
using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using BiblioGest.Data;

namespace BiblioGest.Forms
{
    public partial class FrmLivres : Form
    {
       

     
        private int? livreSelectionneId = null;

        public FrmLivres()
        {
            InitializeComponent();
            Load += FrmLivres_Load;
            nudTotal.ValueChanged += NudTotal_ValueChanged;
            btnAjouter.Click += BtnAjouter_Click;
            btnModifier.Click += BtnModifier_Click;
            btnSupprimer.Click += BtnSupprimer_Click;
            btnNouveau.Click += BtnNouveau_Click;
            txtRecherche.TextChanged += TxtRecherche_TextChanged;
            dgvLivres.CellClick += DgvLivres_CellClick;
        }

  

        

 

        private void NudTotal_ValueChanged(object? sender, EventArgs e)
        {
            if (nudDisponibles.Value > nudTotal.Value)
                nudDisponibles.Value = nudTotal.Value;
        }

        private void FrmLivres_Load(
            object? sender,
            EventArgs e)
        {
            if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            ChargerCategories();
            ChargerLivres();
        }

        
        private void ChargerCategories()
        {
            try
            {
                using (SqlConnection connexion =
                    Database.GetConnection())
                {
                    connexion.Open();

                    string sql = @"
                        SELECT CategoryId, NomCategorie
                        FROM dbo.Categories
                        ORDER BY NomCategorie;
                    ";

                    using (SqlDataAdapter adaptateur =
                        new SqlDataAdapter(sql, connexion))
                    {
                        DataTable table = new DataTable();

                        adaptateur.Fill(table);

                        cmbCategories.DataSource = null;
                        cmbCategories.DisplayMember = "NomCategorie";
                        cmbCategories.ValueMember = "CategoryId";
                        cmbCategories.DataSource = table;
                        cmbCategories.SelectedIndex = -1;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur de chargement des catégories :\n" +
                    ex.Message,
                    "BiblioGest",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        
        private void ChargerLivres(string recherche = "")
        {
            try
            {
                using (SqlConnection connexion =
                    Database.GetConnection())
                {
                    connexion.Open();

                    string sql = @"
                        SELECT
                            L.LivreId,
                            L.ISBN,
                            L.Titre,
                            L.Auteur,
                            L.CategoryId,
                            C.NomCategorie AS Categorie,
                            L.Annee,
                            L.NombreExemplaires,
                            L.ExemplairesDisponibles
                        FROM dbo.Livres L
                        INNER JOIN dbo.Categories C
                            ON L.CategoryId = C.CategoryId
                        WHERE
                            L.ISBN LIKE @Recherche
                            OR L.Titre LIKE @Recherche
                            OR L.Auteur LIKE @Recherche
                            OR C.NomCategorie LIKE @Recherche
                        ORDER BY L.LivreId DESC;
                    ";

                    using (SqlDataAdapter adaptateur =
                        new SqlDataAdapter(sql, connexion))
                    {
                        adaptateur.SelectCommand.Parameters.AddWithValue(
                            "@Recherche",
                            "%" + recherche + "%"
                        );

                        DataTable table = new DataTable();

                        adaptateur.Fill(table);

                        dgvLivres.DataSource = table;

                        if (dgvLivres.Columns.Contains("LivreId"))
                            dgvLivres.Columns["LivreId"].Visible = false;

                        if (dgvLivres.Columns.Contains("CategoryId"))
                            dgvLivres.Columns["CategoryId"].Visible = false;

                        ConfigurerColonnes();

                        dgvLivres.ClearSelection();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur de chargement des livres :\n" +
                    ex.Message,
                    "BiblioGest",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

      
        private void ConfigurerColonnes()
        {
            if (dgvLivres.Columns.Contains("ISBN"))
                dgvLivres.Columns["ISBN"].HeaderText = "ISBN";

            if (dgvLivres.Columns.Contains("Titre"))
                dgvLivres.Columns["Titre"].HeaderText = "Titre du livre";

            if (dgvLivres.Columns.Contains("Auteur"))
                dgvLivres.Columns["Auteur"].HeaderText = "Auteur";

            if (dgvLivres.Columns.Contains("Categorie"))
                dgvLivres.Columns["Categorie"].HeaderText = "Catégorie";

            if (dgvLivres.Columns.Contains("Annee"))
                dgvLivres.Columns["Annee"].HeaderText = "Année";

            if (dgvLivres.Columns.Contains("NombreExemplaires"))
                dgvLivres.Columns["NombreExemplaires"].HeaderText = "Total";

            if (dgvLivres.Columns.Contains("ExemplairesDisponibles"))
                dgvLivres.Columns["ExemplairesDisponibles"].HeaderText =
                    "Disponibles";
        }

        

        private bool ValiderFormulaire()
        {
            if (string.IsNullOrWhiteSpace(txtISBN.Text))
            {
                MessageBox.Show("Veuillez saisir l'ISBN du livre.");
                txtISBN.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtTitre.Text))
            {
                MessageBox.Show("Veuillez saisir le titre du livre.");
                txtTitre.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtAuteur.Text))
            {
                MessageBox.Show("Veuillez saisir le nom de l'auteur.");
                txtAuteur.Focus();
                return false;
            }

            if (cmbCategories.SelectedValue == null)
            {
                MessageBox.Show(
                    "Veuillez sélectionner une catégorie. " +
                    "Vérifiez que des catégories existent.",
                    "BiblioGest",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                cmbCategories.Focus();
                return false;
            }

            if (nudDisponibles.Value > nudTotal.Value)
            {
                MessageBox.Show(
                    "Les exemplaires disponibles ne peuvent pas " +
                    "dépasser le nombre total.",
                    "BiblioGest",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return false;
            }

            return true;
        }

       

        private bool ISBNExiste(
            SqlConnection connexion,
            string isbn,
            int? livreId = null)
        {
            string sql = @"
                SELECT COUNT(*)
                FROM dbo.Livres
                WHERE ISBN = @ISBN
            ";

            if (livreId.HasValue)
            {
                sql += " AND LivreId <> @LivreId";
            }

            using (SqlCommand commande =
                new SqlCommand(sql, connexion))
            {
                commande.Parameters.AddWithValue("@ISBN", isbn);

                if (livreId.HasValue)
                {
                    commande.Parameters.AddWithValue(
                        "@LivreId",
                        livreId.Value
                    );
                }

                return Convert.ToInt32(
                    commande.ExecuteScalar()
                ) > 0;
            }
        }

        
        private void BtnAjouter_Click(object? sender, EventArgs e)
        {
            if (!ValiderFormulaire())
                return;

            try
            {
                using (SqlConnection connexion =
                    Database.GetConnection())
                {
                    connexion.Open();

                    string isbn = txtISBN.Text.Trim();

                    if (ISBNExiste(connexion, isbn))
                    {
                        MessageBox.Show(
                            "Un livre avec cet ISBN existe déjà.",
                            "ISBN déjà utilisé",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );

                        return;
                    }

                    string sql = @"
                        INSERT INTO dbo.Livres
                        (
                            ISBN,
                            Titre,
                            Auteur,
                            CategoryId,
                            Annee,
                            NombreExemplaires,
                            ExemplairesDisponibles
                        )
                        VALUES
                        (
                            @ISBN,
                            @Titre,
                            @Auteur,
                            @CategoryId,
                            @Annee,
                            @NombreExemplaires,
                            @ExemplairesDisponibles
                        );
                    ";

                    using (SqlCommand commande =
                        new SqlCommand(sql, connexion))
                    {
                        AjouterParametresLivre(commande);

                        commande.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Livre ajouté avec succès !",
                    "BiblioGest",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                ViderFormulaire();
                ChargerLivres(txtRecherche.Text.Trim());
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur lors de l'ajout du livre :\n" +
                    ex.Message,
                    "BiblioGest",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        

        private void AjouterParametresLivre(
            SqlCommand commande)
        {
            commande.Parameters.AddWithValue(
                "@ISBN",
                txtISBN.Text.Trim()
            );

            commande.Parameters.AddWithValue(
                "@Titre",
                txtTitre.Text.Trim()
            );

            commande.Parameters.AddWithValue(
                "@Auteur",
                txtAuteur.Text.Trim()
            );

            commande.Parameters.AddWithValue(
                "@CategoryId",
                Convert.ToInt32(cmbCategories.SelectedValue)
            );

            commande.Parameters.AddWithValue(
                "@Annee",
                Convert.ToInt32(nudAnnee.Value)
            );

            commande.Parameters.AddWithValue(
                "@NombreExemplaires",
                Convert.ToInt32(nudTotal.Value)
            );

            commande.Parameters.AddWithValue(
                "@ExemplairesDisponibles",
                Convert.ToInt32(nudDisponibles.Value)
            );
        }

     

        private void DgvLivres_CellClick(
            object? sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow ligne =
                dgvLivres.Rows[e.RowIndex];

            livreSelectionneId = Convert.ToInt32(
                ligne.Cells["LivreId"].Value
            );

            txtISBN.Text =
                ligne.Cells["ISBN"].Value?.ToString() ?? "";

            txtTitre.Text =
                ligne.Cells["Titre"].Value?.ToString() ?? "";

            txtAuteur.Text =
                ligne.Cells["Auteur"].Value?.ToString() ?? "";

            cmbCategories.SelectedValue =
                Convert.ToInt32(ligne.Cells["CategoryId"].Value);

            nudAnnee.Value =
                Convert.ToDecimal(ligne.Cells["Annee"].Value);

            nudTotal.Value =
                Convert.ToDecimal(ligne.Cells["NombreExemplaires"].Value);

            nudDisponibles.Value =
                Convert.ToDecimal(
                    ligne.Cells["ExemplairesDisponibles"].Value
                );
        }

       

        private void BtnModifier_Click(object? sender, EventArgs e)
        {
            if (livreSelectionneId == null)
            {
                MessageBox.Show(
                    "Veuillez sélectionner un livre dans le tableau.",
                    "BiblioGest",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            if (!ValiderFormulaire())
                return;

            try
            {
                using (SqlConnection connexion =
                    Database.GetConnection())
                {
                    connexion.Open();

                    string isbn = txtISBN.Text.Trim();

                    if (ISBNExiste(
                        connexion,
                        isbn,
                        livreSelectionneId.Value))
                    {
                        MessageBox.Show(
                            "Cet ISBN est déjà utilisé par un autre livre.",
                            "ISBN déjà utilisé",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );

                        return;
                    }

                    string sql = @"
                        UPDATE dbo.Livres
                        SET
                            ISBN = @ISBN,
                            Titre = @Titre,
                            Auteur = @Auteur,
                            CategoryId = @CategoryId,
                            Annee = @Annee,
                            NombreExemplaires = @NombreExemplaires,
                            ExemplairesDisponibles = @ExemplairesDisponibles
                        WHERE LivreId = @LivreId;
                    ";

                    using (SqlCommand commande =
                        new SqlCommand(sql, connexion))
                    {
                        AjouterParametresLivre(commande);

                        commande.Parameters.AddWithValue(
                            "@LivreId",
                            livreSelectionneId.Value
                        );

                        int lignes = commande.ExecuteNonQuery();

                        if (lignes == 0)
                        {
                            MessageBox.Show("Livre introuvable.");
                            return;
                        }
                    }
                }

                MessageBox.Show(
                    "Livre modifié avec succès !",
                    "BiblioGest",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                ViderFormulaire();
                ChargerLivres(txtRecherche.Text.Trim());
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur lors de la modification :\n" +
                    ex.Message,
                    "BiblioGest",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void BtnSupprimer_Click(object? sender, EventArgs e)
        {
            if (livreSelectionneId == null)
            {
                MessageBox.Show(
                    "Veuillez sélectionner un livre à supprimer.",
                    "BiblioGest",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            DialogResult confirmation = MessageBox.Show(
                "Voulez-vous vraiment supprimer ce livre ?",
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirmation != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection connexion =
                    Database.GetConnection())
                {
                    connexion.Open();

                    using (SqlCommand verification = new SqlCommand(
                        "SELECT COUNT(*) FROM dbo.Emprunts WHERE LivreId = @LivreId;",
                        connexion))
                    {
                        verification.Parameters.Add(
                            "@LivreId",
                            SqlDbType.Int
                        ).Value = livreSelectionneId.Value;

                        if (Convert.ToInt32(verification.ExecuteScalar()) > 0)
                        {
                            MessageBox.Show(
                                "Ce livre a déjà été emprunté et ne peut pas être supprimé.",
                                "Suppression impossible",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning
                            );
                            return;
                        }
                    }

                    string sql = @"
                        DELETE FROM dbo.Livres
                        WHERE LivreId = @LivreId;
                    ";

                    using (SqlCommand commande =
                        new SqlCommand(sql, connexion))
                    {
                        commande.Parameters.Add(
                            "@LivreId",
                            SqlDbType.Int
                        ).Value = livreSelectionneId.Value;

                        commande.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Livre supprimé avec succès !",
                    "BiblioGest",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                ViderFormulaire();
                ChargerLivres(txtRecherche.Text.Trim());
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                MessageBox.Show(
                    "Impossible de supprimer ce livre car il est " +
                    "associé à un ou plusieurs emprunts.",
                    "Suppression impossible",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur lors de la suppression :\n" +
                    ex.Message,
                    "BiblioGest",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

    

        private void TxtRecherche_TextChanged(
            object? sender,
            EventArgs e)
        {
            ChargerLivres(txtRecherche.Text.Trim());
        }

        private void BtnNouveau_Click(object? sender, EventArgs e)
        {
            ViderFormulaire();
        }

        private void ViderFormulaire()
        {
            livreSelectionneId = null;

            txtISBN.Clear();
            txtTitre.Clear();
            txtAuteur.Clear();

            cmbCategories.SelectedIndex = -1;

            nudAnnee.Value = DateTime.Now.Year;
            nudTotal.Value = 1;
            nudDisponibles.Value = 1;

            dgvLivres.ClearSelection();

            txtISBN.Focus();
        }
    }
}
