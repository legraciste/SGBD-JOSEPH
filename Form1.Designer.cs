namespace SGBDJOSEPH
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            panelMenu = new Panel();
            panel1 = new Panel();
            label1 = new Label();
            btnEmployes = new Button();
            lblMenu = new Label();
            btnDepartements = new Button();
            btnProjets = new Button();
            btnEmployesProjets = new Button();
            btnRoles = new Button();
            btnEmployesParDepartement = new Button();
            btnEmployesParProjet = new Button();
            btnProjetsEmploye = new Button();
            panelContenu = new Panel();
            panelEmployes = new Panel();
            progressBar1 = new ProgressBar();
            lblChargementEmployes = new Label();
            gpActions = new GroupBox();
            lblRechercheEmployes = new Label();
            rtbRechercheEmployes = new RichTextBox();
            btnRafraichirEmployes = new Button();
            btnEnregistrerModificationsEmployes = new Button();
            gpEmploye = new GroupBox();
            btnAjouterEmployes = new Button();
            btnSupprimerEmployes = new Button();
            lblIdEmploye = new Label();
            rtbIdEmploye = new RichTextBox();
            lblPrenom = new Label();
            rtbPrenom = new RichTextBox();
            lblNom = new Label();
            rtbNom = new RichTextBox();
            lblDateEmbauche = new Label();
            dtpDateEmbauche = new DateTimePicker();
            lblDateFinEmploi = new Label();
            dtpDateFinEmploi = new DateTimePicker();
            lblDepartementEmploye = new Label();
            cboDepartementEmploye = new ComboBox();
            lblSalaire = new Label();
            nudSalaire = new NumericUpDown();
            btnModifierEmployes = new Button();
            btnEffacerEmployes = new Button();
            lblTitrePage = new Label();
            btnAllerAuPremierBloc = new Button();
            btnPrecedentDixMille = new Button();
            btnPrecedentUn = new Button();
            btnSuivantUn = new Button();
            btnSuivantDixMille = new Button();
            btnAllerAuDernierBloc = new Button();
            dgvEmployes = new DataGridView();
            idEmploye = new DataGridViewTextBoxColumn();
            prenomEmploye = new DataGridViewTextBoxColumn();
            nomEmploye = new DataGridViewTextBoxColumn();
            dateEmbauche = new DataGridViewTextBoxColumn();
            dateFinEmploi = new DataGridViewTextBoxColumn();
            idDepartement = new DataGridViewTextBoxColumn();
            salaire = new DataGridViewTextBoxColumn();
            lblNbEmployes = new Label();
            panelEmployesParProjets = new Panel();
            lblTitreEmployesParProjets = new Label();
            gpSelectionProjet = new GroupBox();
            lblChoixProjet = new Label();
            cboFiltreProjet = new ComboBox();
            btnEnregistrerModificationsEmployesParProjets = new Button();
            btnRafraichirEmployesParProjets = new Button();
            dgvEmployesAssignes = new DataGridView();
            colEmpAssId = new DataGridViewTextBoxColumn();
            colEmpAssPrenom = new DataGridViewTextBoxColumn();
            colEmpAssNom = new DataGridViewTextBoxColumn();
            colEmpAssRole = new DataGridViewTextBoxColumn();
            lblNbEmployesAssignes = new Label();
            btnAllerAuPremierBlocEmployesAssignes = new Button();
            btnPrecedentDixMilleEmployesAssignes = new Button();
            btnPrecedentUnEmployesAssignes = new Button();
            btnSuivantUnEmployesAssignes = new Button();
            btnSuivantDixMilleEmployesAssignes = new Button();
            btnAllerAuDernierBlocEmployesAssignes = new Button();
            gpEmployeSelectionneProjet = new GroupBox();
            btnRetirerEmploye = new Button();
            lblIdEmployeSelProjet = new Label();
            rtbIdEmployeSelProjet = new RichTextBox();
            lblPrenomEmployeSelProjet = new Label();
            rtbPrenomEmployeSelProjet = new RichTextBox();
            lblNomEmployeSelProjet = new Label();
            rtbNomEmployeSelProjet = new RichTextBox();
            lblRoleEmployeProjet = new Label();
            cboRoleEmployeProjet = new ComboBox();
            btnModifierRoleEmploye = new Button();
            btnEffacerEmployeSelProjet = new Button();
            gpAssignerEmploye = new GroupBox();
            lblEmployeDisponible = new Label();
            cboEmployesDisponibles = new ComboBox();
            lblRoleAssignationEmploye = new Label();
            cboRoleAssignationEmploye = new ComboBox();
            btnAssignerEmploye = new Button();
            btnEffacerAssignationEmploye = new Button();
            lblChargementEmployesParProjets = new Label();
            progressBarEmployesParProjets = new ProgressBar();
            panelEmployesParDepartement = new Panel();
            lblTitreEmployesParDepartement = new Label();
            gpSelectionDepartement = new GroupBox();
            lblChoixDepartement = new Label();
            cboFiltreDepartement = new ComboBox();
            btnEnregistrerModificationsEmployesParDepartement = new Button();
            btnRafraichirEmployesParDepartement = new Button();
            dgvEmployesDuDepartement = new DataGridView();
            colEmpDepId = new DataGridViewTextBoxColumn();
            colEmpDepPrenom = new DataGridViewTextBoxColumn();
            colEmpDepNom = new DataGridViewTextBoxColumn();
            colEmpDepDateEmbauche = new DataGridViewTextBoxColumn();
            colEmpDepDateFinEmploi = new DataGridViewTextBoxColumn();
            colEmpDepSalaire = new DataGridViewTextBoxColumn();
            lblNbEmployesDuDepartement = new Label();
            btnAllerAuPremierBlocEmployesDuDepartement = new Button();
            btnPrecedentDixMilleEmployesDuDepartement = new Button();
            btnPrecedentUnEmployesDuDepartement = new Button();
            btnSuivantUnEmployesDuDepartement = new Button();
            btnSuivantDixMilleEmployesDuDepartement = new Button();
            btnAllerAuDernierBlocEmployesDuDepartement = new Button();
            gpEmployeSelectionneDep = new GroupBox();
            btnRetirerEmployeDepartement = new Button();
            lblIdEmployeSelDep = new Label();
            rtbIdEmployeSelDep = new RichTextBox();
            lblPrenomEmployeSelDep = new Label();
            rtbPrenomEmployeSelDep = new RichTextBox();
            lblNomEmployeSelDep = new Label();
            rtbNomEmployeSelDep = new RichTextBox();
            lblDepartementEmployeSelDep = new Label();
            rtbDepartementEmployeSelDep = new RichTextBox();
            lblDepartementCible = new Label();
            cboDepartementCible = new ComboBox();
            btnDeplacer = new Button();
            btnEffacerEmployeSelDep = new Button();
            lblChargementEmployesParDepartement = new Label();
            progressBarEmployesParDepartement = new ProgressBar();
            panelEmployesProjets = new Panel();
            progressBarEmployesProjets = new ProgressBar();
            lblChargementEmployesProjets = new Label();
            gpActionsEmployesProjets = new GroupBox();
            lblRechercheEmployesProjets = new Label();
            rtbRechercheEmployesProjets = new RichTextBox();
            btnRafraichirEmployesProjets = new Button();
            btnEnregistrerModificationsEmployesProjets = new Button();
            gpEmployeProjet = new GroupBox();
            btnAjouterEmployesProjets = new Button();
            btnSupprimerEmployesProjets = new Button();
            lblEmployeAffectation = new Label();
            cboEmployeAffectation = new ComboBox();
            lblProjetAffectation = new Label();
            cboProjetAffectation = new ComboBox();
            lblRoleAffectation = new Label();
            cboRoleAffectation = new ComboBox();
            btnModifierRoleEmployesProjets = new Button();
            btnEffacerEmployesProjets = new Button();
            lblTitreEmployesProjets = new Label();
            btnAllerAuPremierBlocEmployesProjets = new Button();
            btnPrecedentDixMilleEmployesProjets = new Button();
            btnPrecedentUnEmployesProjets = new Button();
            btnSuivantUnEmployesProjets = new Button();
            btnSuivantDixMilleEmployesProjets = new Button();
            btnAllerAuDernierBlocEmployesProjets = new Button();
            dgvEmployesProjets = new DataGridView();
            colEmployesProjetsIdEmploye = new DataGridViewTextBoxColumn();
            colEmployesProjetsIdProjet = new DataGridViewTextBoxColumn();
            colEmployesProjetsIdRole = new DataGridViewTextBoxColumn();
            lblNbEmployesProjets = new Label();
            panelProjets = new Panel();
            progressBarProjets = new ProgressBar();
            lblChargementProjets = new Label();
            gpActionsProjets = new GroupBox();
            lblRechercheProjets = new Label();
            rtbRechercheProjets = new RichTextBox();
            btnRafraichirProjets = new Button();
            btnEnregistrerModificationsProjets = new Button();
            gpProjet = new GroupBox();
            btnAjouterProjets = new Button();
            btnSupprimerProjets = new Button();
            lblIdProjet = new Label();
            rtbIdProjet = new RichTextBox();
            lblNomProjet = new Label();
            rtbNomProjet = new RichTextBox();
            lblDateDebutProjet = new Label();
            dtpDateDebutProjet = new DateTimePicker();
            lblDateFinProjet = new Label();
            dtpDateFinProjet = new DateTimePicker();
            btnModifierProjets = new Button();
            btnEffacerProjets = new Button();
            lblTitreProjets = new Label();
            btnAllerAuPremierBlocProjets = new Button();
            btnPrecedentDixMilleProjets = new Button();
            btnPrecedentUnProjets = new Button();
            btnSuivantUnProjets = new Button();
            btnSuivantDixMilleProjets = new Button();
            btnAllerAuDernierBlocProjets = new Button();
            dgvProjets = new DataGridView();
            colProjetsId = new DataGridViewTextBoxColumn();
            colProjetsNom = new DataGridViewTextBoxColumn();
            colProjetsDateDebut = new DataGridViewTextBoxColumn();
            colProjetsDateFin = new DataGridViewTextBoxColumn();
            lblNbProjets = new Label();
            panelDepartements = new Panel();
            progressBarDepartements = new ProgressBar();
            lblChargementDepartements = new Label();
            gpActionsDepartements = new GroupBox();
            lblRechercheDepartements = new Label();
            rtbRechercheDepartements = new RichTextBox();
            btnRafraichirDepartements = new Button();
            btnEnregistrerModificationsDepartements = new Button();
            gpDepartement = new GroupBox();
            btnAjouterDepartements = new Button();
            btnSupprimerDepartements = new Button();
            lblIdDepartement = new Label();
            rtbIdDepartement = new RichTextBox();
            lblNomDepartement = new Label();
            rtbNomDepartement = new RichTextBox();
            btnModifierDepartements = new Button();
            btnEffacerDepartements = new Button();
            lblTitreDepartements = new Label();
            btnAllerAuPremierBlocDepartements = new Button();
            btnPrecedentDixMilleDepartements = new Button();
            btnPrecedentUnDepartements = new Button();
            btnSuivantUnDepartements = new Button();
            btnSuivantDixMilleDepartements = new Button();
            btnAllerAuDernierBlocDepartements = new Button();
            dgvDepartements = new DataGridView();
            colDepartementsId = new DataGridViewTextBoxColumn();
            colDepartementsNom = new DataGridViewTextBoxColumn();
            lblNbDepartements = new Label();
            panelProjetsUnEmploye = new Panel();
            lblTitreProjetsUnEmploye = new Label();
            gpSelectionEmploye = new GroupBox();
            lblChoixEmploye = new Label();
            cboFiltreEmploye = new ComboBox();
            btnEnregistrerModificationsProjetsUnEmploye = new Button();
            btnRafraichirProjetsUnEmploye = new Button();
            dgvProjetsAssignes = new DataGridView();
            colProjAssId = new DataGridViewTextBoxColumn();
            colProjAssNom = new DataGridViewTextBoxColumn();
            colProjAssDateDebut = new DataGridViewTextBoxColumn();
            colProjAssDateFin = new DataGridViewTextBoxColumn();
            colProjAssRole = new DataGridViewTextBoxColumn();
            lblNbProjetsAssignes = new Label();
            btnAllerAuPremierBlocProjetsAssignes = new Button();
            btnPrecedentDixMilleProjetsAssignes = new Button();
            btnPrecedentUnProjetsAssignes = new Button();
            btnSuivantUnProjetsAssignes = new Button();
            btnSuivantDixMilleProjetsAssignes = new Button();
            btnAllerAuDernierBlocProjetsAssignes = new Button();
            gpProjetSelectionne = new GroupBox();
            btnRetirerProjet = new Button();
            lblIdProjetSel = new Label();
            rtbIdProjetSel = new RichTextBox();
            lblNomProjetSel = new Label();
            rtbNomProjetSel = new RichTextBox();
            lblRoleProjetEmploye = new Label();
            cboRoleProjetEmploye = new ComboBox();
            btnModifierRoleProjet = new Button();
            btnEffacerProjetSel = new Button();
            gpAssignerProjet = new GroupBox();
            lblProjetDisponible = new Label();
            cboProjetsDisponibles = new ComboBox();
            lblRoleAssignationProjet = new Label();
            cboRoleAssignationProjet = new ComboBox();
            btnAssignerProjet = new Button();
            btnEffacerAssignationProjet = new Button();
            lblChargementProjetsUnEmploye = new Label();
            progressBarProjetsUnEmploye = new ProgressBar();
            panelRoles = new Panel();
            progressBarRoles = new ProgressBar();
            lblChargementRoles = new Label();
            gpActionsRoles = new GroupBox();
            lblRechercheRoles = new Label();
            rtbRechercheRoles = new RichTextBox();
            btnRafraichirRoles = new Button();
            btnEnregistrerModificationsRoles = new Button();
            gpRole = new GroupBox();
            btnAjouterRoles = new Button();
            btnSupprimerRoles = new Button();
            lblIdRole = new Label();
            rtbIdRole = new RichTextBox();
            lblNomRole = new Label();
            rtbNomRole = new RichTextBox();
            btnModifierRoles = new Button();
            btnEffacerRoles = new Button();
            lblTitreRoles = new Label();
            btnAllerAuPremierBlocRoles = new Button();
            btnPrecedentDixMilleRoles = new Button();
            btnPrecedentUnRoles = new Button();
            btnSuivantUnRoles = new Button();
            btnSuivantDixMilleRoles = new Button();
            btnAllerAuDernierBlocRoles = new Button();
            dgvRoles = new DataGridView();
            colRolesId = new DataGridViewTextBoxColumn();
            colRolesNom = new DataGridViewTextBoxColumn();
            lblNbRoles = new Label();
            lblTitreAccueil = new Label();
            lblTexteAccueil = new Label();
            panelEnTete = new Panel();
            lblTitreApplication = new Label();
            panelMenu.SuspendLayout();
            panel1.SuspendLayout();
            panelContenu.SuspendLayout();
            panelEmployes.SuspendLayout();
            gpActions.SuspendLayout();
            gpEmploye.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudSalaire).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvEmployes).BeginInit();
            panelEmployesParProjets.SuspendLayout();
            gpSelectionProjet.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEmployesAssignes).BeginInit();
            gpEmployeSelectionneProjet.SuspendLayout();
            gpAssignerEmploye.SuspendLayout();
            panelEmployesParDepartement.SuspendLayout();
            gpSelectionDepartement.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEmployesDuDepartement).BeginInit();
            gpEmployeSelectionneDep.SuspendLayout();
            panelEmployesProjets.SuspendLayout();
            gpActionsEmployesProjets.SuspendLayout();
            gpEmployeProjet.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEmployesProjets).BeginInit();
            panelProjets.SuspendLayout();
            gpActionsProjets.SuspendLayout();
            gpProjet.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProjets).BeginInit();
            panelDepartements.SuspendLayout();
            gpActionsDepartements.SuspendLayout();
            gpDepartement.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDepartements).BeginInit();
            panelProjetsUnEmploye.SuspendLayout();
            gpSelectionEmploye.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProjetsAssignes).BeginInit();
            gpProjetSelectionne.SuspendLayout();
            gpAssignerProjet.SuspendLayout();
            panelRoles.SuspendLayout();
            gpActionsRoles.SuspendLayout();
            gpRole.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRoles).BeginInit();
            panelEnTete.SuspendLayout();
            SuspendLayout();
            // 
            // panelMenu
            // 
            panelMenu.BackColor = SystemColors.ControlDarkDark;
            panelMenu.Controls.Add(panel1);
            panelMenu.Controls.Add(btnEmployes);
            panelMenu.Controls.Add(lblMenu);
            panelMenu.Controls.Add(btnDepartements);
            panelMenu.Controls.Add(btnProjets);
            panelMenu.Controls.Add(btnEmployesProjets);
            panelMenu.Controls.Add(btnRoles);
            panelMenu.Controls.Add(btnEmployesParDepartement);
            panelMenu.Controls.Add(btnEmployesParProjet);
            panelMenu.Controls.Add(btnProjetsEmploye);
            panelMenu.Dock = DockStyle.Left;
            panelMenu.Location = new Point(0, 0);
            panelMenu.Name = "panelMenu";
            panelMenu.Size = new Size(300, 869);
            panelMenu.TabIndex = 0;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ButtonHighlight;
            panel1.BorderStyle = BorderStyle.Fixed3D;
            panel1.Controls.Add(label1);
            panel1.Location = new Point(12, 10);
            panel1.Name = "panel1";
            panel1.Size = new Size(269, 100);
            panel1.TabIndex = 1;
            // 
            // label1
            // 
            label1.Font = new Font("Goudy Stout", 10F, FontStyle.Bold);
            label1.Location = new Point(3, 20);
            label1.Name = "label1";
            label1.Size = new Size(259, 61);
            label1.TabIndex = 0;
            label1.Text = "Mini-système de gestion de base de données";
            // 
            // btnEmployes
            // 
            btnEmployes.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEmployes.ForeColor = SystemColors.ControlDarkDark;
            btnEmployes.Location = new Point(29, 200);
            btnEmployes.Name = "btnEmployes";
            btnEmployes.Size = new Size(239, 48);
            btnEmployes.TabIndex = 0;
            btnEmployes.Text = "Employés";
            btnEmployes.UseVisualStyleBackColor = true;
            btnEmployes.Click += btnEmployes_Click;
            // 
            // lblMenu
            // 
            lblMenu.AutoSize = true;
            lblMenu.BorderStyle = BorderStyle.Fixed3D;
            lblMenu.Font = new Font("Goudy Stout", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMenu.ForeColor = SystemColors.ControlLightLight;
            lblMenu.Location = new Point(59, 128);
            lblMenu.Name = "lblMenu";
            lblMenu.Size = new Size(174, 42);
            lblMenu.TabIndex = 8;
            lblMenu.Text = "Menu";
            // 
            // btnDepartements
            // 
            btnDepartements.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDepartements.ForeColor = SystemColors.ControlDarkDark;
            btnDepartements.Location = new Point(29, 280);
            btnDepartements.Name = "btnDepartements";
            btnDepartements.Size = new Size(239, 48);
            btnDepartements.TabIndex = 1;
            btnDepartements.Text = "Départements";
            btnDepartements.UseVisualStyleBackColor = true;
            btnDepartements.Click += btnDepartements_Click;
            // 
            // btnProjets
            // 
            btnProjets.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnProjets.ForeColor = SystemColors.ControlDarkDark;
            btnProjets.Location = new Point(29, 360);
            btnProjets.Name = "btnProjets";
            btnProjets.Size = new Size(239, 48);
            btnProjets.TabIndex = 2;
            btnProjets.Text = "Projets";
            btnProjets.UseVisualStyleBackColor = true;
            btnProjets.Click += btnProjets_Click;
            // 
            // btnEmployesProjets
            // 
            btnEmployesProjets.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEmployesProjets.ForeColor = SystemColors.ControlDarkDark;
            btnEmployesProjets.Location = new Point(29, 520);
            btnEmployesProjets.Name = "btnEmployesProjets";
            btnEmployesProjets.Size = new Size(239, 48);
            btnEmployesProjets.TabIndex = 4;
            btnEmployesProjets.Text = "Employés_Projets";
            btnEmployesProjets.UseVisualStyleBackColor = true;
            btnEmployesProjets.Click += btnEmployesProjets_Click;
            // 
            // btnRoles
            // 
            btnRoles.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRoles.ForeColor = SystemColors.ControlDarkDark;
            btnRoles.Location = new Point(29, 440);
            btnRoles.Name = "btnRoles";
            btnRoles.Size = new Size(239, 48);
            btnRoles.TabIndex = 3;
            btnRoles.Text = "Rôles";
            btnRoles.UseVisualStyleBackColor = true;
            btnRoles.Click += btnRoles_Click;
            // 
            // btnEmployesParDepartement
            // 
            btnEmployesParDepartement.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEmployesParDepartement.ForeColor = SystemColors.ControlDarkDark;
            btnEmployesParDepartement.Location = new Point(29, 600);
            btnEmployesParDepartement.Name = "btnEmployesParDepartement";
            btnEmployesParDepartement.Size = new Size(239, 48);
            btnEmployesParDepartement.TabIndex = 5;
            btnEmployesParDepartement.Text = "Employés par Départements";
            btnEmployesParDepartement.UseVisualStyleBackColor = true;
            btnEmployesParDepartement.Click += btnEmployesParDepartement_Click;
            // 
            // btnEmployesParProjet
            // 
            btnEmployesParProjet.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEmployesParProjet.ForeColor = SystemColors.ControlDarkDark;
            btnEmployesParProjet.Location = new Point(29, 680);
            btnEmployesParProjet.Name = "btnEmployesParProjet";
            btnEmployesParProjet.Size = new Size(239, 48);
            btnEmployesParProjet.TabIndex = 6;
            btnEmployesParProjet.Text = "Employes par projets";
            btnEmployesParProjet.UseVisualStyleBackColor = true;
            btnEmployesParProjet.Click += btnEmployesParProjet_Click;
            // 
            // btnProjetsEmploye
            // 
            btnProjetsEmploye.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnProjetsEmploye.ForeColor = SystemColors.ControlDarkDark;
            btnProjetsEmploye.Location = new Point(29, 760);
            btnProjetsEmploye.Name = "btnProjetsEmploye";
            btnProjetsEmploye.Size = new Size(239, 48);
            btnProjetsEmploye.TabIndex = 7;
            btnProjetsEmploye.Text = "Projets d'un employé";
            btnProjetsEmploye.UseVisualStyleBackColor = true;
            btnProjetsEmploye.Click += btnProjetsEmploye_Click;
            // 
            // panelContenu
            // 
            panelContenu.BackColor = Color.White;
            panelContenu.BorderStyle = BorderStyle.Fixed3D;
            panelContenu.Controls.Add(panelEmployes);
            panelContenu.Controls.Add(panelEmployesParProjets);
            panelContenu.Controls.Add(panelEmployesParDepartement);
            panelContenu.Controls.Add(panelEmployesProjets);
            panelContenu.Controls.Add(panelProjets);
            panelContenu.Controls.Add(panelDepartements);
            panelContenu.Controls.Add(panelProjetsUnEmploye);
            panelContenu.Controls.Add(panelRoles);
            panelContenu.Controls.Add(lblTitreAccueil);
            panelContenu.Controls.Add(lblTexteAccueil);
            panelContenu.Dock = DockStyle.Fill;
            panelContenu.Location = new Point(300, 0);
            panelContenu.Name = "panelContenu";
            panelContenu.Size = new Size(1046, 869);
            panelContenu.TabIndex = 1;
            // 
            // panelEmployes
            // 
            panelEmployes.BackColor = Color.White;
            panelEmployes.Controls.Add(progressBar1);
            panelEmployes.Controls.Add(lblChargementEmployes);
            panelEmployes.Controls.Add(gpActions);
            panelEmployes.Controls.Add(gpEmploye);
            panelEmployes.Controls.Add(lblTitrePage);
            panelEmployes.Controls.Add(btnAllerAuPremierBloc);
            panelEmployes.Controls.Add(btnPrecedentDixMille);
            panelEmployes.Controls.Add(btnPrecedentUn);
            panelEmployes.Controls.Add(btnSuivantUn);
            panelEmployes.Controls.Add(btnSuivantDixMille);
            panelEmployes.Controls.Add(btnAllerAuDernierBloc);
            panelEmployes.Controls.Add(dgvEmployes);
            panelEmployes.Controls.Add(lblNbEmployes);
            panelEmployes.Dock = DockStyle.Fill;
            panelEmployes.Location = new Point(0, 0);
            panelEmployes.Name = "panelEmployes";
            panelEmployes.Size = new Size(1042, 865);
            panelEmployes.TabIndex = 0;
            panelEmployes.Visible = false;
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(670, 819);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(362, 23);
            progressBar1.TabIndex = 0;
            // 
            // lblChargementEmployes
            // 
            lblChargementEmployes.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblChargementEmployes.ForeColor = SystemColors.GrayText;
            lblChargementEmployes.Location = new Point(670, 799);
            lblChargementEmployes.Name = "lblChargementEmployes";
            lblChargementEmployes.Size = new Size(362, 18);
            lblChargementEmployes.TabIndex = 1;
            lblChargementEmployes.Text = "Chargement...";
            lblChargementEmployes.TextAlign = ContentAlignment.MiddleLeft;
            lblChargementEmployes.Visible = false;
            // 
            // gpActions
            // 
            gpActions.Controls.Add(lblRechercheEmployes);
            gpActions.Controls.Add(rtbRechercheEmployes);
            gpActions.Controls.Add(btnRafraichirEmployes);
            gpActions.Controls.Add(btnEnregistrerModificationsEmployes);
            gpActions.Font = new Font("Segoe UI Black", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gpActions.ForeColor = SystemColors.ControlText;
            gpActions.Location = new Point(14, 183);
            gpActions.Name = "gpActions";
            gpActions.Size = new Size(1018, 100);
            gpActions.TabIndex = 2;
            gpActions.TabStop = false;
            gpActions.Text = "Actions";
            // 
            // lblRechercheEmployes
            // 
            lblRechercheEmployes.AutoSize = true;
            lblRechercheEmployes.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRechercheEmployes.Location = new Point(20, 48);
            lblRechercheEmployes.Name = "lblRechercheEmployes";
            lblRechercheEmployes.Size = new Size(83, 19);
            lblRechercheEmployes.TabIndex = 0;
            lblRechercheEmployes.Text = "Rechercher :";
            // 
            // rtbRechercheEmployes
            // 
            rtbRechercheEmployes.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rtbRechercheEmployes.ForeColor = SystemColors.GrayText;
            rtbRechercheEmployes.Location = new Point(125, 42);
            rtbRechercheEmployes.Multiline = false;
            rtbRechercheEmployes.Name = "rtbRechercheEmployes";
            rtbRechercheEmployes.ScrollBars = RichTextBoxScrollBars.None;
            rtbRechercheEmployes.Size = new Size(300, 32);
            rtbRechercheEmployes.TabIndex = 1;
            rtbRechercheEmployes.Text = "Rechercher par ID";
            rtbRechercheEmployes.TextChanged += txtRecherche_TextChanged;
            rtbRechercheEmployes.Enter += rtbRecherche_Enter;
            rtbRechercheEmployes.Leave += rtbRecherche_Leave;
            // 
            // btnRafraichirEmployes
            // 
            btnRafraichirEmployes.Cursor = Cursors.Hand;
            btnRafraichirEmployes.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRafraichirEmployes.Location = new Point(730, 40);
            btnRafraichirEmployes.Name = "btnRafraichirEmployes";
            btnRafraichirEmployes.Size = new Size(130, 36);
            btnRafraichirEmployes.TabIndex = 4;
            btnRafraichirEmployes.Text = "Rafraîchir";
            btnRafraichirEmployes.UseVisualStyleBackColor = true;
            btnRafraichirEmployes.Click += btnRafraichir_Click;
            // 
            // btnEnregistrerModificationsEmployes
            // 
            btnEnregistrerModificationsEmployes.Cursor = Cursors.Hand;
            btnEnregistrerModificationsEmployes.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEnregistrerModificationsEmployes.Location = new Point(870, 40);
            btnEnregistrerModificationsEmployes.Name = "btnEnregistrerModificationsEmployes";
            btnEnregistrerModificationsEmployes.Size = new Size(130, 36);
            btnEnregistrerModificationsEmployes.TabIndex = 5;
            btnEnregistrerModificationsEmployes.Text = "Enregistrer";
            btnEnregistrerModificationsEmployes.UseVisualStyleBackColor = true;
            btnEnregistrerModificationsEmployes.Click += btnEnregistrerModifications_Click;
            // 
            // gpEmploye
            // 
            gpEmploye.Controls.Add(btnAjouterEmployes);
            gpEmploye.Controls.Add(btnSupprimerEmployes);
            gpEmploye.Controls.Add(lblIdEmploye);
            gpEmploye.Controls.Add(rtbIdEmploye);
            gpEmploye.Controls.Add(lblPrenom);
            gpEmploye.Controls.Add(rtbPrenom);
            gpEmploye.Controls.Add(lblNom);
            gpEmploye.Controls.Add(rtbNom);
            gpEmploye.Controls.Add(lblDateEmbauche);
            gpEmploye.Controls.Add(dtpDateEmbauche);
            gpEmploye.Controls.Add(lblDateFinEmploi);
            gpEmploye.Controls.Add(dtpDateFinEmploi);
            gpEmploye.Controls.Add(lblDepartementEmploye);
            gpEmploye.Controls.Add(cboDepartementEmploye);
            gpEmploye.Controls.Add(lblSalaire);
            gpEmploye.Controls.Add(nudSalaire);
            gpEmploye.Controls.Add(btnModifierEmployes);
            gpEmploye.Controls.Add(btnEffacerEmployes);
            gpEmploye.Font = new Font("Segoe UI Black", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gpEmploye.ForeColor = SystemColors.ControlText;
            gpEmploye.Location = new Point(670, 289);
            gpEmploye.Name = "gpEmploye";
            gpEmploye.Size = new Size(362, 500);
            gpEmploye.TabIndex = 3;
            gpEmploye.TabStop = false;
            gpEmploye.Text = "Informations de l'employé";
            // 
            // btnAjouterEmployes
            // 
            btnAjouterEmployes.Cursor = Cursors.Hand;
            btnAjouterEmployes.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAjouterEmployes.Location = new Point(15, 396);
            btnAjouterEmployes.Name = "btnAjouterEmployes";
            btnAjouterEmployes.Size = new Size(160, 40);
            btnAjouterEmployes.TabIndex = 2;
            btnAjouterEmployes.Text = "Ajouter";
            btnAjouterEmployes.UseVisualStyleBackColor = true;
            btnAjouterEmployes.Click += btnAjouter_Click;
            // 
            // btnSupprimerEmployes
            // 
            btnSupprimerEmployes.Cursor = Cursors.Hand;
            btnSupprimerEmployes.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSupprimerEmployes.Location = new Point(15, 444);
            btnSupprimerEmployes.Name = "btnSupprimerEmployes";
            btnSupprimerEmployes.Size = new Size(160, 40);
            btnSupprimerEmployes.TabIndex = 3;
            btnSupprimerEmployes.Text = "Supprimer";
            btnSupprimerEmployes.UseVisualStyleBackColor = true;
            btnSupprimerEmployes.Click += btnSupprimer_Click;
            // 
            // lblIdEmploye
            // 
            lblIdEmploye.AutoSize = true;
            lblIdEmploye.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblIdEmploye.Location = new Point(15, 56);
            lblIdEmploye.Name = "lblIdEmploye";
            lblIdEmploye.Size = new Size(23, 19);
            lblIdEmploye.TabIndex = 0;
            lblIdEmploye.Text = "ID";
            // 
            // rtbIdEmploye
            // 
            rtbIdEmploye.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rtbIdEmploye.Location = new Point(140, 50);
            rtbIdEmploye.Multiline = false;
            rtbIdEmploye.Name = "rtbIdEmploye";
            rtbIdEmploye.ReadOnly = true;
            rtbIdEmploye.ScrollBars = RichTextBoxScrollBars.None;
            rtbIdEmploye.Size = new Size(205, 32);
            rtbIdEmploye.TabIndex = 1;
            rtbIdEmploye.Text = "";
            // 
            // lblPrenom
            // 
            lblPrenom.AutoSize = true;
            lblPrenom.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPrenom.Location = new Point(15, 106);
            lblPrenom.Name = "lblPrenom";
            lblPrenom.Size = new Size(57, 19);
            lblPrenom.TabIndex = 2;
            lblPrenom.Text = "Prénom";
            // 
            // rtbPrenom
            // 
            rtbPrenom.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rtbPrenom.Location = new Point(140, 100);
            rtbPrenom.Multiline = false;
            rtbPrenom.Name = "rtbPrenom";
            rtbPrenom.ScrollBars = RichTextBoxScrollBars.None;
            rtbPrenom.Size = new Size(205, 32);
            rtbPrenom.TabIndex = 3;
            rtbPrenom.Text = "";
            // 
            // lblNom
            // 
            lblNom.AutoSize = true;
            lblNom.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNom.Location = new Point(15, 156);
            lblNom.Name = "lblNom";
            lblNom.Size = new Size(39, 19);
            lblNom.TabIndex = 4;
            lblNom.Text = "Nom";
            // 
            // rtbNom
            // 
            rtbNom.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rtbNom.Location = new Point(140, 150);
            rtbNom.Multiline = false;
            rtbNom.Name = "rtbNom";
            rtbNom.ScrollBars = RichTextBoxScrollBars.None;
            rtbNom.Size = new Size(205, 32);
            rtbNom.TabIndex = 5;
            rtbNom.Text = "";
            // 
            // lblDateEmbauche
            // 
            lblDateEmbauche.AutoSize = true;
            lblDateEmbauche.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDateEmbauche.Location = new Point(15, 206);
            lblDateEmbauche.Name = "lblDateEmbauche";
            lblDateEmbauche.Size = new Size(72, 19);
            lblDateEmbauche.TabIndex = 6;
            lblDateEmbauche.Text = "Embauche";
            // 
            // dtpDateEmbauche
            // 
            dtpDateEmbauche.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpDateEmbauche.Format = DateTimePickerFormat.Short;
            dtpDateEmbauche.Location = new Point(140, 200);
            dtpDateEmbauche.Name = "dtpDateEmbauche";
            dtpDateEmbauche.Size = new Size(205, 25);
            dtpDateEmbauche.TabIndex = 7;
            // 
            // lblDateFinEmploi
            // 
            lblDateFinEmploi.AutoSize = true;
            lblDateFinEmploi.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDateFinEmploi.Location = new Point(15, 256);
            lblDateFinEmploi.Name = "lblDateFinEmploi";
            lblDateFinEmploi.Size = new Size(83, 19);
            lblDateFinEmploi.TabIndex = 8;
            lblDateFinEmploi.Text = "Fin d'emploi";
            // 
            // dtpDateFinEmploi
            // 
            dtpDateFinEmploi.Checked = false;
            dtpDateFinEmploi.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpDateFinEmploi.Format = DateTimePickerFormat.Short;
            dtpDateFinEmploi.Location = new Point(140, 250);
            dtpDateFinEmploi.Name = "dtpDateFinEmploi";
            dtpDateFinEmploi.ShowCheckBox = true;
            dtpDateFinEmploi.Size = new Size(205, 25);
            dtpDateFinEmploi.TabIndex = 9;
            // 
            // lblDepartementEmploye
            // 
            lblDepartementEmploye.AutoSize = true;
            lblDepartementEmploye.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDepartementEmploye.Location = new Point(15, 306);
            lblDepartementEmploye.Name = "lblDepartementEmploye";
            lblDepartementEmploye.Size = new Size(90, 19);
            lblDepartementEmploye.TabIndex = 10;
            lblDepartementEmploye.Text = "Département";
            // 
            // cboDepartementEmploye
            // 
            cboDepartementEmploye.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDepartementEmploye.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboDepartementEmploye.FormattingEnabled = true;
            cboDepartementEmploye.Location = new Point(140, 300);
            cboDepartementEmploye.Name = "cboDepartementEmploye";
            cboDepartementEmploye.Size = new Size(205, 25);
            cboDepartementEmploye.TabIndex = 11;
            // 
            // lblSalaire
            // 
            lblSalaire.AutoSize = true;
            lblSalaire.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSalaire.Location = new Point(15, 356);
            lblSalaire.Name = "lblSalaire";
            lblSalaire.Size = new Size(48, 19);
            lblSalaire.TabIndex = 12;
            lblSalaire.Text = "Salaire";
            // 
            // nudSalaire
            // 
            nudSalaire.DecimalPlaces = 2;
            nudSalaire.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            nudSalaire.Location = new Point(140, 350);
            nudSalaire.Maximum = new decimal(new int[] { 999999999, 0, 0, 0 });
            nudSalaire.Name = "nudSalaire";
            nudSalaire.Size = new Size(205, 25);
            nudSalaire.TabIndex = 13;
            nudSalaire.ThousandsSeparator = true;
            // 
            // btnModifierEmployes
            // 
            btnModifierEmployes.Cursor = Cursors.Hand;
            btnModifierEmployes.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnModifierEmployes.Location = new Point(187, 396);
            btnModifierEmployes.Name = "btnModifierEmployes";
            btnModifierEmployes.Size = new Size(160, 40);
            btnModifierEmployes.TabIndex = 14;
            btnModifierEmployes.Text = "Modifier";
            btnModifierEmployes.UseVisualStyleBackColor = true;
            btnModifierEmployes.Click += btnModifier_Click;
            // 
            // btnEffacerEmployes
            // 
            btnEffacerEmployes.Cursor = Cursors.Hand;
            btnEffacerEmployes.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEffacerEmployes.Location = new Point(187, 444);
            btnEffacerEmployes.Name = "btnEffacerEmployes";
            btnEffacerEmployes.Size = new Size(160, 40);
            btnEffacerEmployes.TabIndex = 15;
            btnEffacerEmployes.Text = "Vider";
            btnEffacerEmployes.UseVisualStyleBackColor = true;
            btnEffacerEmployes.Click += btnEffacer_Click;
            // 
            // lblTitrePage
            // 
            lblTitrePage.BorderStyle = BorderStyle.FixedSingle;
            lblTitrePage.Font = new Font("Segoe UI Black", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTitrePage.Location = new Point(271, 126);
            lblTitrePage.Name = "lblTitrePage";
            lblTitrePage.Size = new Size(500, 44);
            lblTitrePage.TabIndex = 4;
            lblTitrePage.Text = "Table Employés";
            lblTitrePage.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnAllerAuPremierBloc
            // 
            btnAllerAuPremierBloc.Cursor = Cursors.Hand;
            btnAllerAuPremierBloc.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAllerAuPremierBloc.Location = new Point(42, 819);
            btnAllerAuPremierBloc.Name = "btnAllerAuPremierBloc";
            btnAllerAuPremierBloc.Size = new Size(75, 23);
            btnAllerAuPremierBloc.TabIndex = 5;
            btnAllerAuPremierBloc.Text = "|<";
            btnAllerAuPremierBloc.UseVisualStyleBackColor = true;
            btnAllerAuPremierBloc.Click += btnAllerAuPremierBloc_Click;
            // 
            // btnPrecedentDixMille
            // 
            btnPrecedentDixMille.Cursor = Cursors.Hand;
            btnPrecedentDixMille.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPrecedentDixMille.Location = new Point(145, 819);
            btnPrecedentDixMille.Name = "btnPrecedentDixMille";
            btnPrecedentDixMille.Size = new Size(75, 23);
            btnPrecedentDixMille.TabIndex = 6;
            btnPrecedentDixMille.Text = "❮❮";
            btnPrecedentDixMille.UseVisualStyleBackColor = true;
            btnPrecedentDixMille.Click += btnPrecedentDixMille_Click;
            // 
            // btnPrecedentUn
            // 
            btnPrecedentUn.Cursor = Cursors.Hand;
            btnPrecedentUn.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPrecedentUn.Location = new Point(243, 819);
            btnPrecedentUn.Name = "btnPrecedentUn";
            btnPrecedentUn.Size = new Size(75, 23);
            btnPrecedentUn.TabIndex = 7;
            btnPrecedentUn.Text = "❮";
            btnPrecedentUn.UseVisualStyleBackColor = true;
            btnPrecedentUn.Click += btnPrecedentUn_Click;
            // 
            // btnSuivantUn
            // 
            btnSuivantUn.Cursor = Cursors.Hand;
            btnSuivantUn.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSuivantUn.Location = new Point(343, 819);
            btnSuivantUn.Name = "btnSuivantUn";
            btnSuivantUn.Size = new Size(75, 23);
            btnSuivantUn.TabIndex = 8;
            btnSuivantUn.Text = "❯";
            btnSuivantUn.UseVisualStyleBackColor = true;
            btnSuivantUn.Click += btnSuivantUn_Click;
            // 
            // btnSuivantDixMille
            // 
            btnSuivantDixMille.Cursor = Cursors.Hand;
            btnSuivantDixMille.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSuivantDixMille.Location = new Point(447, 819);
            btnSuivantDixMille.Name = "btnSuivantDixMille";
            btnSuivantDixMille.Size = new Size(75, 23);
            btnSuivantDixMille.TabIndex = 9;
            btnSuivantDixMille.Text = "❯❯";
            btnSuivantDixMille.UseVisualStyleBackColor = true;
            btnSuivantDixMille.Click += btnSuivantDixMille_Click;
            // 
            // btnAllerAuDernierBloc
            // 
            btnAllerAuDernierBloc.Cursor = Cursors.Hand;
            btnAllerAuDernierBloc.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAllerAuDernierBloc.Location = new Point(551, 819);
            btnAllerAuDernierBloc.Name = "btnAllerAuDernierBloc";
            btnAllerAuDernierBloc.Size = new Size(75, 23);
            btnAllerAuDernierBloc.TabIndex = 10;
            btnAllerAuDernierBloc.Text = ">|";
            btnAllerAuDernierBloc.UseVisualStyleBackColor = true;
            btnAllerAuDernierBloc.Click += btnAllerAuDernierBloc_Click;
            // 
            // dgvEmployes
            // 
            dgvEmployes.AllowUserToAddRows = false;
            dgvEmployes.AllowUserToDeleteRows = false;
            dgvEmployes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEmployes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEmployes.Columns.AddRange(new DataGridViewColumn[] { idEmploye, prenomEmploye, nomEmploye, dateEmbauche, dateFinEmploi, idDepartement, salaire });
            dgvEmployes.Location = new Point(14, 296);
            dgvEmployes.Name = "dgvEmployes";
            dgvEmployes.ReadOnly = true;
            dgvEmployes.Size = new Size(641, 486);
            dgvEmployes.TabIndex = 11;
            dgvEmployes.CellFormatting += dgvIdEnAttente_CellFormatting;
            dgvEmployes.DataBindingComplete += dgvSansSelection_DataBindingComplete;
            dgvEmployes.SelectionChanged += dgvTable_SelectionChanged;
            // 
            // idEmploye
            // 
            idEmploye.DataPropertyName = "idEmploye";
            idEmploye.FillWeight = 90F;
            idEmploye.HeaderText = "ID_Employé";
            idEmploye.Name = "idEmploye";
            idEmploye.ReadOnly = true;
            // 
            // prenomEmploye
            // 
            prenomEmploye.DataPropertyName = "prenom";
            prenomEmploye.FillWeight = 85F;
            prenomEmploye.HeaderText = "Prénom";
            prenomEmploye.Name = "prenomEmploye";
            prenomEmploye.ReadOnly = true;
            // 
            // nomEmploye
            // 
            nomEmploye.DataPropertyName = "nom";
            nomEmploye.FillWeight = 85F;
            nomEmploye.HeaderText = "Nom";
            nomEmploye.Name = "nomEmploye";
            nomEmploye.ReadOnly = true;
            // 
            // dateEmbauche
            // 
            dateEmbauche.DataPropertyName = "dateEmbauche";
            dateEmbauche.FillWeight = 90F;
            dateEmbauche.HeaderText = "Date d'embauche";
            dateEmbauche.Name = "dateEmbauche";
            dateEmbauche.ReadOnly = true;
            // 
            // dateFinEmploi
            // 
            dateFinEmploi.DataPropertyName = "dateFinEmploi";
            dateFinEmploi.FillWeight = 90F;
            dateFinEmploi.HeaderText = "Date fin d'emploi";
            dateFinEmploi.Name = "dateFinEmploi";
            dateFinEmploi.ReadOnly = true;
            // 
            // idDepartement
            // 
            idDepartement.DataPropertyName = "idDepartement";
            idDepartement.FillWeight = 105F;
            idDepartement.HeaderText = "ID_Département";
            idDepartement.Name = "idDepartement";
            idDepartement.ReadOnly = true;
            // 
            // salaire
            // 
            salaire.DataPropertyName = "salaire";
            salaire.FillWeight = 75F;
            salaire.HeaderText = "Salaire";
            salaire.Name = "salaire";
            salaire.ReadOnly = true;
            // 
            // lblNbEmployes
            // 
            lblNbEmployes.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblNbEmployes.ForeColor = SystemColors.GrayText;
            lblNbEmployes.Location = new Point(14, 784);
            lblNbEmployes.Name = "lblNbEmployes";
            lblNbEmployes.Size = new Size(641, 18);
            lblNbEmployes.TabIndex = 12;
            lblNbEmployes.Text = "0 résultat";
            lblNbEmployes.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panelEmployesParProjets
            // 
            panelEmployesParProjets.BackColor = Color.White;
            panelEmployesParProjets.Controls.Add(lblTitreEmployesParProjets);
            panelEmployesParProjets.Controls.Add(gpSelectionProjet);
            panelEmployesParProjets.Controls.Add(dgvEmployesAssignes);
            panelEmployesParProjets.Controls.Add(lblNbEmployesAssignes);
            panelEmployesParProjets.Controls.Add(btnAllerAuPremierBlocEmployesAssignes);
            panelEmployesParProjets.Controls.Add(btnPrecedentDixMilleEmployesAssignes);
            panelEmployesParProjets.Controls.Add(btnPrecedentUnEmployesAssignes);
            panelEmployesParProjets.Controls.Add(btnSuivantUnEmployesAssignes);
            panelEmployesParProjets.Controls.Add(btnSuivantDixMilleEmployesAssignes);
            panelEmployesParProjets.Controls.Add(btnAllerAuDernierBlocEmployesAssignes);
            panelEmployesParProjets.Controls.Add(gpEmployeSelectionneProjet);
            panelEmployesParProjets.Controls.Add(gpAssignerEmploye);
            panelEmployesParProjets.Controls.Add(lblChargementEmployesParProjets);
            panelEmployesParProjets.Controls.Add(progressBarEmployesParProjets);
            panelEmployesParProjets.Dock = DockStyle.Fill;
            panelEmployesParProjets.Location = new Point(0, 0);
            panelEmployesParProjets.Name = "panelEmployesParProjets";
            panelEmployesParProjets.Size = new Size(1042, 865);
            panelEmployesParProjets.TabIndex = 1;
            panelEmployesParProjets.Visible = false;
            // 
            // lblTitreEmployesParProjets
            // 
            lblTitreEmployesParProjets.BorderStyle = BorderStyle.FixedSingle;
            lblTitreEmployesParProjets.Font = new Font("Segoe UI Black", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTitreEmployesParProjets.Location = new Point(271, 126);
            lblTitreEmployesParProjets.Name = "lblTitreEmployesParProjets";
            lblTitreEmployesParProjets.Size = new Size(500, 44);
            lblTitreEmployesParProjets.TabIndex = 0;
            lblTitreEmployesParProjets.Text = "Employés par projet";
            lblTitreEmployesParProjets.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // gpSelectionProjet
            // 
            gpSelectionProjet.Controls.Add(lblChoixProjet);
            gpSelectionProjet.Controls.Add(cboFiltreProjet);
            gpSelectionProjet.Controls.Add(btnEnregistrerModificationsEmployesParProjets);
            gpSelectionProjet.Controls.Add(btnRafraichirEmployesParProjets);
            gpSelectionProjet.Font = new Font("Segoe UI Black", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gpSelectionProjet.ForeColor = SystemColors.ControlText;
            gpSelectionProjet.Location = new Point(14, 183);
            gpSelectionProjet.Name = "gpSelectionProjet";
            gpSelectionProjet.Size = new Size(1018, 100);
            gpSelectionProjet.TabIndex = 1;
            gpSelectionProjet.TabStop = false;
            gpSelectionProjet.Text = "Sélection";
            // 
            // lblChoixProjet
            // 
            lblChoixProjet.AutoSize = true;
            lblChoixProjet.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblChoixProjet.Location = new Point(20, 48);
            lblChoixProjet.Name = "lblChoixProjet";
            lblChoixProjet.Size = new Size(52, 19);
            lblChoixProjet.TabIndex = 0;
            lblChoixProjet.Text = "Projet :";
            // 
            // cboFiltreProjet
            // 
            cboFiltreProjet.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFiltreProjet.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboFiltreProjet.FormattingEnabled = true;
            cboFiltreProjet.Location = new Point(110, 45);
            cboFiltreProjet.Name = "cboFiltreProjet";
            cboFiltreProjet.Size = new Size(320, 25);
            cboFiltreProjet.TabIndex = 1;
            cboFiltreProjet.SelectionChangeCommitted += cboFiltreProjet_SelectedIndexChanged;
            // 
            // btnEnregistrerModificationsEmployesParProjets
            // 
            btnEnregistrerModificationsEmployesParProjets.Cursor = Cursors.Hand;
            btnEnregistrerModificationsEmployesParProjets.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEnregistrerModificationsEmployesParProjets.Location = new Point(870, 40);
            btnEnregistrerModificationsEmployesParProjets.Name = "btnEnregistrerModificationsEmployesParProjets";
            btnEnregistrerModificationsEmployesParProjets.Size = new Size(130, 36);
            btnEnregistrerModificationsEmployesParProjets.TabIndex = 2;
            btnEnregistrerModificationsEmployesParProjets.Text = "Enregistrer";
            btnEnregistrerModificationsEmployesParProjets.UseVisualStyleBackColor = true;
            btnEnregistrerModificationsEmployesParProjets.Click += btnEnregistrerModifications_Click;
            // 
            // btnRafraichirEmployesParProjets
            // 
            btnRafraichirEmployesParProjets.Cursor = Cursors.Hand;
            btnRafraichirEmployesParProjets.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRafraichirEmployesParProjets.Location = new Point(730, 40);
            btnRafraichirEmployesParProjets.Name = "btnRafraichirEmployesParProjets";
            btnRafraichirEmployesParProjets.Size = new Size(130, 36);
            btnRafraichirEmployesParProjets.TabIndex = 3;
            btnRafraichirEmployesParProjets.Text = "Rafraîchir";
            btnRafraichirEmployesParProjets.UseVisualStyleBackColor = true;
            btnRafraichirEmployesParProjets.Click += btnRafraichir_Click;
            // 
            // dgvEmployesAssignes
            // 
            dgvEmployesAssignes.AllowUserToAddRows = false;
            dgvEmployesAssignes.AllowUserToDeleteRows = false;
            dgvEmployesAssignes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEmployesAssignes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEmployesAssignes.Columns.AddRange(new DataGridViewColumn[] { colEmpAssId, colEmpAssPrenom, colEmpAssNom, colEmpAssRole });
            dgvEmployesAssignes.Location = new Point(14, 296);
            dgvEmployesAssignes.Name = "dgvEmployesAssignes";
            dgvEmployesAssignes.ReadOnly = true;
            dgvEmployesAssignes.Size = new Size(641, 486);
            dgvEmployesAssignes.TabIndex = 3;
            dgvEmployesAssignes.DataBindingComplete += dgvSansSelection_DataBindingComplete;
            dgvEmployesAssignes.SelectionChanged += dgvEmployesAssignes_SelectionChanged;
            // 
            // colEmpAssId
            // 
            colEmpAssId.DataPropertyName = "idEmploye";
            colEmpAssId.HeaderText = "ID_Employé";
            colEmpAssId.Name = "colEmpAssId";
            colEmpAssId.ReadOnly = true;
            // 
            // colEmpAssPrenom
            // 
            colEmpAssPrenom.DataPropertyName = "prenom";
            colEmpAssPrenom.HeaderText = "Prénom";
            colEmpAssPrenom.Name = "colEmpAssPrenom";
            colEmpAssPrenom.ReadOnly = true;
            // 
            // colEmpAssNom
            // 
            colEmpAssNom.DataPropertyName = "nom";
            colEmpAssNom.HeaderText = "Nom";
            colEmpAssNom.Name = "colEmpAssNom";
            colEmpAssNom.ReadOnly = true;
            // 
            // colEmpAssRole
            // 
            colEmpAssRole.DataPropertyName = "role";
            colEmpAssRole.HeaderText = "Rôle";
            colEmpAssRole.Name = "colEmpAssRole";
            colEmpAssRole.ReadOnly = true;
            // 
            // lblNbEmployesAssignes
            // 
            lblNbEmployesAssignes.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblNbEmployesAssignes.ForeColor = SystemColors.GrayText;
            lblNbEmployesAssignes.Location = new Point(14, 784);
            lblNbEmployesAssignes.Name = "lblNbEmployesAssignes";
            lblNbEmployesAssignes.Size = new Size(641, 18);
            lblNbEmployesAssignes.TabIndex = 4;
            lblNbEmployesAssignes.Text = "0 résultat";
            lblNbEmployesAssignes.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnAllerAuPremierBlocEmployesAssignes
            // 
            btnAllerAuPremierBlocEmployesAssignes.Cursor = Cursors.Hand;
            btnAllerAuPremierBlocEmployesAssignes.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAllerAuPremierBlocEmployesAssignes.Location = new Point(42, 819);
            btnAllerAuPremierBlocEmployesAssignes.Name = "btnAllerAuPremierBlocEmployesAssignes";
            btnAllerAuPremierBlocEmployesAssignes.Size = new Size(75, 23);
            btnAllerAuPremierBlocEmployesAssignes.TabIndex = 15;
            btnAllerAuPremierBlocEmployesAssignes.Text = "|<";
            btnAllerAuPremierBlocEmployesAssignes.UseVisualStyleBackColor = true;
            btnAllerAuPremierBlocEmployesAssignes.Click += btnAllerAuPremierBloc_Click;
            // 
            // btnPrecedentDixMilleEmployesAssignes
            // 
            btnPrecedentDixMilleEmployesAssignes.Cursor = Cursors.Hand;
            btnPrecedentDixMilleEmployesAssignes.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPrecedentDixMilleEmployesAssignes.Location = new Point(145, 819);
            btnPrecedentDixMilleEmployesAssignes.Name = "btnPrecedentDixMilleEmployesAssignes";
            btnPrecedentDixMilleEmployesAssignes.Size = new Size(75, 23);
            btnPrecedentDixMilleEmployesAssignes.TabIndex = 16;
            btnPrecedentDixMilleEmployesAssignes.Text = "❮❮";
            btnPrecedentDixMilleEmployesAssignes.UseVisualStyleBackColor = true;
            btnPrecedentDixMilleEmployesAssignes.Click += btnPrecedentDixMille_Click;
            // 
            // btnPrecedentUnEmployesAssignes
            // 
            btnPrecedentUnEmployesAssignes.Cursor = Cursors.Hand;
            btnPrecedentUnEmployesAssignes.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPrecedentUnEmployesAssignes.Location = new Point(243, 819);
            btnPrecedentUnEmployesAssignes.Name = "btnPrecedentUnEmployesAssignes";
            btnPrecedentUnEmployesAssignes.Size = new Size(75, 23);
            btnPrecedentUnEmployesAssignes.TabIndex = 17;
            btnPrecedentUnEmployesAssignes.Text = "❮";
            btnPrecedentUnEmployesAssignes.UseVisualStyleBackColor = true;
            btnPrecedentUnEmployesAssignes.Click += btnPrecedentUn_Click;
            // 
            // btnSuivantUnEmployesAssignes
            // 
            btnSuivantUnEmployesAssignes.Cursor = Cursors.Hand;
            btnSuivantUnEmployesAssignes.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSuivantUnEmployesAssignes.Location = new Point(343, 819);
            btnSuivantUnEmployesAssignes.Name = "btnSuivantUnEmployesAssignes";
            btnSuivantUnEmployesAssignes.Size = new Size(75, 23);
            btnSuivantUnEmployesAssignes.TabIndex = 18;
            btnSuivantUnEmployesAssignes.Text = "❯";
            btnSuivantUnEmployesAssignes.UseVisualStyleBackColor = true;
            btnSuivantUnEmployesAssignes.Click += btnSuivantUn_Click;
            // 
            // btnSuivantDixMilleEmployesAssignes
            // 
            btnSuivantDixMilleEmployesAssignes.Cursor = Cursors.Hand;
            btnSuivantDixMilleEmployesAssignes.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSuivantDixMilleEmployesAssignes.Location = new Point(447, 819);
            btnSuivantDixMilleEmployesAssignes.Name = "btnSuivantDixMilleEmployesAssignes";
            btnSuivantDixMilleEmployesAssignes.Size = new Size(75, 23);
            btnSuivantDixMilleEmployesAssignes.TabIndex = 19;
            btnSuivantDixMilleEmployesAssignes.Text = "❯❯";
            btnSuivantDixMilleEmployesAssignes.UseVisualStyleBackColor = true;
            btnSuivantDixMilleEmployesAssignes.Click += btnSuivantDixMille_Click;
            // 
            // btnAllerAuDernierBlocEmployesAssignes
            // 
            btnAllerAuDernierBlocEmployesAssignes.Cursor = Cursors.Hand;
            btnAllerAuDernierBlocEmployesAssignes.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAllerAuDernierBlocEmployesAssignes.Location = new Point(551, 819);
            btnAllerAuDernierBlocEmployesAssignes.Name = "btnAllerAuDernierBlocEmployesAssignes";
            btnAllerAuDernierBlocEmployesAssignes.Size = new Size(75, 23);
            btnAllerAuDernierBlocEmployesAssignes.TabIndex = 20;
            btnAllerAuDernierBlocEmployesAssignes.Text = ">|";
            btnAllerAuDernierBlocEmployesAssignes.UseVisualStyleBackColor = true;
            btnAllerAuDernierBlocEmployesAssignes.Click += btnAllerAuDernierBloc_Click;
            // 
            // gpEmployeSelectionneProjet
            // 
            gpEmployeSelectionneProjet.Controls.Add(btnRetirerEmploye);
            gpEmployeSelectionneProjet.Controls.Add(lblIdEmployeSelProjet);
            gpEmployeSelectionneProjet.Controls.Add(rtbIdEmployeSelProjet);
            gpEmployeSelectionneProjet.Controls.Add(lblPrenomEmployeSelProjet);
            gpEmployeSelectionneProjet.Controls.Add(rtbPrenomEmployeSelProjet);
            gpEmployeSelectionneProjet.Controls.Add(lblNomEmployeSelProjet);
            gpEmployeSelectionneProjet.Controls.Add(rtbNomEmployeSelProjet);
            gpEmployeSelectionneProjet.Controls.Add(lblRoleEmployeProjet);
            gpEmployeSelectionneProjet.Controls.Add(cboRoleEmployeProjet);
            gpEmployeSelectionneProjet.Controls.Add(btnModifierRoleEmploye);
            gpEmployeSelectionneProjet.Controls.Add(btnEffacerEmployeSelProjet);
            gpEmployeSelectionneProjet.Font = new Font("Segoe UI Black", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gpEmployeSelectionneProjet.ForeColor = SystemColors.ControlText;
            gpEmployeSelectionneProjet.Location = new Point(670, 289);
            gpEmployeSelectionneProjet.Name = "gpEmployeSelectionneProjet";
            gpEmployeSelectionneProjet.Size = new Size(362, 298);
            gpEmployeSelectionneProjet.TabIndex = 20;
            gpEmployeSelectionneProjet.TabStop = false;
            gpEmployeSelectionneProjet.Text = "Employé sélectionné";
            // 
            // btnRetirerEmploye
            // 
            btnRetirerEmploye.Cursor = Cursors.Hand;
            btnRetirerEmploye.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRetirerEmploye.Location = new Point(15, 248);
            btnRetirerEmploye.Name = "btnRetirerEmploye";
            btnRetirerEmploye.Size = new Size(332, 40);
            btnRetirerEmploye.TabIndex = 3;
            btnRetirerEmploye.Text = "Retirer du projet";
            btnRetirerEmploye.UseVisualStyleBackColor = true;
            btnRetirerEmploye.Click += btnRetirerEmploye_Click;
            // 
            // lblIdEmployeSelProjet
            // 
            lblIdEmployeSelProjet.AutoSize = true;
            lblIdEmployeSelProjet.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblIdEmployeSelProjet.Location = new Point(15, 41);
            lblIdEmployeSelProjet.Name = "lblIdEmployeSelProjet";
            lblIdEmployeSelProjet.Size = new Size(23, 19);
            lblIdEmployeSelProjet.TabIndex = 0;
            lblIdEmployeSelProjet.Text = "ID";
            // 
            // rtbIdEmployeSelProjet
            // 
            rtbIdEmployeSelProjet.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rtbIdEmployeSelProjet.Location = new Point(140, 35);
            rtbIdEmployeSelProjet.Multiline = false;
            rtbIdEmployeSelProjet.Name = "rtbIdEmployeSelProjet";
            rtbIdEmployeSelProjet.ReadOnly = true;
            rtbIdEmployeSelProjet.ScrollBars = RichTextBoxScrollBars.None;
            rtbIdEmployeSelProjet.Size = new Size(205, 32);
            rtbIdEmployeSelProjet.TabIndex = 1;
            rtbIdEmployeSelProjet.Text = "";
            // 
            // lblPrenomEmployeSelProjet
            // 
            lblPrenomEmployeSelProjet.AutoSize = true;
            lblPrenomEmployeSelProjet.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPrenomEmployeSelProjet.Location = new Point(15, 81);
            lblPrenomEmployeSelProjet.Name = "lblPrenomEmployeSelProjet";
            lblPrenomEmployeSelProjet.Size = new Size(57, 19);
            lblPrenomEmployeSelProjet.TabIndex = 2;
            lblPrenomEmployeSelProjet.Text = "Prénom";
            // 
            // rtbPrenomEmployeSelProjet
            // 
            rtbPrenomEmployeSelProjet.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rtbPrenomEmployeSelProjet.Location = new Point(140, 75);
            rtbPrenomEmployeSelProjet.Multiline = false;
            rtbPrenomEmployeSelProjet.Name = "rtbPrenomEmployeSelProjet";
            rtbPrenomEmployeSelProjet.ReadOnly = true;
            rtbPrenomEmployeSelProjet.ScrollBars = RichTextBoxScrollBars.None;
            rtbPrenomEmployeSelProjet.Size = new Size(205, 32);
            rtbPrenomEmployeSelProjet.TabIndex = 3;
            rtbPrenomEmployeSelProjet.Text = "";
            // 
            // lblNomEmployeSelProjet
            // 
            lblNomEmployeSelProjet.AutoSize = true;
            lblNomEmployeSelProjet.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNomEmployeSelProjet.Location = new Point(15, 121);
            lblNomEmployeSelProjet.Name = "lblNomEmployeSelProjet";
            lblNomEmployeSelProjet.Size = new Size(39, 19);
            lblNomEmployeSelProjet.TabIndex = 4;
            lblNomEmployeSelProjet.Text = "Nom";
            // 
            // rtbNomEmployeSelProjet
            // 
            rtbNomEmployeSelProjet.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rtbNomEmployeSelProjet.Location = new Point(140, 115);
            rtbNomEmployeSelProjet.Multiline = false;
            rtbNomEmployeSelProjet.Name = "rtbNomEmployeSelProjet";
            rtbNomEmployeSelProjet.ReadOnly = true;
            rtbNomEmployeSelProjet.ScrollBars = RichTextBoxScrollBars.None;
            rtbNomEmployeSelProjet.Size = new Size(205, 32);
            rtbNomEmployeSelProjet.TabIndex = 5;
            rtbNomEmployeSelProjet.Text = "";
            // 
            // lblRoleEmployeProjet
            // 
            lblRoleEmployeProjet.AutoSize = true;
            lblRoleEmployeProjet.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRoleEmployeProjet.Location = new Point(15, 161);
            lblRoleEmployeProjet.Name = "lblRoleEmployeProjet";
            lblRoleEmployeProjet.Size = new Size(35, 19);
            lblRoleEmployeProjet.TabIndex = 6;
            lblRoleEmployeProjet.Text = "Rôle";
            // 
            // cboRoleEmployeProjet
            // 
            cboRoleEmployeProjet.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRoleEmployeProjet.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboRoleEmployeProjet.FormattingEnabled = true;
            cboRoleEmployeProjet.Location = new Point(140, 158);
            cboRoleEmployeProjet.Name = "cboRoleEmployeProjet";
            cboRoleEmployeProjet.Size = new Size(205, 25);
            cboRoleEmployeProjet.TabIndex = 7;
            // 
            // btnModifierRoleEmploye
            // 
            btnModifierRoleEmploye.Cursor = Cursors.Hand;
            btnModifierRoleEmploye.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnModifierRoleEmploye.Location = new Point(15, 200);
            btnModifierRoleEmploye.Name = "btnModifierRoleEmploye";
            btnModifierRoleEmploye.Size = new Size(160, 40);
            btnModifierRoleEmploye.TabIndex = 8;
            btnModifierRoleEmploye.Text = "Modifier le rôle";
            btnModifierRoleEmploye.UseVisualStyleBackColor = true;
            btnModifierRoleEmploye.Click += btnModifierRole_Click;
            // 
            // btnEffacerEmployeSelProjet
            // 
            btnEffacerEmployeSelProjet.Cursor = Cursors.Hand;
            btnEffacerEmployeSelProjet.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEffacerEmployeSelProjet.Location = new Point(187, 200);
            btnEffacerEmployeSelProjet.Name = "btnEffacerEmployeSelProjet";
            btnEffacerEmployeSelProjet.Size = new Size(160, 40);
            btnEffacerEmployeSelProjet.TabIndex = 9;
            btnEffacerEmployeSelProjet.Text = "Vider";
            btnEffacerEmployeSelProjet.UseVisualStyleBackColor = true;
            btnEffacerEmployeSelProjet.Click += btnEffacer_Click;
            // 
            // gpAssignerEmploye
            // 
            gpAssignerEmploye.Controls.Add(lblEmployeDisponible);
            gpAssignerEmploye.Controls.Add(cboEmployesDisponibles);
            gpAssignerEmploye.Controls.Add(lblRoleAssignationEmploye);
            gpAssignerEmploye.Controls.Add(cboRoleAssignationEmploye);
            gpAssignerEmploye.Controls.Add(btnAssignerEmploye);
            gpAssignerEmploye.Controls.Add(btnEffacerAssignationEmploye);
            gpAssignerEmploye.Font = new Font("Segoe UI Black", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gpAssignerEmploye.ForeColor = SystemColors.ControlText;
            gpAssignerEmploye.Location = new Point(670, 597);
            gpAssignerEmploye.Name = "gpAssignerEmploye";
            gpAssignerEmploye.Size = new Size(362, 180);
            gpAssignerEmploye.TabIndex = 21;
            gpAssignerEmploye.TabStop = false;
            gpAssignerEmploye.Text = "Assigner un employé";
            // 
            // lblEmployeDisponible
            // 
            lblEmployeDisponible.AutoSize = true;
            lblEmployeDisponible.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblEmployeDisponible.Location = new Point(15, 46);
            lblEmployeDisponible.Name = "lblEmployeDisponible";
            lblEmployeDisponible.Size = new Size(61, 19);
            lblEmployeDisponible.TabIndex = 0;
            lblEmployeDisponible.Text = "Employé";
            // 
            // cboEmployesDisponibles
            // 
            cboEmployesDisponibles.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboEmployesDisponibles.FormattingEnabled = true;
            cboEmployesDisponibles.Location = new Point(140, 43);
            cboEmployesDisponibles.Name = "cboEmployesDisponibles";
            cboEmployesDisponibles.Size = new Size(205, 25);
            cboEmployesDisponibles.TabIndex = 1;
            cboEmployesDisponibles.TextUpdate += cboEmployesDisponibles_TextUpdate;
            // 
            // lblRoleAssignationEmploye
            // 
            lblRoleAssignationEmploye.AutoSize = true;
            lblRoleAssignationEmploye.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRoleAssignationEmploye.Location = new Point(15, 91);
            lblRoleAssignationEmploye.Name = "lblRoleAssignationEmploye";
            lblRoleAssignationEmploye.Size = new Size(35, 19);
            lblRoleAssignationEmploye.TabIndex = 2;
            lblRoleAssignationEmploye.Text = "Rôle";
            // 
            // cboRoleAssignationEmploye
            // 
            cboRoleAssignationEmploye.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRoleAssignationEmploye.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboRoleAssignationEmploye.FormattingEnabled = true;
            cboRoleAssignationEmploye.Location = new Point(140, 88);
            cboRoleAssignationEmploye.Name = "cboRoleAssignationEmploye";
            cboRoleAssignationEmploye.Size = new Size(205, 25);
            cboRoleAssignationEmploye.TabIndex = 3;
            // 
            // btnAssignerEmploye
            // 
            btnAssignerEmploye.Cursor = Cursors.Hand;
            btnAssignerEmploye.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAssignerEmploye.Location = new Point(15, 130);
            btnAssignerEmploye.Name = "btnAssignerEmploye";
            btnAssignerEmploye.Size = new Size(160, 40);
            btnAssignerEmploye.TabIndex = 4;
            btnAssignerEmploye.Text = "Assigner";
            btnAssignerEmploye.UseVisualStyleBackColor = true;
            btnAssignerEmploye.Click += btnAssignerEmploye_Click;
            // 
            // btnEffacerAssignationEmploye
            // 
            btnEffacerAssignationEmploye.Cursor = Cursors.Hand;
            btnEffacerAssignationEmploye.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEffacerAssignationEmploye.Location = new Point(187, 130);
            btnEffacerAssignationEmploye.Name = "btnEffacerAssignationEmploye";
            btnEffacerAssignationEmploye.Size = new Size(160, 40);
            btnEffacerAssignationEmploye.TabIndex = 5;
            btnEffacerAssignationEmploye.Text = "Vider";
            btnEffacerAssignationEmploye.UseVisualStyleBackColor = true;
            btnEffacerAssignationEmploye.Click += btnEffacer_Click;
            // 
            // lblChargementEmployesParProjets
            // 
            lblChargementEmployesParProjets.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblChargementEmployesParProjets.ForeColor = SystemColors.GrayText;
            lblChargementEmployesParProjets.Location = new Point(670, 799);
            lblChargementEmployesParProjets.Name = "lblChargementEmployesParProjets";
            lblChargementEmployesParProjets.Size = new Size(362, 18);
            lblChargementEmployesParProjets.TabIndex = 30;
            lblChargementEmployesParProjets.Text = "Chargement...";
            lblChargementEmployesParProjets.TextAlign = ContentAlignment.MiddleLeft;
            lblChargementEmployesParProjets.Visible = false;
            // 
            // progressBarEmployesParProjets
            // 
            progressBarEmployesParProjets.Location = new Point(670, 819);
            progressBarEmployesParProjets.Name = "progressBarEmployesParProjets";
            progressBarEmployesParProjets.Size = new Size(362, 23);
            progressBarEmployesParProjets.TabIndex = 31;
            // 
            // panelEmployesParDepartement
            // 
            panelEmployesParDepartement.BackColor = Color.White;
            panelEmployesParDepartement.Controls.Add(lblTitreEmployesParDepartement);
            panelEmployesParDepartement.Controls.Add(gpSelectionDepartement);
            panelEmployesParDepartement.Controls.Add(dgvEmployesDuDepartement);
            panelEmployesParDepartement.Controls.Add(lblNbEmployesDuDepartement);
            panelEmployesParDepartement.Controls.Add(btnAllerAuPremierBlocEmployesDuDepartement);
            panelEmployesParDepartement.Controls.Add(btnPrecedentDixMilleEmployesDuDepartement);
            panelEmployesParDepartement.Controls.Add(btnPrecedentUnEmployesDuDepartement);
            panelEmployesParDepartement.Controls.Add(btnSuivantUnEmployesDuDepartement);
            panelEmployesParDepartement.Controls.Add(btnSuivantDixMilleEmployesDuDepartement);
            panelEmployesParDepartement.Controls.Add(btnAllerAuDernierBlocEmployesDuDepartement);
            panelEmployesParDepartement.Controls.Add(gpEmployeSelectionneDep);
            panelEmployesParDepartement.Controls.Add(lblChargementEmployesParDepartement);
            panelEmployesParDepartement.Controls.Add(progressBarEmployesParDepartement);
            panelEmployesParDepartement.Dock = DockStyle.Fill;
            panelEmployesParDepartement.Location = new Point(0, 0);
            panelEmployesParDepartement.Name = "panelEmployesParDepartement";
            panelEmployesParDepartement.Size = new Size(1042, 865);
            panelEmployesParDepartement.TabIndex = 2;
            panelEmployesParDepartement.Visible = false;
            // 
            // lblTitreEmployesParDepartement
            // 
            lblTitreEmployesParDepartement.BorderStyle = BorderStyle.FixedSingle;
            lblTitreEmployesParDepartement.Font = new Font("Segoe UI Black", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTitreEmployesParDepartement.Location = new Point(271, 126);
            lblTitreEmployesParDepartement.Name = "lblTitreEmployesParDepartement";
            lblTitreEmployesParDepartement.Size = new Size(500, 44);
            lblTitreEmployesParDepartement.TabIndex = 0;
            lblTitreEmployesParDepartement.Text = "Employés par département";
            lblTitreEmployesParDepartement.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // gpSelectionDepartement
            // 
            gpSelectionDepartement.Controls.Add(lblChoixDepartement);
            gpSelectionDepartement.Controls.Add(cboFiltreDepartement);
            gpSelectionDepartement.Controls.Add(btnEnregistrerModificationsEmployesParDepartement);
            gpSelectionDepartement.Controls.Add(btnRafraichirEmployesParDepartement);
            gpSelectionDepartement.Font = new Font("Segoe UI Black", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gpSelectionDepartement.ForeColor = SystemColors.ControlText;
            gpSelectionDepartement.Location = new Point(14, 183);
            gpSelectionDepartement.Name = "gpSelectionDepartement";
            gpSelectionDepartement.Size = new Size(1018, 100);
            gpSelectionDepartement.TabIndex = 1;
            gpSelectionDepartement.TabStop = false;
            gpSelectionDepartement.Text = "Sélection";
            // 
            // lblChoixDepartement
            // 
            lblChoixDepartement.AutoSize = true;
            lblChoixDepartement.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblChoixDepartement.Location = new Point(20, 48);
            lblChoixDepartement.Name = "lblChoixDepartement";
            lblChoixDepartement.Size = new Size(97, 19);
            lblChoixDepartement.TabIndex = 0;
            lblChoixDepartement.Text = "Département :";
            // 
            // cboFiltreDepartement
            // 
            cboFiltreDepartement.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFiltreDepartement.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboFiltreDepartement.FormattingEnabled = true;
            cboFiltreDepartement.Location = new Point(130, 45);
            cboFiltreDepartement.Name = "cboFiltreDepartement";
            cboFiltreDepartement.Size = new Size(300, 25);
            cboFiltreDepartement.TabIndex = 1;
            cboFiltreDepartement.SelectionChangeCommitted += cboFiltreDepartement_SelectedIndexChanged;
            // 
            // btnEnregistrerModificationsEmployesParDepartement
            // 
            btnEnregistrerModificationsEmployesParDepartement.Cursor = Cursors.Hand;
            btnEnregistrerModificationsEmployesParDepartement.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEnregistrerModificationsEmployesParDepartement.Location = new Point(870, 40);
            btnEnregistrerModificationsEmployesParDepartement.Name = "btnEnregistrerModificationsEmployesParDepartement";
            btnEnregistrerModificationsEmployesParDepartement.Size = new Size(130, 36);
            btnEnregistrerModificationsEmployesParDepartement.TabIndex = 2;
            btnEnregistrerModificationsEmployesParDepartement.Text = "Enregistrer";
            btnEnregistrerModificationsEmployesParDepartement.UseVisualStyleBackColor = true;
            btnEnregistrerModificationsEmployesParDepartement.Click += btnEnregistrerModifications_Click;
            // 
            // btnRafraichirEmployesParDepartement
            // 
            btnRafraichirEmployesParDepartement.Cursor = Cursors.Hand;
            btnRafraichirEmployesParDepartement.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRafraichirEmployesParDepartement.Location = new Point(730, 40);
            btnRafraichirEmployesParDepartement.Name = "btnRafraichirEmployesParDepartement";
            btnRafraichirEmployesParDepartement.Size = new Size(130, 36);
            btnRafraichirEmployesParDepartement.TabIndex = 3;
            btnRafraichirEmployesParDepartement.Text = "Rafraîchir";
            btnRafraichirEmployesParDepartement.UseVisualStyleBackColor = true;
            btnRafraichirEmployesParDepartement.Click += btnRafraichir_Click;
            // 
            // dgvEmployesDuDepartement
            // 
            dgvEmployesDuDepartement.AllowUserToAddRows = false;
            dgvEmployesDuDepartement.AllowUserToDeleteRows = false;
            dgvEmployesDuDepartement.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEmployesDuDepartement.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEmployesDuDepartement.Columns.AddRange(new DataGridViewColumn[] { colEmpDepId, colEmpDepPrenom, colEmpDepNom, colEmpDepDateEmbauche, colEmpDepDateFinEmploi, colEmpDepSalaire });
            dgvEmployesDuDepartement.Location = new Point(14, 296);
            dgvEmployesDuDepartement.Name = "dgvEmployesDuDepartement";
            dgvEmployesDuDepartement.ReadOnly = true;
            dgvEmployesDuDepartement.Size = new Size(641, 486);
            dgvEmployesDuDepartement.TabIndex = 2;
            dgvEmployesDuDepartement.DataBindingComplete += dgvSansSelection_DataBindingComplete;
            dgvEmployesDuDepartement.SelectionChanged += dgvEmployesDuDepartement_SelectionChanged;
            // 
            // colEmpDepId
            // 
            colEmpDepId.DataPropertyName = "idEmploye";
            colEmpDepId.HeaderText = "ID_Employé";
            colEmpDepId.Name = "colEmpDepId";
            colEmpDepId.ReadOnly = true;
            // 
            // colEmpDepPrenom
            // 
            colEmpDepPrenom.DataPropertyName = "prenom";
            colEmpDepPrenom.HeaderText = "Prénom";
            colEmpDepPrenom.Name = "colEmpDepPrenom";
            colEmpDepPrenom.ReadOnly = true;
            // 
            // colEmpDepNom
            // 
            colEmpDepNom.DataPropertyName = "nom";
            colEmpDepNom.HeaderText = "Nom";
            colEmpDepNom.Name = "colEmpDepNom";
            colEmpDepNom.ReadOnly = true;
            // 
            // colEmpDepDateEmbauche
            // 
            colEmpDepDateEmbauche.DataPropertyName = "dateEmbauche";
            colEmpDepDateEmbauche.HeaderText = "Date d'embauche";
            colEmpDepDateEmbauche.Name = "colEmpDepDateEmbauche";
            colEmpDepDateEmbauche.ReadOnly = true;
            // 
            // colEmpDepDateFinEmploi
            // 
            colEmpDepDateFinEmploi.DataPropertyName = "dateFinEmploi";
            colEmpDepDateFinEmploi.HeaderText = "Date fin d'emploi";
            colEmpDepDateFinEmploi.Name = "colEmpDepDateFinEmploi";
            colEmpDepDateFinEmploi.ReadOnly = true;
            // 
            // colEmpDepSalaire
            // 
            colEmpDepSalaire.DataPropertyName = "salaire";
            colEmpDepSalaire.HeaderText = "Salaire";
            colEmpDepSalaire.Name = "colEmpDepSalaire";
            colEmpDepSalaire.ReadOnly = true;
            // 
            // lblNbEmployesDuDepartement
            // 
            lblNbEmployesDuDepartement.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblNbEmployesDuDepartement.ForeColor = SystemColors.GrayText;
            lblNbEmployesDuDepartement.Location = new Point(14, 784);
            lblNbEmployesDuDepartement.Name = "lblNbEmployesDuDepartement";
            lblNbEmployesDuDepartement.Size = new Size(641, 18);
            lblNbEmployesDuDepartement.TabIndex = 3;
            lblNbEmployesDuDepartement.Text = "0 résultat";
            lblNbEmployesDuDepartement.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnAllerAuPremierBlocEmployesDuDepartement
            // 
            btnAllerAuPremierBlocEmployesDuDepartement.Cursor = Cursors.Hand;
            btnAllerAuPremierBlocEmployesDuDepartement.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAllerAuPremierBlocEmployesDuDepartement.Location = new Point(42, 819);
            btnAllerAuPremierBlocEmployesDuDepartement.Name = "btnAllerAuPremierBlocEmployesDuDepartement";
            btnAllerAuPremierBlocEmployesDuDepartement.Size = new Size(75, 23);
            btnAllerAuPremierBlocEmployesDuDepartement.TabIndex = 5;
            btnAllerAuPremierBlocEmployesDuDepartement.Text = "|<";
            btnAllerAuPremierBlocEmployesDuDepartement.UseVisualStyleBackColor = true;
            btnAllerAuPremierBlocEmployesDuDepartement.Click += btnAllerAuPremierBloc_Click;
            // 
            // btnPrecedentDixMilleEmployesDuDepartement
            // 
            btnPrecedentDixMilleEmployesDuDepartement.Cursor = Cursors.Hand;
            btnPrecedentDixMilleEmployesDuDepartement.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPrecedentDixMilleEmployesDuDepartement.Location = new Point(145, 819);
            btnPrecedentDixMilleEmployesDuDepartement.Name = "btnPrecedentDixMilleEmployesDuDepartement";
            btnPrecedentDixMilleEmployesDuDepartement.Size = new Size(75, 23);
            btnPrecedentDixMilleEmployesDuDepartement.TabIndex = 6;
            btnPrecedentDixMilleEmployesDuDepartement.Text = "❮❮";
            btnPrecedentDixMilleEmployesDuDepartement.UseVisualStyleBackColor = true;
            btnPrecedentDixMilleEmployesDuDepartement.Click += btnPrecedentDixMille_Click;
            // 
            // btnPrecedentUnEmployesDuDepartement
            // 
            btnPrecedentUnEmployesDuDepartement.Cursor = Cursors.Hand;
            btnPrecedentUnEmployesDuDepartement.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPrecedentUnEmployesDuDepartement.Location = new Point(243, 819);
            btnPrecedentUnEmployesDuDepartement.Name = "btnPrecedentUnEmployesDuDepartement";
            btnPrecedentUnEmployesDuDepartement.Size = new Size(75, 23);
            btnPrecedentUnEmployesDuDepartement.TabIndex = 7;
            btnPrecedentUnEmployesDuDepartement.Text = "❮";
            btnPrecedentUnEmployesDuDepartement.UseVisualStyleBackColor = true;
            btnPrecedentUnEmployesDuDepartement.Click += btnPrecedentUn_Click;
            // 
            // btnSuivantUnEmployesDuDepartement
            // 
            btnSuivantUnEmployesDuDepartement.Cursor = Cursors.Hand;
            btnSuivantUnEmployesDuDepartement.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSuivantUnEmployesDuDepartement.Location = new Point(343, 819);
            btnSuivantUnEmployesDuDepartement.Name = "btnSuivantUnEmployesDuDepartement";
            btnSuivantUnEmployesDuDepartement.Size = new Size(75, 23);
            btnSuivantUnEmployesDuDepartement.TabIndex = 8;
            btnSuivantUnEmployesDuDepartement.Text = "❯";
            btnSuivantUnEmployesDuDepartement.UseVisualStyleBackColor = true;
            btnSuivantUnEmployesDuDepartement.Click += btnSuivantUn_Click;
            // 
            // btnSuivantDixMilleEmployesDuDepartement
            // 
            btnSuivantDixMilleEmployesDuDepartement.Cursor = Cursors.Hand;
            btnSuivantDixMilleEmployesDuDepartement.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSuivantDixMilleEmployesDuDepartement.Location = new Point(447, 819);
            btnSuivantDixMilleEmployesDuDepartement.Name = "btnSuivantDixMilleEmployesDuDepartement";
            btnSuivantDixMilleEmployesDuDepartement.Size = new Size(75, 23);
            btnSuivantDixMilleEmployesDuDepartement.TabIndex = 9;
            btnSuivantDixMilleEmployesDuDepartement.Text = "❯❯";
            btnSuivantDixMilleEmployesDuDepartement.UseVisualStyleBackColor = true;
            btnSuivantDixMilleEmployesDuDepartement.Click += btnSuivantDixMille_Click;
            // 
            // btnAllerAuDernierBlocEmployesDuDepartement
            // 
            btnAllerAuDernierBlocEmployesDuDepartement.Cursor = Cursors.Hand;
            btnAllerAuDernierBlocEmployesDuDepartement.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAllerAuDernierBlocEmployesDuDepartement.Location = new Point(551, 819);
            btnAllerAuDernierBlocEmployesDuDepartement.Name = "btnAllerAuDernierBlocEmployesDuDepartement";
            btnAllerAuDernierBlocEmployesDuDepartement.Size = new Size(75, 23);
            btnAllerAuDernierBlocEmployesDuDepartement.TabIndex = 10;
            btnAllerAuDernierBlocEmployesDuDepartement.Text = ">|";
            btnAllerAuDernierBlocEmployesDuDepartement.UseVisualStyleBackColor = true;
            btnAllerAuDernierBlocEmployesDuDepartement.Click += btnAllerAuDernierBloc_Click;
            // 
            // gpEmployeSelectionneDep
            // 
            gpEmployeSelectionneDep.Controls.Add(btnRetirerEmployeDepartement);
            gpEmployeSelectionneDep.Controls.Add(lblIdEmployeSelDep);
            gpEmployeSelectionneDep.Controls.Add(rtbIdEmployeSelDep);
            gpEmployeSelectionneDep.Controls.Add(lblPrenomEmployeSelDep);
            gpEmployeSelectionneDep.Controls.Add(rtbPrenomEmployeSelDep);
            gpEmployeSelectionneDep.Controls.Add(lblNomEmployeSelDep);
            gpEmployeSelectionneDep.Controls.Add(rtbNomEmployeSelDep);
            gpEmployeSelectionneDep.Controls.Add(lblDepartementEmployeSelDep);
            gpEmployeSelectionneDep.Controls.Add(rtbDepartementEmployeSelDep);
            gpEmployeSelectionneDep.Controls.Add(lblDepartementCible);
            gpEmployeSelectionneDep.Controls.Add(cboDepartementCible);
            gpEmployeSelectionneDep.Controls.Add(btnDeplacer);
            gpEmployeSelectionneDep.Controls.Add(btnEffacerEmployeSelDep);
            gpEmployeSelectionneDep.Font = new Font("Segoe UI Black", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gpEmployeSelectionneDep.ForeColor = SystemColors.ControlText;
            gpEmployeSelectionneDep.Location = new Point(670, 289);
            gpEmployeSelectionneDep.Name = "gpEmployeSelectionneDep";
            gpEmployeSelectionneDep.Size = new Size(362, 500);
            gpEmployeSelectionneDep.TabIndex = 20;
            gpEmployeSelectionneDep.TabStop = false;
            gpEmployeSelectionneDep.Text = "Employé sélectionné";
            // 
            // btnRetirerEmployeDepartement
            // 
            btnRetirerEmployeDepartement.Cursor = Cursors.Hand;
            btnRetirerEmployeDepartement.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRetirerEmployeDepartement.Location = new Point(15, 444);
            btnRetirerEmployeDepartement.Name = "btnRetirerEmployeDepartement";
            btnRetirerEmployeDepartement.Size = new Size(332, 40);
            btnRetirerEmployeDepartement.TabIndex = 3;
            btnRetirerEmployeDepartement.Text = "Retirer du département";
            btnRetirerEmployeDepartement.UseVisualStyleBackColor = true;
            btnRetirerEmployeDepartement.Click += btnRetirerEmployeDepartement_Click;
            // 
            // lblIdEmployeSelDep
            // 
            lblIdEmployeSelDep.AutoSize = true;
            lblIdEmployeSelDep.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblIdEmployeSelDep.Location = new Point(15, 41);
            lblIdEmployeSelDep.Name = "lblIdEmployeSelDep";
            lblIdEmployeSelDep.Size = new Size(23, 19);
            lblIdEmployeSelDep.TabIndex = 0;
            lblIdEmployeSelDep.Text = "ID";
            // 
            // rtbIdEmployeSelDep
            // 
            rtbIdEmployeSelDep.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rtbIdEmployeSelDep.Location = new Point(140, 35);
            rtbIdEmployeSelDep.Multiline = false;
            rtbIdEmployeSelDep.Name = "rtbIdEmployeSelDep";
            rtbIdEmployeSelDep.ReadOnly = true;
            rtbIdEmployeSelDep.ScrollBars = RichTextBoxScrollBars.None;
            rtbIdEmployeSelDep.Size = new Size(205, 32);
            rtbIdEmployeSelDep.TabIndex = 1;
            rtbIdEmployeSelDep.Text = "";
            // 
            // lblPrenomEmployeSelDep
            // 
            lblPrenomEmployeSelDep.AutoSize = true;
            lblPrenomEmployeSelDep.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPrenomEmployeSelDep.Location = new Point(15, 81);
            lblPrenomEmployeSelDep.Name = "lblPrenomEmployeSelDep";
            lblPrenomEmployeSelDep.Size = new Size(57, 19);
            lblPrenomEmployeSelDep.TabIndex = 2;
            lblPrenomEmployeSelDep.Text = "Prénom";
            // 
            // rtbPrenomEmployeSelDep
            // 
            rtbPrenomEmployeSelDep.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rtbPrenomEmployeSelDep.Location = new Point(140, 75);
            rtbPrenomEmployeSelDep.Multiline = false;
            rtbPrenomEmployeSelDep.Name = "rtbPrenomEmployeSelDep";
            rtbPrenomEmployeSelDep.ReadOnly = true;
            rtbPrenomEmployeSelDep.ScrollBars = RichTextBoxScrollBars.None;
            rtbPrenomEmployeSelDep.Size = new Size(205, 32);
            rtbPrenomEmployeSelDep.TabIndex = 3;
            rtbPrenomEmployeSelDep.Text = "";
            // 
            // lblNomEmployeSelDep
            // 
            lblNomEmployeSelDep.AutoSize = true;
            lblNomEmployeSelDep.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNomEmployeSelDep.Location = new Point(15, 121);
            lblNomEmployeSelDep.Name = "lblNomEmployeSelDep";
            lblNomEmployeSelDep.Size = new Size(39, 19);
            lblNomEmployeSelDep.TabIndex = 4;
            lblNomEmployeSelDep.Text = "Nom";
            // 
            // rtbNomEmployeSelDep
            // 
            rtbNomEmployeSelDep.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rtbNomEmployeSelDep.Location = new Point(140, 115);
            rtbNomEmployeSelDep.Multiline = false;
            rtbNomEmployeSelDep.Name = "rtbNomEmployeSelDep";
            rtbNomEmployeSelDep.ReadOnly = true;
            rtbNomEmployeSelDep.ScrollBars = RichTextBoxScrollBars.None;
            rtbNomEmployeSelDep.Size = new Size(205, 32);
            rtbNomEmployeSelDep.TabIndex = 5;
            rtbNomEmployeSelDep.Text = "";
            // 
            // lblDepartementEmployeSelDep
            // 
            lblDepartementEmployeSelDep.AutoSize = true;
            lblDepartementEmployeSelDep.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDepartementEmployeSelDep.Location = new Point(15, 161);
            lblDepartementEmployeSelDep.Name = "lblDepartementEmployeSelDep";
            lblDepartementEmployeSelDep.Size = new Size(90, 19);
            lblDepartementEmployeSelDep.TabIndex = 6;
            lblDepartementEmployeSelDep.Text = "Département";
            // 
            // rtbDepartementEmployeSelDep
            // 
            rtbDepartementEmployeSelDep.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rtbDepartementEmployeSelDep.Location = new Point(140, 155);
            rtbDepartementEmployeSelDep.Multiline = false;
            rtbDepartementEmployeSelDep.Name = "rtbDepartementEmployeSelDep";
            rtbDepartementEmployeSelDep.ReadOnly = true;
            rtbDepartementEmployeSelDep.ScrollBars = RichTextBoxScrollBars.None;
            rtbDepartementEmployeSelDep.Size = new Size(205, 32);
            rtbDepartementEmployeSelDep.TabIndex = 7;
            rtbDepartementEmployeSelDep.Text = "";
            // 
            // lblDepartementCible
            // 
            lblDepartementCible.AutoSize = true;
            lblDepartementCible.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDepartementCible.Location = new Point(15, 221);
            lblDepartementCible.Name = "lblDepartementCible";
            lblDepartementCible.Size = new Size(91, 19);
            lblDepartementCible.TabIndex = 8;
            lblDepartementCible.Text = "Déplacer vers";
            // 
            // cboDepartementCible
            // 
            cboDepartementCible.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDepartementCible.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboDepartementCible.FormattingEnabled = true;
            cboDepartementCible.Location = new Point(140, 218);
            cboDepartementCible.Name = "cboDepartementCible";
            cboDepartementCible.Size = new Size(205, 25);
            cboDepartementCible.TabIndex = 9;
            // 
            // btnDeplacer
            // 
            btnDeplacer.Cursor = Cursors.Hand;
            btnDeplacer.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDeplacer.Location = new Point(15, 396);
            btnDeplacer.Name = "btnDeplacer";
            btnDeplacer.Size = new Size(160, 40);
            btnDeplacer.TabIndex = 10;
            btnDeplacer.Text = "Déplacer";
            btnDeplacer.UseVisualStyleBackColor = true;
            btnDeplacer.Click += btnDeplacer_Click;
            // 
            // btnEffacerEmployeSelDep
            // 
            btnEffacerEmployeSelDep.Cursor = Cursors.Hand;
            btnEffacerEmployeSelDep.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEffacerEmployeSelDep.Location = new Point(187, 396);
            btnEffacerEmployeSelDep.Name = "btnEffacerEmployeSelDep";
            btnEffacerEmployeSelDep.Size = new Size(160, 40);
            btnEffacerEmployeSelDep.TabIndex = 11;
            btnEffacerEmployeSelDep.Text = "Vider";
            btnEffacerEmployeSelDep.UseVisualStyleBackColor = true;
            btnEffacerEmployeSelDep.Click += btnEffacer_Click;
            // 
            // lblChargementEmployesParDepartement
            // 
            lblChargementEmployesParDepartement.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblChargementEmployesParDepartement.ForeColor = SystemColors.GrayText;
            lblChargementEmployesParDepartement.Location = new Point(670, 799);
            lblChargementEmployesParDepartement.Name = "lblChargementEmployesParDepartement";
            lblChargementEmployesParDepartement.Size = new Size(362, 18);
            lblChargementEmployesParDepartement.TabIndex = 30;
            lblChargementEmployesParDepartement.Text = "Chargement...";
            lblChargementEmployesParDepartement.TextAlign = ContentAlignment.MiddleLeft;
            lblChargementEmployesParDepartement.Visible = false;
            // 
            // progressBarEmployesParDepartement
            // 
            progressBarEmployesParDepartement.Location = new Point(670, 819);
            progressBarEmployesParDepartement.Name = "progressBarEmployesParDepartement";
            progressBarEmployesParDepartement.Size = new Size(362, 23);
            progressBarEmployesParDepartement.TabIndex = 31;
            // 
            // panelEmployesProjets
            // 
            panelEmployesProjets.BackColor = Color.White;
            panelEmployesProjets.Controls.Add(progressBarEmployesProjets);
            panelEmployesProjets.Controls.Add(lblChargementEmployesProjets);
            panelEmployesProjets.Controls.Add(gpActionsEmployesProjets);
            panelEmployesProjets.Controls.Add(gpEmployeProjet);
            panelEmployesProjets.Controls.Add(lblTitreEmployesProjets);
            panelEmployesProjets.Controls.Add(btnAllerAuPremierBlocEmployesProjets);
            panelEmployesProjets.Controls.Add(btnPrecedentDixMilleEmployesProjets);
            panelEmployesProjets.Controls.Add(btnPrecedentUnEmployesProjets);
            panelEmployesProjets.Controls.Add(btnSuivantUnEmployesProjets);
            panelEmployesProjets.Controls.Add(btnSuivantDixMilleEmployesProjets);
            panelEmployesProjets.Controls.Add(btnAllerAuDernierBlocEmployesProjets);
            panelEmployesProjets.Controls.Add(dgvEmployesProjets);
            panelEmployesProjets.Controls.Add(lblNbEmployesProjets);
            panelEmployesProjets.Dock = DockStyle.Fill;
            panelEmployesProjets.Location = new Point(0, 0);
            panelEmployesProjets.Name = "panelEmployesProjets";
            panelEmployesProjets.Size = new Size(1042, 865);
            panelEmployesProjets.TabIndex = 3;
            panelEmployesProjets.Visible = false;
            // 
            // progressBarEmployesProjets
            // 
            progressBarEmployesProjets.Location = new Point(670, 819);
            progressBarEmployesProjets.Name = "progressBarEmployesProjets";
            progressBarEmployesProjets.Size = new Size(362, 23);
            progressBarEmployesProjets.TabIndex = 0;
            // 
            // lblChargementEmployesProjets
            // 
            lblChargementEmployesProjets.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblChargementEmployesProjets.ForeColor = SystemColors.GrayText;
            lblChargementEmployesProjets.Location = new Point(670, 799);
            lblChargementEmployesProjets.Name = "lblChargementEmployesProjets";
            lblChargementEmployesProjets.Size = new Size(362, 18);
            lblChargementEmployesProjets.TabIndex = 1;
            lblChargementEmployesProjets.Text = "Chargement...";
            lblChargementEmployesProjets.TextAlign = ContentAlignment.MiddleLeft;
            lblChargementEmployesProjets.Visible = false;
            // 
            // gpActionsEmployesProjets
            // 
            gpActionsEmployesProjets.Controls.Add(lblRechercheEmployesProjets);
            gpActionsEmployesProjets.Controls.Add(rtbRechercheEmployesProjets);
            gpActionsEmployesProjets.Controls.Add(btnRafraichirEmployesProjets);
            gpActionsEmployesProjets.Controls.Add(btnEnregistrerModificationsEmployesProjets);
            gpActionsEmployesProjets.Font = new Font("Segoe UI Black", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gpActionsEmployesProjets.ForeColor = SystemColors.ControlText;
            gpActionsEmployesProjets.Location = new Point(14, 183);
            gpActionsEmployesProjets.Name = "gpActionsEmployesProjets";
            gpActionsEmployesProjets.Size = new Size(1018, 100);
            gpActionsEmployesProjets.TabIndex = 2;
            gpActionsEmployesProjets.TabStop = false;
            gpActionsEmployesProjets.Text = "Actions";
            // 
            // lblRechercheEmployesProjets
            // 
            lblRechercheEmployesProjets.AutoSize = true;
            lblRechercheEmployesProjets.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRechercheEmployesProjets.Location = new Point(20, 48);
            lblRechercheEmployesProjets.Name = "lblRechercheEmployesProjets";
            lblRechercheEmployesProjets.Size = new Size(83, 19);
            lblRechercheEmployesProjets.TabIndex = 0;
            lblRechercheEmployesProjets.Text = "Rechercher :";
            // 
            // rtbRechercheEmployesProjets
            // 
            rtbRechercheEmployesProjets.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rtbRechercheEmployesProjets.ForeColor = SystemColors.GrayText;
            rtbRechercheEmployesProjets.Location = new Point(125, 42);
            rtbRechercheEmployesProjets.Multiline = false;
            rtbRechercheEmployesProjets.Name = "rtbRechercheEmployesProjets";
            rtbRechercheEmployesProjets.ScrollBars = RichTextBoxScrollBars.None;
            rtbRechercheEmployesProjets.Size = new Size(300, 32);
            rtbRechercheEmployesProjets.TabIndex = 1;
            rtbRechercheEmployesProjets.Text = "Rechercher par ID";
            rtbRechercheEmployesProjets.TextChanged += txtRecherche_TextChanged;
            rtbRechercheEmployesProjets.Enter += rtbRecherche_Enter;
            rtbRechercheEmployesProjets.Leave += rtbRecherche_Leave;
            // 
            // btnRafraichirEmployesProjets
            // 
            btnRafraichirEmployesProjets.Cursor = Cursors.Hand;
            btnRafraichirEmployesProjets.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRafraichirEmployesProjets.Location = new Point(730, 40);
            btnRafraichirEmployesProjets.Name = "btnRafraichirEmployesProjets";
            btnRafraichirEmployesProjets.Size = new Size(130, 36);
            btnRafraichirEmployesProjets.TabIndex = 4;
            btnRafraichirEmployesProjets.Text = "Rafraîchir";
            btnRafraichirEmployesProjets.UseVisualStyleBackColor = true;
            btnRafraichirEmployesProjets.Click += btnRafraichir_Click;
            // 
            // btnEnregistrerModificationsEmployesProjets
            // 
            btnEnregistrerModificationsEmployesProjets.Cursor = Cursors.Hand;
            btnEnregistrerModificationsEmployesProjets.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEnregistrerModificationsEmployesProjets.Location = new Point(870, 40);
            btnEnregistrerModificationsEmployesProjets.Name = "btnEnregistrerModificationsEmployesProjets";
            btnEnregistrerModificationsEmployesProjets.Size = new Size(130, 36);
            btnEnregistrerModificationsEmployesProjets.TabIndex = 5;
            btnEnregistrerModificationsEmployesProjets.Text = "Enregistrer";
            btnEnregistrerModificationsEmployesProjets.UseVisualStyleBackColor = true;
            btnEnregistrerModificationsEmployesProjets.Click += btnEnregistrerModifications_Click;
            // 
            // gpEmployeProjet
            // 
            gpEmployeProjet.Controls.Add(btnAjouterEmployesProjets);
            gpEmployeProjet.Controls.Add(btnSupprimerEmployesProjets);
            gpEmployeProjet.Controls.Add(lblEmployeAffectation);
            gpEmployeProjet.Controls.Add(cboEmployeAffectation);
            gpEmployeProjet.Controls.Add(lblProjetAffectation);
            gpEmployeProjet.Controls.Add(cboProjetAffectation);
            gpEmployeProjet.Controls.Add(lblRoleAffectation);
            gpEmployeProjet.Controls.Add(cboRoleAffectation);
            gpEmployeProjet.Controls.Add(btnModifierRoleEmployesProjets);
            gpEmployeProjet.Controls.Add(btnEffacerEmployesProjets);
            gpEmployeProjet.Font = new Font("Segoe UI Black", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gpEmployeProjet.ForeColor = SystemColors.ControlText;
            gpEmployeProjet.Location = new Point(670, 289);
            gpEmployeProjet.Name = "gpEmployeProjet";
            gpEmployeProjet.Size = new Size(362, 500);
            gpEmployeProjet.TabIndex = 3;
            gpEmployeProjet.TabStop = false;
            gpEmployeProjet.Text = "Informations de l'affectation";
            // 
            // btnAjouterEmployesProjets
            // 
            btnAjouterEmployesProjets.Cursor = Cursors.Hand;
            btnAjouterEmployesProjets.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAjouterEmployesProjets.Location = new Point(15, 396);
            btnAjouterEmployesProjets.Name = "btnAjouterEmployesProjets";
            btnAjouterEmployesProjets.Size = new Size(160, 40);
            btnAjouterEmployesProjets.TabIndex = 2;
            btnAjouterEmployesProjets.Text = "Ajouter";
            btnAjouterEmployesProjets.UseVisualStyleBackColor = true;
            btnAjouterEmployesProjets.Click += btnAjouter_Click;
            // 
            // btnSupprimerEmployesProjets
            // 
            btnSupprimerEmployesProjets.Cursor = Cursors.Hand;
            btnSupprimerEmployesProjets.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSupprimerEmployesProjets.Location = new Point(15, 444);
            btnSupprimerEmployesProjets.Name = "btnSupprimerEmployesProjets";
            btnSupprimerEmployesProjets.Size = new Size(160, 40);
            btnSupprimerEmployesProjets.TabIndex = 3;
            btnSupprimerEmployesProjets.Text = "Supprimer";
            btnSupprimerEmployesProjets.UseVisualStyleBackColor = true;
            btnSupprimerEmployesProjets.Click += btnSupprimer_Click;
            // 
            // lblEmployeAffectation
            // 
            lblEmployeAffectation.AutoSize = true;
            lblEmployeAffectation.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblEmployeAffectation.Location = new Point(15, 56);
            lblEmployeAffectation.Name = "lblEmployeAffectation";
            lblEmployeAffectation.Size = new Size(61, 19);
            lblEmployeAffectation.TabIndex = 0;
            lblEmployeAffectation.Text = "Employé";
            // 
            // cboEmployeAffectation
            // 
            cboEmployeAffectation.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboEmployeAffectation.FormattingEnabled = true;
            cboEmployeAffectation.Location = new Point(140, 50);
            cboEmployeAffectation.Name = "cboEmployeAffectation";
            cboEmployeAffectation.Size = new Size(205, 25);
            cboEmployeAffectation.TabIndex = 1;
            cboEmployeAffectation.TextUpdate += cboEmployeAffectation_TextUpdate;
            // 
            // lblProjetAffectation
            // 
            lblProjetAffectation.AutoSize = true;
            lblProjetAffectation.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblProjetAffectation.Location = new Point(15, 106);
            lblProjetAffectation.Name = "lblProjetAffectation";
            lblProjetAffectation.Size = new Size(45, 19);
            lblProjetAffectation.TabIndex = 2;
            lblProjetAffectation.Text = "Projet";
            // 
            // cboProjetAffectation
            // 
            cboProjetAffectation.DropDownStyle = ComboBoxStyle.DropDownList;
            cboProjetAffectation.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboProjetAffectation.FormattingEnabled = true;
            cboProjetAffectation.Location = new Point(140, 100);
            cboProjetAffectation.Name = "cboProjetAffectation";
            cboProjetAffectation.Size = new Size(205, 25);
            cboProjetAffectation.TabIndex = 3;
            // 
            // lblRoleAffectation
            // 
            lblRoleAffectation.AutoSize = true;
            lblRoleAffectation.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRoleAffectation.Location = new Point(15, 156);
            lblRoleAffectation.Name = "lblRoleAffectation";
            lblRoleAffectation.Size = new Size(35, 19);
            lblRoleAffectation.TabIndex = 4;
            lblRoleAffectation.Text = "Rôle";
            // 
            // cboRoleAffectation
            // 
            cboRoleAffectation.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRoleAffectation.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboRoleAffectation.FormattingEnabled = true;
            cboRoleAffectation.Location = new Point(140, 150);
            cboRoleAffectation.Name = "cboRoleAffectation";
            cboRoleAffectation.Size = new Size(205, 25);
            cboRoleAffectation.TabIndex = 5;
            // 
            // btnModifierRoleEmployesProjets
            // 
            btnModifierRoleEmployesProjets.Cursor = Cursors.Hand;
            btnModifierRoleEmployesProjets.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnModifierRoleEmployesProjets.Location = new Point(187, 396);
            btnModifierRoleEmployesProjets.Name = "btnModifierRoleEmployesProjets";
            btnModifierRoleEmployesProjets.Size = new Size(160, 40);
            btnModifierRoleEmployesProjets.TabIndex = 6;
            btnModifierRoleEmployesProjets.Text = "Modifier le rôle";
            btnModifierRoleEmployesProjets.UseVisualStyleBackColor = true;
            btnModifierRoleEmployesProjets.Click += btnModifierRole_Click;
            // 
            // btnEffacerEmployesProjets
            // 
            btnEffacerEmployesProjets.Cursor = Cursors.Hand;
            btnEffacerEmployesProjets.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEffacerEmployesProjets.Location = new Point(187, 444);
            btnEffacerEmployesProjets.Name = "btnEffacerEmployesProjets";
            btnEffacerEmployesProjets.Size = new Size(160, 40);
            btnEffacerEmployesProjets.TabIndex = 7;
            btnEffacerEmployesProjets.Text = "Vider";
            btnEffacerEmployesProjets.UseVisualStyleBackColor = true;
            btnEffacerEmployesProjets.Click += btnEffacer_Click;
            // 
            // lblTitreEmployesProjets
            // 
            lblTitreEmployesProjets.BorderStyle = BorderStyle.FixedSingle;
            lblTitreEmployesProjets.Font = new Font("Segoe UI Black", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTitreEmployesProjets.Location = new Point(271, 126);
            lblTitreEmployesProjets.Name = "lblTitreEmployesProjets";
            lblTitreEmployesProjets.Size = new Size(500, 44);
            lblTitreEmployesProjets.TabIndex = 4;
            lblTitreEmployesProjets.Text = "Table Employés_Projets";
            lblTitreEmployesProjets.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnAllerAuPremierBlocEmployesProjets
            // 
            btnAllerAuPremierBlocEmployesProjets.Cursor = Cursors.Hand;
            btnAllerAuPremierBlocEmployesProjets.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAllerAuPremierBlocEmployesProjets.Location = new Point(42, 819);
            btnAllerAuPremierBlocEmployesProjets.Name = "btnAllerAuPremierBlocEmployesProjets";
            btnAllerAuPremierBlocEmployesProjets.Size = new Size(75, 23);
            btnAllerAuPremierBlocEmployesProjets.TabIndex = 5;
            btnAllerAuPremierBlocEmployesProjets.Text = "|<";
            btnAllerAuPremierBlocEmployesProjets.UseVisualStyleBackColor = true;
            btnAllerAuPremierBlocEmployesProjets.Click += btnAllerAuPremierBloc_Click;
            // 
            // btnPrecedentDixMilleEmployesProjets
            // 
            btnPrecedentDixMilleEmployesProjets.Cursor = Cursors.Hand;
            btnPrecedentDixMilleEmployesProjets.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPrecedentDixMilleEmployesProjets.Location = new Point(145, 819);
            btnPrecedentDixMilleEmployesProjets.Name = "btnPrecedentDixMilleEmployesProjets";
            btnPrecedentDixMilleEmployesProjets.Size = new Size(75, 23);
            btnPrecedentDixMilleEmployesProjets.TabIndex = 6;
            btnPrecedentDixMilleEmployesProjets.Text = "❮❮";
            btnPrecedentDixMilleEmployesProjets.UseVisualStyleBackColor = true;
            btnPrecedentDixMilleEmployesProjets.Click += btnPrecedentDixMille_Click;
            // 
            // btnPrecedentUnEmployesProjets
            // 
            btnPrecedentUnEmployesProjets.Cursor = Cursors.Hand;
            btnPrecedentUnEmployesProjets.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPrecedentUnEmployesProjets.Location = new Point(243, 819);
            btnPrecedentUnEmployesProjets.Name = "btnPrecedentUnEmployesProjets";
            btnPrecedentUnEmployesProjets.Size = new Size(75, 23);
            btnPrecedentUnEmployesProjets.TabIndex = 7;
            btnPrecedentUnEmployesProjets.Text = "❮";
            btnPrecedentUnEmployesProjets.UseVisualStyleBackColor = true;
            btnPrecedentUnEmployesProjets.Click += btnPrecedentUn_Click;
            // 
            // btnSuivantUnEmployesProjets
            // 
            btnSuivantUnEmployesProjets.Cursor = Cursors.Hand;
            btnSuivantUnEmployesProjets.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSuivantUnEmployesProjets.Location = new Point(343, 819);
            btnSuivantUnEmployesProjets.Name = "btnSuivantUnEmployesProjets";
            btnSuivantUnEmployesProjets.Size = new Size(75, 23);
            btnSuivantUnEmployesProjets.TabIndex = 8;
            btnSuivantUnEmployesProjets.Text = "❯";
            btnSuivantUnEmployesProjets.UseVisualStyleBackColor = true;
            btnSuivantUnEmployesProjets.Click += btnSuivantUn_Click;
            // 
            // btnSuivantDixMilleEmployesProjets
            // 
            btnSuivantDixMilleEmployesProjets.Cursor = Cursors.Hand;
            btnSuivantDixMilleEmployesProjets.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSuivantDixMilleEmployesProjets.Location = new Point(447, 819);
            btnSuivantDixMilleEmployesProjets.Name = "btnSuivantDixMilleEmployesProjets";
            btnSuivantDixMilleEmployesProjets.Size = new Size(75, 23);
            btnSuivantDixMilleEmployesProjets.TabIndex = 9;
            btnSuivantDixMilleEmployesProjets.Text = "❯❯";
            btnSuivantDixMilleEmployesProjets.UseVisualStyleBackColor = true;
            btnSuivantDixMilleEmployesProjets.Click += btnSuivantDixMille_Click;
            // 
            // btnAllerAuDernierBlocEmployesProjets
            // 
            btnAllerAuDernierBlocEmployesProjets.Cursor = Cursors.Hand;
            btnAllerAuDernierBlocEmployesProjets.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAllerAuDernierBlocEmployesProjets.Location = new Point(551, 819);
            btnAllerAuDernierBlocEmployesProjets.Name = "btnAllerAuDernierBlocEmployesProjets";
            btnAllerAuDernierBlocEmployesProjets.Size = new Size(75, 23);
            btnAllerAuDernierBlocEmployesProjets.TabIndex = 10;
            btnAllerAuDernierBlocEmployesProjets.Text = ">|";
            btnAllerAuDernierBlocEmployesProjets.UseVisualStyleBackColor = true;
            btnAllerAuDernierBlocEmployesProjets.Click += btnAllerAuDernierBloc_Click;
            // 
            // dgvEmployesProjets
            // 
            dgvEmployesProjets.AllowUserToAddRows = false;
            dgvEmployesProjets.AllowUserToDeleteRows = false;
            dgvEmployesProjets.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEmployesProjets.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEmployesProjets.Columns.AddRange(new DataGridViewColumn[] { colEmployesProjetsIdEmploye, colEmployesProjetsIdProjet, colEmployesProjetsIdRole });
            dgvEmployesProjets.Location = new Point(14, 296);
            dgvEmployesProjets.Name = "dgvEmployesProjets";
            dgvEmployesProjets.ReadOnly = true;
            dgvEmployesProjets.Size = new Size(641, 486);
            dgvEmployesProjets.TabIndex = 11;
            dgvEmployesProjets.CellFormatting += dgvEmployesProjets_CellFormatting;
            dgvEmployesProjets.DataBindingComplete += dgvSansSelection_DataBindingComplete;
            dgvEmployesProjets.SelectionChanged += dgvTable_SelectionChanged;
            // 
            // colEmployesProjetsIdEmploye
            // 
            colEmployesProjetsIdEmploye.DataPropertyName = "idEmploye";
            colEmployesProjetsIdEmploye.HeaderText = "Employé";
            colEmployesProjetsIdEmploye.Name = "colEmployesProjetsIdEmploye";
            colEmployesProjetsIdEmploye.ReadOnly = true;
            // 
            // colEmployesProjetsIdProjet
            // 
            colEmployesProjetsIdProjet.DataPropertyName = "idProjet";
            colEmployesProjetsIdProjet.HeaderText = "Projet";
            colEmployesProjetsIdProjet.Name = "colEmployesProjetsIdProjet";
            colEmployesProjetsIdProjet.ReadOnly = true;
            // 
            // colEmployesProjetsIdRole
            // 
            colEmployesProjetsIdRole.DataPropertyName = "idRole";
            colEmployesProjetsIdRole.HeaderText = "Rôle";
            colEmployesProjetsIdRole.Name = "colEmployesProjetsIdRole";
            colEmployesProjetsIdRole.ReadOnly = true;
            // 
            // lblNbEmployesProjets
            // 
            lblNbEmployesProjets.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblNbEmployesProjets.ForeColor = SystemColors.GrayText;
            lblNbEmployesProjets.Location = new Point(14, 784);
            lblNbEmployesProjets.Name = "lblNbEmployesProjets";
            lblNbEmployesProjets.Size = new Size(641, 18);
            lblNbEmployesProjets.TabIndex = 12;
            lblNbEmployesProjets.Text = "0 résultat";
            lblNbEmployesProjets.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panelProjets
            // 
            panelProjets.BackColor = Color.White;
            panelProjets.Controls.Add(progressBarProjets);
            panelProjets.Controls.Add(lblChargementProjets);
            panelProjets.Controls.Add(gpActionsProjets);
            panelProjets.Controls.Add(gpProjet);
            panelProjets.Controls.Add(lblTitreProjets);
            panelProjets.Controls.Add(btnAllerAuPremierBlocProjets);
            panelProjets.Controls.Add(btnPrecedentDixMilleProjets);
            panelProjets.Controls.Add(btnPrecedentUnProjets);
            panelProjets.Controls.Add(btnSuivantUnProjets);
            panelProjets.Controls.Add(btnSuivantDixMilleProjets);
            panelProjets.Controls.Add(btnAllerAuDernierBlocProjets);
            panelProjets.Controls.Add(dgvProjets);
            panelProjets.Controls.Add(lblNbProjets);
            panelProjets.Dock = DockStyle.Fill;
            panelProjets.Location = new Point(0, 0);
            panelProjets.Name = "panelProjets";
            panelProjets.Size = new Size(1042, 865);
            panelProjets.TabIndex = 4;
            panelProjets.Visible = false;
            // 
            // progressBarProjets
            // 
            progressBarProjets.Location = new Point(670, 819);
            progressBarProjets.Name = "progressBarProjets";
            progressBarProjets.Size = new Size(362, 23);
            progressBarProjets.TabIndex = 0;
            // 
            // lblChargementProjets
            // 
            lblChargementProjets.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblChargementProjets.ForeColor = SystemColors.GrayText;
            lblChargementProjets.Location = new Point(670, 799);
            lblChargementProjets.Name = "lblChargementProjets";
            lblChargementProjets.Size = new Size(362, 18);
            lblChargementProjets.TabIndex = 1;
            lblChargementProjets.Text = "Chargement...";
            lblChargementProjets.TextAlign = ContentAlignment.MiddleLeft;
            lblChargementProjets.Visible = false;
            // 
            // gpActionsProjets
            // 
            gpActionsProjets.Controls.Add(lblRechercheProjets);
            gpActionsProjets.Controls.Add(rtbRechercheProjets);
            gpActionsProjets.Controls.Add(btnRafraichirProjets);
            gpActionsProjets.Controls.Add(btnEnregistrerModificationsProjets);
            gpActionsProjets.Font = new Font("Segoe UI Black", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gpActionsProjets.ForeColor = SystemColors.ControlText;
            gpActionsProjets.Location = new Point(14, 183);
            gpActionsProjets.Name = "gpActionsProjets";
            gpActionsProjets.Size = new Size(1018, 100);
            gpActionsProjets.TabIndex = 2;
            gpActionsProjets.TabStop = false;
            gpActionsProjets.Text = "Actions";
            // 
            // lblRechercheProjets
            // 
            lblRechercheProjets.AutoSize = true;
            lblRechercheProjets.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRechercheProjets.Location = new Point(20, 48);
            lblRechercheProjets.Name = "lblRechercheProjets";
            lblRechercheProjets.Size = new Size(83, 19);
            lblRechercheProjets.TabIndex = 0;
            lblRechercheProjets.Text = "Rechercher :";
            // 
            // rtbRechercheProjets
            // 
            rtbRechercheProjets.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rtbRechercheProjets.ForeColor = SystemColors.GrayText;
            rtbRechercheProjets.Location = new Point(125, 42);
            rtbRechercheProjets.Multiline = false;
            rtbRechercheProjets.Name = "rtbRechercheProjets";
            rtbRechercheProjets.ScrollBars = RichTextBoxScrollBars.None;
            rtbRechercheProjets.Size = new Size(300, 32);
            rtbRechercheProjets.TabIndex = 1;
            rtbRechercheProjets.Text = "Rechercher par ID";
            rtbRechercheProjets.TextChanged += txtRecherche_TextChanged;
            rtbRechercheProjets.Enter += rtbRecherche_Enter;
            rtbRechercheProjets.Leave += rtbRecherche_Leave;
            // 
            // btnRafraichirProjets
            // 
            btnRafraichirProjets.Cursor = Cursors.Hand;
            btnRafraichirProjets.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRafraichirProjets.Location = new Point(730, 40);
            btnRafraichirProjets.Name = "btnRafraichirProjets";
            btnRafraichirProjets.Size = new Size(130, 36);
            btnRafraichirProjets.TabIndex = 4;
            btnRafraichirProjets.Text = "Rafraîchir";
            btnRafraichirProjets.UseVisualStyleBackColor = true;
            btnRafraichirProjets.Click += btnRafraichir_Click;
            // 
            // btnEnregistrerModificationsProjets
            // 
            btnEnregistrerModificationsProjets.Cursor = Cursors.Hand;
            btnEnregistrerModificationsProjets.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEnregistrerModificationsProjets.Location = new Point(870, 40);
            btnEnregistrerModificationsProjets.Name = "btnEnregistrerModificationsProjets";
            btnEnregistrerModificationsProjets.Size = new Size(130, 36);
            btnEnregistrerModificationsProjets.TabIndex = 5;
            btnEnregistrerModificationsProjets.Text = "Enregistrer";
            btnEnregistrerModificationsProjets.UseVisualStyleBackColor = true;
            btnEnregistrerModificationsProjets.Click += btnEnregistrerModifications_Click;
            // 
            // gpProjet
            // 
            gpProjet.Controls.Add(btnAjouterProjets);
            gpProjet.Controls.Add(btnSupprimerProjets);
            gpProjet.Controls.Add(lblIdProjet);
            gpProjet.Controls.Add(rtbIdProjet);
            gpProjet.Controls.Add(lblNomProjet);
            gpProjet.Controls.Add(rtbNomProjet);
            gpProjet.Controls.Add(lblDateDebutProjet);
            gpProjet.Controls.Add(dtpDateDebutProjet);
            gpProjet.Controls.Add(lblDateFinProjet);
            gpProjet.Controls.Add(dtpDateFinProjet);
            gpProjet.Controls.Add(btnModifierProjets);
            gpProjet.Controls.Add(btnEffacerProjets);
            gpProjet.Font = new Font("Segoe UI Black", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gpProjet.ForeColor = SystemColors.ControlText;
            gpProjet.Location = new Point(670, 289);
            gpProjet.Name = "gpProjet";
            gpProjet.Size = new Size(362, 500);
            gpProjet.TabIndex = 3;
            gpProjet.TabStop = false;
            gpProjet.Text = "Informations du projet";
            // 
            // btnAjouterProjets
            // 
            btnAjouterProjets.Cursor = Cursors.Hand;
            btnAjouterProjets.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAjouterProjets.Location = new Point(15, 396);
            btnAjouterProjets.Name = "btnAjouterProjets";
            btnAjouterProjets.Size = new Size(160, 40);
            btnAjouterProjets.TabIndex = 2;
            btnAjouterProjets.Text = "Ajouter";
            btnAjouterProjets.UseVisualStyleBackColor = true;
            btnAjouterProjets.Click += btnAjouter_Click;
            // 
            // btnSupprimerProjets
            // 
            btnSupprimerProjets.Cursor = Cursors.Hand;
            btnSupprimerProjets.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSupprimerProjets.Location = new Point(15, 444);
            btnSupprimerProjets.Name = "btnSupprimerProjets";
            btnSupprimerProjets.Size = new Size(160, 40);
            btnSupprimerProjets.TabIndex = 3;
            btnSupprimerProjets.Text = "Supprimer";
            btnSupprimerProjets.UseVisualStyleBackColor = true;
            btnSupprimerProjets.Click += btnSupprimer_Click;
            // 
            // lblIdProjet
            // 
            lblIdProjet.AutoSize = true;
            lblIdProjet.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblIdProjet.Location = new Point(15, 56);
            lblIdProjet.Name = "lblIdProjet";
            lblIdProjet.Size = new Size(23, 19);
            lblIdProjet.TabIndex = 0;
            lblIdProjet.Text = "ID";
            // 
            // rtbIdProjet
            // 
            rtbIdProjet.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rtbIdProjet.Location = new Point(140, 50);
            rtbIdProjet.Multiline = false;
            rtbIdProjet.Name = "rtbIdProjet";
            rtbIdProjet.ReadOnly = true;
            rtbIdProjet.ScrollBars = RichTextBoxScrollBars.None;
            rtbIdProjet.Size = new Size(205, 32);
            rtbIdProjet.TabIndex = 1;
            rtbIdProjet.Text = "";
            // 
            // lblNomProjet
            // 
            lblNomProjet.AutoSize = true;
            lblNomProjet.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNomProjet.Location = new Point(15, 106);
            lblNomProjet.Name = "lblNomProjet";
            lblNomProjet.Size = new Size(39, 19);
            lblNomProjet.TabIndex = 2;
            lblNomProjet.Text = "Nom";
            // 
            // rtbNomProjet
            // 
            rtbNomProjet.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rtbNomProjet.Location = new Point(140, 100);
            rtbNomProjet.Multiline = false;
            rtbNomProjet.Name = "rtbNomProjet";
            rtbNomProjet.ScrollBars = RichTextBoxScrollBars.None;
            rtbNomProjet.Size = new Size(205, 32);
            rtbNomProjet.TabIndex = 3;
            rtbNomProjet.Text = "";
            // 
            // lblDateDebutProjet
            // 
            lblDateDebutProjet.AutoSize = true;
            lblDateDebutProjet.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDateDebutProjet.Location = new Point(15, 156);
            lblDateDebutProjet.Name = "lblDateDebutProjet";
            lblDateDebutProjet.Size = new Size(47, 19);
            lblDateDebutProjet.TabIndex = 4;
            lblDateDebutProjet.Text = "Début";
            // 
            // dtpDateDebutProjet
            // 
            dtpDateDebutProjet.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpDateDebutProjet.Format = DateTimePickerFormat.Short;
            dtpDateDebutProjet.Location = new Point(140, 150);
            dtpDateDebutProjet.Name = "dtpDateDebutProjet";
            dtpDateDebutProjet.Size = new Size(205, 25);
            dtpDateDebutProjet.TabIndex = 5;
            // 
            // lblDateFinProjet
            // 
            lblDateFinProjet.AutoSize = true;
            lblDateFinProjet.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDateFinProjet.Location = new Point(15, 206);
            lblDateFinProjet.Name = "lblDateFinProjet";
            lblDateFinProjet.Size = new Size(27, 19);
            lblDateFinProjet.TabIndex = 6;
            lblDateFinProjet.Text = "Fin";
            // 
            // dtpDateFinProjet
            // 
            dtpDateFinProjet.Checked = false;
            dtpDateFinProjet.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpDateFinProjet.Format = DateTimePickerFormat.Short;
            dtpDateFinProjet.Location = new Point(140, 200);
            dtpDateFinProjet.Name = "dtpDateFinProjet";
            dtpDateFinProjet.ShowCheckBox = true;
            dtpDateFinProjet.Size = new Size(205, 25);
            dtpDateFinProjet.TabIndex = 7;
            // 
            // btnModifierProjets
            // 
            btnModifierProjets.Cursor = Cursors.Hand;
            btnModifierProjets.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnModifierProjets.Location = new Point(187, 396);
            btnModifierProjets.Name = "btnModifierProjets";
            btnModifierProjets.Size = new Size(160, 40);
            btnModifierProjets.TabIndex = 8;
            btnModifierProjets.Text = "Modifier";
            btnModifierProjets.UseVisualStyleBackColor = true;
            btnModifierProjets.Click += btnModifier_Click;
            // 
            // btnEffacerProjets
            // 
            btnEffacerProjets.Cursor = Cursors.Hand;
            btnEffacerProjets.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEffacerProjets.Location = new Point(187, 444);
            btnEffacerProjets.Name = "btnEffacerProjets";
            btnEffacerProjets.Size = new Size(160, 40);
            btnEffacerProjets.TabIndex = 9;
            btnEffacerProjets.Text = "Vider";
            btnEffacerProjets.UseVisualStyleBackColor = true;
            btnEffacerProjets.Click += btnEffacer_Click;
            // 
            // lblTitreProjets
            // 
            lblTitreProjets.BorderStyle = BorderStyle.FixedSingle;
            lblTitreProjets.Font = new Font("Segoe UI Black", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTitreProjets.Location = new Point(271, 126);
            lblTitreProjets.Name = "lblTitreProjets";
            lblTitreProjets.Size = new Size(500, 44);
            lblTitreProjets.TabIndex = 4;
            lblTitreProjets.Text = "Table Projets";
            lblTitreProjets.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnAllerAuPremierBlocProjets
            // 
            btnAllerAuPremierBlocProjets.Cursor = Cursors.Hand;
            btnAllerAuPremierBlocProjets.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAllerAuPremierBlocProjets.Location = new Point(42, 819);
            btnAllerAuPremierBlocProjets.Name = "btnAllerAuPremierBlocProjets";
            btnAllerAuPremierBlocProjets.Size = new Size(75, 23);
            btnAllerAuPremierBlocProjets.TabIndex = 5;
            btnAllerAuPremierBlocProjets.Text = "|<";
            btnAllerAuPremierBlocProjets.UseVisualStyleBackColor = true;
            btnAllerAuPremierBlocProjets.Click += btnAllerAuPremierBloc_Click;
            // 
            // btnPrecedentDixMilleProjets
            // 
            btnPrecedentDixMilleProjets.Cursor = Cursors.Hand;
            btnPrecedentDixMilleProjets.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPrecedentDixMilleProjets.Location = new Point(145, 819);
            btnPrecedentDixMilleProjets.Name = "btnPrecedentDixMilleProjets";
            btnPrecedentDixMilleProjets.Size = new Size(75, 23);
            btnPrecedentDixMilleProjets.TabIndex = 6;
            btnPrecedentDixMilleProjets.Text = "❮❮";
            btnPrecedentDixMilleProjets.UseVisualStyleBackColor = true;
            btnPrecedentDixMilleProjets.Click += btnPrecedentDixMille_Click;
            // 
            // btnPrecedentUnProjets
            // 
            btnPrecedentUnProjets.Cursor = Cursors.Hand;
            btnPrecedentUnProjets.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPrecedentUnProjets.Location = new Point(243, 819);
            btnPrecedentUnProjets.Name = "btnPrecedentUnProjets";
            btnPrecedentUnProjets.Size = new Size(75, 23);
            btnPrecedentUnProjets.TabIndex = 7;
            btnPrecedentUnProjets.Text = "❮";
            btnPrecedentUnProjets.UseVisualStyleBackColor = true;
            btnPrecedentUnProjets.Click += btnPrecedentUn_Click;
            // 
            // btnSuivantUnProjets
            // 
            btnSuivantUnProjets.Cursor = Cursors.Hand;
            btnSuivantUnProjets.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSuivantUnProjets.Location = new Point(343, 819);
            btnSuivantUnProjets.Name = "btnSuivantUnProjets";
            btnSuivantUnProjets.Size = new Size(75, 23);
            btnSuivantUnProjets.TabIndex = 8;
            btnSuivantUnProjets.Text = "❯";
            btnSuivantUnProjets.UseVisualStyleBackColor = true;
            btnSuivantUnProjets.Click += btnSuivantUn_Click;
            // 
            // btnSuivantDixMilleProjets
            // 
            btnSuivantDixMilleProjets.Cursor = Cursors.Hand;
            btnSuivantDixMilleProjets.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSuivantDixMilleProjets.Location = new Point(447, 819);
            btnSuivantDixMilleProjets.Name = "btnSuivantDixMilleProjets";
            btnSuivantDixMilleProjets.Size = new Size(75, 23);
            btnSuivantDixMilleProjets.TabIndex = 9;
            btnSuivantDixMilleProjets.Text = "❯❯";
            btnSuivantDixMilleProjets.UseVisualStyleBackColor = true;
            btnSuivantDixMilleProjets.Click += btnSuivantDixMille_Click;
            // 
            // btnAllerAuDernierBlocProjets
            // 
            btnAllerAuDernierBlocProjets.Cursor = Cursors.Hand;
            btnAllerAuDernierBlocProjets.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAllerAuDernierBlocProjets.Location = new Point(551, 819);
            btnAllerAuDernierBlocProjets.Name = "btnAllerAuDernierBlocProjets";
            btnAllerAuDernierBlocProjets.Size = new Size(75, 23);
            btnAllerAuDernierBlocProjets.TabIndex = 10;
            btnAllerAuDernierBlocProjets.Text = ">|";
            btnAllerAuDernierBlocProjets.UseVisualStyleBackColor = true;
            btnAllerAuDernierBlocProjets.Click += btnAllerAuDernierBloc_Click;
            // 
            // dgvProjets
            // 
            dgvProjets.AllowUserToAddRows = false;
            dgvProjets.AllowUserToDeleteRows = false;
            dgvProjets.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProjets.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProjets.Columns.AddRange(new DataGridViewColumn[] { colProjetsId, colProjetsNom, colProjetsDateDebut, colProjetsDateFin });
            dgvProjets.Location = new Point(14, 296);
            dgvProjets.Name = "dgvProjets";
            dgvProjets.ReadOnly = true;
            dgvProjets.Size = new Size(641, 486);
            dgvProjets.TabIndex = 11;
            dgvProjets.CellFormatting += dgvIdEnAttente_CellFormatting;
            dgvProjets.DataBindingComplete += dgvSansSelection_DataBindingComplete;
            dgvProjets.SelectionChanged += dgvTable_SelectionChanged;
            // 
            // colProjetsId
            // 
            colProjetsId.DataPropertyName = "idProjet";
            colProjetsId.HeaderText = "ID_Projet";
            colProjetsId.Name = "colProjetsId";
            colProjetsId.ReadOnly = true;
            // 
            // colProjetsNom
            // 
            colProjetsNom.DataPropertyName = "nomProjet";
            colProjetsNom.HeaderText = "Nom du projet";
            colProjetsNom.Name = "colProjetsNom";
            colProjetsNom.ReadOnly = true;
            // 
            // colProjetsDateDebut
            // 
            colProjetsDateDebut.DataPropertyName = "dateDebut";
            colProjetsDateDebut.HeaderText = "Date de début";
            colProjetsDateDebut.Name = "colProjetsDateDebut";
            colProjetsDateDebut.ReadOnly = true;
            // 
            // colProjetsDateFin
            // 
            colProjetsDateFin.DataPropertyName = "dateFin";
            colProjetsDateFin.HeaderText = "Date de fin";
            colProjetsDateFin.Name = "colProjetsDateFin";
            colProjetsDateFin.ReadOnly = true;
            // 
            // lblNbProjets
            // 
            lblNbProjets.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblNbProjets.ForeColor = SystemColors.GrayText;
            lblNbProjets.Location = new Point(14, 784);
            lblNbProjets.Name = "lblNbProjets";
            lblNbProjets.Size = new Size(641, 18);
            lblNbProjets.TabIndex = 12;
            lblNbProjets.Text = "0 résultat";
            lblNbProjets.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panelDepartements
            // 
            panelDepartements.BackColor = Color.White;
            panelDepartements.Controls.Add(progressBarDepartements);
            panelDepartements.Controls.Add(lblChargementDepartements);
            panelDepartements.Controls.Add(gpActionsDepartements);
            panelDepartements.Controls.Add(gpDepartement);
            panelDepartements.Controls.Add(lblTitreDepartements);
            panelDepartements.Controls.Add(btnAllerAuPremierBlocDepartements);
            panelDepartements.Controls.Add(btnPrecedentDixMilleDepartements);
            panelDepartements.Controls.Add(btnPrecedentUnDepartements);
            panelDepartements.Controls.Add(btnSuivantUnDepartements);
            panelDepartements.Controls.Add(btnSuivantDixMilleDepartements);
            panelDepartements.Controls.Add(btnAllerAuDernierBlocDepartements);
            panelDepartements.Controls.Add(dgvDepartements);
            panelDepartements.Controls.Add(lblNbDepartements);
            panelDepartements.Dock = DockStyle.Fill;
            panelDepartements.Location = new Point(0, 0);
            panelDepartements.Name = "panelDepartements";
            panelDepartements.Size = new Size(1042, 865);
            panelDepartements.TabIndex = 5;
            panelDepartements.Visible = false;
            // 
            // progressBarDepartements
            // 
            progressBarDepartements.Location = new Point(670, 819);
            progressBarDepartements.Name = "progressBarDepartements";
            progressBarDepartements.Size = new Size(362, 23);
            progressBarDepartements.TabIndex = 0;
            // 
            // lblChargementDepartements
            // 
            lblChargementDepartements.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblChargementDepartements.ForeColor = SystemColors.GrayText;
            lblChargementDepartements.Location = new Point(670, 799);
            lblChargementDepartements.Name = "lblChargementDepartements";
            lblChargementDepartements.Size = new Size(362, 18);
            lblChargementDepartements.TabIndex = 1;
            lblChargementDepartements.Text = "Chargement...";
            lblChargementDepartements.TextAlign = ContentAlignment.MiddleLeft;
            lblChargementDepartements.Visible = false;
            // 
            // gpActionsDepartements
            // 
            gpActionsDepartements.Controls.Add(lblRechercheDepartements);
            gpActionsDepartements.Controls.Add(rtbRechercheDepartements);
            gpActionsDepartements.Controls.Add(btnRafraichirDepartements);
            gpActionsDepartements.Controls.Add(btnEnregistrerModificationsDepartements);
            gpActionsDepartements.Font = new Font("Segoe UI Black", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gpActionsDepartements.ForeColor = SystemColors.ControlText;
            gpActionsDepartements.Location = new Point(14, 183);
            gpActionsDepartements.Name = "gpActionsDepartements";
            gpActionsDepartements.Size = new Size(1018, 100);
            gpActionsDepartements.TabIndex = 2;
            gpActionsDepartements.TabStop = false;
            gpActionsDepartements.Text = "Actions";
            // 
            // lblRechercheDepartements
            // 
            lblRechercheDepartements.AutoSize = true;
            lblRechercheDepartements.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRechercheDepartements.Location = new Point(20, 48);
            lblRechercheDepartements.Name = "lblRechercheDepartements";
            lblRechercheDepartements.Size = new Size(83, 19);
            lblRechercheDepartements.TabIndex = 0;
            lblRechercheDepartements.Text = "Rechercher :";
            // 
            // rtbRechercheDepartements
            // 
            rtbRechercheDepartements.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rtbRechercheDepartements.ForeColor = SystemColors.GrayText;
            rtbRechercheDepartements.Location = new Point(125, 42);
            rtbRechercheDepartements.Multiline = false;
            rtbRechercheDepartements.Name = "rtbRechercheDepartements";
            rtbRechercheDepartements.ScrollBars = RichTextBoxScrollBars.None;
            rtbRechercheDepartements.Size = new Size(300, 32);
            rtbRechercheDepartements.TabIndex = 1;
            rtbRechercheDepartements.Text = "Rechercher par ID";
            rtbRechercheDepartements.TextChanged += txtRecherche_TextChanged;
            rtbRechercheDepartements.Enter += rtbRecherche_Enter;
            rtbRechercheDepartements.Leave += rtbRecherche_Leave;
            // 
            // btnRafraichirDepartements
            // 
            btnRafraichirDepartements.Cursor = Cursors.Hand;
            btnRafraichirDepartements.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRafraichirDepartements.Location = new Point(730, 40);
            btnRafraichirDepartements.Name = "btnRafraichirDepartements";
            btnRafraichirDepartements.Size = new Size(130, 36);
            btnRafraichirDepartements.TabIndex = 4;
            btnRafraichirDepartements.Text = "Rafraîchir";
            btnRafraichirDepartements.UseVisualStyleBackColor = true;
            btnRafraichirDepartements.Click += btnRafraichir_Click;
            // 
            // btnEnregistrerModificationsDepartements
            // 
            btnEnregistrerModificationsDepartements.Cursor = Cursors.Hand;
            btnEnregistrerModificationsDepartements.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEnregistrerModificationsDepartements.Location = new Point(870, 40);
            btnEnregistrerModificationsDepartements.Name = "btnEnregistrerModificationsDepartements";
            btnEnregistrerModificationsDepartements.Size = new Size(130, 36);
            btnEnregistrerModificationsDepartements.TabIndex = 5;
            btnEnregistrerModificationsDepartements.Text = "Enregistrer";
            btnEnregistrerModificationsDepartements.UseVisualStyleBackColor = true;
            btnEnregistrerModificationsDepartements.Click += btnEnregistrerModifications_Click;
            // 
            // gpDepartement
            // 
            gpDepartement.Controls.Add(btnAjouterDepartements);
            gpDepartement.Controls.Add(btnSupprimerDepartements);
            gpDepartement.Controls.Add(lblIdDepartement);
            gpDepartement.Controls.Add(rtbIdDepartement);
            gpDepartement.Controls.Add(lblNomDepartement);
            gpDepartement.Controls.Add(rtbNomDepartement);
            gpDepartement.Controls.Add(btnModifierDepartements);
            gpDepartement.Controls.Add(btnEffacerDepartements);
            gpDepartement.Font = new Font("Segoe UI Black", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gpDepartement.ForeColor = SystemColors.ControlText;
            gpDepartement.Location = new Point(670, 289);
            gpDepartement.Name = "gpDepartement";
            gpDepartement.Size = new Size(362, 500);
            gpDepartement.TabIndex = 3;
            gpDepartement.TabStop = false;
            gpDepartement.Text = "Informations du département";
            // 
            // btnAjouterDepartements
            // 
            btnAjouterDepartements.Cursor = Cursors.Hand;
            btnAjouterDepartements.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAjouterDepartements.Location = new Point(15, 396);
            btnAjouterDepartements.Name = "btnAjouterDepartements";
            btnAjouterDepartements.Size = new Size(160, 40);
            btnAjouterDepartements.TabIndex = 2;
            btnAjouterDepartements.Text = "Ajouter";
            btnAjouterDepartements.UseVisualStyleBackColor = true;
            btnAjouterDepartements.Click += btnAjouter_Click;
            // 
            // btnSupprimerDepartements
            // 
            btnSupprimerDepartements.Cursor = Cursors.Hand;
            btnSupprimerDepartements.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSupprimerDepartements.Location = new Point(15, 444);
            btnSupprimerDepartements.Name = "btnSupprimerDepartements";
            btnSupprimerDepartements.Size = new Size(160, 40);
            btnSupprimerDepartements.TabIndex = 3;
            btnSupprimerDepartements.Text = "Supprimer";
            btnSupprimerDepartements.UseVisualStyleBackColor = true;
            btnSupprimerDepartements.Click += btnSupprimer_Click;
            // 
            // lblIdDepartement
            // 
            lblIdDepartement.AutoSize = true;
            lblIdDepartement.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblIdDepartement.Location = new Point(15, 56);
            lblIdDepartement.Name = "lblIdDepartement";
            lblIdDepartement.Size = new Size(23, 19);
            lblIdDepartement.TabIndex = 0;
            lblIdDepartement.Text = "ID";
            // 
            // rtbIdDepartement
            // 
            rtbIdDepartement.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rtbIdDepartement.Location = new Point(140, 50);
            rtbIdDepartement.Multiline = false;
            rtbIdDepartement.Name = "rtbIdDepartement";
            rtbIdDepartement.ReadOnly = true;
            rtbIdDepartement.ScrollBars = RichTextBoxScrollBars.None;
            rtbIdDepartement.Size = new Size(205, 32);
            rtbIdDepartement.TabIndex = 1;
            rtbIdDepartement.Text = "";
            // 
            // lblNomDepartement
            // 
            lblNomDepartement.AutoSize = true;
            lblNomDepartement.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNomDepartement.Location = new Point(15, 106);
            lblNomDepartement.Name = "lblNomDepartement";
            lblNomDepartement.Size = new Size(39, 19);
            lblNomDepartement.TabIndex = 2;
            lblNomDepartement.Text = "Nom";
            // 
            // rtbNomDepartement
            // 
            rtbNomDepartement.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rtbNomDepartement.Location = new Point(140, 100);
            rtbNomDepartement.Multiline = false;
            rtbNomDepartement.Name = "rtbNomDepartement";
            rtbNomDepartement.ScrollBars = RichTextBoxScrollBars.None;
            rtbNomDepartement.Size = new Size(205, 32);
            rtbNomDepartement.TabIndex = 3;
            rtbNomDepartement.Text = "";
            // 
            // btnModifierDepartements
            // 
            btnModifierDepartements.Cursor = Cursors.Hand;
            btnModifierDepartements.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnModifierDepartements.Location = new Point(187, 396);
            btnModifierDepartements.Name = "btnModifierDepartements";
            btnModifierDepartements.Size = new Size(160, 40);
            btnModifierDepartements.TabIndex = 4;
            btnModifierDepartements.Text = "Modifier";
            btnModifierDepartements.UseVisualStyleBackColor = true;
            btnModifierDepartements.Click += btnModifier_Click;
            // 
            // btnEffacerDepartements
            // 
            btnEffacerDepartements.Cursor = Cursors.Hand;
            btnEffacerDepartements.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEffacerDepartements.Location = new Point(187, 444);
            btnEffacerDepartements.Name = "btnEffacerDepartements";
            btnEffacerDepartements.Size = new Size(160, 40);
            btnEffacerDepartements.TabIndex = 5;
            btnEffacerDepartements.Text = "Vider";
            btnEffacerDepartements.UseVisualStyleBackColor = true;
            btnEffacerDepartements.Click += btnEffacer_Click;
            // 
            // lblTitreDepartements
            // 
            lblTitreDepartements.BorderStyle = BorderStyle.FixedSingle;
            lblTitreDepartements.Font = new Font("Segoe UI Black", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTitreDepartements.Location = new Point(271, 126);
            lblTitreDepartements.Name = "lblTitreDepartements";
            lblTitreDepartements.Size = new Size(500, 44);
            lblTitreDepartements.TabIndex = 4;
            lblTitreDepartements.Text = "Table Départements";
            lblTitreDepartements.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnAllerAuPremierBlocDepartements
            // 
            btnAllerAuPremierBlocDepartements.Cursor = Cursors.Hand;
            btnAllerAuPremierBlocDepartements.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAllerAuPremierBlocDepartements.Location = new Point(42, 819);
            btnAllerAuPremierBlocDepartements.Name = "btnAllerAuPremierBlocDepartements";
            btnAllerAuPremierBlocDepartements.Size = new Size(75, 23);
            btnAllerAuPremierBlocDepartements.TabIndex = 5;
            btnAllerAuPremierBlocDepartements.Text = "|<";
            btnAllerAuPremierBlocDepartements.UseVisualStyleBackColor = true;
            btnAllerAuPremierBlocDepartements.Click += btnAllerAuPremierBloc_Click;
            // 
            // btnPrecedentDixMilleDepartements
            // 
            btnPrecedentDixMilleDepartements.Cursor = Cursors.Hand;
            btnPrecedentDixMilleDepartements.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPrecedentDixMilleDepartements.Location = new Point(145, 819);
            btnPrecedentDixMilleDepartements.Name = "btnPrecedentDixMilleDepartements";
            btnPrecedentDixMilleDepartements.Size = new Size(75, 23);
            btnPrecedentDixMilleDepartements.TabIndex = 6;
            btnPrecedentDixMilleDepartements.Text = "❮❮";
            btnPrecedentDixMilleDepartements.UseVisualStyleBackColor = true;
            btnPrecedentDixMilleDepartements.Click += btnPrecedentDixMille_Click;
            // 
            // btnPrecedentUnDepartements
            // 
            btnPrecedentUnDepartements.Cursor = Cursors.Hand;
            btnPrecedentUnDepartements.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPrecedentUnDepartements.Location = new Point(243, 819);
            btnPrecedentUnDepartements.Name = "btnPrecedentUnDepartements";
            btnPrecedentUnDepartements.Size = new Size(75, 23);
            btnPrecedentUnDepartements.TabIndex = 7;
            btnPrecedentUnDepartements.Text = "❮";
            btnPrecedentUnDepartements.UseVisualStyleBackColor = true;
            btnPrecedentUnDepartements.Click += btnPrecedentUn_Click;
            // 
            // btnSuivantUnDepartements
            // 
            btnSuivantUnDepartements.Cursor = Cursors.Hand;
            btnSuivantUnDepartements.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSuivantUnDepartements.Location = new Point(343, 819);
            btnSuivantUnDepartements.Name = "btnSuivantUnDepartements";
            btnSuivantUnDepartements.Size = new Size(75, 23);
            btnSuivantUnDepartements.TabIndex = 8;
            btnSuivantUnDepartements.Text = "❯";
            btnSuivantUnDepartements.UseVisualStyleBackColor = true;
            btnSuivantUnDepartements.Click += btnSuivantUn_Click;
            // 
            // btnSuivantDixMilleDepartements
            // 
            btnSuivantDixMilleDepartements.Cursor = Cursors.Hand;
            btnSuivantDixMilleDepartements.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSuivantDixMilleDepartements.Location = new Point(447, 819);
            btnSuivantDixMilleDepartements.Name = "btnSuivantDixMilleDepartements";
            btnSuivantDixMilleDepartements.Size = new Size(75, 23);
            btnSuivantDixMilleDepartements.TabIndex = 9;
            btnSuivantDixMilleDepartements.Text = "❯❯";
            btnSuivantDixMilleDepartements.UseVisualStyleBackColor = true;
            btnSuivantDixMilleDepartements.Click += btnSuivantDixMille_Click;
            // 
            // btnAllerAuDernierBlocDepartements
            // 
            btnAllerAuDernierBlocDepartements.Cursor = Cursors.Hand;
            btnAllerAuDernierBlocDepartements.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAllerAuDernierBlocDepartements.Location = new Point(551, 819);
            btnAllerAuDernierBlocDepartements.Name = "btnAllerAuDernierBlocDepartements";
            btnAllerAuDernierBlocDepartements.Size = new Size(75, 23);
            btnAllerAuDernierBlocDepartements.TabIndex = 10;
            btnAllerAuDernierBlocDepartements.Text = ">|";
            btnAllerAuDernierBlocDepartements.UseVisualStyleBackColor = true;
            btnAllerAuDernierBlocDepartements.Click += btnAllerAuDernierBloc_Click;
            // 
            // dgvDepartements
            // 
            dgvDepartements.AllowUserToAddRows = false;
            dgvDepartements.AllowUserToDeleteRows = false;
            dgvDepartements.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDepartements.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDepartements.Columns.AddRange(new DataGridViewColumn[] { colDepartementsId, colDepartementsNom });
            dgvDepartements.Location = new Point(14, 296);
            dgvDepartements.Name = "dgvDepartements";
            dgvDepartements.ReadOnly = true;
            dgvDepartements.Size = new Size(641, 486);
            dgvDepartements.TabIndex = 11;
            dgvDepartements.CellFormatting += dgvIdEnAttente_CellFormatting;
            dgvDepartements.DataBindingComplete += dgvSansSelection_DataBindingComplete;
            dgvDepartements.SelectionChanged += dgvTable_SelectionChanged;
            // 
            // colDepartementsId
            // 
            colDepartementsId.DataPropertyName = "idDepartement";
            colDepartementsId.HeaderText = "ID_Département";
            colDepartementsId.Name = "colDepartementsId";
            colDepartementsId.ReadOnly = true;
            // 
            // colDepartementsNom
            // 
            colDepartementsNom.DataPropertyName = "nomDepartement";
            colDepartementsNom.HeaderText = "Nom du département";
            colDepartementsNom.Name = "colDepartementsNom";
            colDepartementsNom.ReadOnly = true;
            // 
            // lblNbDepartements
            // 
            lblNbDepartements.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblNbDepartements.ForeColor = SystemColors.GrayText;
            lblNbDepartements.Location = new Point(14, 784);
            lblNbDepartements.Name = "lblNbDepartements";
            lblNbDepartements.Size = new Size(641, 18);
            lblNbDepartements.TabIndex = 12;
            lblNbDepartements.Text = "0 résultat";
            lblNbDepartements.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panelProjetsUnEmploye
            // 
            panelProjetsUnEmploye.BackColor = Color.White;
            panelProjetsUnEmploye.Controls.Add(lblTitreProjetsUnEmploye);
            panelProjetsUnEmploye.Controls.Add(gpSelectionEmploye);
            panelProjetsUnEmploye.Controls.Add(dgvProjetsAssignes);
            panelProjetsUnEmploye.Controls.Add(lblNbProjetsAssignes);
            panelProjetsUnEmploye.Controls.Add(btnAllerAuPremierBlocProjetsAssignes);
            panelProjetsUnEmploye.Controls.Add(btnPrecedentDixMilleProjetsAssignes);
            panelProjetsUnEmploye.Controls.Add(btnPrecedentUnProjetsAssignes);
            panelProjetsUnEmploye.Controls.Add(btnSuivantUnProjetsAssignes);
            panelProjetsUnEmploye.Controls.Add(btnSuivantDixMilleProjetsAssignes);
            panelProjetsUnEmploye.Controls.Add(btnAllerAuDernierBlocProjetsAssignes);
            panelProjetsUnEmploye.Controls.Add(gpProjetSelectionne);
            panelProjetsUnEmploye.Controls.Add(gpAssignerProjet);
            panelProjetsUnEmploye.Controls.Add(lblChargementProjetsUnEmploye);
            panelProjetsUnEmploye.Controls.Add(progressBarProjetsUnEmploye);
            panelProjetsUnEmploye.Dock = DockStyle.Fill;
            panelProjetsUnEmploye.Location = new Point(0, 0);
            panelProjetsUnEmploye.Name = "panelProjetsUnEmploye";
            panelProjetsUnEmploye.Size = new Size(1042, 865);
            panelProjetsUnEmploye.TabIndex = 6;
            panelProjetsUnEmploye.Visible = false;
            // 
            // lblTitreProjetsUnEmploye
            // 
            lblTitreProjetsUnEmploye.BorderStyle = BorderStyle.FixedSingle;
            lblTitreProjetsUnEmploye.Font = new Font("Segoe UI Black", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTitreProjetsUnEmploye.Location = new Point(271, 126);
            lblTitreProjetsUnEmploye.Name = "lblTitreProjetsUnEmploye";
            lblTitreProjetsUnEmploye.Size = new Size(500, 44);
            lblTitreProjetsUnEmploye.TabIndex = 0;
            lblTitreProjetsUnEmploye.Text = "Projets d'un employé";
            lblTitreProjetsUnEmploye.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // gpSelectionEmploye
            // 
            gpSelectionEmploye.Controls.Add(lblChoixEmploye);
            gpSelectionEmploye.Controls.Add(cboFiltreEmploye);
            gpSelectionEmploye.Controls.Add(btnEnregistrerModificationsProjetsUnEmploye);
            gpSelectionEmploye.Controls.Add(btnRafraichirProjetsUnEmploye);
            gpSelectionEmploye.Font = new Font("Segoe UI Black", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gpSelectionEmploye.ForeColor = SystemColors.ControlText;
            gpSelectionEmploye.Location = new Point(14, 183);
            gpSelectionEmploye.Name = "gpSelectionEmploye";
            gpSelectionEmploye.Size = new Size(1018, 100);
            gpSelectionEmploye.TabIndex = 1;
            gpSelectionEmploye.TabStop = false;
            gpSelectionEmploye.Text = "Sélection";
            // 
            // lblChoixEmploye
            // 
            lblChoixEmploye.AutoSize = true;
            lblChoixEmploye.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblChoixEmploye.Location = new Point(20, 48);
            lblChoixEmploye.Name = "lblChoixEmploye";
            lblChoixEmploye.Size = new Size(68, 19);
            lblChoixEmploye.TabIndex = 0;
            lblChoixEmploye.Text = "Employé :";
            // 
            // cboFiltreEmploye
            // 
            cboFiltreEmploye.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboFiltreEmploye.FormattingEnabled = true;
            cboFiltreEmploye.Location = new Point(110, 45);
            cboFiltreEmploye.Name = "cboFiltreEmploye";
            cboFiltreEmploye.Size = new Size(320, 25);
            cboFiltreEmploye.TabIndex = 1;
            cboFiltreEmploye.SelectionChangeCommitted += cboFiltreEmploye_SelectedIndexChanged;
            cboFiltreEmploye.TextUpdate += cboFiltreEmploye_TextUpdate;
            // 
            // btnEnregistrerModificationsProjetsUnEmploye
            // 
            btnEnregistrerModificationsProjetsUnEmploye.Cursor = Cursors.Hand;
            btnEnregistrerModificationsProjetsUnEmploye.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEnregistrerModificationsProjetsUnEmploye.Location = new Point(870, 40);
            btnEnregistrerModificationsProjetsUnEmploye.Name = "btnEnregistrerModificationsProjetsUnEmploye";
            btnEnregistrerModificationsProjetsUnEmploye.Size = new Size(130, 36);
            btnEnregistrerModificationsProjetsUnEmploye.TabIndex = 2;
            btnEnregistrerModificationsProjetsUnEmploye.Text = "Enregistrer";
            btnEnregistrerModificationsProjetsUnEmploye.UseVisualStyleBackColor = true;
            btnEnregistrerModificationsProjetsUnEmploye.Click += btnEnregistrerModifications_Click;
            // 
            // btnRafraichirProjetsUnEmploye
            // 
            btnRafraichirProjetsUnEmploye.Cursor = Cursors.Hand;
            btnRafraichirProjetsUnEmploye.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRafraichirProjetsUnEmploye.Location = new Point(730, 40);
            btnRafraichirProjetsUnEmploye.Name = "btnRafraichirProjetsUnEmploye";
            btnRafraichirProjetsUnEmploye.Size = new Size(130, 36);
            btnRafraichirProjetsUnEmploye.TabIndex = 3;
            btnRafraichirProjetsUnEmploye.Text = "Rafraîchir";
            btnRafraichirProjetsUnEmploye.UseVisualStyleBackColor = true;
            btnRafraichirProjetsUnEmploye.Click += btnRafraichir_Click;
            // 
            // dgvProjetsAssignes
            // 
            dgvProjetsAssignes.AllowUserToAddRows = false;
            dgvProjetsAssignes.AllowUserToDeleteRows = false;
            dgvProjetsAssignes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProjetsAssignes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProjetsAssignes.Columns.AddRange(new DataGridViewColumn[] { colProjAssId, colProjAssNom, colProjAssDateDebut, colProjAssDateFin, colProjAssRole });
            dgvProjetsAssignes.Location = new Point(14, 296);
            dgvProjetsAssignes.Name = "dgvProjetsAssignes";
            dgvProjetsAssignes.ReadOnly = true;
            dgvProjetsAssignes.Size = new Size(641, 486);
            dgvProjetsAssignes.TabIndex = 3;
            dgvProjetsAssignes.DataBindingComplete += dgvSansSelection_DataBindingComplete;
            dgvProjetsAssignes.SelectionChanged += dgvProjetsAssignes_SelectionChanged;
            // 
            // colProjAssId
            // 
            colProjAssId.DataPropertyName = "idProjet";
            colProjAssId.HeaderText = "ID_Projet";
            colProjAssId.Name = "colProjAssId";
            colProjAssId.ReadOnly = true;
            // 
            // colProjAssNom
            // 
            colProjAssNom.DataPropertyName = "nomProjet";
            colProjAssNom.HeaderText = "Nom du projet";
            colProjAssNom.Name = "colProjAssNom";
            colProjAssNom.ReadOnly = true;
            // 
            // colProjAssDateDebut
            // 
            colProjAssDateDebut.DataPropertyName = "dateDebut";
            colProjAssDateDebut.HeaderText = "Date de début";
            colProjAssDateDebut.Name = "colProjAssDateDebut";
            colProjAssDateDebut.ReadOnly = true;
            // 
            // colProjAssDateFin
            // 
            colProjAssDateFin.DataPropertyName = "dateFin";
            colProjAssDateFin.HeaderText = "Date de fin";
            colProjAssDateFin.Name = "colProjAssDateFin";
            colProjAssDateFin.ReadOnly = true;
            // 
            // colProjAssRole
            // 
            colProjAssRole.DataPropertyName = "role";
            colProjAssRole.HeaderText = "Rôle";
            colProjAssRole.Name = "colProjAssRole";
            colProjAssRole.ReadOnly = true;
            // 
            // lblNbProjetsAssignes
            // 
            lblNbProjetsAssignes.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblNbProjetsAssignes.ForeColor = SystemColors.GrayText;
            lblNbProjetsAssignes.Location = new Point(14, 784);
            lblNbProjetsAssignes.Name = "lblNbProjetsAssignes";
            lblNbProjetsAssignes.Size = new Size(641, 18);
            lblNbProjetsAssignes.TabIndex = 4;
            lblNbProjetsAssignes.Text = "0 résultat";
            lblNbProjetsAssignes.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnAllerAuPremierBlocProjetsAssignes
            // 
            btnAllerAuPremierBlocProjetsAssignes.Cursor = Cursors.Hand;
            btnAllerAuPremierBlocProjetsAssignes.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAllerAuPremierBlocProjetsAssignes.Location = new Point(42, 819);
            btnAllerAuPremierBlocProjetsAssignes.Name = "btnAllerAuPremierBlocProjetsAssignes";
            btnAllerAuPremierBlocProjetsAssignes.Size = new Size(75, 23);
            btnAllerAuPremierBlocProjetsAssignes.TabIndex = 15;
            btnAllerAuPremierBlocProjetsAssignes.Text = "|<";
            btnAllerAuPremierBlocProjetsAssignes.UseVisualStyleBackColor = true;
            btnAllerAuPremierBlocProjetsAssignes.Click += btnAllerAuPremierBloc_Click;
            // 
            // btnPrecedentDixMilleProjetsAssignes
            // 
            btnPrecedentDixMilleProjetsAssignes.Cursor = Cursors.Hand;
            btnPrecedentDixMilleProjetsAssignes.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPrecedentDixMilleProjetsAssignes.Location = new Point(145, 819);
            btnPrecedentDixMilleProjetsAssignes.Name = "btnPrecedentDixMilleProjetsAssignes";
            btnPrecedentDixMilleProjetsAssignes.Size = new Size(75, 23);
            btnPrecedentDixMilleProjetsAssignes.TabIndex = 16;
            btnPrecedentDixMilleProjetsAssignes.Text = "❮❮";
            btnPrecedentDixMilleProjetsAssignes.UseVisualStyleBackColor = true;
            btnPrecedentDixMilleProjetsAssignes.Click += btnPrecedentDixMille_Click;
            // 
            // btnPrecedentUnProjetsAssignes
            // 
            btnPrecedentUnProjetsAssignes.Cursor = Cursors.Hand;
            btnPrecedentUnProjetsAssignes.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPrecedentUnProjetsAssignes.Location = new Point(243, 819);
            btnPrecedentUnProjetsAssignes.Name = "btnPrecedentUnProjetsAssignes";
            btnPrecedentUnProjetsAssignes.Size = new Size(75, 23);
            btnPrecedentUnProjetsAssignes.TabIndex = 17;
            btnPrecedentUnProjetsAssignes.Text = "❮";
            btnPrecedentUnProjetsAssignes.UseVisualStyleBackColor = true;
            btnPrecedentUnProjetsAssignes.Click += btnPrecedentUn_Click;
            // 
            // btnSuivantUnProjetsAssignes
            // 
            btnSuivantUnProjetsAssignes.Cursor = Cursors.Hand;
            btnSuivantUnProjetsAssignes.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSuivantUnProjetsAssignes.Location = new Point(343, 819);
            btnSuivantUnProjetsAssignes.Name = "btnSuivantUnProjetsAssignes";
            btnSuivantUnProjetsAssignes.Size = new Size(75, 23);
            btnSuivantUnProjetsAssignes.TabIndex = 18;
            btnSuivantUnProjetsAssignes.Text = "❯";
            btnSuivantUnProjetsAssignes.UseVisualStyleBackColor = true;
            btnSuivantUnProjetsAssignes.Click += btnSuivantUn_Click;
            // 
            // btnSuivantDixMilleProjetsAssignes
            // 
            btnSuivantDixMilleProjetsAssignes.Cursor = Cursors.Hand;
            btnSuivantDixMilleProjetsAssignes.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSuivantDixMilleProjetsAssignes.Location = new Point(447, 819);
            btnSuivantDixMilleProjetsAssignes.Name = "btnSuivantDixMilleProjetsAssignes";
            btnSuivantDixMilleProjetsAssignes.Size = new Size(75, 23);
            btnSuivantDixMilleProjetsAssignes.TabIndex = 19;
            btnSuivantDixMilleProjetsAssignes.Text = "❯❯";
            btnSuivantDixMilleProjetsAssignes.UseVisualStyleBackColor = true;
            btnSuivantDixMilleProjetsAssignes.Click += btnSuivantDixMille_Click;
            // 
            // btnAllerAuDernierBlocProjetsAssignes
            // 
            btnAllerAuDernierBlocProjetsAssignes.Cursor = Cursors.Hand;
            btnAllerAuDernierBlocProjetsAssignes.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAllerAuDernierBlocProjetsAssignes.Location = new Point(551, 819);
            btnAllerAuDernierBlocProjetsAssignes.Name = "btnAllerAuDernierBlocProjetsAssignes";
            btnAllerAuDernierBlocProjetsAssignes.Size = new Size(75, 23);
            btnAllerAuDernierBlocProjetsAssignes.TabIndex = 20;
            btnAllerAuDernierBlocProjetsAssignes.Text = ">|";
            btnAllerAuDernierBlocProjetsAssignes.UseVisualStyleBackColor = true;
            btnAllerAuDernierBlocProjetsAssignes.Click += btnAllerAuDernierBloc_Click;
            // 
            // gpProjetSelectionne
            // 
            gpProjetSelectionne.Controls.Add(btnRetirerProjet);
            gpProjetSelectionne.Controls.Add(lblIdProjetSel);
            gpProjetSelectionne.Controls.Add(rtbIdProjetSel);
            gpProjetSelectionne.Controls.Add(lblNomProjetSel);
            gpProjetSelectionne.Controls.Add(rtbNomProjetSel);
            gpProjetSelectionne.Controls.Add(lblRoleProjetEmploye);
            gpProjetSelectionne.Controls.Add(cboRoleProjetEmploye);
            gpProjetSelectionne.Controls.Add(btnModifierRoleProjet);
            gpProjetSelectionne.Controls.Add(btnEffacerProjetSel);
            gpProjetSelectionne.Font = new Font("Segoe UI Black", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gpProjetSelectionne.ForeColor = SystemColors.ControlText;
            gpProjetSelectionne.Location = new Point(670, 289);
            gpProjetSelectionne.Name = "gpProjetSelectionne";
            gpProjetSelectionne.Size = new Size(362, 298);
            gpProjetSelectionne.TabIndex = 20;
            gpProjetSelectionne.TabStop = false;
            gpProjetSelectionne.Text = "Projet sélectionné";
            // 
            // btnRetirerProjet
            // 
            btnRetirerProjet.Cursor = Cursors.Hand;
            btnRetirerProjet.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRetirerProjet.Location = new Point(15, 248);
            btnRetirerProjet.Name = "btnRetirerProjet";
            btnRetirerProjet.Size = new Size(332, 40);
            btnRetirerProjet.TabIndex = 3;
            btnRetirerProjet.Text = "Retirer le projet";
            btnRetirerProjet.UseVisualStyleBackColor = true;
            btnRetirerProjet.Click += btnRetirerProjet_Click;
            // 
            // lblIdProjetSel
            // 
            lblIdProjetSel.AutoSize = true;
            lblIdProjetSel.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblIdProjetSel.Location = new Point(15, 41);
            lblIdProjetSel.Name = "lblIdProjetSel";
            lblIdProjetSel.Size = new Size(23, 19);
            lblIdProjetSel.TabIndex = 0;
            lblIdProjetSel.Text = "ID";
            // 
            // rtbIdProjetSel
            // 
            rtbIdProjetSel.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rtbIdProjetSel.Location = new Point(140, 35);
            rtbIdProjetSel.Multiline = false;
            rtbIdProjetSel.Name = "rtbIdProjetSel";
            rtbIdProjetSel.ReadOnly = true;
            rtbIdProjetSel.ScrollBars = RichTextBoxScrollBars.None;
            rtbIdProjetSel.Size = new Size(205, 32);
            rtbIdProjetSel.TabIndex = 1;
            rtbIdProjetSel.Text = "";
            // 
            // lblNomProjetSel
            // 
            lblNomProjetSel.AutoSize = true;
            lblNomProjetSel.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNomProjetSel.Location = new Point(15, 81);
            lblNomProjetSel.Name = "lblNomProjetSel";
            lblNomProjetSel.Size = new Size(39, 19);
            lblNomProjetSel.TabIndex = 2;
            lblNomProjetSel.Text = "Nom";
            // 
            // rtbNomProjetSel
            // 
            rtbNomProjetSel.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rtbNomProjetSel.Location = new Point(140, 75);
            rtbNomProjetSel.Multiline = false;
            rtbNomProjetSel.Name = "rtbNomProjetSel";
            rtbNomProjetSel.ReadOnly = true;
            rtbNomProjetSel.ScrollBars = RichTextBoxScrollBars.None;
            rtbNomProjetSel.Size = new Size(205, 32);
            rtbNomProjetSel.TabIndex = 3;
            rtbNomProjetSel.Text = "";
            // 
            // lblRoleProjetEmploye
            // 
            lblRoleProjetEmploye.AutoSize = true;
            lblRoleProjetEmploye.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRoleProjetEmploye.Location = new Point(15, 121);
            lblRoleProjetEmploye.Name = "lblRoleProjetEmploye";
            lblRoleProjetEmploye.Size = new Size(35, 19);
            lblRoleProjetEmploye.TabIndex = 4;
            lblRoleProjetEmploye.Text = "Rôle";
            // 
            // cboRoleProjetEmploye
            // 
            cboRoleProjetEmploye.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRoleProjetEmploye.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboRoleProjetEmploye.FormattingEnabled = true;
            cboRoleProjetEmploye.Location = new Point(140, 118);
            cboRoleProjetEmploye.Name = "cboRoleProjetEmploye";
            cboRoleProjetEmploye.Size = new Size(205, 25);
            cboRoleProjetEmploye.TabIndex = 5;
            // 
            // btnModifierRoleProjet
            // 
            btnModifierRoleProjet.Cursor = Cursors.Hand;
            btnModifierRoleProjet.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnModifierRoleProjet.Location = new Point(15, 200);
            btnModifierRoleProjet.Name = "btnModifierRoleProjet";
            btnModifierRoleProjet.Size = new Size(160, 40);
            btnModifierRoleProjet.TabIndex = 6;
            btnModifierRoleProjet.Text = "Modifier le rôle";
            btnModifierRoleProjet.UseVisualStyleBackColor = true;
            btnModifierRoleProjet.Click += btnModifierRole_Click;
            // 
            // btnEffacerProjetSel
            // 
            btnEffacerProjetSel.Cursor = Cursors.Hand;
            btnEffacerProjetSel.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEffacerProjetSel.Location = new Point(187, 200);
            btnEffacerProjetSel.Name = "btnEffacerProjetSel";
            btnEffacerProjetSel.Size = new Size(160, 40);
            btnEffacerProjetSel.TabIndex = 7;
            btnEffacerProjetSel.Text = "Vider";
            btnEffacerProjetSel.UseVisualStyleBackColor = true;
            btnEffacerProjetSel.Click += btnEffacer_Click;
            // 
            // gpAssignerProjet
            // 
            gpAssignerProjet.Controls.Add(lblProjetDisponible);
            gpAssignerProjet.Controls.Add(cboProjetsDisponibles);
            gpAssignerProjet.Controls.Add(lblRoleAssignationProjet);
            gpAssignerProjet.Controls.Add(cboRoleAssignationProjet);
            gpAssignerProjet.Controls.Add(btnAssignerProjet);
            gpAssignerProjet.Controls.Add(btnEffacerAssignationProjet);
            gpAssignerProjet.Font = new Font("Segoe UI Black", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gpAssignerProjet.ForeColor = SystemColors.ControlText;
            gpAssignerProjet.Location = new Point(670, 597);
            gpAssignerProjet.Name = "gpAssignerProjet";
            gpAssignerProjet.Size = new Size(362, 180);
            gpAssignerProjet.TabIndex = 21;
            gpAssignerProjet.TabStop = false;
            gpAssignerProjet.Text = "Assigner un projet";
            // 
            // lblProjetDisponible
            // 
            lblProjetDisponible.AutoSize = true;
            lblProjetDisponible.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblProjetDisponible.Location = new Point(15, 46);
            lblProjetDisponible.Name = "lblProjetDisponible";
            lblProjetDisponible.Size = new Size(45, 19);
            lblProjetDisponible.TabIndex = 0;
            lblProjetDisponible.Text = "Projet";
            // 
            // cboProjetsDisponibles
            // 
            cboProjetsDisponibles.DropDownStyle = ComboBoxStyle.DropDownList;
            cboProjetsDisponibles.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboProjetsDisponibles.FormattingEnabled = true;
            cboProjetsDisponibles.Location = new Point(140, 43);
            cboProjetsDisponibles.Name = "cboProjetsDisponibles";
            cboProjetsDisponibles.Size = new Size(205, 25);
            cboProjetsDisponibles.TabIndex = 1;
            // 
            // lblRoleAssignationProjet
            // 
            lblRoleAssignationProjet.AutoSize = true;
            lblRoleAssignationProjet.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRoleAssignationProjet.Location = new Point(15, 91);
            lblRoleAssignationProjet.Name = "lblRoleAssignationProjet";
            lblRoleAssignationProjet.Size = new Size(35, 19);
            lblRoleAssignationProjet.TabIndex = 2;
            lblRoleAssignationProjet.Text = "Rôle";
            // 
            // cboRoleAssignationProjet
            // 
            cboRoleAssignationProjet.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRoleAssignationProjet.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboRoleAssignationProjet.FormattingEnabled = true;
            cboRoleAssignationProjet.Location = new Point(140, 88);
            cboRoleAssignationProjet.Name = "cboRoleAssignationProjet";
            cboRoleAssignationProjet.Size = new Size(205, 25);
            cboRoleAssignationProjet.TabIndex = 3;
            // 
            // btnAssignerProjet
            // 
            btnAssignerProjet.Cursor = Cursors.Hand;
            btnAssignerProjet.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAssignerProjet.Location = new Point(15, 130);
            btnAssignerProjet.Name = "btnAssignerProjet";
            btnAssignerProjet.Size = new Size(160, 40);
            btnAssignerProjet.TabIndex = 4;
            btnAssignerProjet.Text = "Assigner";
            btnAssignerProjet.UseVisualStyleBackColor = true;
            btnAssignerProjet.Click += btnAssignerProjet_Click;
            // 
            // btnEffacerAssignationProjet
            // 
            btnEffacerAssignationProjet.Cursor = Cursors.Hand;
            btnEffacerAssignationProjet.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEffacerAssignationProjet.Location = new Point(187, 130);
            btnEffacerAssignationProjet.Name = "btnEffacerAssignationProjet";
            btnEffacerAssignationProjet.Size = new Size(160, 40);
            btnEffacerAssignationProjet.TabIndex = 5;
            btnEffacerAssignationProjet.Text = "Vider";
            btnEffacerAssignationProjet.UseVisualStyleBackColor = true;
            btnEffacerAssignationProjet.Click += btnEffacer_Click;
            // 
            // lblChargementProjetsUnEmploye
            // 
            lblChargementProjetsUnEmploye.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblChargementProjetsUnEmploye.ForeColor = SystemColors.GrayText;
            lblChargementProjetsUnEmploye.Location = new Point(670, 799);
            lblChargementProjetsUnEmploye.Name = "lblChargementProjetsUnEmploye";
            lblChargementProjetsUnEmploye.Size = new Size(362, 18);
            lblChargementProjetsUnEmploye.TabIndex = 30;
            lblChargementProjetsUnEmploye.Text = "Chargement...";
            lblChargementProjetsUnEmploye.TextAlign = ContentAlignment.MiddleLeft;
            lblChargementProjetsUnEmploye.Visible = false;
            // 
            // progressBarProjetsUnEmploye
            // 
            progressBarProjetsUnEmploye.Location = new Point(670, 819);
            progressBarProjetsUnEmploye.Name = "progressBarProjetsUnEmploye";
            progressBarProjetsUnEmploye.Size = new Size(362, 23);
            progressBarProjetsUnEmploye.TabIndex = 31;
            // 
            // panelRoles
            // 
            panelRoles.BackColor = Color.White;
            panelRoles.Controls.Add(progressBarRoles);
            panelRoles.Controls.Add(lblChargementRoles);
            panelRoles.Controls.Add(gpActionsRoles);
            panelRoles.Controls.Add(gpRole);
            panelRoles.Controls.Add(lblTitreRoles);
            panelRoles.Controls.Add(btnAllerAuPremierBlocRoles);
            panelRoles.Controls.Add(btnPrecedentDixMilleRoles);
            panelRoles.Controls.Add(btnPrecedentUnRoles);
            panelRoles.Controls.Add(btnSuivantUnRoles);
            panelRoles.Controls.Add(btnSuivantDixMilleRoles);
            panelRoles.Controls.Add(btnAllerAuDernierBlocRoles);
            panelRoles.Controls.Add(dgvRoles);
            panelRoles.Controls.Add(lblNbRoles);
            panelRoles.Dock = DockStyle.Fill;
            panelRoles.Location = new Point(0, 0);
            panelRoles.Name = "panelRoles";
            panelRoles.Size = new Size(1042, 865);
            panelRoles.TabIndex = 7;
            panelRoles.Visible = false;
            // 
            // progressBarRoles
            // 
            progressBarRoles.Location = new Point(670, 819);
            progressBarRoles.Name = "progressBarRoles";
            progressBarRoles.Size = new Size(362, 23);
            progressBarRoles.TabIndex = 0;
            // 
            // lblChargementRoles
            // 
            lblChargementRoles.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblChargementRoles.ForeColor = SystemColors.GrayText;
            lblChargementRoles.Location = new Point(670, 799);
            lblChargementRoles.Name = "lblChargementRoles";
            lblChargementRoles.Size = new Size(362, 18);
            lblChargementRoles.TabIndex = 1;
            lblChargementRoles.Text = "Chargement...";
            lblChargementRoles.TextAlign = ContentAlignment.MiddleLeft;
            lblChargementRoles.Visible = false;
            // 
            // gpActionsRoles
            // 
            gpActionsRoles.Controls.Add(lblRechercheRoles);
            gpActionsRoles.Controls.Add(rtbRechercheRoles);
            gpActionsRoles.Controls.Add(btnRafraichirRoles);
            gpActionsRoles.Controls.Add(btnEnregistrerModificationsRoles);
            gpActionsRoles.Font = new Font("Segoe UI Black", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gpActionsRoles.ForeColor = SystemColors.ControlText;
            gpActionsRoles.Location = new Point(14, 183);
            gpActionsRoles.Name = "gpActionsRoles";
            gpActionsRoles.Size = new Size(1018, 100);
            gpActionsRoles.TabIndex = 2;
            gpActionsRoles.TabStop = false;
            gpActionsRoles.Text = "Actions";
            // 
            // lblRechercheRoles
            // 
            lblRechercheRoles.AutoSize = true;
            lblRechercheRoles.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRechercheRoles.Location = new Point(20, 48);
            lblRechercheRoles.Name = "lblRechercheRoles";
            lblRechercheRoles.Size = new Size(83, 19);
            lblRechercheRoles.TabIndex = 0;
            lblRechercheRoles.Text = "Rechercher :";
            // 
            // rtbRechercheRoles
            // 
            rtbRechercheRoles.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rtbRechercheRoles.ForeColor = SystemColors.GrayText;
            rtbRechercheRoles.Location = new Point(125, 42);
            rtbRechercheRoles.Multiline = false;
            rtbRechercheRoles.Name = "rtbRechercheRoles";
            rtbRechercheRoles.ScrollBars = RichTextBoxScrollBars.None;
            rtbRechercheRoles.Size = new Size(300, 32);
            rtbRechercheRoles.TabIndex = 1;
            rtbRechercheRoles.Text = "Rechercher par ID";
            rtbRechercheRoles.TextChanged += txtRecherche_TextChanged;
            rtbRechercheRoles.Enter += rtbRecherche_Enter;
            rtbRechercheRoles.Leave += rtbRecherche_Leave;
            // 
            // btnRafraichirRoles
            // 
            btnRafraichirRoles.Cursor = Cursors.Hand;
            btnRafraichirRoles.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRafraichirRoles.Location = new Point(730, 40);
            btnRafraichirRoles.Name = "btnRafraichirRoles";
            btnRafraichirRoles.Size = new Size(130, 36);
            btnRafraichirRoles.TabIndex = 4;
            btnRafraichirRoles.Text = "Rafraîchir";
            btnRafraichirRoles.UseVisualStyleBackColor = true;
            btnRafraichirRoles.Click += btnRafraichir_Click;
            // 
            // btnEnregistrerModificationsRoles
            // 
            btnEnregistrerModificationsRoles.Cursor = Cursors.Hand;
            btnEnregistrerModificationsRoles.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEnregistrerModificationsRoles.Location = new Point(870, 40);
            btnEnregistrerModificationsRoles.Name = "btnEnregistrerModificationsRoles";
            btnEnregistrerModificationsRoles.Size = new Size(130, 36);
            btnEnregistrerModificationsRoles.TabIndex = 5;
            btnEnregistrerModificationsRoles.Text = "Enregistrer";
            btnEnregistrerModificationsRoles.UseVisualStyleBackColor = true;
            btnEnregistrerModificationsRoles.Click += btnEnregistrerModifications_Click;
            // 
            // gpRole
            // 
            gpRole.Controls.Add(btnAjouterRoles);
            gpRole.Controls.Add(btnSupprimerRoles);
            gpRole.Controls.Add(lblIdRole);
            gpRole.Controls.Add(rtbIdRole);
            gpRole.Controls.Add(lblNomRole);
            gpRole.Controls.Add(rtbNomRole);
            gpRole.Controls.Add(btnModifierRoles);
            gpRole.Controls.Add(btnEffacerRoles);
            gpRole.Font = new Font("Segoe UI Black", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gpRole.ForeColor = SystemColors.ControlText;
            gpRole.Location = new Point(670, 289);
            gpRole.Name = "gpRole";
            gpRole.Size = new Size(362, 500);
            gpRole.TabIndex = 3;
            gpRole.TabStop = false;
            gpRole.Text = "Informations du rôle";
            // 
            // btnAjouterRoles
            // 
            btnAjouterRoles.Cursor = Cursors.Hand;
            btnAjouterRoles.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAjouterRoles.Location = new Point(15, 396);
            btnAjouterRoles.Name = "btnAjouterRoles";
            btnAjouterRoles.Size = new Size(160, 40);
            btnAjouterRoles.TabIndex = 2;
            btnAjouterRoles.Text = "Ajouter";
            btnAjouterRoles.UseVisualStyleBackColor = true;
            btnAjouterRoles.Click += btnAjouter_Click;
            // 
            // btnSupprimerRoles
            // 
            btnSupprimerRoles.Cursor = Cursors.Hand;
            btnSupprimerRoles.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSupprimerRoles.Location = new Point(15, 444);
            btnSupprimerRoles.Name = "btnSupprimerRoles";
            btnSupprimerRoles.Size = new Size(160, 40);
            btnSupprimerRoles.TabIndex = 3;
            btnSupprimerRoles.Text = "Supprimer";
            btnSupprimerRoles.UseVisualStyleBackColor = true;
            btnSupprimerRoles.Click += btnSupprimer_Click;
            // 
            // lblIdRole
            // 
            lblIdRole.AutoSize = true;
            lblIdRole.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblIdRole.Location = new Point(15, 56);
            lblIdRole.Name = "lblIdRole";
            lblIdRole.Size = new Size(23, 19);
            lblIdRole.TabIndex = 0;
            lblIdRole.Text = "ID";
            // 
            // rtbIdRole
            // 
            rtbIdRole.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rtbIdRole.Location = new Point(140, 50);
            rtbIdRole.Multiline = false;
            rtbIdRole.Name = "rtbIdRole";
            rtbIdRole.ReadOnly = true;
            rtbIdRole.ScrollBars = RichTextBoxScrollBars.None;
            rtbIdRole.Size = new Size(205, 32);
            rtbIdRole.TabIndex = 1;
            rtbIdRole.Text = "";
            // 
            // lblNomRole
            // 
            lblNomRole.AutoSize = true;
            lblNomRole.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNomRole.Location = new Point(15, 106);
            lblNomRole.Name = "lblNomRole";
            lblNomRole.Size = new Size(39, 19);
            lblNomRole.TabIndex = 2;
            lblNomRole.Text = "Nom";
            // 
            // rtbNomRole
            // 
            rtbNomRole.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rtbNomRole.Location = new Point(140, 100);
            rtbNomRole.Multiline = false;
            rtbNomRole.Name = "rtbNomRole";
            rtbNomRole.ScrollBars = RichTextBoxScrollBars.None;
            rtbNomRole.Size = new Size(205, 32);
            rtbNomRole.TabIndex = 3;
            rtbNomRole.Text = "";
            // 
            // btnModifierRoles
            // 
            btnModifierRoles.Cursor = Cursors.Hand;
            btnModifierRoles.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnModifierRoles.Location = new Point(187, 396);
            btnModifierRoles.Name = "btnModifierRoles";
            btnModifierRoles.Size = new Size(160, 40);
            btnModifierRoles.TabIndex = 4;
            btnModifierRoles.Text = "Modifier";
            btnModifierRoles.UseVisualStyleBackColor = true;
            btnModifierRoles.Click += btnModifier_Click;
            // 
            // btnEffacerRoles
            // 
            btnEffacerRoles.Cursor = Cursors.Hand;
            btnEffacerRoles.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEffacerRoles.Location = new Point(187, 444);
            btnEffacerRoles.Name = "btnEffacerRoles";
            btnEffacerRoles.Size = new Size(160, 40);
            btnEffacerRoles.TabIndex = 5;
            btnEffacerRoles.Text = "Vider";
            btnEffacerRoles.UseVisualStyleBackColor = true;
            btnEffacerRoles.Click += btnEffacer_Click;
            // 
            // lblTitreRoles
            // 
            lblTitreRoles.BorderStyle = BorderStyle.FixedSingle;
            lblTitreRoles.Font = new Font("Segoe UI Black", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTitreRoles.Location = new Point(271, 126);
            lblTitreRoles.Name = "lblTitreRoles";
            lblTitreRoles.Size = new Size(500, 44);
            lblTitreRoles.TabIndex = 4;
            lblTitreRoles.Text = "Table Rôles";
            lblTitreRoles.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnAllerAuPremierBlocRoles
            // 
            btnAllerAuPremierBlocRoles.Cursor = Cursors.Hand;
            btnAllerAuPremierBlocRoles.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAllerAuPremierBlocRoles.Location = new Point(42, 819);
            btnAllerAuPremierBlocRoles.Name = "btnAllerAuPremierBlocRoles";
            btnAllerAuPremierBlocRoles.Size = new Size(75, 23);
            btnAllerAuPremierBlocRoles.TabIndex = 5;
            btnAllerAuPremierBlocRoles.Text = "|<";
            btnAllerAuPremierBlocRoles.UseVisualStyleBackColor = true;
            btnAllerAuPremierBlocRoles.Click += btnAllerAuPremierBloc_Click;
            // 
            // btnPrecedentDixMilleRoles
            // 
            btnPrecedentDixMilleRoles.Cursor = Cursors.Hand;
            btnPrecedentDixMilleRoles.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPrecedentDixMilleRoles.Location = new Point(145, 819);
            btnPrecedentDixMilleRoles.Name = "btnPrecedentDixMilleRoles";
            btnPrecedentDixMilleRoles.Size = new Size(75, 23);
            btnPrecedentDixMilleRoles.TabIndex = 6;
            btnPrecedentDixMilleRoles.Text = "❮❮";
            btnPrecedentDixMilleRoles.UseVisualStyleBackColor = true;
            btnPrecedentDixMilleRoles.Click += btnPrecedentDixMille_Click;
            // 
            // btnPrecedentUnRoles
            // 
            btnPrecedentUnRoles.Cursor = Cursors.Hand;
            btnPrecedentUnRoles.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPrecedentUnRoles.Location = new Point(243, 819);
            btnPrecedentUnRoles.Name = "btnPrecedentUnRoles";
            btnPrecedentUnRoles.Size = new Size(75, 23);
            btnPrecedentUnRoles.TabIndex = 7;
            btnPrecedentUnRoles.Text = "❮";
            btnPrecedentUnRoles.UseVisualStyleBackColor = true;
            btnPrecedentUnRoles.Click += btnPrecedentUn_Click;
            // 
            // btnSuivantUnRoles
            // 
            btnSuivantUnRoles.Cursor = Cursors.Hand;
            btnSuivantUnRoles.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSuivantUnRoles.Location = new Point(343, 819);
            btnSuivantUnRoles.Name = "btnSuivantUnRoles";
            btnSuivantUnRoles.Size = new Size(75, 23);
            btnSuivantUnRoles.TabIndex = 8;
            btnSuivantUnRoles.Text = "❯";
            btnSuivantUnRoles.UseVisualStyleBackColor = true;
            btnSuivantUnRoles.Click += btnSuivantUn_Click;
            // 
            // btnSuivantDixMilleRoles
            // 
            btnSuivantDixMilleRoles.Cursor = Cursors.Hand;
            btnSuivantDixMilleRoles.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSuivantDixMilleRoles.Location = new Point(447, 819);
            btnSuivantDixMilleRoles.Name = "btnSuivantDixMilleRoles";
            btnSuivantDixMilleRoles.Size = new Size(75, 23);
            btnSuivantDixMilleRoles.TabIndex = 9;
            btnSuivantDixMilleRoles.Text = "❯❯";
            btnSuivantDixMilleRoles.UseVisualStyleBackColor = true;
            btnSuivantDixMilleRoles.Click += btnSuivantDixMille_Click;
            // 
            // btnAllerAuDernierBlocRoles
            // 
            btnAllerAuDernierBlocRoles.Cursor = Cursors.Hand;
            btnAllerAuDernierBlocRoles.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAllerAuDernierBlocRoles.Location = new Point(551, 819);
            btnAllerAuDernierBlocRoles.Name = "btnAllerAuDernierBlocRoles";
            btnAllerAuDernierBlocRoles.Size = new Size(75, 23);
            btnAllerAuDernierBlocRoles.TabIndex = 10;
            btnAllerAuDernierBlocRoles.Text = ">|";
            btnAllerAuDernierBlocRoles.UseVisualStyleBackColor = true;
            btnAllerAuDernierBlocRoles.Click += btnAllerAuDernierBloc_Click;
            // 
            // dgvRoles
            // 
            dgvRoles.AllowUserToAddRows = false;
            dgvRoles.AllowUserToDeleteRows = false;
            dgvRoles.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRoles.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRoles.Columns.AddRange(new DataGridViewColumn[] { colRolesId, colRolesNom });
            dgvRoles.Location = new Point(14, 296);
            dgvRoles.Name = "dgvRoles";
            dgvRoles.ReadOnly = true;
            dgvRoles.Size = new Size(641, 486);
            dgvRoles.TabIndex = 11;
            dgvRoles.CellFormatting += dgvIdEnAttente_CellFormatting;
            dgvRoles.DataBindingComplete += dgvSansSelection_DataBindingComplete;
            dgvRoles.SelectionChanged += dgvTable_SelectionChanged;
            // 
            // colRolesId
            // 
            colRolesId.DataPropertyName = "idRole";
            colRolesId.HeaderText = "ID_Rôle";
            colRolesId.Name = "colRolesId";
            colRolesId.ReadOnly = true;
            // 
            // colRolesNom
            // 
            colRolesNom.DataPropertyName = "nomRole";
            colRolesNom.HeaderText = "Nom du rôle";
            colRolesNom.Name = "colRolesNom";
            colRolesNom.ReadOnly = true;
            // 
            // lblNbRoles
            // 
            lblNbRoles.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblNbRoles.ForeColor = SystemColors.GrayText;
            lblNbRoles.Location = new Point(14, 784);
            lblNbRoles.Name = "lblNbRoles";
            lblNbRoles.Size = new Size(641, 18);
            lblNbRoles.TabIndex = 12;
            lblNbRoles.Text = "0 résultat";
            lblNbRoles.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblTitreAccueil
            // 
            lblTitreAccueil.BorderStyle = BorderStyle.FixedSingle;
            lblTitreAccueil.Font = new Font("Segoe UI Black", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTitreAccueil.Location = new Point(271, 126);
            lblTitreAccueil.Name = "lblTitreAccueil";
            lblTitreAccueil.Size = new Size(500, 44);
            lblTitreAccueil.TabIndex = 8;
            lblTitreAccueil.Text = "Bienvenue";
            lblTitreAccueil.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTexteAccueil
            // 
            lblTexteAccueil.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTexteAccueil.Location = new Point(60, 195);
            lblTexteAccueil.Name = "lblTexteAccueil";
            lblTexteAccueil.Size = new Size(920, 640);
            lblTexteAccueil.TabIndex = 9;
            lblTexteAccueil.Text = resources.GetString("lblTexteAccueil.Text");
            lblTexteAccueil.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelEnTete
            // 
            panelEnTete.BackColor = SystemColors.ControlDarkDark;
            panelEnTete.BorderStyle = BorderStyle.Fixed3D;
            panelEnTete.Controls.Add(lblTitreApplication);
            panelEnTete.Dock = DockStyle.Top;
            panelEnTete.Location = new Point(300, 0);
            panelEnTete.Name = "panelEnTete";
            panelEnTete.Size = new Size(1046, 112);
            panelEnTete.TabIndex = 2;
            // 
            // lblTitreApplication
            // 
            lblTitreApplication.BackColor = SystemColors.ControlDarkDark;
            lblTitreApplication.Dock = DockStyle.Fill;
            lblTitreApplication.Font = new Font("Goudy Stout", 21.75F);
            lblTitreApplication.ForeColor = SystemColors.ControlLightLight;
            lblTitreApplication.Location = new Point(0, 0);
            lblTitreApplication.Name = "lblTitreApplication";
            lblTitreApplication.Size = new Size(1042, 108);
            lblTitreApplication.TabIndex = 0;
            lblTitreApplication.Text = "SGBD - Joseph";
            lblTitreApplication.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1346, 869);
            Controls.Add(panelEnTete);
            Controls.Add(panelContenu);
            Controls.Add(panelMenu);
            Name = "Form1";
            Text = "SGBD - Joseph";
            FormClosing += Form1_FormClosing;
            Shown += Form1_Shown;
            panelMenu.ResumeLayout(false);
            panelMenu.PerformLayout();
            panel1.ResumeLayout(false);
            panelContenu.ResumeLayout(false);
            panelEmployes.ResumeLayout(false);
            gpActions.ResumeLayout(false);
            gpActions.PerformLayout();
            gpEmploye.ResumeLayout(false);
            gpEmploye.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudSalaire).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvEmployes).EndInit();
            panelEmployesParProjets.ResumeLayout(false);
            gpSelectionProjet.ResumeLayout(false);
            gpSelectionProjet.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEmployesAssignes).EndInit();
            gpEmployeSelectionneProjet.ResumeLayout(false);
            gpEmployeSelectionneProjet.PerformLayout();
            gpAssignerEmploye.ResumeLayout(false);
            gpAssignerEmploye.PerformLayout();
            panelEmployesParDepartement.ResumeLayout(false);
            gpSelectionDepartement.ResumeLayout(false);
            gpSelectionDepartement.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEmployesDuDepartement).EndInit();
            gpEmployeSelectionneDep.ResumeLayout(false);
            gpEmployeSelectionneDep.PerformLayout();
            panelEmployesProjets.ResumeLayout(false);
            gpActionsEmployesProjets.ResumeLayout(false);
            gpActionsEmployesProjets.PerformLayout();
            gpEmployeProjet.ResumeLayout(false);
            gpEmployeProjet.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEmployesProjets).EndInit();
            panelProjets.ResumeLayout(false);
            gpActionsProjets.ResumeLayout(false);
            gpActionsProjets.PerformLayout();
            gpProjet.ResumeLayout(false);
            gpProjet.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProjets).EndInit();
            panelDepartements.ResumeLayout(false);
            gpActionsDepartements.ResumeLayout(false);
            gpActionsDepartements.PerformLayout();
            gpDepartement.ResumeLayout(false);
            gpDepartement.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDepartements).EndInit();
            panelProjetsUnEmploye.ResumeLayout(false);
            gpSelectionEmploye.ResumeLayout(false);
            gpSelectionEmploye.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProjetsAssignes).EndInit();
            gpProjetSelectionne.ResumeLayout(false);
            gpProjetSelectionne.PerformLayout();
            gpAssignerProjet.ResumeLayout(false);
            gpAssignerProjet.PerformLayout();
            panelRoles.ResumeLayout(false);
            gpActionsRoles.ResumeLayout(false);
            gpActionsRoles.PerformLayout();
            gpRole.ResumeLayout(false);
            gpRole.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRoles).EndInit();
            panelEnTete.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelMenu;
        private Button btnEmployes;
        private Label lblMenu;
        private Button btnDepartements;
        private Button btnProjets;
        private Button btnEmployesProjets;
        private Button btnRoles;
        private Button btnEmployesParDepartement;
        private Button btnEmployesParProjet;
        private Button btnProjetsEmploye;
        private Panel panelContenu;
        private Label lblTitreAccueil;
        private Label lblTexteAccueil;
        private Panel panelEmployes;
        private ProgressBar progressBar1;
        private Label lblChargementEmployes;
        private GroupBox gpActions;
        private Label lblRechercheEmployes;
        private RichTextBox rtbRechercheEmployes;
        private Button btnAjouterEmployes;
        private Button btnSupprimerEmployes;
        private Button btnRafraichirEmployes;
        private Button btnRafraichirProjetsUnEmploye;
        private Button btnRafraichirEmployesParProjets;
        private Button btnRafraichirEmployesParDepartement;
        private GroupBox gpEmploye;
        private Label lblIdEmploye;
        private RichTextBox rtbIdEmploye;
        private Label lblPrenom;
        private RichTextBox rtbPrenom;
        private Label lblNom;
        private RichTextBox rtbNom;
        private Label lblDateEmbauche;
        private DateTimePicker dtpDateEmbauche;
        private Label lblDateFinEmploi;
        private DateTimePicker dtpDateFinEmploi;
        private Label lblDepartementEmploye;
        private ComboBox cboDepartementEmploye;
        private Label lblSalaire;
        private NumericUpDown nudSalaire;
        private Button btnModifierEmployes;
        private Button btnEffacerEmployes;
        private Label lblTitrePage;
        private Button btnAllerAuPremierBloc;
        private Button btnPrecedentDixMille;
        private Button btnPrecedentUn;
        private Button btnSuivantUn;
        private Button btnSuivantDixMille;
        private Button btnAllerAuDernierBloc;
        private DataGridView dgvEmployes;
        private Label lblNbEmployes;
        private Panel panelEmployesParProjets;
        private Label lblTitreEmployesParProjets;
        private GroupBox gpSelectionProjet;
        private Label lblChoixProjet;
        private ComboBox cboFiltreProjet;
        private DataGridView dgvEmployesAssignes;
        private Label lblNbEmployesAssignes;
        private Button btnAllerAuPremierBlocEmployesAssignes;
        private Button btnPrecedentDixMilleEmployesAssignes;
        private Button btnPrecedentUnEmployesAssignes;
        private Button btnSuivantUnEmployesAssignes;
        private Button btnSuivantDixMilleEmployesAssignes;
        private Button btnAllerAuDernierBlocEmployesAssignes;
        private Panel panelEmployesParDepartement;
        private Label lblTitreEmployesParDepartement;
        private GroupBox gpSelectionDepartement;
        private Label lblChoixDepartement;
        private ComboBox cboFiltreDepartement;
        private DataGridView dgvEmployesDuDepartement;
        private Label lblNbEmployesDuDepartement;
        private Button btnAllerAuPremierBlocEmployesDuDepartement;
        private Button btnPrecedentDixMilleEmployesDuDepartement;
        private Button btnPrecedentUnEmployesDuDepartement;
        private Button btnSuivantUnEmployesDuDepartement;
        private Button btnSuivantDixMilleEmployesDuDepartement;
        private Button btnAllerAuDernierBlocEmployesDuDepartement;
        private Panel panelEmployesProjets;
        private ProgressBar progressBarEmployesProjets;
        private Label lblChargementEmployesProjets;
        private GroupBox gpActionsEmployesProjets;
        private Label lblRechercheEmployesProjets;
        private RichTextBox rtbRechercheEmployesProjets;
        private Button btnRafraichirEmployesProjets;
        private GroupBox gpEmployeProjet;
        private Label lblEmployeAffectation;
        private ComboBox cboEmployeAffectation;
        private Label lblProjetAffectation;
        private ComboBox cboProjetAffectation;
        private Label lblRoleAffectation;
        private ComboBox cboRoleAffectation;
        private Label lblTitreEmployesProjets;
        private Button btnAllerAuPremierBlocEmployesProjets;
        private Button btnPrecedentDixMilleEmployesProjets;
        private Button btnPrecedentUnEmployesProjets;
        private Button btnSuivantUnEmployesProjets;
        private Button btnSuivantDixMilleEmployesProjets;
        private Button btnAllerAuDernierBlocEmployesProjets;
        private DataGridView dgvEmployesProjets;
        private Label lblNbEmployesProjets;
        private Panel panelProjets;
        private ProgressBar progressBarProjets;
        private Label lblChargementProjets;
        private GroupBox gpActionsProjets;
        private Label lblRechercheProjets;
        private RichTextBox rtbRechercheProjets;
        private Button btnAjouterProjets;
        private Button btnSupprimerProjets;
        private Button btnRafraichirProjets;
        private GroupBox gpProjet;
        private Label lblIdProjet;
        private RichTextBox rtbIdProjet;
        private Label lblNomProjet;
        private RichTextBox rtbNomProjet;
        private Label lblDateDebutProjet;
        private DateTimePicker dtpDateDebutProjet;
        private Label lblDateFinProjet;
        private DateTimePicker dtpDateFinProjet;
        private Button btnModifierProjets;
        private Button btnEffacerProjets;
        private Label lblTitreProjets;
        private Button btnAllerAuPremierBlocProjets;
        private Button btnPrecedentDixMilleProjets;
        private Button btnPrecedentUnProjets;
        private Button btnSuivantUnProjets;
        private Button btnSuivantDixMilleProjets;
        private Button btnAllerAuDernierBlocProjets;
        private DataGridView dgvProjets;
        private Label lblNbProjets;
        private Panel panelDepartements;
        private ProgressBar progressBarDepartements;
        private Label lblChargementDepartements;
        private GroupBox gpActionsDepartements;
        private Label lblRechercheDepartements;
        private RichTextBox rtbRechercheDepartements;
        private Button btnAjouterDepartements;
        private Button btnSupprimerDepartements;
        private Button btnRafraichirDepartements;
        private GroupBox gpDepartement;
        private Label lblIdDepartement;
        private RichTextBox rtbIdDepartement;
        private Label lblNomDepartement;
        private RichTextBox rtbNomDepartement;
        private Button btnModifierDepartements;
        private Button btnEffacerDepartements;
        private Label lblTitreDepartements;
        private Button btnAllerAuPremierBlocDepartements;
        private Button btnPrecedentDixMilleDepartements;
        private Button btnPrecedentUnDepartements;
        private Button btnSuivantUnDepartements;
        private Button btnSuivantDixMilleDepartements;
        private Button btnAllerAuDernierBlocDepartements;
        private DataGridView dgvDepartements;
        private Label lblNbDepartements;
        private Panel panelProjetsUnEmploye;
        private Label lblTitreProjetsUnEmploye;
        private GroupBox gpSelectionEmploye;
        private Label lblChoixEmploye;
        private ComboBox cboFiltreEmploye;
        private DataGridView dgvProjetsAssignes;
        private Label lblNbProjetsAssignes;
        private Button btnAllerAuPremierBlocProjetsAssignes;
        private Button btnPrecedentDixMilleProjetsAssignes;
        private Button btnPrecedentUnProjetsAssignes;
        private Button btnSuivantUnProjetsAssignes;
        private Button btnSuivantDixMilleProjetsAssignes;
        private Button btnAllerAuDernierBlocProjetsAssignes;
        private Panel panelRoles;
        private ProgressBar progressBarRoles;
        private Label lblChargementRoles;
        private GroupBox gpActionsRoles;
        private Label lblRechercheRoles;
        private RichTextBox rtbRechercheRoles;
        private Button btnAjouterRoles;
        private Button btnSupprimerRoles;
        private Button btnRafraichirRoles;
        private GroupBox gpRole;
        private Label lblIdRole;
        private RichTextBox rtbIdRole;
        private Label lblNomRole;
        private RichTextBox rtbNomRole;
        private Button btnModifierRoles;
        private Button btnEffacerRoles;
        private Label lblTitreRoles;
        private Button btnAllerAuPremierBlocRoles;
        private Button btnPrecedentDixMilleRoles;
        private Button btnPrecedentUnRoles;
        private Button btnSuivantUnRoles;
        private Button btnSuivantDixMilleRoles;
        private Button btnAllerAuDernierBlocRoles;
        private DataGridView dgvRoles;
        private Label lblNbRoles;
        private GroupBox gpEmployeSelectionneProjet;
        private Label lblIdEmployeSelProjet;
        private RichTextBox rtbIdEmployeSelProjet;
        private Label lblPrenomEmployeSelProjet;
        private RichTextBox rtbPrenomEmployeSelProjet;
        private Label lblNomEmployeSelProjet;
        private RichTextBox rtbNomEmployeSelProjet;
        private Label lblRoleEmployeProjet;
        private ComboBox cboRoleEmployeProjet;
        private GroupBox gpAssignerEmploye;
        private Label lblEmployeDisponible;
        private ComboBox cboEmployesDisponibles;
        private Label lblRoleAssignationEmploye;
        private ComboBox cboRoleAssignationEmploye;
        private Button btnAssignerEmploye;
        private Label lblChargementEmployesParProjets;
        private ProgressBar progressBarEmployesParProjets;
        private GroupBox gpProjetSelectionne;
        private Label lblIdProjetSel;
        private RichTextBox rtbIdProjetSel;
        private Label lblNomProjetSel;
        private RichTextBox rtbNomProjetSel;
        private Label lblRoleProjetEmploye;
        private ComboBox cboRoleProjetEmploye;
        private GroupBox gpAssignerProjet;
        private Label lblProjetDisponible;
        private ComboBox cboProjetsDisponibles;
        private Label lblRoleAssignationProjet;
        private ComboBox cboRoleAssignationProjet;
        private Button btnAssignerProjet;
        private Label lblChargementProjetsUnEmploye;
        private ProgressBar progressBarProjetsUnEmploye;
        private GroupBox gpEmployeSelectionneDep;
        private Label lblIdEmployeSelDep;
        private RichTextBox rtbIdEmployeSelDep;
        private Label lblPrenomEmployeSelDep;
        private RichTextBox rtbPrenomEmployeSelDep;
        private Label lblNomEmployeSelDep;
        private RichTextBox rtbNomEmployeSelDep;
        private Label lblDepartementEmployeSelDep;
        private RichTextBox rtbDepartementEmployeSelDep;
        private Label lblDepartementCible;
        private ComboBox cboDepartementCible;
        private Button btnDeplacer;
        private Label lblChargementEmployesParDepartement;
        private ProgressBar progressBarEmployesParDepartement;
        private Button btnEnregistrerModificationsEmployes;
        private Button btnEnregistrerModificationsDepartements;
        private Button btnEnregistrerModificationsProjets;
        private Button btnEnregistrerModificationsRoles;
        private Button btnEnregistrerModificationsEmployesProjets;
        private Button btnEnregistrerModificationsEmployesParDepartement;
        private Button btnEffacerEmployeSelDep;
        private Button btnEnregistrerModificationsEmployesParProjets;
        private Button btnEffacerAssignationEmploye;
        private Button btnEnregistrerModificationsProjetsUnEmploye;
        private Button btnEffacerAssignationProjet;
        private Button btnRetirerEmployeDepartement;
        private Button btnRetirerEmploye;
        private Button btnModifierRoleEmploye;
        private Button btnRetirerProjet;
        private Button btnModifierRoleProjet;
        private Button btnAjouterEmployesProjets;
        private Button btnSupprimerEmployesProjets;
        private Button btnModifierRoleEmployesProjets;
        private Button btnEffacerEmployesProjets;
        private Button btnEffacerEmployeSelProjet;
        private Button btnEffacerProjetSel;
        private Panel panelEnTete;
        private Label lblTitreApplication;
        private DataGridViewTextBoxColumn idEmploye;
        private DataGridViewTextBoxColumn prenomEmploye;
        private DataGridViewTextBoxColumn nomEmploye;
        private DataGridViewTextBoxColumn dateEmbauche;
        private DataGridViewTextBoxColumn dateFinEmploi;
        private DataGridViewTextBoxColumn idDepartement;
        private DataGridViewTextBoxColumn salaire;
        private DataGridViewTextBoxColumn colEmpAssId;
        private DataGridViewTextBoxColumn colEmpAssPrenom;
        private DataGridViewTextBoxColumn colEmpAssNom;
        private DataGridViewTextBoxColumn colEmpAssRole;
        private DataGridViewTextBoxColumn colEmpDepId;
        private DataGridViewTextBoxColumn colEmpDepPrenom;
        private DataGridViewTextBoxColumn colEmpDepNom;
        private DataGridViewTextBoxColumn colEmpDepDateEmbauche;
        private DataGridViewTextBoxColumn colEmpDepDateFinEmploi;
        private DataGridViewTextBoxColumn colEmpDepSalaire;
        private DataGridViewTextBoxColumn colEmployesProjetsIdEmploye;
        private DataGridViewTextBoxColumn colEmployesProjetsIdProjet;
        private DataGridViewTextBoxColumn colEmployesProjetsIdRole;
        private DataGridViewTextBoxColumn colProjetsId;
        private DataGridViewTextBoxColumn colProjetsNom;
        private DataGridViewTextBoxColumn colProjetsDateDebut;
        private DataGridViewTextBoxColumn colProjetsDateFin;
        private DataGridViewTextBoxColumn colDepartementsId;
        private DataGridViewTextBoxColumn colDepartementsNom;
        private DataGridViewTextBoxColumn colProjAssId;
        private DataGridViewTextBoxColumn colProjAssNom;
        private DataGridViewTextBoxColumn colProjAssDateDebut;
        private DataGridViewTextBoxColumn colProjAssDateFin;
        private DataGridViewTextBoxColumn colProjAssRole;
        private DataGridViewTextBoxColumn colRolesId;
        private DataGridViewTextBoxColumn colRolesNom;
        private Panel panel1;
        private Label label1;
    }
}
