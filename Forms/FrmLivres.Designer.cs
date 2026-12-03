#nullable disable
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace BiblioGest.Forms
{
    partial class FrmLivres
    {
        private IContainer components = null;
        private TextBox txtISBN;
        private TextBox txtTitre;
        private TextBox txtAuteur;
        private TextBox txtRecherche;
        private ComboBox cmbCategories;
        private NumericUpDown nudAnnee;
        private NumericUpDown nudTotal;
        private NumericUpDown nudDisponibles;
        private DataGridView dgvLivres;
        private Button btnAjouter;
        private Button btnModifier;
        private Button btnSupprimer;
        private Button btnNouveau;
        private Panel pnlEntete;
        private Panel pnlContenu;
        private TableLayoutPanel layoutPrincipal;
        private Label lblTitre;
        private Label lblSousTitre;
        private Label lblISBN;
        private Label lblTitreLivre;
        private Label lblAuteur;
        private Label lblCategorie;
        private Label lblAnnee;
        private Label lblTotal;
        private Label lblDisponibles;
        private Label lblRecherche;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            txtISBN = new TextBox();
            txtTitre = new TextBox();
            txtAuteur = new TextBox();
            txtRecherche = new TextBox();
            cmbCategories = new ComboBox();
            nudAnnee = new NumericUpDown();
            nudTotal = new NumericUpDown();
            nudDisponibles = new NumericUpDown();
            dgvLivres = new DataGridView();
            btnAjouter = new Button();
            btnModifier = new Button();
            btnSupprimer = new Button();
            btnNouveau = new Button();
            pnlEntete = new Panel();
            pnlContenu = new Panel();
            layoutPrincipal = new TableLayoutPanel();
            lblTitre = new Label();
            lblSousTitre = new Label();
            lblISBN = new Label();
            lblTitreLivre = new Label();
            lblAuteur = new Label();
            lblCategorie = new Label();
            lblAnnee = new Label();
            lblTotal = new Label();
            lblDisponibles = new Label();
            lblRecherche = new Label();
            txtISBN.Name = "txtISBN";
            txtTitre.Name = "txtTitre";
            txtAuteur.Name = "txtAuteur";
            txtRecherche.Name = "txtRecherche";
            cmbCategories.Name = "cmbCategories";
            nudAnnee.Name = "nudAnnee";
            nudTotal.Name = "nudTotal";
            nudDisponibles.Name = "nudDisponibles";
            dgvLivres.Name = "dgvLivres";
            btnAjouter.Name = "btnAjouter";
            btnModifier.Name = "btnModifier";
            btnSupprimer.Name = "btnSupprimer";
            btnNouveau.Name = "btnNouveau";
            pnlEntete.Name = "pnlEntete";
            pnlContenu.Name = "pnlContenu";
            layoutPrincipal.Name = "layoutPrincipal";
            lblTitre.Name = "lblTitre";
            lblSousTitre.Name = "lblSousTitre";
            lblISBN.Name = "lblISBN";
            lblTitreLivre.Name = "lblTitreLivre";
            lblAuteur.Name = "lblAuteur";
            lblCategorie.Name = "lblCategorie";
            lblAnnee.Name = "lblAnnee";
            lblTotal.Name = "lblTotal";
            lblDisponibles.Name = "lblDisponibles";
            lblRecherche.Name = "lblRecherche";
            SuspendLayout();
            pnlEntete.SuspendLayout();
            pnlContenu.SuspendLayout();
            layoutPrincipal.SuspendLayout();

            layoutPrincipal.ColumnCount = 1;
            layoutPrincipal.RowCount = 2;
            layoutPrincipal.Dock = DockStyle.Fill;
            layoutPrincipal.Margin = Padding.Empty;
            layoutPrincipal.Padding = Padding.Empty;
            layoutPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 85F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutPrincipal.Controls.Add(pnlEntete, 0, 0);
            layoutPrincipal.Controls.Add(pnlContenu, 0, 1);

            pnlEntete.Dock = DockStyle.Fill;
            pnlEntete.BackColor = Color.FromArgb(30, 41, 59);
            pnlEntete.Controls.Add(lblTitre);
            pnlEntete.Controls.Add(lblSousTitre);
            lblTitre.AutoSize = true;
            lblTitre.Location = new Point(25, 12);
            lblTitre.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitre.ForeColor = Color.White;
            lblTitre.Text = "Gestion des livres";
            lblSousTitre.AutoSize = true;
            lblSousTitre.Location = new Point(28, 53);
            lblSousTitre.ForeColor = Color.FromArgb(203, 213, 225);
            lblSousTitre.Text = "Gestion du catalogue et des exemplaires";

            pnlContenu.Dock = DockStyle.Fill;
            pnlContenu.BackColor = Color.FromArgb(245, 247, 250);
            pnlContenu.AutoScroll = true;
            pnlContenu.Controls.Add(lblISBN);
            pnlContenu.Controls.Add(txtISBN);
            pnlContenu.Controls.Add(lblTitreLivre);
            pnlContenu.Controls.Add(txtTitre);
            pnlContenu.Controls.Add(lblAuteur);
            pnlContenu.Controls.Add(txtAuteur);
            pnlContenu.Controls.Add(lblCategorie);
            pnlContenu.Controls.Add(cmbCategories);
            pnlContenu.Controls.Add(lblAnnee);
            pnlContenu.Controls.Add(nudAnnee);
            pnlContenu.Controls.Add(lblTotal);
            pnlContenu.Controls.Add(nudTotal);
            pnlContenu.Controls.Add(lblDisponibles);
            pnlContenu.Controls.Add(nudDisponibles);
            pnlContenu.Controls.Add(btnAjouter);
            pnlContenu.Controls.Add(btnModifier);
            pnlContenu.Controls.Add(btnSupprimer);
            pnlContenu.Controls.Add(btnNouveau);
            pnlContenu.Controls.Add(lblRecherche);
            pnlContenu.Controls.Add(txtRecherche);
            pnlContenu.Controls.Add(dgvLivres);

            lblISBN.Text = "ISBN";
            lblISBN.Location = new Point(25, 18);
            lblISBN.AutoSize = true;
            lblISBN.ForeColor = Color.FromArgb(30, 41, 59);
            lblISBN.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txtISBN.Location = new Point(25, 45);
            txtISBN.Size = new Size(220, 32);
            txtISBN.MaxLength = 20;
            txtISBN.PlaceholderText = "Ex. : 978-2-07-036822-8";

            lblTitreLivre.Text = "Titre du livre";
            lblTitreLivre.Location = new Point(270, 18);
            lblTitreLivre.AutoSize = true;
            lblTitreLivre.ForeColor = Color.FromArgb(30, 41, 59);
            lblTitreLivre.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txtTitre.Location = new Point(270, 45);
            txtTitre.Size = new Size(280, 32);
            txtTitre.MaxLength = 200;
            txtTitre.PlaceholderText = "Saisir le titre du livre";

            lblAuteur.Text = "Auteur";
            lblAuteur.Location = new Point(575, 18);
            lblAuteur.AutoSize = true;
            lblAuteur.ForeColor = Color.FromArgb(30, 41, 59);
            lblAuteur.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txtAuteur.Location = new Point(575, 45);
            txtAuteur.Size = new Size(250, 32);
            txtAuteur.MaxLength = 150;
            txtAuteur.PlaceholderText = "Nom et prénom de l'auteur";

            lblCategorie.Text = "Catégorie";
            lblCategorie.Location = new Point(850, 18);
            lblCategorie.AutoSize = true;
            lblCategorie.ForeColor = Color.FromArgb(30, 41, 59);
            lblCategorie.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            cmbCategories.Location = new Point(850, 45);
            cmbCategories.Size = new Size(280, 32);
            cmbCategories.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategories.Font = new Font("Segoe UI", 10F);
            cmbCategories.AccessibleName = "Catégorie du livre";

            lblAnnee.Text = "Année de publication";
            lblAnnee.Location = new Point(25, 100);
            lblAnnee.AutoSize = true;
            lblAnnee.ForeColor = Color.FromArgb(30, 41, 59);
            lblAnnee.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            nudAnnee.Location = new Point(25, 127);
            nudAnnee.Size = new Size(140, 32);
            nudAnnee.Minimum = 0;
            nudAnnee.Maximum = 9999;
            nudAnnee.Value = DateTime.Now.Year;

            lblTotal.Text = "Nombre d'exemplaires";
            lblTotal.Location = new Point(190, 100);
            lblTotal.AutoSize = true;
            lblTotal.ForeColor = Color.FromArgb(30, 41, 59);
            lblTotal.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            nudTotal.Location = new Point(190, 127);
            nudTotal.Size = new Size(150, 32);
            nudTotal.Minimum = 1;
            nudTotal.Maximum = 100000;
            nudTotal.Value = 1;

            lblDisponibles.Text = "Disponibles";
            lblDisponibles.Location = new Point(365, 100);
            lblDisponibles.AutoSize = true;
            lblDisponibles.ForeColor = Color.FromArgb(30, 41, 59);
            lblDisponibles.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            nudDisponibles.Location = new Point(365, 127);
            nudDisponibles.Size = new Size(135, 32);
            nudDisponibles.Minimum = 0;
            nudDisponibles.Maximum = 100000;
            nudDisponibles.Value = 1;

            btnAjouter.Text = "Ajouter";
            btnAjouter.Location = new Point(525, 125);
            btnAjouter.Size = new Size(135, 40);
            btnAjouter.BackColor = Color.FromArgb(37, 99, 235);
            btnModifier.Text = "Modifier";
            btnModifier.Location = new Point(675, 125);
            btnModifier.Size = new Size(135, 40);
            btnModifier.BackColor = Color.FromArgb(5, 150, 105);
            btnSupprimer.Text = "Supprimer";
            btnSupprimer.Location = new Point(825, 125);
            btnSupprimer.Size = new Size(135, 40);
            btnSupprimer.BackColor = Color.FromArgb(185, 28, 28);
            btnNouveau.Text = "Nouveau";
            btnNouveau.Location = new Point(975, 125);
            btnNouveau.Size = new Size(135, 40);
            btnNouveau.BackColor = Color.FromArgb(71, 85, 105);
            btnAjouter.ForeColor = Color.White;
            btnAjouter.FlatStyle = FlatStyle.Flat;
            btnAjouter.FlatAppearance.BorderSize = 0;
            btnAjouter.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAjouter.Cursor = Cursors.Hand;
            btnModifier.ForeColor = Color.White;
            btnModifier.FlatStyle = FlatStyle.Flat;
            btnModifier.FlatAppearance.BorderSize = 0;
            btnModifier.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnModifier.Cursor = Cursors.Hand;
            btnSupprimer.ForeColor = Color.White;
            btnSupprimer.FlatStyle = FlatStyle.Flat;
            btnSupprimer.FlatAppearance.BorderSize = 0;
            btnSupprimer.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSupprimer.Cursor = Cursors.Hand;
            btnNouveau.ForeColor = Color.White;
            btnNouveau.FlatStyle = FlatStyle.Flat;
            btnNouveau.FlatAppearance.BorderSize = 0;
            btnNouveau.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnNouveau.Cursor = Cursors.Hand;

            lblRecherche.Text = "Rechercher un livre";
            lblRecherche.Location = new Point(25, 185);
            lblRecherche.AutoSize = true;
            lblRecherche.ForeColor = Color.FromArgb(30, 41, 59);
            lblRecherche.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txtRecherche.Location = new Point(25, 212);
            txtRecherche.Size = new Size(450, 32);

            dgvLivres.Name = "dgvLivres";
            dgvLivres.Location = new Point(25, 265);
            dgvLivres.Size = new Size(1105, 380);
            dgvLivres.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvLivres.BackgroundColor = Color.White;
            dgvLivres.BorderStyle = BorderStyle.None;
            dgvLivres.GridColor = Color.FromArgb(229, 231, 235);
            dgvLivres.ReadOnly = true;
            dgvLivres.AllowUserToAddRows = false;
            dgvLivres.AllowUserToDeleteRows = false;
            dgvLivres.AllowUserToResizeRows = false;
            dgvLivres.AutoGenerateColumns = true;
            dgvLivres.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLivres.RowHeadersVisible = false;
            dgvLivres.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLivres.MultiSelect = false;
            dgvLivres.EnableHeadersVisualStyles = false;
            dgvLivres.ColumnHeadersHeight = 40;
            dgvLivres.RowTemplate.Height = 35;
            dgvLivres.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 41, 59);
            dgvLivres.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvLivres.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvLivres.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgvLivres.DefaultCellStyle.SelectionForeColor = Color.FromArgb(30, 58, 138);
            dgvLivres.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);

            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(1200, 780);
            MinimumSize = new Size(1000, 650);
            Font = new Font("Segoe UI", 9F);
            StartPosition = FormStartPosition.CenterParent;
            Name = "FrmLivres";
            Text = "BiblioGest - Gestion des livres";
            Controls.Add(layoutPrincipal);
            layoutPrincipal.ResumeLayout(false);
            pnlContenu.ResumeLayout(false);
            pnlContenu.PerformLayout();
            pnlEntete.ResumeLayout(false);
            pnlEntete.PerformLayout();
            ResumeLayout(false);
        }
    }
}
