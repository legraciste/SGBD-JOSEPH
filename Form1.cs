namespace SGBDJOSEPH
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            panelControlesCommuns.Visible = false;
		}

        public void AfficherPanel(Panel panel)
        {
			panelControlesCommuns.Visible = true;

			panelDepartements.Visible = false;
            panelEmployes.Visible = false;
            panelEmployesParDepartement.Visible = false;
            panelEmployesParProjets.Visible = false;
            panelEmployesProjets.Visible = false;
            panelProjets.Visible = false;
            panelProjetsUnEmploye.Visible = false;

            panel.Visible = true;
            panel.BringToFront();

            dgvDonneesRecuperees.BringToFront();
		}

        private void btnEmployes_Click(object sender, EventArgs e)
        {
            AfficherPanel(panelEmployes);
        }

        private void btnDepartements_Click(object sender, EventArgs e)
        {
            AfficherPanel(panelDepartements);
        }

        private void btnProjets_Click(object sender, EventArgs e)
        {
            AfficherPanel(panelProjets);
        }

        private void btnEmployesProjets_Click(object sender, EventArgs e)
        {
            AfficherPanel(panelEmployesProjets);
        }

        private void btnEmployesParDepartement_Click(object sender, EventArgs e)
        {
            AfficherPanel(panelEmployesParDepartement);
        }

        private void btnEmployesParProjet_Click(object sender, EventArgs e)
        {
            AfficherPanel(panelEmployesParProjets);
        }

        private void btnProjetsEmploye_Click(object sender, EventArgs e)
        {
            AfficherPanel(panelProjetsUnEmploye);
		}
    }
}
