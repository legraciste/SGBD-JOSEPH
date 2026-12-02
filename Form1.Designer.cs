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
            panelMenu = new Panel();
            btnEmployes = new Button();
            lblMenu = new Label();
            btnEmployesProjets = new Button();
            btnProjetsEmploye = new Button();
            btnEmployesParProjet = new Button();
            btnEmployesParDepartement = new Button();
            btnProjets = new Button();
            btnDepartements = new Button();
            panelContenu = new Panel();
            panelProjetsUnEmploye = new Panel();
            label1 = new Label();
            panelDepartements = new Panel();
            panelProjets = new Panel();
            panelEmployesProjets = new Panel();
            panelEmployesParDepartement = new Panel();
            panelEmployesParProjets = new Panel();
            panelEmployes = new Panel();
            panelEnTete = new Panel();
            lblTitreApplication = new Label();
            panelMenu.SuspendLayout();
            panelContenu.SuspendLayout();
            panelEnTete.SuspendLayout();
            SuspendLayout();
            // 
            // panelMenu
            // 
            panelMenu.BackColor = SystemColors.ControlDarkDark;
            panelMenu.Controls.Add(btnEmployes);
            panelMenu.Controls.Add(lblMenu);
            panelMenu.Controls.Add(btnEmployesProjets);
            panelMenu.Controls.Add(btnProjetsEmploye);
            panelMenu.Controls.Add(btnEmployesParProjet);
            panelMenu.Controls.Add(btnEmployesParDepartement);
            panelMenu.Controls.Add(btnProjets);
            panelMenu.Controls.Add(btnDepartements);
            panelMenu.Dock = DockStyle.Left;
            panelMenu.Location = new Point(0, 0);
            panelMenu.Name = "panelMenu";
            panelMenu.Size = new Size(300, 869);
            panelMenu.TabIndex = 0;
            // 
            // btnEmployes
            // 
            btnEmployes.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEmployes.ForeColor = SystemColors.ControlDarkDark;
            btnEmployes.Location = new Point(29, 219);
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
            lblMenu.TabIndex = 4;
            lblMenu.Text = "Menu";
            // 
            // btnEmployesProjets
            // 
            btnEmployesProjets.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEmployesProjets.ForeColor = SystemColors.ControlDarkDark;
            btnEmployesProjets.Location = new Point(29, 495);
            btnEmployesProjets.Name = "btnEmployesProjets";
            btnEmployesProjets.Size = new Size(239, 48);
            btnEmployesProjets.TabIndex = 8;
            btnEmployesProjets.Text = "Employés_Projets";
            btnEmployesProjets.UseVisualStyleBackColor = true;
            btnEmployesProjets.Click += btnEmployesProjets_Click;
            // 
            // btnProjetsEmploye
            // 
            btnProjetsEmploye.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnProjetsEmploye.ForeColor = SystemColors.ControlDarkDark;
            btnProjetsEmploye.Location = new Point(29, 768);
            btnProjetsEmploye.Name = "btnProjetsEmploye";
            btnProjetsEmploye.Size = new Size(239, 48);
            btnProjetsEmploye.TabIndex = 7;
            btnProjetsEmploye.Text = "Projets d'un employé";
            btnProjetsEmploye.UseVisualStyleBackColor = true;
            btnProjetsEmploye.Click += btnProjetsEmploye_Click;
            // 
            // btnEmployesParProjet
            // 
            btnEmployesParProjet.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEmployesParProjet.ForeColor = SystemColors.ControlDarkDark;
            btnEmployesParProjet.Location = new Point(29, 676);
            btnEmployesParProjet.Name = "btnEmployesParProjet";
            btnEmployesParProjet.Size = new Size(239, 48);
            btnEmployesParProjet.TabIndex = 5;
            btnEmployesParProjet.Text = "Employes par projets";
            btnEmployesParProjet.UseVisualStyleBackColor = true;
            btnEmployesParProjet.Click += btnEmployesParProjet_Click;
            // 
            // btnEmployesParDepartement
            // 
            btnEmployesParDepartement.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEmployesParDepartement.ForeColor = SystemColors.ControlDarkDark;
            btnEmployesParDepartement.Location = new Point(29, 586);
            btnEmployesParDepartement.Name = "btnEmployesParDepartement";
            btnEmployesParDepartement.Size = new Size(239, 48);
            btnEmployesParDepartement.TabIndex = 3;
            btnEmployesParDepartement.Text = "Employés par Départements";
            btnEmployesParDepartement.UseVisualStyleBackColor = true;
            btnEmployesParDepartement.Click += btnEmployesParDepartement_Click;
            // 
            // btnProjets
            // 
            btnProjets.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnProjets.ForeColor = SystemColors.ControlDarkDark;
            btnProjets.Location = new Point(29, 405);
            btnProjets.Name = "btnProjets";
            btnProjets.Size = new Size(239, 48);
            btnProjets.TabIndex = 2;
            btnProjets.Text = "Projets";
            btnProjets.UseVisualStyleBackColor = true;
            btnProjets.Click += btnProjets_Click;
            // 
            // btnDepartements
            // 
            btnDepartements.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDepartements.ForeColor = SystemColors.ControlDarkDark;
            btnDepartements.Location = new Point(29, 313);
            btnDepartements.Name = "btnDepartements";
            btnDepartements.Size = new Size(239, 48);
            btnDepartements.TabIndex = 1;
            btnDepartements.Text = "Départements";
            btnDepartements.UseVisualStyleBackColor = true;
            btnDepartements.Click += btnDepartements_Click;
            // 
            // panelContenu
            // 
            panelContenu.BackColor = SystemColors.ControlLightLight;
            panelContenu.BorderStyle = BorderStyle.Fixed3D;
            panelContenu.Controls.Add(label1);
            panelContenu.Controls.Add(panelProjetsUnEmploye);
            panelContenu.Controls.Add(panelDepartements);
            panelContenu.Controls.Add(panelProjets);
            panelContenu.Controls.Add(panelEmployesProjets);
            panelContenu.Controls.Add(panelEmployesParDepartement);
            panelContenu.Controls.Add(panelEmployesParProjets);
            panelContenu.Controls.Add(panelEmployes);
            panelContenu.Dock = DockStyle.Fill;
            panelContenu.Location = new Point(300, 0);
            panelContenu.Name = "panelContenu";
            panelContenu.Size = new Size(1046, 869);
            panelContenu.TabIndex = 1;
            // 
            // panelProjetsUnEmploye
            // 
            panelProjetsUnEmploye.BackColor = SystemColors.InactiveCaption;
            panelProjetsUnEmploye.Dock = DockStyle.Fill;
            panelProjetsUnEmploye.ForeColor = SystemColors.ControlLightLight;
            panelProjetsUnEmploye.Location = new Point(0, 0);
            panelProjetsUnEmploye.Name = "panelProjetsUnEmploye";
            panelProjetsUnEmploye.Size = new Size(1042, 865);
            panelProjetsUnEmploye.TabIndex = 1;
            panelProjetsUnEmploye.Visible = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ControlDarkDark;
            label1.Location = new Point(367, 312);
            label1.Name = "label1";
            label1.Size = new Size(78, 32);
            label1.TabIndex = 0;
            label1.Text = "label1";
            // 
            // panelDepartements
            // 
            panelDepartements.BackColor = SystemColors.ActiveCaptionText;
            panelDepartements.Dock = DockStyle.Fill;
            panelDepartements.Location = new Point(0, 0);
            panelDepartements.Name = "panelDepartements";
            panelDepartements.Size = new Size(1042, 865);
            panelDepartements.TabIndex = 1;
            panelDepartements.Visible = false;
            // 
            // panelProjets
            // 
            panelProjets.BackColor = SystemColors.Highlight;
            panelProjets.Dock = DockStyle.Fill;
            panelProjets.Location = new Point(0, 0);
            panelProjets.Name = "panelProjets";
            panelProjets.Size = new Size(1042, 865);
            panelProjets.TabIndex = 1;
            panelProjets.Visible = false;
            // 
            // panelEmployesProjets
            // 
            panelEmployesProjets.BackColor = SystemColors.Info;
            panelEmployesProjets.Dock = DockStyle.Fill;
            panelEmployesProjets.Location = new Point(0, 0);
            panelEmployesProjets.Name = "panelEmployesProjets";
            panelEmployesProjets.Size = new Size(1042, 865);
            panelEmployesProjets.TabIndex = 1;
            panelEmployesProjets.Visible = false;
            // 
            // panelEmployesParDepartement
            // 
            panelEmployesParDepartement.BackColor = SystemColors.AppWorkspace;
            panelEmployesParDepartement.Dock = DockStyle.Fill;
            panelEmployesParDepartement.Location = new Point(0, 0);
            panelEmployesParDepartement.Name = "panelEmployesParDepartement";
            panelEmployesParDepartement.Size = new Size(1042, 865);
            panelEmployesParDepartement.TabIndex = 1;
            panelEmployesParDepartement.Visible = false;
            // 
            // panelEmployesParProjets
            // 
            panelEmployesParProjets.BackColor = SystemColors.GradientInactiveCaption;
            panelEmployesParProjets.ForeColor = SystemColors.ControlText;
            panelEmployesParProjets.Location = new Point(0, 0);
            panelEmployesParProjets.Name = "panelEmployesParProjets";
            panelEmployesParProjets.Size = new Size(1046, 869);
            panelEmployesParProjets.TabIndex = 1;
            panelEmployesParProjets.Visible = false;
            // 
            // panelEmployes
            // 
            panelEmployes.BackColor = SystemColors.ActiveCaption;
            panelEmployes.Dock = DockStyle.Fill;
            panelEmployes.Location = new Point(0, 0);
            panelEmployes.Name = "panelEmployes";
            panelEmployes.Size = new Size(1042, 865);
            panelEmployes.TabIndex = 0;
            panelEmployes.Visible = false;
            // 
            // panelEnTete
            // 
            panelEnTete.BackColor = SystemColors.ControlDarkDark;
            panelEnTete.Controls.Add(lblTitreApplication);
            panelEnTete.Dock = DockStyle.Top;
            panelEnTete.Location = new Point(300, 0);
            panelEnTete.Name = "panelEnTete";
            panelEnTete.Size = new Size(1046, 112);
            panelEnTete.TabIndex = 2;
            // 
            // lblTitreApplication
            // 
            lblTitreApplication.AutoSize = true;
            lblTitreApplication.BackColor = SystemColors.ControlDarkDark;
            lblTitreApplication.BorderStyle = BorderStyle.Fixed3D;
            lblTitreApplication.Font = new Font("Goudy Stout", 21.75F);
            lblTitreApplication.ForeColor = SystemColors.ControlLightLight;
            lblTitreApplication.Location = new Point(0, 36);
            lblTitreApplication.Name = "lblTitreApplication";
            lblTitreApplication.Size = new Size(401, 42);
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
            Text = "Form1";
            panelMenu.ResumeLayout(false);
            panelMenu.PerformLayout();
            panelContenu.ResumeLayout(false);
            panelContenu.PerformLayout();
            panelEnTete.ResumeLayout(false);
            panelEnTete.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelMenu;
        private Panel panelContenu;
        private Label lblMenu;
        private Button btnEmployes;
        private Button btnDepartements;
        private Button btnProjets;
        private Button btnEmployesParDepartement;
        private Button btnEmployesParProjet;
        private Button btnProjetsEmploye;
        private Panel panelEnTete;
        private Button btnEmployesProjets;
        private Label lblTitreApplication;
        private Panel panelEmployes;
        private Panel panelEmployesParProjets;
        private Panel panelEmployesParDepartement;
        private Panel panelEmployesProjets;
        private Panel panelProjets;
        private Panel panelDepartements;
        private Panel panelProjetsUnEmploye;
        private Label label1;
    }
}
