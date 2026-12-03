namespace BiblioGest.Forms
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            pnlMenu = new Panel();
            btnQuitter = new Button();
            btnEmprunts = new Button();
            btnAdherents = new Button();
            btnLivres = new Button();
            btnRecherche = new Button();
            btnCategories = new Button();
            btnAccueil = new Button();
            pnlSeparateur = new Panel();
            lblLogo = new Label();
            pnlLivres = new Panel();
            lblNombreLivres = new Label();
            lblTitreLivres = new Label();
            pnlCategories = new Panel();
            lblNombreCategories = new Label();
            lblTitreCategories = new Label();
            pnlAdherents = new Panel();
            lblNombreAdherents = new Label();
            lblTitreAdherents = new Label();
            pnlEmprunts = new Panel();
            lblNombreEmprunts = new Label();
            lblTitreEmprunts = new Label();
            label1 = new Label();
            BIENVENUE = new Label();
            lblDerniersLivres = new Label();
            dgvDerniersLivres = new DataGridView();
            pnlMenu.SuspendLayout();
            pnlLivres.SuspendLayout();
            pnlCategories.SuspendLayout();
            pnlAdherents.SuspendLayout();
            pnlEmprunts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDerniersLivres).BeginInit();
            SuspendLayout();
            // 
            // pnlMenu
            // 
            pnlMenu.BackColor = Color.FromArgb(30, 41, 59);
            pnlMenu.Controls.Add(btnQuitter);
            pnlMenu.Controls.Add(btnEmprunts);
            pnlMenu.Controls.Add(btnAdherents);
            pnlMenu.Controls.Add(btnLivres);
            pnlMenu.Controls.Add(btnRecherche);
            pnlMenu.Controls.Add(btnCategories);
            pnlMenu.Controls.Add(btnAccueil);
            pnlMenu.Controls.Add(pnlSeparateur);
            pnlMenu.Controls.Add(lblLogo);
            pnlMenu.Dock = DockStyle.Left;
            pnlMenu.Location = new Point(0, 0);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new Size(240, 703);
            pnlMenu.TabIndex = 0;
            pnlMenu.Paint += pnlMenu_Paint;
            // 
            // btnQuitter
            // 
            btnQuitter.BackColor = Color.FromArgb(185, 28, 28);
            btnQuitter.Cursor = Cursors.Hand;
            btnQuitter.FlatAppearance.BorderSize = 0;
            btnQuitter.FlatAppearance.MouseOverBackColor = Color.FromArgb(71, 85, 105);
            btnQuitter.FlatStyle = FlatStyle.Flat;
            btnQuitter.Font = new Font("Segoe UI", 10F);
            btnQuitter.ForeColor = Color.White;
            btnQuitter.Location = new Point(12, 445);
            btnQuitter.Name = "btnQuitter";
            btnQuitter.Padding = new Padding(12, 0, 0, 0);
            btnQuitter.Size = new Size(216, 45);
            btnQuitter.TabIndex = 8;
            btnQuitter.Text = "⇥   Quitter";
            btnQuitter.TextAlign = ContentAlignment.MiddleLeft;
            btnQuitter.UseVisualStyleBackColor = false;
            // 
            // btnEmprunts
            // 
            btnEmprunts.BackColor = Color.FromArgb(51, 65, 85);
            btnEmprunts.Cursor = Cursors.Hand;
            btnEmprunts.FlatAppearance.BorderSize = 0;
            btnEmprunts.FlatAppearance.MouseOverBackColor = Color.FromArgb(71, 85, 105);
            btnEmprunts.FlatStyle = FlatStyle.Flat;
            btnEmprunts.Font = new Font("Segoe UI", 10F);
            btnEmprunts.ForeColor = Color.White;
            btnEmprunts.Location = new Point(12, 385);
            btnEmprunts.Name = "btnEmprunts";
            btnEmprunts.Padding = new Padding(12, 0, 0, 0);
            btnEmprunts.Size = new Size(216, 45);
            btnEmprunts.TabIndex = 9;
            btnEmprunts.Text = "▤   Emprunts";
            btnEmprunts.TextAlign = ContentAlignment.MiddleLeft;
            btnEmprunts.UseVisualStyleBackColor = false;
            // 
            // btnAdherents
            // 
            btnAdherents.BackColor = Color.FromArgb(51, 65, 85);
            btnAdherents.Cursor = Cursors.Hand;
            btnAdherents.FlatAppearance.BorderSize = 0;
            btnAdherents.FlatAppearance.MouseOverBackColor = Color.FromArgb(71, 85, 105);
            btnAdherents.FlatStyle = FlatStyle.Flat;
            btnAdherents.Font = new Font("Segoe UI", 10F);
            btnAdherents.ForeColor = Color.White;
            btnAdherents.Location = new Point(12, 322);
            btnAdherents.Name = "btnAdherents";
            btnAdherents.Padding = new Padding(12, 0, 0, 0);
            btnAdherents.Size = new Size(216, 45);
            btnAdherents.TabIndex = 4;
            btnAdherents.Text = "♙   Adhérents";
            btnAdherents.TextAlign = ContentAlignment.MiddleLeft;
            btnAdherents.UseVisualStyleBackColor = false;
            // 
            // btnLivres
            // 
            btnLivres.BackColor = Color.FromArgb(51, 65, 85);
            btnLivres.Cursor = Cursors.Hand;
            btnLivres.FlatAppearance.BorderSize = 0;
            btnLivres.FlatAppearance.MouseOverBackColor = Color.FromArgb(71, 85, 105);
            btnLivres.FlatStyle = FlatStyle.Flat;
            btnLivres.Font = new Font("Segoe UI", 10F);
            btnLivres.ForeColor = Color.White;
            btnLivres.Location = new Point(12, 199);
            btnLivres.Name = "btnLivres";
            btnLivres.Padding = new Padding(12, 0, 0, 0);
            btnLivres.Size = new Size(216, 45);
            btnLivres.TabIndex = 2;
            btnLivres.Text = "▣   Livres";
            btnLivres.TextAlign = ContentAlignment.MiddleLeft;
            btnLivres.UseVisualStyleBackColor = false;
            btnLivres.Click += btnLivres_Click_1;
            // 
            // btnRecherche
            // 
            btnRecherche.BackColor = Color.FromArgb(51, 65, 85);
            btnRecherche.Cursor = Cursors.Hand;
            btnRecherche.FlatAppearance.BorderSize = 0;
            btnRecherche.FlatAppearance.MouseOverBackColor = Color.FromArgb(71, 85, 105);
            btnRecherche.FlatStyle = FlatStyle.Flat;
            btnRecherche.Font = new Font("Segoe UI", 10F);
            btnRecherche.ForeColor = Color.White;
            btnRecherche.Location = new Point(12, 259);
            btnRecherche.Name = "btnRecherche";
            btnRecherche.Padding = new Padding(12, 0, 0, 0);
            btnRecherche.Size = new Size(216, 45);
            btnRecherche.TabIndex = 5;
            btnRecherche.Text = "⌕   Recherche";
            btnRecherche.TextAlign = ContentAlignment.MiddleLeft;
            btnRecherche.UseVisualStyleBackColor = false;
            // 
            // btnCategories
            // 
            btnCategories.BackColor = Color.FromArgb(51, 65, 85);
            btnCategories.Cursor = Cursors.Hand;
            btnCategories.FlatAppearance.BorderSize = 0;
            btnCategories.FlatAppearance.MouseOverBackColor = Color.FromArgb(71, 85, 105);
            btnCategories.FlatStyle = FlatStyle.Flat;
            btnCategories.Font = new Font("Segoe UI", 10F);
            btnCategories.ForeColor = Color.White;
            btnCategories.Location = new Point(12, 136);
            btnCategories.Name = "btnCategories";
            btnCategories.Padding = new Padding(12, 0, 0, 0);
            btnCategories.Size = new Size(216, 45);
            btnCategories.TabIndex = 3;
            btnCategories.Text = "◇   Catégories";
            btnCategories.TextAlign = ContentAlignment.MiddleLeft;
            btnCategories.UseVisualStyleBackColor = false;
            btnCategories.Click += btnCategories_Click;
            // 
            // btnAccueil
            // 
            btnAccueil.BackColor = Color.FromArgb(37, 99, 235);
            btnAccueil.Cursor = Cursors.Hand;
            btnAccueil.FlatAppearance.BorderSize = 0;
            btnAccueil.FlatAppearance.MouseOverBackColor = Color.FromArgb(71, 85, 105);
            btnAccueil.FlatStyle = FlatStyle.Flat;
            btnAccueil.Font = new Font("Segoe UI", 10F);
            btnAccueil.ForeColor = Color.White;
            btnAccueil.Location = new Point(12, 75);
            btnAccueil.Name = "btnAccueil";
            btnAccueil.Padding = new Padding(12, 0, 0, 0);
            btnAccueil.Size = new Size(216, 45);
            btnAccueil.TabIndex = 1;
            btnAccueil.Text = "⌂   Accueil";
            btnAccueil.TextAlign = ContentAlignment.MiddleLeft;
            btnAccueil.UseVisualStyleBackColor = false;
            btnAccueil.Click += button1_Click;
            // 
            // pnlSeparateur
            // 
            pnlSeparateur.BackColor = Color.FromArgb(71, 85, 105);
            pnlSeparateur.Location = new Point(12, 70);
            pnlSeparateur.Name = "pnlSeparateur";
            pnlSeparateur.Size = new Size(216, 1);
            pnlSeparateur.TabIndex = 10;
            // 
            // lblLogo
            // 
            lblLogo.AutoSize = true;
            lblLogo.BackColor = Color.Transparent;
            lblLogo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblLogo.ForeColor = Color.FromArgb(203, 213, 225);
            lblLogo.Location = new Point(12, 20);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(206, 20);
            lblLogo.TabIndex = 1;
            lblLogo.Text = "GESTION DE BIBLIOTHÈQUE";
            // 
            // pnlLivres
            // 
            pnlLivres.BackColor = Color.White;
            pnlLivres.BorderStyle = BorderStyle.FixedSingle;
            pnlLivres.Controls.Add(lblNombreLivres);
            pnlLivres.Controls.Add(lblTitreLivres);
            pnlLivres.Location = new Point(270, 120);
            pnlLivres.Name = "pnlLivres";
            pnlLivres.Size = new Size(265, 115);
            pnlLivres.TabIndex = 1;
            pnlLivres.UseWaitCursor = true;
            // 
            // lblNombreLivres
            // 
            lblNombreLivres.AutoSize = true;
            lblNombreLivres.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            lblNombreLivres.ForeColor = Color.FromArgb(37, 99, 235);
            lblNombreLivres.Location = new Point(15, 50);
            lblNombreLivres.Name = "lblNombreLivres";
            lblNombreLivres.Size = new Size(50, 60);
            lblNombreLivres.TabIndex = 0;
            lblNombreLivres.Text = "0";
            lblNombreLivres.UseWaitCursor = true;
            // 
            // lblTitreLivres
            // 
            lblTitreLivres.AutoSize = true;
            lblTitreLivres.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTitreLivres.ForeColor = Color.FromArgb(100, 116, 139);
            lblTitreLivres.Location = new Point(15, 15);
            lblTitreLivres.Name = "lblTitreLivres";
            lblTitreLivres.Size = new Size(163, 23);
            lblTitreLivres.TabIndex = 1;
            lblTitreLivres.Text = "Livres au catalogue";
            lblTitreLivres.UseWaitCursor = true;
            // 
            // pnlCategories
            // 
            pnlCategories.BackColor = Color.White;
            pnlCategories.BorderStyle = BorderStyle.FixedSingle;
            pnlCategories.Controls.Add(lblNombreCategories);
            pnlCategories.Controls.Add(lblTitreCategories);
            pnlCategories.Location = new Point(752, 120);
            pnlCategories.Name = "pnlCategories";
            pnlCategories.Size = new Size(270, 115);
            pnlCategories.TabIndex = 2;
            // 
            // lblNombreCategories
            // 
            lblNombreCategories.AutoSize = true;
            lblNombreCategories.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            lblNombreCategories.ForeColor = Color.FromArgb(22, 163, 74);
            lblNombreCategories.Location = new Point(15, 50);
            lblNombreCategories.Name = "lblNombreCategories";
            lblNombreCategories.Size = new Size(50, 60);
            lblNombreCategories.TabIndex = 0;
            lblNombreCategories.Text = "0";
            // 
            // lblTitreCategories
            // 
            lblTitreCategories.AutoSize = true;
            lblTitreCategories.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTitreCategories.ForeColor = Color.FromArgb(100, 116, 139);
            lblTitreCategories.Location = new Point(15, 15);
            lblTitreCategories.Name = "lblTitreCategories";
            lblTitreCategories.Size = new Size(95, 23);
            lblTitreCategories.TabIndex = 1;
            lblTitreCategories.Text = "Catégories";
            // 
            // pnlAdherents
            // 
            pnlAdherents.BackColor = Color.White;
            pnlAdherents.BorderStyle = BorderStyle.FixedSingle;
            pnlAdherents.Controls.Add(lblNombreAdherents);
            pnlAdherents.Controls.Add(lblTitreAdherents);
            pnlAdherents.Location = new Point(270, 306);
            pnlAdherents.Name = "pnlAdherents";
            pnlAdherents.Size = new Size(265, 115);
            pnlAdherents.TabIndex = 3;
            // 
            // lblNombreAdherents
            // 
            lblNombreAdherents.AutoSize = true;
            lblNombreAdherents.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            lblNombreAdherents.ForeColor = Color.FromArgb(217, 119, 6);
            lblNombreAdherents.Location = new Point(15, 50);
            lblNombreAdherents.Name = "lblNombreAdherents";
            lblNombreAdherents.Size = new Size(50, 60);
            lblNombreAdherents.TabIndex = 0;
            lblNombreAdherents.Text = "0";
            // 
            // lblTitreAdherents
            // 
            lblTitreAdherents.AutoSize = true;
            lblTitreAdherents.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTitreAdherents.ForeColor = Color.FromArgb(100, 116, 139);
            lblTitreAdherents.Location = new Point(15, 15);
            lblTitreAdherents.Name = "lblTitreAdherents";
            lblTitreAdherents.Size = new Size(92, 23);
            lblTitreAdherents.TabIndex = 1;
            lblTitreAdherents.Text = "Adhérents";
            // 
            // pnlEmprunts
            // 
            pnlEmprunts.BackColor = Color.White;
            pnlEmprunts.BorderStyle = BorderStyle.FixedSingle;
            pnlEmprunts.Controls.Add(lblNombreEmprunts);
            pnlEmprunts.Controls.Add(lblTitreEmprunts);
            pnlEmprunts.Location = new Point(752, 306);
            pnlEmprunts.Name = "pnlEmprunts";
            pnlEmprunts.Size = new Size(270, 115);
            pnlEmprunts.TabIndex = 4;
            // 
            // lblNombreEmprunts
            // 
            lblNombreEmprunts.AutoSize = true;
            lblNombreEmprunts.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            lblNombreEmprunts.ForeColor = Color.FromArgb(124, 58, 237);
            lblNombreEmprunts.Location = new Point(15, 50);
            lblNombreEmprunts.Name = "lblNombreEmprunts";
            lblNombreEmprunts.Size = new Size(50, 60);
            lblNombreEmprunts.TabIndex = 0;
            lblNombreEmprunts.Text = "0";
            // 
            // lblTitreEmprunts
            // 
            lblTitreEmprunts.AutoSize = true;
            lblTitreEmprunts.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTitreEmprunts.ForeColor = Color.FromArgb(100, 116, 139);
            lblTitreEmprunts.Location = new Point(15, 15);
            lblTitreEmprunts.Name = "lblTitreEmprunts";
            lblTitreEmprunts.Size = new Size(158, 23);
            lblTitreEmprunts.TabIndex = 1;
            lblTitreEmprunts.Text = "Emprunts en cours";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.FlatStyle = FlatStyle.System;
            label1.Font = new Font("Bookman Old Style", 16.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.DarkOliveGreen;
            label1.Location = new Point(491, 11);
            label1.Name = "label1";
            label1.Size = new Size(297, 32);
            label1.TabIndex = 5;
            label1.Text = "TABLEAU DE BORD";
            label1.Click += label1_Click;
            // 
            // BIENVENUE
            // 
            BIENVENUE.AutoSize = true;
            BIENVENUE.Font = new Font("Bahnschrift SemiBold Condensed", 12F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 186);
            BIENVENUE.ForeColor = Color.Crimson;
            BIENVENUE.Location = new Point(249, 11);
            BIENVENUE.Name = "BIENVENUE";
            BIENVENUE.Size = new Size(80, 24);
            BIENVENUE.TabIndex = 6;
            BIENVENUE.Text = "BIENVENUE";
            // 
            // lblDerniersLivres
            // 
            lblDerniersLivres.AutoSize = true;
            lblDerniersLivres.BackColor = Color.Transparent;
            lblDerniersLivres.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblDerniersLivres.ForeColor = Color.FromArgb(30, 41, 59);
            lblDerniersLivres.Location = new Point(270, 436);
            lblDerniersLivres.Name = "lblDerniersLivres";
            lblDerniersLivres.Size = new Size(242, 30);
            lblDerniersLivres.TabIndex = 7;
            lblDerniersLivres.Text = "Derniers livres ajoutés";
            // 
            // dgvDerniersLivres
            // 
            dgvDerniersLivres.AllowUserToAddRows = false;
            dgvDerniersLivres.AllowUserToDeleteRows = false;
            dgvDerniersLivres.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 250, 252);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(51, 65, 85);
            dgvDerniersLivres.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvDerniersLivres.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDerniersLivres.BackgroundColor = Color.White;
            dgvDerniersLivres.BorderStyle = BorderStyle.None;
            dgvDerniersLivres.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvDerniersLivres.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvDerniersLivres.ColumnHeadersHeight = 38;
            dgvDerniersLivres.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(51, 65, 85);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(30, 58, 138);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvDerniersLivres.DefaultCellStyle = dataGridViewCellStyle3;
            dgvDerniersLivres.EditMode = DataGridViewEditMode.EditProgrammatically;
            dgvDerniersLivres.EnableHeadersVisualStyles = false;
            dgvDerniersLivres.GridColor = Color.FromArgb(229, 231, 235);
            dgvDerniersLivres.Location = new Point(270, 480);
            dgvDerniersLivres.MultiSelect = false;
            dgvDerniersLivres.Name = "dgvDerniersLivres";
            dgvDerniersLivres.ReadOnly = true;
            dgvDerniersLivres.RowHeadersVisible = false;
            dgvDerniersLivres.RowHeadersWidth = 51;
            dgvDerniersLivres.RowTemplate.Height = 35;
            dgvDerniersLivres.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDerniersLivres.Size = new Size(760, 223);
            dgvDerniersLivres.TabIndex = 8;
            dgvDerniersLivres.CellContentClick += dataGridView1_CellContentClick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Turquoise;
            ClientSize = new Size(1096, 703);
            Controls.Add(dgvDerniersLivres);
            Controls.Add(lblDerniersLivres);
            Controls.Add(BIENVENUE);
            Controls.Add(label1);
            Controls.Add(pnlEmprunts);
            Controls.Add(pnlAdherents);
            Controls.Add(pnlCategories);
            Controls.Add(pnlLivres);
            Controls.Add(pnlMenu);
            Cursor = Cursors.Hand;
            Name = "Form1";
            Text = "BiblioGest - Gestion de bibliothèque";
            pnlMenu.ResumeLayout(false);
            pnlMenu.PerformLayout();
            pnlLivres.ResumeLayout(false);
            pnlLivres.PerformLayout();
            pnlCategories.ResumeLayout(false);
            pnlCategories.PerformLayout();
            pnlAdherents.ResumeLayout(false);
            pnlAdherents.PerformLayout();
            pnlEmprunts.ResumeLayout(false);
            pnlEmprunts.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDerniersLivres).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlMenu;
        private Panel pnlSeparateur;
        private Panel pnlLivres;
        private Panel pnlCategories;
        private Panel pnlAdherents;
        private Panel pnlEmprunts;
        private Label lblTitreLivres;
        private Label lblNombreLivres;
        private Label lblTitreCategories;
        private Label lblNombreCategories;
        private Label lblTitreAdherents;
        private Label lblNombreAdherents;
        private Label lblTitreEmprunts;
        private Label lblNombreEmprunts;
        private Label lblLogo;
        private Button btnAccueil;
        private Button btnCategories;
        private Button btnLivres;
        private Button btnRecherche;
        private Button btnAdherents;
        private Button btnEmprunts;
        private Button btnQuitter;
        private Label label1;
        private Label BIENVENUE;
        private Label lblDerniersLivres;
        private DataGridView dgvDerniersLivres;
    }
}
