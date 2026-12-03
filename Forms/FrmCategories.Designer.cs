#nullable disable
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace BiblioGest.Forms
{
    partial class FrmCategories
    {
        private IContainer components = null;
        private TextBox txtNomCategorie;
        private TextBox txtRecherche;
        private DataGridView dgvCategories;
        private Button btnAjouter;
        private Button btnModifier;
        private Button btnSupprimer;
        private Button btnNouveau;
        private TableLayoutPanel layoutPrincipal;
        private Panel pnlEntete;
        private Panel pnlContenu;
        private Label lblTitre;
        private Label lblSousTitre;
        private Label lblNom;
        private Label lblRecherche;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            txtNomCategorie = new TextBox();
            txtRecherche = new TextBox();
            dgvCategories = new DataGridView();
            btnAjouter = new Button();
            btnModifier = new Button();
            btnSupprimer = new Button();
            btnNouveau = new Button();
            layoutPrincipal = new TableLayoutPanel();
            pnlEntete = new Panel();
            pnlContenu = new Panel();
            lblTitre = new Label();
            lblSousTitre = new Label();
            lblNom = new Label();
            lblRecherche = new Label();
            txtNomCategorie.Name = "txtNomCategorie";
            txtRecherche.Name = "txtRecherche";
            dgvCategories.Name = "dgvCategories";
            btnAjouter.Name = "btnAjouter";
            btnModifier.Name = "btnModifier";
            btnSupprimer.Name = "btnSupprimer";
            btnNouveau.Name = "btnNouveau";
            layoutPrincipal.Name = "layoutPrincipal";
            pnlEntete.Name = "pnlEntete";
            pnlContenu.Name = "pnlContenu";
            lblTitre.Name = "lblTitre";
            lblSousTitre.Name = "lblSousTitre";
            lblNom.Name = "lblNom";
            lblRecherche.Name = "lblRecherche";
            SuspendLayout();
            layoutPrincipal.SuspendLayout();
            pnlEntete.SuspendLayout();
            pnlContenu.SuspendLayout();

            layoutPrincipal.ColumnCount = 1;
            layoutPrincipal.RowCount = 2;
            layoutPrincipal.Dock = DockStyle.Fill;
            layoutPrincipal.BackColor = Color.FromArgb(245, 247, 250);
            layoutPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 90F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutPrincipal.Controls.Add(pnlEntete, 0, 0);
            layoutPrincipal.Controls.Add(pnlContenu, 0, 1);

            pnlEntete.Dock = DockStyle.Fill;
            pnlEntete.BackColor = Color.FromArgb(30, 41, 59);
            pnlEntete.Controls.Add(lblTitre);
            pnlEntete.Controls.Add(lblSousTitre);
            lblTitre.AutoSize = true;
            lblTitre.Location = new Point(25, 15);
            lblTitre.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitre.ForeColor = Color.White;
            lblTitre.Text = "Gestion des catégories";
            lblSousTitre.AutoSize = true;
            lblSousTitre.Location = new Point(27, 55);
            lblSousTitre.Font = new Font("Segoe UI", 9F);
            lblSousTitre.ForeColor = Color.FromArgb(203, 213, 225);
            lblSousTitre.Text = "Ajouter, modifier, supprimer et rechercher des catégories";

            pnlContenu.Dock = DockStyle.Fill;
            pnlContenu.BackColor = Color.FromArgb(245, 247, 250);
            pnlContenu.Controls.Add(lblNom);
            pnlContenu.Controls.Add(txtNomCategorie);
            pnlContenu.Controls.Add(btnAjouter);
            pnlContenu.Controls.Add(btnModifier);
            pnlContenu.Controls.Add(btnSupprimer);
            pnlContenu.Controls.Add(btnNouveau);
            pnlContenu.Controls.Add(lblRecherche);
            pnlContenu.Controls.Add(txtRecherche);
            pnlContenu.Controls.Add(dgvCategories);

            lblNom.AutoSize = true;
            lblNom.Location = new Point(25, 20);
            lblNom.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblNom.ForeColor = Color.FromArgb(30, 41, 59);
            lblNom.Text = "Nom de la catégorie";
            txtNomCategorie.Location = new Point(25, 48);
            txtNomCategorie.Size = new Size(420, 35);
            txtNomCategorie.Font = new Font("Segoe UI", 11F);
            txtNomCategorie.MaxLength = 100;

            btnAjouter.Text = "Ajouter";
            btnAjouter.Location = new Point(25, 105);
            btnAjouter.Size = new Size(130, 40);
            btnAjouter.BackColor = Color.FromArgb(37, 99, 235);
            btnModifier.Text = "Modifier";
            btnModifier.Location = new Point(170, 105);
            btnModifier.Size = new Size(130, 40);
            btnModifier.BackColor = Color.FromArgb(5, 150, 105);
            btnSupprimer.Text = "Supprimer";
            btnSupprimer.Location = new Point(315, 105);
            btnSupprimer.Size = new Size(130, 40);
            btnSupprimer.BackColor = Color.FromArgb(185, 28, 28);
            btnNouveau.Text = "Nouveau";
            btnNouveau.Location = new Point(460, 105);
            btnNouveau.Size = new Size(130, 40);
            btnNouveau.BackColor = Color.FromArgb(71, 85, 105);
            btnAjouter.ForeColor = Color.White;
            btnAjouter.FlatStyle = FlatStyle.Flat;
            btnAjouter.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAjouter.Cursor = Cursors.Hand;
            btnModifier.ForeColor = Color.White;
            btnModifier.FlatStyle = FlatStyle.Flat;
            btnModifier.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnModifier.Cursor = Cursors.Hand;
            btnSupprimer.ForeColor = Color.White;
            btnSupprimer.FlatStyle = FlatStyle.Flat;
            btnSupprimer.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSupprimer.Cursor = Cursors.Hand;
            btnNouveau.ForeColor = Color.White;
            btnNouveau.FlatStyle = FlatStyle.Flat;
            btnNouveau.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnNouveau.Cursor = Cursors.Hand;

            lblRecherche.AutoSize = true;
            lblRecherche.Location = new Point(25, 165);
            lblRecherche.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblRecherche.ForeColor = Color.FromArgb(30, 41, 59);
            lblRecherche.Text = "Rechercher une catégorie";
            txtRecherche.Location = new Point(25, 192);
            txtRecherche.Size = new Size(420, 32);
            txtRecherche.Font = new Font("Segoe UI", 10F);
            txtRecherche.MaxLength = 100;

            dgvCategories.Name = "dgvCategories";
            dgvCategories.Location = new Point(25, 240);
            dgvCategories.Size = new Size(920, 310);
            dgvCategories.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvCategories.BackgroundColor = Color.White;
            dgvCategories.BorderStyle = BorderStyle.None;
            dgvCategories.GridColor = Color.FromArgb(229, 231, 235);
            dgvCategories.ReadOnly = true;
            dgvCategories.AllowUserToAddRows = false;
            dgvCategories.AllowUserToDeleteRows = false;
            dgvCategories.AllowUserToResizeRows = false;
            dgvCategories.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCategories.RowHeadersVisible = false;
            dgvCategories.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCategories.MultiSelect = false;
            dgvCategories.EnableHeadersVisualStyles = false;
            dgvCategories.ColumnHeadersHeight = 40;
            dgvCategories.RowTemplate.Height = 38;
            dgvCategories.Font = new Font("Segoe UI", 9F);
            dgvCategories.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 41, 59);
            dgvCategories.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvCategories.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvCategories.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgvCategories.DefaultCellStyle.SelectionForeColor = Color.FromArgb(30, 58, 138);

            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(1000, 650);
            MinimumSize = new Size(900, 600);
            Font = new Font("Segoe UI", 9F);
            StartPosition = FormStartPosition.CenterParent;
            Name = "FrmCategories";
            Text = "BiblioGest - Gestion des catégories";
            Controls.Add(layoutPrincipal);
            pnlContenu.ResumeLayout(false);
            pnlContenu.PerformLayout();
            pnlEntete.ResumeLayout(false);
            pnlEntete.PerformLayout();
            layoutPrincipal.ResumeLayout(false);
            ResumeLayout(false);
        }

    }
}
