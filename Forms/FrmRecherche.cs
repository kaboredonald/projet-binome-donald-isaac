
using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using BiblioGest.Data;

namespace BiblioGest.Forms
{
    public partial class FrmRecherche : Form
    {
        private bool filtresActifs;

        public FrmRecherche()
        {
            InitializeComponent();

            Load += FrmRecherche_Load;
            btnRechercher.Click += BtnRechercher_Click;
            btnToutAfficher.Click += BtnToutAfficher_Click;
            txtTitre.KeyDown += TxtRecherche_KeyDown;
            txtAuteur.KeyDown += TxtRecherche_KeyDown;
            txtISBN.KeyDown += TxtRecherche_KeyDown;
            cmbCategories.SelectedIndexChanged += Filtres_Changed;
            cmbDisponibilite.SelectedIndexChanged += Filtres_Changed;
            cmbTri.SelectedIndexChanged += Filtres_Changed;
            cmbOrdre.SelectedIndexChanged += Filtres_Changed;
        }


        private void FrmRecherche_Load(
            object? sender,
            EventArgs e)
        {
            if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            ChargerCategories();
            filtresActifs = true;
            ChargerLivres();
        }

        private void ChargerCategories()
        {
            try
            {
                using SqlConnection connexion = Database.GetConnection();
                using SqlDataAdapter adaptateur = new(
                    "SELECT CategoryId, NomCategorie FROM dbo.Categories ORDER BY NomCategorie;",
                    connexion);
                DataTable categories = new();
                adaptateur.Fill(categories);

                DataRow toutes = categories.NewRow();
                toutes["CategoryId"] = 0;
                toutes["NomCategorie"] = "Toutes les catégories";
                categories.Rows.InsertAt(toutes, 0);

                cmbCategories.DisplayMember = "NomCategorie";
                cmbCategories.ValueMember = "CategoryId";
                cmbCategories.DataSource = categories;
                cmbCategories.SelectedValue = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur lors du chargement des catégories :\n" + ex.Message,
                    "BiblioGest",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void ChargerLivres()
        {
            try
            {
                string colonneTri = cmbTri.SelectedIndex switch
                {
                    1 => "L.Auteur",
                    2 => "C.NomCategorie",
                    3 => "L.Annee",
                    4 => "L.ExemplairesDisponibles",
                    _ => "L.Titre"
                };
                string colonneSecondaire = cmbTri.SelectedIndex == 0
                    ? "L.Auteur"
                    : "L.Titre";
                string ordreTri = cmbOrdre.SelectedIndex == 1
                    ? "DESC"
                    : "ASC";

                string sql = $@"
                    SELECT
                        L.ISBN,
                        L.Titre,
                        L.Auteur,
                        C.NomCategorie AS Categorie,
                        L.Annee,
                        L.NombreExemplaires,
                        L.ExemplairesDisponibles
                    FROM dbo.Livres L
                    INNER JOIN dbo.Categories C
                        ON L.CategoryId = C.CategoryId
                    WHERE
                        (@Titre = N'' OR L.Titre LIKE @MotifTitre)
                        AND (@Auteur = N'' OR L.Auteur LIKE @MotifAuteur)
                        AND (@ISBN = N'' OR L.ISBN LIKE @MotifISBN)
                        AND (@CategoryId = 0 OR L.CategoryId = @CategoryId)
                        AND (
                            @Disponibilite = 0
                            OR (@Disponibilite = 1 AND L.ExemplairesDisponibles > 0)
                            OR (@Disponibilite = 2 AND L.ExemplairesDisponibles = 0)
                        )
                    ORDER BY {colonneTri} {ordreTri}, {colonneSecondaire} ASC, L.ISBN ASC;
                ";

                using SqlConnection connexion = Database.GetConnection();
                using SqlCommand commande = new(sql, connexion);
                commande.Parameters.Add("@Titre", SqlDbType.NVarChar, 200)
                    .Value = txtTitre.Text.Trim();
                commande.Parameters.Add("@MotifTitre", SqlDbType.NVarChar, 202)
                    .Value = "%" + txtTitre.Text.Trim() + "%";
                commande.Parameters.Add("@Auteur", SqlDbType.NVarChar, 150)
                    .Value = txtAuteur.Text.Trim();
                commande.Parameters.Add("@MotifAuteur", SqlDbType.NVarChar, 152)
                    .Value = "%" + txtAuteur.Text.Trim() + "%";
                commande.Parameters.Add("@ISBN", SqlDbType.NVarChar, 20)
                    .Value = txtISBN.Text.Trim();
                commande.Parameters.Add("@MotifISBN", SqlDbType.NVarChar, 22)
                    .Value = "%" + txtISBN.Text.Trim() + "%";
                commande.Parameters.Add("@CategoryId", SqlDbType.Int)
                    .Value = cmbCategories.SelectedValue ?? 0;
                commande.Parameters.Add("@Disponibilite", SqlDbType.Int)
                    .Value = cmbDisponibilite.SelectedIndex;

                using SqlDataAdapter adaptateur = new(commande);
                DataTable table = new();
                adaptateur.Fill(table);
                dgvResultats.DataSource = table;
                ConfigurerColonnes();
                lblResultats.Text = table.Rows.Count +
                    (table.Rows.Count == 1 ? " livre trouvé." : " livres trouvés.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur lors de la recherche :\n" + ex.Message,
                    "BiblioGest",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }



        private void ConfigurerColonnes()
        {
            if (dgvResultats.Columns.Contains("ISBN"))
                dgvResultats.Columns["ISBN"].HeaderText = "ISBN";

            if (dgvResultats.Columns.Contains("Titre"))
                dgvResultats.Columns["Titre"].HeaderText = "Titre du livre";

            if (dgvResultats.Columns.Contains("Auteur"))
                dgvResultats.Columns["Auteur"].HeaderText = "Auteur";

            if (dgvResultats.Columns.Contains("Categorie"))
                dgvResultats.Columns["Categorie"].HeaderText = "Catégorie";

            if (dgvResultats.Columns.Contains("Annee"))
                dgvResultats.Columns["Annee"].HeaderText = "Année";

            if (dgvResultats.Columns.Contains("NombreExemplaires"))
                dgvResultats.Columns["NombreExemplaires"].HeaderText =
                    "Exemplaires totaux";

            if (dgvResultats.Columns.Contains("ExemplairesDisponibles"))
                dgvResultats.Columns["ExemplairesDisponibles"].HeaderText =
                    "Disponibles";
        }


        private void BtnRechercher_Click(
            object? sender,
            EventArgs e)
        {
            ChargerLivres();
        }

        private void TxtRecherche_KeyDown(
            object? sender,
            KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                ChargerLivres();
            }
        }

        private void Filtres_Changed(object? sender, EventArgs e)
        {
            if (filtresActifs && !IsDisposed)
                ChargerLivres();
        }

        private void BtnToutAfficher_Click(
            object? sender,
            EventArgs e)
        {
            filtresActifs = false;
            txtTitre.Clear();
            txtAuteur.Clear();
            txtISBN.Clear();
            cmbCategories.SelectedValue = 0;
            cmbDisponibilite.SelectedIndex = 0;
            cmbTri.SelectedIndex = 0;
            cmbOrdre.SelectedIndex = 0;
            filtresActifs = true;
            ChargerLivres();
        }
    }
}
