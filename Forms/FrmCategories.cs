
using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using BiblioGest.Data;

namespace BiblioGest.Forms
{
    public partial class FrmCategories : Form
    {

        private int? categorieSelectionneeId = null;

        public FrmCategories()
        {
            InitializeComponent();

            Load += FrmCategories_Load;
            btnAjouter.Click += BtnAjouter_Click;
            btnModifier.Click += BtnModifier_Click;
            btnSupprimer.Click += BtnSupprimer_Click;
            btnNouveau.Click += BtnNouveau_Click;
            txtRecherche.TextChanged += TxtRecherche_TextChanged;
            dgvCategories.CellClick += DgvCategories_CellClick;
        }


        private void FrmCategories_Load(object? sender, EventArgs e)
        {
            if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            ChargerCategories();
        }



        private void ChargerCategories(string recherche = "")
        {
            try
            {
                string sql = @"
                    SELECT CategoryId, NomCategorie
                    FROM dbo.Categories
                    WHERE NomCategorie LIKE @Recherche
                    ORDER BY NomCategorie;
                ";

                using (SqlConnection connexion =
                    Database.GetConnection())

                using (SqlDataAdapter adaptateur =
                    new SqlDataAdapter(sql, connexion))
                {
                    adaptateur.SelectCommand.Parameters.Add(
                        "@Recherche",
                        SqlDbType.NVarChar,
                        100
                    ).Value = "%" + recherche + "%";

                    DataTable table = new DataTable();

                    adaptateur.Fill(table);

                    dgvCategories.DataSource = table;

                    if (dgvCategories.Columns.Contains("CategoryId"))
                    {
                        dgvCategories.Columns["CategoryId"].Visible = false;
                    }

                    if (dgvCategories.Columns.Contains("NomCategorie"))
                    {
                        dgvCategories.Columns["NomCategorie"].HeaderText =
                            "Nom de la catégorie";

                        dgvCategories.Columns["NomCategorie"].FillWeight = 100;
                    }

                    dgvCategories.ClearSelection();
                    categorieSelectionneeId = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur lors du chargement des catégories :\n"
                    + ex.Message,
                    "BiblioGest",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }



        private void BtnAjouter_Click(object? sender, EventArgs e)
        {
            string nom = txtNomCategorie.Text.Trim();

            if (string.IsNullOrWhiteSpace(nom))
            {
                MessageBox.Show(
                    "Veuillez saisir le nom de la catégorie.",
                    "BiblioGest",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtNomCategorie.Focus();
                return;
            }

            try
            {
                using (SqlConnection connexion =
                    Database.GetConnection())
                {
                    connexion.Open();

                    string sql = @"
                        INSERT INTO dbo.Categories (NomCategorie)
                        VALUES (@NomCategorie);
                    ";

                    using (SqlCommand commande =
                        new SqlCommand(sql, connexion))
                    {
                        commande.Parameters.Add(
                            "@NomCategorie",
                            SqlDbType.NVarChar,
                            100
                        ).Value = nom;

                        commande.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Catégorie ajoutée avec succès !",
                    "BiblioGest",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                ViderFormulaire();
                txtRecherche.Clear();
                ChargerCategories();
            }
            catch (SqlException ex) when (
                ex.Number == 2601 || ex.Number == 2627)
            {
                MessageBox.Show(
                    "Cette catégorie existe déjà.",
                    "BiblioGest",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur lors de l'ajout :\n" + ex.Message,
                    "BiblioGest",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }



        private void DgvCategories_CellClick(
            object? sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow ligne =
                dgvCategories.Rows[e.RowIndex];

            categorieSelectionneeId =
                Convert.ToInt32(ligne.Cells["CategoryId"].Value);

            txtNomCategorie.Text =
                ligne.Cells["NomCategorie"].Value?.ToString() ?? "";
        }

        private void BtnModifier_Click(object? sender, EventArgs e)
        {
            if (categorieSelectionneeId == null)
            {
                MessageBox.Show(
                    "Veuillez sélectionner une catégorie dans le tableau.",
                    "BiblioGest",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            string nom = txtNomCategorie.Text.Trim();

            if (string.IsNullOrWhiteSpace(nom))
            {
                MessageBox.Show("Veuillez saisir un nom de catégorie.");
                return;
            }

            try
            {
                using (SqlConnection connexion =
                    Database.GetConnection())
                {
                    connexion.Open();

                    string sql = @"
                        UPDATE dbo.Categories
                        SET NomCategorie = @NomCategorie
                        WHERE CategoryId = @CategoryId;
                    ";

                    using (SqlCommand commande =
                        new SqlCommand(sql, connexion))
                    {
                        commande.Parameters.Add(
                            "@NomCategorie",
                            SqlDbType.NVarChar,
                            100
                        ).Value = nom;

                        commande.Parameters.Add(
                            "@CategoryId",
                            SqlDbType.Int
                        ).Value = categorieSelectionneeId.Value;

                        if (commande.ExecuteNonQuery() == 0)
                        {
                            MessageBox.Show("Catégorie introuvable.");
                            return;
                        }
                    }
                }

                MessageBox.Show(
                    "Catégorie modifiée avec succès !",
                    "BiblioGest",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                ViderFormulaire();
                txtRecherche.Clear();
                ChargerCategories();
            }
            catch (SqlException ex) when (
                ex.Number == 2601 || ex.Number == 2627)
            {
                MessageBox.Show(
                    "Une catégorie portant ce nom existe déjà.",
                    "BiblioGest",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur lors de la modification :\n" + ex.Message,
                    "BiblioGest",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }



        private void BtnSupprimer_Click(object? sender, EventArgs e)
        {
            if (categorieSelectionneeId == null)
            {
                MessageBox.Show(
                    "Veuillez sélectionner une catégorie à supprimer.",
                    "BiblioGest",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            DialogResult confirmation = MessageBox.Show(
                "Voulez-vous vraiment supprimer cette catégorie ?",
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

                    string sql = @"
                        DELETE FROM dbo.Categories
                        WHERE CategoryId = @CategoryId;
                    ";

                    using (SqlCommand commande =
                        new SqlCommand(sql, connexion))
                    {
                        commande.Parameters.Add(
                            "@CategoryId",
                            SqlDbType.Int
                        ).Value = categorieSelectionneeId.Value;

                        commande.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Catégorie supprimée avec succès !",
                    "BiblioGest",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                ViderFormulaire();
                ChargerCategories(txtRecherche.Text.Trim());
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                MessageBox.Show(
                    "Impossible de supprimer cette catégorie : " +
                    "elle est utilisée par un ou plusieurs livres.",
                    "Suppression impossible",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur lors de la suppression :\n" + ex.Message,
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
            ChargerCategories(txtRecherche.Text.Trim());
        }


        private void BtnNouveau_Click(object? sender, EventArgs e)
        {
            ViderFormulaire();
        }

        private void ViderFormulaire()
        {
            txtNomCategorie.Clear();
            categorieSelectionneeId = null;

            dgvCategories.ClearSelection();

            txtNomCategorie.Focus();
        }
    }
}
