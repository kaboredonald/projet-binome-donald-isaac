using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using BiblioGest.Data;
using BiblioGest.Models;
using BiblioGest.Services;
using Microsoft.Data.SqlClient;

namespace BiblioGest.Forms;

public partial class FrmEmprunts : Form
{
    private readonly EmpruntService service = new();
    private int? empruntSelectionneId;
    private Emprunt? empruntSelectionne;

    public FrmEmprunts()
    {
        InitializeComponent();
        Load += FrmEmprunts_Load;
        dgvEmprunts.CellClick += DgvEmprunts_CellClick;
        btnAjouter.Click += BtnAjouter_Click;
        btnModifier.Click += BtnModifier_Click;
        btnRetourner.Click += BtnRetourner_Click;
        btnSupprimer.Click += BtnSupprimer_Click;
        btnNouveau.Click += (_, _) => ViderSelection();
        chkEnCours.CheckedChanged += (_, _) => ChargerEmprunts();
    }

    private void ConstruireInterface()
    {
        Text = "BiblioGest - Gestion des emprunts";
        Size = new Size(1200, 760);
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
            Text = "Gestion des emprunts",
            Location = new Point(25, 12),
            AutoSize = true,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 20F, FontStyle.Bold)
        });
        entete.Controls.Add(new Label
        {
            Text = "Enregistrer les prêts, prolonger et gérer les retours",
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

        AjouterChamp(contenu, "Livre disponible *", cmbLivre, 25, 18, 480);
        cmbLivre.DropDownStyle = ComboBoxStyle.DropDownList;
        AjouterChamp(contenu, "Adhérent actif *", cmbAdherent, 530, 18, 350);
        cmbAdherent.DropDownStyle = ComboBoxStyle.DropDownList;
        AjouterChamp(contenu, "Date d'emprunt", dtpDateEmprunt, 25, 92, 200);
        dtpDateEmprunt.Format = DateTimePickerFormat.Short;
        dtpDateEmprunt.Value = DateTime.Today;
        AjouterChamp(contenu, "Retour prévu", dtpRetourPrevu, 250, 92, 200);
        dtpRetourPrevu.Format = DateTimePickerFormat.Short;
        dtpRetourPrevu.Value = DateTime.Today.AddDays(14);
        chkEnCours.Text = "Afficher seulement les emprunts en cours";
        chkEnCours.Location = new Point(490, 122);
        chkEnCours.AutoSize = true;
        contenu.Controls.Add(chkEnCours);

        CreerBouton(btnAjouter, "Nouvel emprunt", 25, 165, 145, Color.FromArgb(37, 99, 235));
        CreerBouton(btnModifier, "Modifier échéance", 185, 165, 155, Color.FromArgb(5, 150, 105));
        CreerBouton(btnRetourner, "Enregistrer retour", 355, 165, 155, Color.FromArgb(8, 145, 178));
        CreerBouton(btnSupprimer, "Supprimer", 525, 165, 130, Color.FromArgb(185, 28, 28));
        CreerBouton(btnNouveau, "Nouveau", 670, 165, 130, Color.FromArgb(71, 85, 105));
        contenu.Controls.AddRange(new Control[]
            { btnAjouter, btnModifier, btnRetourner, btnSupprimer, btnNouveau });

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
        dgvEmprunts.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 41, 59);
        dgvEmprunts.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        dgvEmprunts.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        contenu.Controls.Add(dgvEmprunts);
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

    private static void CreerBouton(Button bouton, string texte, int x, int y, int largeur, Color couleur)
    {
        bouton.Text = texte;
        bouton.Location = new Point(x, y);
        bouton.Size = new Size(largeur, 40);
        bouton.BackColor = couleur;
        bouton.ForeColor = Color.White;
        bouton.FlatStyle = FlatStyle.Flat;
        bouton.FlatAppearance.BorderSize = 0;
        bouton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        bouton.Cursor = Cursors.Hand;
    }

    private void FrmEmprunts_Load(object? sender, EventArgs e)
    {
        if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime)
            return;

        ChargerListes();
        ChargerEmprunts();
    }

    private void ChargerListes()
    {
        try
        {
            using SqlConnection connexion = Database.GetConnection();
            using SqlDataAdapter livres = new(
                "SELECT LivreId, ISBN + N' - ' + Titre + N' (' + CONVERT(nvarchar(10), ExemplairesDisponibles) + N' disponible(s))' AS Libelle FROM dbo.Livres WHERE ExemplairesDisponibles > 0 ORDER BY Titre;",
                connexion);
            DataTable tableLivres = new();
            livres.Fill(tableLivres);
            cmbLivre.DataSource = tableLivres;
            cmbLivre.DisplayMember = "Libelle";
            cmbLivre.ValueMember = "LivreId";
            cmbLivre.SelectedIndex = -1;

            using SqlDataAdapter adherents = new(
                "SELECT AdherentId, Matricule + N' - ' + Prenom + N' ' + Nom AS Libelle FROM dbo.Adherents WHERE EstActif = 1 ORDER BY Nom, Prenom;",
                connexion);
            DataTable tableAdherents = new();
            adherents.Fill(tableAdherents);
            cmbAdherent.DataSource = tableAdherents;
            cmbAdherent.DisplayMember = "Libelle";
            cmbAdherent.ValueMember = "AdherentId";
            cmbAdherent.SelectedIndex = -1;
        }
        catch (Exception ex)
        {
            AfficherErreur("Erreur de chargement des livres et adhérents", ex);
        }
    }

    private void ChargerEmprunts()
    {
        try
        {
            dgvEmprunts.DataSource = service.GetAll(chkEnCours.Checked);
            ConfigurerColonne(nameof(Emprunt.EmpruntId), "EmpruntId", false);
            ConfigurerColonne(nameof(Emprunt.LivreId), "LivreId", false);
            ConfigurerColonne(nameof(Emprunt.AdherentId), "AdherentId", false);
            ConfigurerColonne(nameof(Emprunt.ISBN), "ISBN", true);
            ConfigurerColonne(nameof(Emprunt.TitreLivre), "Livre", true);
            ConfigurerColonne(nameof(Emprunt.MatriculeAdherent), "Matricule", true);
            ConfigurerColonne(nameof(Emprunt.NomAdherent), "Adhérent", true);
            ConfigurerColonne(nameof(Emprunt.DateEmprunt), "Emprunté le", true);
            ConfigurerColonne(nameof(Emprunt.DateRetourPrevue), "Retour prévu", true);
            ConfigurerColonne(nameof(Emprunt.DateRetourReelle), "Retourné le", true);
            ConfigurerColonne(nameof(Emprunt.EnRetard), "En retard", true);
            ViderSelection();
        }
        catch (Exception ex)
        {
            AfficherErreur("Erreur de chargement des emprunts", ex);
        }
    }

    private void ConfigurerColonne(string nom, string entete, bool visible)
    {
        if (dgvEmprunts.Columns.Contains(nom))
        {
            dgvEmprunts.Columns[nom].HeaderText = entete;
            dgvEmprunts.Columns[nom].Visible = visible;
        }
    }

    private void BtnAjouter_Click(object? sender, EventArgs e)
    {
        if (cmbLivre.SelectedValue is not int livreId || cmbAdherent.SelectedValue is not int adherentId)
        {
            MessageBox.Show("Sélectionnez un livre disponible et un adhérent actif.", "BiblioGest",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        Emprunt emprunt = new()
        {
            LivreId = livreId,
            AdherentId = adherentId,
            DateEmprunt = dtpDateEmprunt.Value.Date,
            DateRetourPrevue = dtpRetourPrevu.Value.Date
        };
        if (!ValiderDates(emprunt.DateEmprunt, emprunt.DateRetourPrevue)) return;
        try
        {
            service.Add(emprunt);
            ChargerListes();
            ChargerEmprunts();
        }
        catch (Exception ex) { AfficherErreur("Erreur lors de l'enregistrement de l'emprunt", ex); }
    }

    private void BtnModifier_Click(object? sender, EventArgs e)
    {
        if (empruntSelectionne is null)
        {
            MessageBox.Show("Sélectionnez un emprunt en cours.", "BiblioGest",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (!ValiderDates(empruntSelectionne.DateEmprunt, dtpRetourPrevu.Value.Date)) return;
        empruntSelectionne.DateRetourPrevue = dtpRetourPrevu.Value.Date;
        try
        {
            service.Update(empruntSelectionne);
            ChargerEmprunts();
        }
        catch (Exception ex) { AfficherErreur("Erreur lors de la modification de l'échéance", ex); }
    }

    private void BtnRetourner_Click(object? sender, EventArgs e)
    {
        if (empruntSelectionneId is null || empruntSelectionne is null)
        {
            MessageBox.Show("Sélectionnez un emprunt en cours.", "BiblioGest",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (empruntSelectionne.DateRetourReelle.HasValue)
        {
            MessageBox.Show("Cet emprunt est déjà retourné.", "BiblioGest",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        try
        {
            service.EnregistrerRetour(empruntSelectionneId.Value, DateTime.Today);
            ChargerListes();
            ChargerEmprunts();
        }
        catch (Exception ex) { AfficherErreur("Erreur lors de l'enregistrement du retour", ex); }
    }

    private void BtnSupprimer_Click(object? sender, EventArgs e)
    {
        if (empruntSelectionneId is null)
        {
            MessageBox.Show("Sélectionnez un emprunt à supprimer.", "BiblioGest",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (MessageBox.Show("Supprimer cet emprunt ?", "Confirmation",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;
        try
        {
            service.Delete(empruntSelectionneId.Value);
            ChargerListes();
            ChargerEmprunts();
        }
        catch (Exception ex) { AfficherErreur("Erreur lors de la suppression de l'emprunt", ex); }
    }

    private void DgvEmprunts_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || dgvEmprunts.Rows[e.RowIndex].DataBoundItem is not Emprunt emprunt)
            return;
        empruntSelectionne = emprunt;
        empruntSelectionneId = emprunt.EmpruntId;
        dtpDateEmprunt.Value = emprunt.DateEmprunt;
        dtpRetourPrevu.Value = emprunt.DateRetourPrevue;
        if (cmbLivre.DataSource is not null)
            cmbLivre.SelectedValue = emprunt.LivreId;
        if (cmbAdherent.DataSource is not null)
            cmbAdherent.SelectedValue = emprunt.AdherentId;
    }

    private bool ValiderDates(DateTime dateEmprunt, DateTime dateRetourPrevue)
    {
        if (dateRetourPrevue.Date < dateEmprunt.Date)
        {
            MessageBox.Show("La date de retour prévue ne peut pas précéder la date d'emprunt.",
                "BiblioGest", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }
        return true;
    }

    private void ViderSelection()
    {
        empruntSelectionneId = null;
        empruntSelectionne = null;
        dtpDateEmprunt.Value = DateTime.Today;
        dtpRetourPrevu.Value = DateTime.Today.AddDays(14);
        if (cmbLivre.Items.Count > 0) cmbLivre.SelectedIndex = -1;
        if (cmbAdherent.Items.Count > 0) cmbAdherent.SelectedIndex = -1;
        dgvEmprunts.ClearSelection();
    }

    private static void AfficherErreur(string titre, Exception ex) =>
        MessageBox.Show($"{titre} :\n{ex.Message}", "BiblioGest",
            MessageBoxButtons.OK, MessageBoxIcon.Error);
}
