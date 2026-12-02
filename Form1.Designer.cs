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
            lblMenu = new Label();
            btnEmployesProjets = new Button();
            btnProjetsEmploye = new Button();
            btnEmployesParProjet = new Button();
            btnEmployesParDepartement = new Button();
            btnProjets = new Button();
            btnDepartements = new Button();
            btnEmployes = new Button();
            panelContenu = new Panel();
            panelEnTete = new Panel();
            lblTitreApplication = new Label();
            panelEmployes = new Panel();
            panelDepartements = new Panel();
            panelProjets = new Panel();
            panelEmployesProjets = new Panel();
            panelEmployesParDepartement = new Panel();
            panelEmployesParProjets = new Panel();
            panelProjetsUnEmploye = new Panel();
            panelMenu.SuspendLayout();
            panelContenu.SuspendLayout();
            panelEnTete.SuspendLayout();
            SuspendLayout();
            // 
            // panelMenu
            // 
            panelMenu.BackColor = SystemColors.ControlDarkDark;
            panelMenu.BorderStyle = BorderStyle.Fixed3D;
            panelMenu.Controls.Add(lblMenu);
            panelMenu.Controls.Add(btnEmployesProjets);
            panelMenu.Controls.Add(btnProjetsEmploye);
            panelMenu.Controls.Add(btnEmployesParProjet);
            panelMenu.Controls.Add(btnEmployesParDepartement);
            panelMenu.Controls.Add(btnProjets);
            panelMenu.Controls.Add(btnDepartements);
            panelMenu.Controls.Add(btnEmployes);
            panelMenu.Location = new Point(12, 121);
            panelMenu.Name = "panelMenu";
            panelMenu.Size = new Size(304, 714);
            panelMenu.TabIndex = 0;
            // 
            // lblMenu
            // 
            lblMenu.AutoSize = true;
            lblMenu.BorderStyle = BorderStyle.Fixed3D;
            lblMenu.Font = new Font("Goudy Stout", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMenu.ForeColor = SystemColors.ControlLightLight;
            lblMenu.Location = new Point(63, 26);
            lblMenu.Name = "lblMenu";
            lblMenu.Size = new Size(174, 42);
            lblMenu.TabIndex = 4;
            lblMenu.Text = "Menu";
            // 
            // btnEmployesProjets
            // 
            btnEmployesProjets.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEmployesProjets.ForeColor = SystemColors.ControlDarkDark;
            btnEmployesProjets.Location = new Point(29, 366);
            btnEmployesProjets.Name = "btnEmployesProjets";
            btnEmployesProjets.Size = new Size(239, 48);
            btnEmployesProjets.TabIndex = 8;
            btnEmployesProjets.Text = "Employés_Projets";
            btnEmployesProjets.UseVisualStyleBackColor = true;
            // 
            // btnProjetsEmploye
            // 
            btnProjetsEmploye.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnProjetsEmploye.ForeColor = SystemColors.ControlDarkDark;
            btnProjetsEmploye.Location = new Point(29, 626);
            btnProjetsEmploye.Name = "btnProjetsEmploye";
            btnProjetsEmploye.Size = new Size(239, 48);
            btnProjetsEmploye.TabIndex = 7;
            btnProjetsEmploye.Text = "Projets d'un employé";
            btnProjetsEmploye.UseVisualStyleBackColor = true;
            // 
            // btnEmployesParProjet
            // 
            btnEmployesParProjet.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEmployesParProjet.ForeColor = SystemColors.ControlDarkDark;
            btnEmployesParProjet.Location = new Point(29, 537);
            btnEmployesParProjet.Name = "btnEmployesParProjet";
            btnEmployesParProjet.Size = new Size(239, 48);
            btnEmployesParProjet.TabIndex = 5;
            btnEmployesParProjet.Text = "Employes par projets";
            btnEmployesParProjet.UseVisualStyleBackColor = true;
            // 
            // btnEmployesParDepartement
            // 
            btnEmployesParDepartement.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEmployesParDepartement.ForeColor = SystemColors.ControlDarkDark;
            btnEmployesParDepartement.Location = new Point(29, 451);
            btnEmployesParDepartement.Name = "btnEmployesParDepartement";
            btnEmployesParDepartement.Size = new Size(239, 48);
            btnEmployesParDepartement.TabIndex = 3;
            btnEmployesParDepartement.Text = "Employés par Départements";
            btnEmployesParDepartement.UseVisualStyleBackColor = true;
            // 
            // btnProjets
            // 
            btnProjets.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnProjets.ForeColor = SystemColors.ControlDarkDark;
            btnProjets.Location = new Point(29, 279);
            btnProjets.Name = "btnProjets";
            btnProjets.Size = new Size(239, 48);
            btnProjets.TabIndex = 2;
            btnProjets.Text = "Projets";
            btnProjets.UseVisualStyleBackColor = true;
            // 
            // btnDepartements
            // 
            btnDepartements.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDepartements.ForeColor = SystemColors.ControlDarkDark;
            btnDepartements.Location = new Point(29, 196);
            btnDepartements.Name = "btnDepartements";
            btnDepartements.Size = new Size(239, 48);
            btnDepartements.TabIndex = 1;
            btnDepartements.Text = "Départements";
            btnDepartements.UseVisualStyleBackColor = true;
            // 
            // btnEmployes
            // 
            btnEmployes.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEmployes.ForeColor = SystemColors.ControlDarkDark;
            btnEmployes.Location = new Point(29, 112);
            btnEmployes.Name = "btnEmployes";
            btnEmployes.Size = new Size(239, 48);
            btnEmployes.TabIndex = 0;
            btnEmployes.Text = "Employés";
            btnEmployes.UseVisualStyleBackColor = true;
            // 
            // panelContenu
            // 
            panelContenu.BackColor = SystemColors.ControlLightLight;
            panelContenu.BorderStyle = BorderStyle.Fixed3D;
            panelContenu.Controls.Add(panelEmployes);
            panelContenu.Location = new Point(313, 121);
            panelContenu.Name = "panelContenu";
            panelContenu.Size = new Size(1022, 714);
            panelContenu.TabIndex = 1;
            // 
            // panelEnTete
            // 
            panelEnTete.BackColor = SystemColors.ControlDarkDark;
            panelEnTete.Controls.Add(panelProjetsUnEmploye);
            panelEnTete.Controls.Add(panelEmployesParProjets);
            panelEnTete.Controls.Add(panelEmployesParDepartement);
            panelEnTete.Controls.Add(panelEmployesProjets);
            panelEnTete.Controls.Add(panelProjets);
            panelEnTete.Controls.Add(panelDepartements);
            panelEnTete.Controls.Add(lblTitreApplication);
            panelEnTete.Location = new Point(12, 12);
            panelEnTete.Name = "panelEnTete";
            panelEnTete.Size = new Size(1323, 112);
            panelEnTete.TabIndex = 2;
            // 
            // lblTitreApplication
            // 
            lblTitreApplication.AutoSize = true;
            lblTitreApplication.BackColor = SystemColors.ControlDarkDark;
            lblTitreApplication.BorderStyle = BorderStyle.Fixed3D;
            lblTitreApplication.Font = new Font("Goudy Stout", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitreApplication.ForeColor = SystemColors.ControlLightLight;
            lblTitreApplication.Location = new Point(20, 31);
            lblTitreApplication.Name = "lblTitreApplication";
            lblTitreApplication.Size = new Size(443, 46);
            lblTitreApplication.TabIndex = 0;
            lblTitreApplication.Text = "SGBD - Joseph";
            // 
            // panelEmployes
            // 
            panelEmployes.BackColor = SystemColors.ActiveCaption;
            panelEmployes.Location = new Point(-2, -2);
            panelEmployes.Name = "panelEmployes";
            panelEmployes.Size = new Size(1022, 714);
            panelEmployes.TabIndex = 0;
            // 
            // panelDepartements
            // 
            panelDepartements.BackColor = SystemColors.ActiveCaptionText;
            panelDepartements.Location = new Point(301, 114);
            panelDepartements.Name = "panelDepartements";
            panelDepartements.Size = new Size(1022, 709);
            panelDepartements.TabIndex = 1;
            // 
            // panelProjets
            // 
            panelProjets.BackColor = SystemColors.Highlight;
            panelProjets.Location = new Point(304, 112);
            panelProjets.Name = "panelProjets";
            panelProjets.Size = new Size(1022, 711);
            panelProjets.TabIndex = 1;
            // 
            // panelEmployesProjets
            // 
            panelEmployesProjets.BackColor = SystemColors.Info;
            panelEmployesProjets.Location = new Point(301, 112);
            panelEmployesProjets.Name = "panelEmployesProjets";
            panelEmployesProjets.Size = new Size(1022, 711);
            panelEmployesProjets.TabIndex = 1;
            // 
            // panelEmployesParDepartement
            // 
            panelEmployesParDepartement.BackColor = SystemColors.AppWorkspace;
            panelEmployesParDepartement.Location = new Point(304, 112);
            panelEmployesParDepartement.Name = "panelEmployesParDepartement";
            panelEmployesParDepartement.Size = new Size(1022, 711);
            panelEmployesParDepartement.TabIndex = 1;
            // 
            // panelEmployesParProjets
            // 
            panelEmployesParProjets.BackColor = SystemColors.GradientInactiveCaption;
            panelEmployesParProjets.ForeColor = SystemColors.ControlText;
            panelEmployesParProjets.Location = new Point(301, 112);
            panelEmployesParProjets.Name = "panelEmployesParProjets";
            panelEmployesParProjets.Size = new Size(1022, 711);
            panelEmployesParProjets.TabIndex = 1;
            // 
            // panelProjetsUnEmploye
            // 
            panelProjetsUnEmploye.BackColor = SystemColors.ButtonFace;
            panelProjetsUnEmploye.Location = new Point(298, 112);
            panelProjetsUnEmploye.Name = "panelProjetsUnEmploye";
            panelProjetsUnEmploye.Size = new Size(1022, 711);
            panelProjetsUnEmploye.TabIndex = 1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1346, 845);
            Controls.Add(panelEnTete);
            Controls.Add(panelContenu);
            Controls.Add(panelMenu);
            Name = "Form1";
            Text = "Form1";
            panelMenu.ResumeLayout(false);
            panelMenu.PerformLayout();
            panelContenu.ResumeLayout(false);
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
    }
}
