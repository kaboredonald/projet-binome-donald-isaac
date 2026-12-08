#nullable disable
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace BiblioGest.Forms;

public partial class FrmAdherents
{
    private IContainer components = null;
    private TextBox txtMatricule;
    private TextBox txtNom;
    private TextBox txtPrenom;
    private TextBox txtEmail;
    private TextBox txtTelephone;
    private TextBox txtRecherche;
    private DateTimePicker dtpInscription;
    private CheckBox chkActif;
    private DataGridView dgvAdherents;
    private Button btnAjouter;
    private Button btnModifier;
    private Button btnSupprimer;
    private Button btnNouveau;
    private TableLayoutPanel layoutPrincipal;
    private Panel pnlEntete;
    private Panel pnlContenu;
    private Label lblTitre;
    private Label lblSousTitre;
    private Label lblMatricule;
    private Label lblNom;
    private Label lblPrenom;
    private Label lblEmail;
    private Label lblTelephone;
    private Label lblInscription;
    private Label lblRecherche;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new Container();
        txtMatricule = new TextBox();
        txtNom = new TextBox();
        txtPrenom = new TextBox();
        txtEmail = new TextBox();
        txtTelephone = new TextBox();
        txtRecherche = new TextBox();
        dtpInscription = new DateTimePicker();
        chkActif = new CheckBox();
        dgvAdherents = new DataGridView();
        btnAjouter = new Button();
        btnModifier = new Button();
        btnSupprimer = new Button();
        btnNouveau = new Button();
        layoutPrincipal = new TableLayoutPanel();
        pnlEntete = new Panel();
        pnlContenu = new Panel();
        lblTitre = new Label();
        lblSousTitre = new Label();
        lblMatricule = new Label();
        lblNom = new Label();
        lblPrenom = new Label();
        lblEmail = new Label();
        lblTelephone = new Label();
        lblInscription = new Label();
        lblRecherche = new Label();
        ((ISupportInitialize)dgvAdherents).BeginInit();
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
        lblTitre.Text = "Gestion des adhérents";
        lblSousTitre.AutoSize = true;
        lblSousTitre.Location = new Point(28, 53);
        lblSousTitre.ForeColor = Color.FromArgb(203, 213, 225);
        lblSousTitre.Text = "Créer et mettre à jour les dossiers des adhérents";

        pnlContenu.Dock = DockStyle.Fill;
        pnlContenu.BackColor = Color.FromArgb(245, 247, 250);
        pnlContenu.AutoScroll = true;
        pnlContenu.Controls.AddRange(new Control[]
        {
            lblMatricule, txtMatricule, lblNom, txtNom, lblPrenom, txtPrenom,
            lblEmail, txtEmail, lblTelephone, txtTelephone, lblInscription,
            dtpInscription, chkActif, btnAjouter, btnModifier, btnSupprimer,
            btnNouveau, lblRecherche, txtRecherche, dgvAdherents
        });

        lblMatricule.AutoSize = true;
        lblMatricule.Location = new Point(25, 18);
        lblMatricule.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblMatricule.Text = "Matricule *";
        txtMatricule.Name = "txtMatricule";
        txtMatricule.Location = new Point(25, 44);
        txtMatricule.Size = new Size(200, 30);
        txtMatricule.MaxLength = 30;
        txtMatricule.PlaceholderText = "Ex. ADH-2026-001";

        lblNom.AutoSize = true;
        lblNom.Location = new Point(250, 18);
        lblNom.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblNom.Text = "Nom *";
        txtNom.Name = "txtNom";
        txtNom.Location = new Point(250, 44);
        txtNom.Size = new Size(200, 30);
        txtNom.MaxLength = 100;

        lblPrenom.AutoSize = true;
        lblPrenom.Location = new Point(475, 18);
        lblPrenom.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblPrenom.Text = "Prénom *";
        txtPrenom.Name = "txtPrenom";
        txtPrenom.Location = new Point(475, 44);
        txtPrenom.Size = new Size(200, 30);
        txtPrenom.MaxLength = 100;

