
using System;
using System.ComponentModel;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using BiblioGest.Data;

namespace BiblioGest.Forms
{
    public partial class Form1 : Form
    {


        public Form1()
        {
            InitializeComponent();

            btnQuitter.Click += BtnQuitter_Click;
            btnLivres.Click += BtnLivres_Click;
            btnRecherche.Click += BtnRecherche_Click;
            btnAdherents.Click += BtnAdherents_Click;
            btnEmprunts.Click += BtnEmprunts_Click;
        }



        private void BtnQuitter_Click(object? sender, EventArgs e)
        {
            DialogResult reponse = MessageBox.Show(
                "Voulez-vous vraiment quitter BiblioGest ?",
                "Confirmation de fermeture",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (reponse == DialogResult.Yes)
            {
                Close();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
        }

        private void button2_Click(object sender, EventArgs e)
        {
        }

        private void pnlMenu_Paint(object sender, PaintEventArgs e)
        {
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void dataGridView1_CellContentClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
        }


        private void Form1_Load(object sender, EventArgs e)
        {
            if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            ChargerStatistiques();
            ChargerDerniersLivres();
        }



        private void MettreAJourLabel(string nom, string valeur)
        {
            Control[] controles = this.Controls.Find(nom, true);

            if (controles.Length > 0 && controles[0] is Label lbl)
            {
                lbl.Text = valeur;
            }
        }



        private void ChargerStatistiques()
        {
            try
            {
                using (SqlConnection connexion = Database.GetConnection())
                {
                    connexion.Open();

                    string sql = @"
                        SELECT
                            (SELECT COUNT(*) FROM dbo.Livres) AS TotalLivres,
                            (SELECT COUNT(*) FROM dbo.Categories) AS TotalCategories,
                            (SELECT COUNT(*) FROM dbo.Adherents) AS TotalAdherents,
                            (SELECT COUNT(*) FROM dbo.Emprunts
                             WHERE DateRetourReelle IS NULL) AS TotalEmprunts;
                    ";

                    using (SqlCommand commande =
                        new SqlCommand(sql, connexion))
                    using (SqlDataReader lecteur =
                        commande.ExecuteReader())
                    {
                        if (lecteur.Read())
                        {
                            MettreAJourLabel(
                                "lblNombreLivres",
                                lecteur["TotalLivres"].ToString() ?? "0"
                            );

                            MettreAJourLabel(
                                "lblNombreCategories",
                                lecteur["TotalCategories"].ToString() ?? "0"
                            );

                            MettreAJourLabel(
                                "lblNombreAdherents",
                                lecteur["TotalAdherents"].ToString() ?? "0"
                            );

                            MettreAJourLabel(
                                "lblNombreEmprunts",
                                lecteur["TotalEmprunts"].ToString() ?? "0"
                            );
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur de chargement des statistiques :\n" + ex.Message,
                    "BiblioGest",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        private void ChargerDerniersLivres()
        {
            try
            {
                string sql = @"
                    SELECT TOP 10
                        L.ISBN,
                        L.Titre,
                        L.Auteur,
                        C.NomCategorie AS Categorie,
                        L.NombreExemplaires,
                        L.ExemplairesDisponibles
                    FROM dbo.Livres L
                    INNER JOIN dbo.Categories C
                        ON L.CategoryId = C.CategoryId
                    ORDER BY L.LivreId DESC;
                ";

                using (SqlConnection connexion = Database.GetConnection())
                using (SqlDataAdapter adaptateur =
                    new SqlDataAdapter(sql, connexion))
                {
                    DataTable table = new DataTable();

                    adaptateur.Fill(table);

                    dgvDerniersLivres.DataSource = table;

                    if (dgvDerniersLivres.Columns.Contains("ISBN"))
                        dgvDerniersLivres.Columns["ISBN"].HeaderText = "ISBN";

                    if (dgvDerniersLivres.Columns.Contains("Titre"))
                        dgvDerniersLivres.Columns["Titre"].HeaderText = "Titre";

                    if (dgvDerniersLivres.Columns.Contains("Auteur"))
                        dgvDerniersLivres.Columns["Auteur"].HeaderText = "Auteur";

                    if (dgvDerniersLivres.Columns.Contains("Categorie"))
                        dgvDerniersLivres.Columns["Categorie"].HeaderText = "Catégorie";

                    if (dgvDerniersLivres.Columns.Contains("NombreExemplaires"))
                        dgvDerniersLivres.Columns["NombreExemplaires"].HeaderText =
                            "Exemplaires totaux";

                    if (dgvDerniersLivres.Columns.Contains("ExemplairesDisponibles"))
                        dgvDerniersLivres.Columns["ExemplairesDisponibles"].HeaderText =
                            "Exemplaires disponibles";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur de chargement des livres :\n" + ex.Message,
                    "BiblioGest",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }



        private void btnCategories_Click(object sender, EventArgs e)
        {
            using (BiblioGest.Forms.FrmCategories formulaire =
                new BiblioGest.Forms.FrmCategories())
            {
                formulaire.ShowDialog(this);
            }

            ChargerStatistiques();
            ChargerDerniersLivres();
        }



        private void BtnLivres_Click(object? sender, EventArgs e)
        {
            using (BiblioGest.Forms.FrmLivres formulaire =
                new BiblioGest.Forms.FrmLivres())
            {
                formulaire.ShowDialog(this);
            }

            ChargerStatistiques();
            ChargerDerniersLivres();
        }



        private void BtnRecherche_Click(object? sender, EventArgs e)
        {
            using (BiblioGest.Forms.FrmRecherche formulaire =
                new BiblioGest.Forms.FrmRecherche())
            {
                formulaire.ShowDialog(this);
            }
        }

        private void BtnAdherents_Click(object? sender, EventArgs e)
        {
            using (FrmAdherents formulaire = new())
                formulaire.ShowDialog(this);

            ChargerStatistiques();
        }

        private void BtnEmprunts_Click(object? sender, EventArgs e)
        {
            using (FrmEmprunts formulaire = new())
                formulaire.ShowDialog(this);

            ChargerStatistiques();
            ChargerDerniersLivres();
        }
    }
}
