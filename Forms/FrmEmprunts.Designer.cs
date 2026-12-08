#nullable disable
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace BiblioGest.Forms;

public partial class FrmEmprunts
{
    private IContainer components = null;
    private ComboBox cmbLivre;
    private ComboBox cmbAdherent;
    private DateTimePicker dtpDateEmprunt;
    private DateTimePicker dtpRetourPrevu;
    private CheckBox chkEnCours;
    private DataGridView dgvEmprunts;
    private Button btnAjouter;
    private Button btnModifier;
    private Button btnRetourner;
    private Button btnSupprimer;
    private Button btnNouveau;
    private TableLayoutPanel layoutPrincipal;
    private Panel pnlEntete;
    private Panel pnlContenu;
    private Label lblTitre;
    private Label lblSousTitre;
    private Label lblLivre;
    private Label lblAdherent;
    private Label lblDateEmprunt;
    private Label lblRetourPrevu;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new Container();
        cmbLivre = new ComboBox();
        cmbAdherent = new ComboBox();
        dtpDateEmprunt = new DateTimePicker();
        dtpRetourPrevu = new DateTimePicker();
        chkEnCours = new CheckBox();
        dgvEmprunts = new DataGridView();
        btnAjouter = new Button();
        btnModifier = new Button();
        btnRetourner = new Button();
        btnSupprimer = new Button();
        btnNouveau = new Button();
        layoutPrincipal = new TableLayoutPanel();
        pnlEntete = new Panel();
        pnlContenu = new Panel();
        lblTitre = new Label();
        lblSousTitre = new Label();
        lblLivre = new Label();
        lblAdherent = new Label();
        lblDateEmprunt = new Label();
        lblRetourPrevu = new Label();
        ((ISupportInitialize)dgvEmprunts).BeginInit();
        layoutPrincipal.SuspendLayout();
        pnlEntete.SuspendLayout();
        pnlContenu.SuspendLayout();
        SuspendLayout();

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
        lblTitre.Text = "Gestion des emprunts";
        lblSousTitre.AutoSize = true;
        lblSousTitre.Location = new Point(28, 53);
        lblSousTitre.ForeColor = Color.FromArgb(203, 213, 225);
        lblSousTitre.Text = "Enregistrer les prêts, prolonger et gérer les retours";

        pnlContenu.Dock = DockStyle.Fill;
        pnlContenu.BackColor = Color.FromArgb(245, 247, 250);
        pnlContenu.AutoScroll = true;
        pnlContenu.Controls.AddRange(new Control[]
        {
            lblLivre, cmbLivre, lblAdherent, cmbAdherent, lblDateEmprunt,
            dtpDateEmprunt, lblRetourPrevu, dtpRetourPrevu, chkEnCours,
            btnAjouter, btnModifier, btnRetourner, btnSupprimer, btnNouveau,
            dgvEmprunts
        });

        lblLivre.AutoSize = true;
        lblLivre.Location = new Point(25, 18);
        lblLivre.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblLivre.Text = "Livre disponible *";
        cmbLivre.Name = "cmbLivre";
        cmbLivre.Location = new Point(25, 44);
        cmbLivre.Size = new Size(480, 30);
        cmbLivre.DropDownStyle = ComboBoxStyle.DropDownList;

        lblAdherent.AutoSize = true;
        lblAdherent.Location = new Point(530, 18);
        lblAdherent.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblAdherent.Text = "Adhérent actif *";
        cmbAdherent.Name = "cmbAdherent";
        cmbAdherent.Location = new Point(530, 44);
        cmbAdherent.Size = new Size(350, 30);
        cmbAdherent.DropDownStyle = ComboBoxStyle.DropDownList;

        lblDateEmprunt.AutoSize = true;
        lblDateEmprunt.Location = new Point(25, 92);
        lblDateEmprunt.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblDateEmprunt.Text = "Date d'emprunt";
        dtpDateEmprunt.Name = "dtpDateEmprunt";
        dtpDateEmprunt.Location = new Point(25, 118);
        dtpDateEmprunt.Size = new Size(200, 30);
        dtpDateEmprunt.Format = DateTimePickerFormat.Short;