        lblEmail.AutoSize = true;
        lblEmail.Location = new Point(700, 18);
        lblEmail.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblEmail.Text = "E-mail";
        txtEmail.Name = "txtEmail";
        txtEmail.Location = new Point(700, 44);
        txtEmail.Size = new Size(350, 30);
        txtEmail.MaxLength = 150;

        lblTelephone.AutoSize = true;
        lblTelephone.Location = new Point(25, 92);
        lblTelephone.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblTelephone.Text = "Téléphone";
        txtTelephone.Name = "txtTelephone";
        txtTelephone.Location = new Point(25, 118);
        txtTelephone.Size = new Size(250, 30);
        txtTelephone.MaxLength = 30;

        lblInscription.AutoSize = true;
        lblInscription.Location = new Point(300, 92);
        lblInscription.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblInscription.Text = "Date d'inscription";
        dtpInscription.Name = "dtpInscription";
        dtpInscription.Location = new Point(300, 118);
        dtpInscription.Size = new Size(220, 30);
        dtpInscription.Format = DateTimePickerFormat.Short;

        chkActif.Name = "chkActif";
        chkActif.Text = "Adhérent actif";
        chkActif.Checked = true;
        chkActif.AutoSize = true;
        chkActif.Location = new Point(550, 122);

        btnAjouter.Name = "btnAjouter";
        btnAjouter.Text = "Ajouter";
        btnAjouter.Location = new Point(25, 165);
        btnAjouter.Size = new Size(130, 40);
        btnAjouter.BackColor = Color.FromArgb(37, 99, 235);
        btnModifier.Name = "btnModifier";
        btnModifier.Text = "Modifier";
        btnModifier.Location = new Point(170, 165);
        btnModifier.Size = new Size(130, 40);
        btnModifier.BackColor = Color.FromArgb(5, 150, 105);
        btnSupprimer.Name = "btnSupprimer";
        btnSupprimer.Text = "Supprimer";
        btnSupprimer.Location = new Point(315, 165);
        btnSupprimer.Size = new Size(130, 40);
        btnSupprimer.BackColor = Color.FromArgb(185, 28, 28);
        btnNouveau.Name = "btnNouveau";
        btnNouveau.Text = "Nouveau";
        btnNouveau.Location = new Point(460, 165);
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

        lblRecherche.AutoSize = true;
        lblRecherche.Location = new Point(25, 220);
        lblRecherche.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblRecherche.Text = "Rechercher (matricule, nom, prénom, e-mail, téléphone)";
        txtRecherche.Name = "txtRecherche";
        txtRecherche.Location = new Point(25, 246);
        txtRecherche.Size = new Size(520, 30);
        txtRecherche.MaxLength = 254;

        dgvAdherents.Name = "dgvAdherents";
        dgvAdherents.Location = new Point(25, 290);
        dgvAdherents.Size = new Size(1080, 360);
        dgvAdherents.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvAdherents.ReadOnly = true;
        dgvAdherents.AllowUserToAddRows = false;
        dgvAdherents.AllowUserToDeleteRows = false;
        dgvAdherents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvAdherents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvAdherents.MultiSelect = false;
        dgvAdherents.RowHeadersVisible = false;
        dgvAdherents.BackgroundColor = Color.White;
        dgvAdherents.EnableHeadersVisualStyles = false;
        dgvAdherents.ColumnHeadersHeight = 40;
        dgvAdherents.RowTemplate.Height = 36;
        dgvAdherents.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 41, 59);
        dgvAdherents.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        dgvAdherents.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        dgvAdherents.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
        dgvAdherents.DefaultCellStyle.SelectionForeColor = Color.FromArgb(30, 58, 138);

        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(245, 247, 250);
        ClientSize = new Size(1150, 740);
        MinimumSize = new Size(1000, 650);
        Font = new Font("Segoe UI", 9F);
        StartPosition = FormStartPosition.CenterParent;
        Name = "FrmAdherents";
        Text = "BiblioGest - Gestion des adhérents";
        Controls.Add(layoutPrincipal);
        pnlContenu.ResumeLayout(false);
        pnlContenu.PerformLayout();
        pnlEntete.ResumeLayout(false);
        pnlEntete.PerformLayout();
        layoutPrincipal.ResumeLayout(false);
        ((ISupportInitialize)dgvAdherents).EndInit();
        ResumeLayout(false);
    }
}
