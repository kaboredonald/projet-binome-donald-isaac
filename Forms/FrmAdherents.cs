using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using BiblioGest.Models;
using BiblioGest.Services;
using Microsoft.Data.SqlClient;

namespace BiblioGest.Forms;

public partial class FrmAdherents : Form
{
    private readonly AdherentService service = new();
    private int? adherentSelectionneId;

    public FrmAdherents()
    {
        InitializeComponent();
        Load += FrmAdherents_Load;
        txtRecherche.TextChanged += (_, _) => ChargerAdherents(txtRecherche.Text.Trim());
        dgvAdherents.CellClick += DgvAdherents_CellClick;
        btnAjouter.Click += BtnAjouter_Click;
        btnModifier.Click += BtnModifier_Click;
        btnSupprimer.Click += BtnSupprimer_Click;
        btnNouveau.Click += (_, _) => ViderFormulaire();
    }

    private void ConstruireInterface()
    {
        Text = "BiblioGest - Gestion des adhérents";
        Size = new Size(1150, 740);
        MinimumSize = new Size(1000, 650);
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Color.FromArgb(245, 247, 250);
        Font = new Font("Segoe UI", 9F);

        Panel entete = new()
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(30, 41, 59)
        };
        entete.Controls.Add(new Label
        {
            Text = "Gestion des adhérents",
            Location = new Point(25, 12),
            AutoSize = true,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 20F, FontStyle.Bold)
        });
        entete.Controls.Add(new Label
        {
            Text = "Créer et mettre à jour les dossiers des adhérents",
            Location = new Point(28, 53),
            AutoSize = true,
            ForeColor = Color.FromArgb(203, 213, 225)
        });

        Panel contenu = new()
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(245, 247, 250),
            AutoScroll = true
        };
        TableLayoutPanel layout = new()
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 85));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.Controls.Add(entete, 0, 0);
        layout.Controls.Add(contenu, 0, 1);
        Controls.Add(layout);

        AjouterChamp(contenu, "Matricule *", txtMatricule, 25, 18, 200);
        txtMatricule.MaxLength = 30;
        txtMatricule.PlaceholderText = "Ex. ADH-2026-001";
        AjouterChamp(contenu, "Nom *", txtNom, 250, 18, 200);
        txtNom.MaxLength = 100;
        AjouterChamp(contenu, "Prénom *", txtPrenom, 475, 18, 200);
        txtPrenom.MaxLength = 100;
        AjouterChamp(contenu, "E-mail", txtEmail, 700, 18, 350);
        txtEmail.MaxLength = 150;

        AjouterChamp(contenu, "Téléphone", txtTelephone, 25, 92, 250);
        txtTelephone.MaxLength = 30;
        AjouterChamp(contenu, "Date d'inscription", dtpInscription, 300, 92, 220);
        dtpInscription.Format = DateTimePickerFormat.Short;
        chkActif.Text = "Adhérent actif";
        chkActif.Checked = true;
        chkActif.Location = new Point(550, 122);
        chkActif.AutoSize = true;
        contenu.Controls.Add(chkActif);

        CreerBouton(btnAjouter, "Ajouter", 25, 165, Color.FromArgb(37, 99, 235));
        CreerBouton(btnModifier, "Modifier", 170, 165, Color.FromArgb(5, 150, 105));
        CreerBouton(btnSupprimer, "Supprimer", 315, 165, Color.FromArgb(185, 28, 28));
        CreerBouton(btnNouveau, "Nouveau", 460, 165, Color.FromArgb(71, 85, 105));
        contenu.Controls.AddRange(new Control[] { btnAjouter, btnModifier, btnSupprimer, btnNouveau });

        AjouterChamp(contenu, "Rechercher (matricule, nom, prénom, e-mail, téléphone)", txtRecherche, 25, 220, 520);
        txtRecherche.MaxLength = 254;
        dgvAdherents.Location = new Point(25, 278);
        dgvAdherents.Size = new Size(1080, 370);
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
        dgvAdherents.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 41, 59);
        dgvAdherents.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        dgvAdherents.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        contenu.Controls.Add(dgvAdherents);
    }

    private static void AjouterChamp(Panel parent, string texte, Control controle, int x, int y, int largeur)
    {
        parent.Controls.Add(new Label
        {
            Text = texte,
            Location = new Point(x, y),
            AutoSize = true,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 41, 59)
        });
        controle.Location = new Point(x, y + 26);
        controle.Size = new Size(largeur, 30);
        controle.Font = new Font("Segoe UI", 10F);
        parent.Controls.Add(controle);
    }

    private static void CreerBouton(Button bouton, string texte, int x, int y, Color couleur)
    {
        bouton.Text = texte;
        bouton.Location = new Point(x, y);
        bouton.Size = new Size(130, 40);
        bouton.BackColor = couleur;
        bouton.ForeColor = Color.White;
        bouton.FlatStyle = FlatStyle.Flat;
        bouton.FlatAppearance.BorderSize = 0;
        bouton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        bouton.Cursor = Cursors.Hand;
    }

    private void FrmAdherents_Load(object? sender, EventArgs e)
    {
        if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime)
            return;

        ChargerAdherents();
    }

    private void ChargerAdherents(string recherche = "")
    {
        try
        {
            dgvAdherents.DataSource = service.GetAll(recherche);
            if (dgvAdherents.Columns.Contains(nameof(Adherent.AdherentId)))
                dgvAdherents.Columns[nameof(Adherent.AdherentId)].Visible = false;
            if (dgvAdherents.Columns.Contains(nameof(Adherent.NomComplet)))
                dgvAdherents.Columns[nameof(Adherent.NomComplet)].Visible = false;
            ConfigurerColonne(nameof(Adherent.Matricule), "Matricule");
            ConfigurerColonne(nameof(Adherent.Nom), "Nom");
            ConfigurerColonne(nameof(Adherent.Prenom), "Prénom");
            ConfigurerColonne(nameof(Adherent.Email), "E-mail");
            ConfigurerColonne(nameof(Adherent.Telephone), "Téléphone");
            ConfigurerColonne(nameof(Adherent.DateInscription), "Inscrit le");
            ConfigurerColonne(nameof(Adherent.EstActif), "Actif");
            adherentSelectionneId = null;
        }
        catch (Exception ex)
        {
            AfficherErreur("Erreur de chargement des adhérents", ex);
        }
    }

    private void ConfigurerColonne(string nom, string entete)
    {
        if (dgvAdherents.Columns.Contains(nom))
            dgvAdherents.Columns[nom].HeaderText = entete;
    }

    private Adherent LireFormulaire() => new()
    {
        AdherentId = adherentSelectionneId ?? 0,
        Matricule = txtMatricule.Text.Trim(),
        Nom = txtNom.Text.Trim(),
        Prenom = txtPrenom.Text.Trim(),
        Email = txtEmail.Text.Trim(),
        Telephone = txtTelephone.Text.Trim(),
        DateInscription = dtpInscription.Value.Date,
        EstActif = chkActif.Checked
    };

    private bool ValiderFormulaire()
    {
        if (string.IsNullOrWhiteSpace(txtMatricule.Text)
            || string.IsNullOrWhiteSpace(txtNom.Text)
            || string.IsNullOrWhiteSpace(txtPrenom.Text))
        {
            MessageBox.Show("Le matricule, le nom et le prénom sont obligatoires.",
                "BiblioGest", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }
        if (!string.IsNullOrWhiteSpace(txtEmail.Text)
            && !System.Net.Mail.MailAddress.TryCreate(txtEmail.Text.Trim(), out _))
        {
            MessageBox.Show("Veuillez saisir une adresse e-mail valide.",
                "BiblioGest", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtEmail.Focus();
            return false;
        }
        return true;
    }

    private void BtnAjouter_Click(object? sender, EventArgs e)
    {
        if (!ValiderFormulaire()) return;
        try
        {
            service.Add(LireFormulaire());
            ViderFormulaire();
            ChargerAdherents(txtRecherche.Text.Trim());
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            MessageBox.Show("Ce matricule est déjà utilisé.", "Matricule en doublon",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex) { AfficherErreur("Erreur lors de l'ajout de l'adhérent", ex); }
    }

    private void BtnModifier_Click(object? sender, EventArgs e)
    {
        if (adherentSelectionneId is null)
        {
            MessageBox.Show("Sélectionnez un adhérent dans le tableau.", "BiblioGest",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (!ValiderFormulaire()) return;
        try
        {
            service.Update(LireFormulaire());
            ViderFormulaire();
            ChargerAdherents(txtRecherche.Text.Trim());
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            MessageBox.Show("Ce matricule est déjà utilisé.", "Matricule en doublon",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex) { AfficherErreur("Erreur lors de la modification de l'adhérent", ex); }
    }

    private void BtnSupprimer_Click(object? sender, EventArgs e)
    {
        if (adherentSelectionneId is null)
        {
            MessageBox.Show("Sélectionnez un adhérent à supprimer.", "BiblioGest",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (MessageBox.Show("Supprimer cet adhérent ?", "Confirmation",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;
        try
        {
            service.Delete(adherentSelectionneId.Value);
            ViderFormulaire();
            ChargerAdherents(txtRecherche.Text.Trim());
        }
        catch (Exception ex) { AfficherErreur("Suppression impossible", ex); }
    }

    private void DgvAdherents_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || dgvAdherents.Rows[e.RowIndex].DataBoundItem is not Adherent adherent)
            return;
        adherentSelectionneId = adherent.AdherentId;
        txtMatricule.Text = adherent.Matricule;
        txtNom.Text = adherent.Nom;
        txtPrenom.Text = adherent.Prenom;
        txtEmail.Text = adherent.Email;
        txtTelephone.Text = adherent.Telephone;
        dtpInscription.Value = adherent.DateInscription;
        chkActif.Checked = adherent.EstActif;
    }

    private void ViderFormulaire()
    {
        adherentSelectionneId = null;
        txtMatricule.Clear();
        txtNom.Clear();
        txtPrenom.Clear();
        txtEmail.Clear();
        txtTelephone.Clear();
        dtpInscription.Value = DateTime.Today;
        chkActif.Checked = true;
        dgvAdherents.ClearSelection();
        txtMatricule.Focus();
    }

    private static void AfficherErreur(string titre, Exception ex) =>
        MessageBox.Show($"{titre} :\n{ex.Message}", "BiblioGest",
            MessageBoxButtons.OK, MessageBoxIcon.Error);
}