        lblRetourPrevu.AutoSize = true;
        lblRetourPrevu.Location = new Point(250, 92);
        lblRetourPrevu.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblRetourPrevu.Text = "Retour prévu";
        dtpRetourPrevu.Name = "dtpRetourPrevu";
        dtpRetourPrevu.Location = new Point(250, 118);
        dtpRetourPrevu.Size = new Size(200, 30);
        dtpRetourPrevu.Format = DateTimePickerFormat.Short;

        chkEnCours.Name = "chkEnCours";
        chkEnCours.Text = "Afficher seulement les emprunts en cours";
        chkEnCours.AutoSize = true;
        chkEnCours.Location = new Point(490, 122);

        btnAjouter.Name = "btnAjouter";
        btnAjouter.Text = "Nouvel emprunt";
        btnAjouter.Location = new Point(25, 165);
        btnAjouter.Size = new Size(145, 40);
        btnAjouter.BackColor = Color.FromArgb(37, 99, 235);
        btnModifier.Name = "btnModifier";
        btnModifier.Text = "Modifier échéance";
        btnModifier.Location = new Point(185, 165);
        btnModifier.Size = new Size(155, 40);
        btnModifier.BackColor = Color.FromArgb(5, 150, 105);
        btnRetourner.Name = "btnRetourner";
        btnRetourner.Text = "Enregistrer retour";
        btnRetourner.Location = new Point(355, 165);
        btnRetourner.Size = new Size(155, 40);
        btnRetourner.BackColor = Color.FromArgb(8, 145, 178);
        btnSupprimer.Name = "btnSupprimer";
        btnSupprimer.Text = "Supprimer";
        btnSupprimer.Location = new Point(525, 165);
        btnSupprimer.Size = new Size(130, 40);
        btnSupprimer.BackColor = Color.FromArgb(185, 28, 28);
        btnNouveau.Name = "btnNouveau";
        btnNouveau.Text = "Nouveau";
        btnNouveau.Location = new Point(670, 165);
        btnNouveau.Size = new Size(130, 40);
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
        btnRetourner.ForeColor = Color.White;
        btnRetourner.FlatStyle = FlatStyle.Flat;
        btnRetourner.FlatAppearance.BorderSize = 0;
        btnRetourner.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnRetourner.Cursor = Cursors.Hand;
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

        dgvEmprunts.Name = "dgvEmprunts";
        dgvEmprunts.Location = new Point(25, 225);
        dgvEmprunts.Size = new Size(1100, 420);
        dgvEmprunts.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvEmprunts.ReadOnly = true;
        dgvEmprunts.AllowUserToAddRows = false;
        dgvEmprunts.AllowUserToDeleteRows = false;
        dgvEmprunts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvEmprunts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvEmprunts.MultiSelect = false;
        dgvEmprunts.RowHeadersVisible = false;
        dgvEmprunts.BackgroundColor = Color.White;
        dgvEmprunts.EnableHeadersVisualStyles = false;
        dgvEmprunts.ColumnHeadersHeight = 40;
        dgvEmprunts.RowTemplate.Height = 36;
        dgvEmprunts.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 41, 59);
        dgvEmprunts.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        dgvEmprunts.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        dgvEmprunts.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
        dgvEmprunts.DefaultCellStyle.SelectionForeColor = Color.FromArgb(30, 58, 138);

        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(245, 247, 250);
        ClientSize = new Size(1200, 760);
        MinimumSize = new Size(1000, 650);
        Font = new Font("Segoe UI", 9F);
        StartPosition = FormStartPosition.CenterParent;
        Name = "FrmEmprunts";
        Text = "BiblioGest - Gestion des emprunts";
        Controls.Add(layoutPrincipal);
        pnlContenu.ResumeLayout(false);
        pnlContenu.PerformLayout();
        pnlEntete.ResumeLayout(false);
        pnlEntete.PerformLayout();
        layoutPrincipal.ResumeLayout(false);
        ((ISupportInitialize)dgvEmprunts).EndInit();
        ResumeLayout(false);
    }
}
