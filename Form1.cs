using CorrigeEF;
using Microsoft.EntityFrameworkCore;

namespace SGBDJOSEPH
{
    public partial class Form1 : Form
    {
        // Page actuellement affichée (null = accueil)
        private Panel? pageActive = null;

        public Form1()
        {
            InitializeComponent();
        }

        // Démarre l'animation de la barre
        private void DebutChargement(ProgressBar barre, Label lblChargement)
        {
            barre.Style = ProgressBarStyle.Marquee;
            barre.MarqueeAnimationSpeed = 30;
            lblChargement.Text = "Chargement...";
            lblChargement.Visible = true;
        }

        // Arrête l'animation et remplit la barre
        private void FinChargement(ProgressBar barre, Label lblChargement)
        {
            barre.Style = ProgressBarStyle.Blocks;
            barre.Value = barre.Maximum;
            lblChargement.Text = "Chargement terminé";
        }

        // Navigation

        public void AfficherPanel(Panel panel)
        {
            panelDepartements.Visible = false;
            panelEmployes.Visible = false;
            panelEmployesParDepartement.Visible = false;
            panelEmployesParProjets.Visible = false;
            panelEmployesProjets.Visible = false;
            panelProjets.Visible = false;
            panelProjetsUnEmploye.Visible = false;
            panelRoles.Visible = false;

            panel.Visible = true;
            panel.BringToFront();
            pageActive = panel;
        }

        // Déplace la sélection de la grille affichée d'une ligne vers le haut ou le bas
        private void SelectionnerLigne(int deplacement)
        {
            DataGridView? grille = GrilleActive();
            if (grille == null || grille.CurrentRow == null)
                return;

            int ligne = grille.CurrentRow.Index + deplacement;

            // Déjà sur la première ou la dernière ligne : on ne bouge pas
            if (ligne < 0 || ligne >= grille.Rows.Count)
                return;

            grille.CurrentCell = grille.Rows[ligne].Cells[0];
        }

        // Grille de la page affichée
        private DataGridView? GrilleActive()
        {
            if (pageActive == panelEmployes) return dgvEmployes;
            if (pageActive == panelDepartements) return dgvDepartements;
            if (pageActive == panelProjets) return dgvProjets;
            if (pageActive == panelRoles) return dgvRoles;
            if (pageActive == panelEmployesProjets) return dgvEmployesProjets;
            if (pageActive == panelEmployesParDepartement) return dgvEmployesDuDepartement;
            if (pageActive == panelEmployesParProjets) return dgvEmployesAssignes;
            if (pageActive == panelProjetsUnEmploye) return dgvProjetsAssignes;
            return null;
        }

        private async void btnEmployes_Click(object sender, EventArgs e)
        {
            AfficherPanel(panelEmployes);
            DebutChargement(progressBar1, lblChargementEmployes);

            try
            {
                using (var context = new PostgreSQLDbContext())
                {
                    var employes = await context.Employes.ToListAsync();

                    dgvEmployes.AutoGenerateColumns = false;
                    dgvEmployes.DataSource = employes;

                    lblNbEmployes.Text = "Nombre d'employés : " + employes.Count;
                }
            }
            finally
            {
                FinChargement(progressBar1, lblChargementEmployes);
            }
        }

        private async void btnDepartements_Click(object sender, EventArgs e)
        {
            AfficherPanel(panelDepartements);

            DebutChargement(progressBarDepartements, lblChargementDepartements);

            try
            {
                using (var context = new PostgreSQLDbContext())
                {
                    var departements = await context.Set<Departement>()
                        .OrderBy(d => d.idDepartement)
                        .ToListAsync();

                    dgvDepartements.AutoGenerateColumns = false;
                    dgvDepartements.DataSource = departements;

                    lblNbDepartements.Text = "Nombre de départements : " + departements.Count;
                }
            }
            finally
            {
                FinChargement(progressBarDepartements, lblChargementDepartements);
            }
        }

        private async void btnProjets_Click(object sender, EventArgs e)
        {
            AfficherPanel(panelProjets);

            DebutChargement(progressBarProjets, lblChargementProjets);

            try
            {
                using (var context = new PostgreSQLDbContext())
                {
                    var projets = await context.Projets
                        .OrderBy(p => p.idProjet)
                        .ToListAsync();

                    dgvProjets.AutoGenerateColumns = false;
                    dgvProjets.DataSource = projets;

                    lblNbProjets.Text = "Nombre de projets : " + projets.Count;
                }
            }
            finally
            {
                FinChargement(progressBarProjets, lblChargementProjets);
            }
        }

        private async void btnRoles_Click(object sender, EventArgs e)
        {
            AfficherPanel(panelRoles);

            DebutChargement(progressBarRoles, lblChargementRoles);

            try
            {
                using (var context = new PostgreSQLDbContext())
                {
                    var roles = await context.Roles
                        .OrderBy(r => r.idRole)
                        .ToListAsync();

                    dgvRoles.AutoGenerateColumns = false;
                    dgvRoles.DataSource = roles;

                    lblNbRoles.Text = "Nombre de rôles : " + roles.Count;
                }
            }
            finally
            {
                FinChargement(progressBarRoles, lblChargementRoles);
            }
        }

        private async void btnEmployesProjets_Click(object sender, EventArgs e)
        {
            AfficherPanel(panelEmployesProjets);

            DebutChargement(progressBarEmployesProjets, lblChargementEmployesProjets);

            try
            {
                using (var context = new PostgreSQLDbContext())
                {
                    var affectations = await context.EmployesProjets
                        .OrderBy(ep => ep.idEmploye)
                        .ThenBy(ep => ep.idProjet)
                        .ToListAsync();

                    dgvEmployesProjets.AutoGenerateColumns = false;
                    dgvEmployesProjets.DataSource = affectations;

                    lblNbEmployesProjets.Text = "Nombre d'affectations : " + affectations.Count;
                }
            }
            finally
            {
                FinChargement(progressBarEmployesProjets, lblChargementEmployesProjets);
            }
        }

        private async void btnEmployesParDepartement_Click(object sender, EventArgs e)
        {
            AfficherPanel(panelEmployesParDepartement);

            DebutChargement(progressBarEmployesParDepartement, lblChargementEmployesParDepartement);

            try
            {
                using (var context = new PostgreSQLDbContext())
                {
                    var departements = await context.Departements
                        .OrderBy(d => d.nomDepartement)
                        .ToListAsync();

                    // Deux listes séparées : sinon les deux ComboBox changent de sélection ensemble
                    cboDepartementCible.DisplayMember = "nomDepartement";
                    cboDepartementCible.ValueMember = "idDepartement";
                    cboDepartementCible.DataSource = departements.ToList();

                    // Le choix dans cette liste déclenche l'affichage des employés
                    cboFiltreDepartement.DisplayMember = "nomDepartement";
                    cboFiltreDepartement.ValueMember = "idDepartement";
                    cboFiltreDepartement.DataSource = departements.ToList();

                    // Aucun choix au départ : les employés se chargent quand l'utilisateur choisit un département
                    cboDepartementCible.SelectedIndex = -1;
                    cboFiltreDepartement.SelectedIndex = -1;
                    dgvEmployesDuDepartement.DataSource = null;
                    lblNbEmployesDuDepartement.Text = "Choisissez un département";
                }
            }
            finally
            {
                FinChargement(progressBarEmployesParDepartement, lblChargementEmployesParDepartement);
            }
        }

        private async void btnEmployesParProjet_Click(object sender, EventArgs e)
        {
            AfficherPanel(panelEmployesParProjets);

            DebutChargement(progressBarEmployesParProjets, lblChargementEmployesParProjets);

            try
            {
                using (var context = new PostgreSQLDbContext())
                {
                    cboRoleEmployeProjet.DisplayMember = "nomRole";
                    cboRoleEmployeProjet.ValueMember = "idRole";
                    cboRoleEmployeProjet.DataSource = await context.Roles
                        .OrderBy(r => r.nomRole)
                        .ToListAsync();

                    cboFiltreProjet.DisplayMember = "nomProjet";
                    cboFiltreProjet.ValueMember = "idProjet";
                    cboFiltreProjet.DataSource = await context.Projets
                        .OrderBy(p => p.nomProjet)
                        .ToListAsync();

                    // Aucun choix au départ : les employés se chargent quand l'utilisateur choisit un projet
                    cboRoleEmployeProjet.SelectedIndex = -1;
                    cboFiltreProjet.SelectedIndex = -1;
                    dgvEmployesAssignes.DataSource = null;
                    lblNbEmployesAssignes.Text = "Choisissez un projet";
                }
            }
            finally
            {
                FinChargement(progressBarEmployesParProjets, lblChargementEmployesParProjets);
            }
        }

        private async void btnProjetsEmploye_Click(object sender, EventArgs e)
        {
            AfficherPanel(panelProjetsUnEmploye);

            DebutChargement(progressBarProjetsUnEmploye, lblChargementProjetsUnEmploye);

            try
            {
                using (var context = new PostgreSQLDbContext())
                {
                    cboRoleProjetEmploye.DisplayMember = "nomRole";
                    cboRoleProjetEmploye.ValueMember = "idRole";
                    cboRoleProjetEmploye.DataSource = await context.Roles
                        .OrderBy(r => r.nomRole)
                        .ToListAsync();

                    cboFiltreEmploye.DisplayMember = "nomComplet";
                    cboFiltreEmploye.ValueMember = "idEmploye";
                    cboFiltreEmploye.DataSource = await context.Employes
                        .OrderBy(emp => emp.nom)
                        .ThenBy(emp => emp.prenom)
                        .Take(50)
                        .Select(emp => new { emp.idEmploye, nomComplet = emp.prenom + " " + emp.nom })
                        .ToListAsync();

                    // Aucun choix au départ : les projets se chargent quand l'utilisateur choisit un employé
                    cboRoleProjetEmploye.SelectedIndex = -1;
                    cboFiltreEmploye.SelectedIndex = -1;
                    dgvProjetsAssignes.DataSource = null;
                    lblNbProjetsAssignes.Text = "Choisissez un employé";
                }
            }
            finally
            {
                FinChargement(progressBarProjetsUnEmploye, lblChargementProjetsUnEmploye);
            }
        }

        // Pages de tables (Employés, Départements, Projets, Employés_Projets)
        // Les boutons des 4 pages partagent ces méthodes : on regarde pageActive.

        private void txtRecherche_TextChanged(object sender, EventArgs e)
        {
            string texte = ((RichTextBox)sender).Text;
            // TODO : filtrer la grille de pageActive avec "texte"
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            if (pageActive == panelRoles)
            {
                // TODO : vider gpRole
            }

            if (pageActive == panelEmployes)
            {
                // TODO : vider gpEmploye pour un nouvel employé
            }
            else if (pageActive == panelDepartements)
            {
                // TODO : vider gpDepartement
            }
            else if (pageActive == panelProjets)
            {
                // TODO : vider gpProjet
            }
            else if (pageActive == panelEmployesProjets)
            {
                // Nouvelle affectation : on peut choisir l'employé et le projet
                cboEmployeAffectation.Enabled = true;
                cboProjetAffectation.Enabled = true;
                // TODO : vider gpEmployeProjet
            }
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            var reponse = MessageBox.Show("Supprimer l'enregistrement sélectionné ?", "Confirmation",
                                          MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (reponse != DialogResult.Yes)
                return;

            if (pageActive == panelRoles)
            {
                // TODO : supprimer le rôle sélectionné dans dgvRoles
                // (refusé par la base s'il est encore utilisé dans employes_projets)
            }

            if (pageActive == panelEmployes)
            {
                // TODO : supprimer l'employé sélectionné dans dgvDonneesRecuperees
            }
            else if (pageActive == panelDepartements)
            {
                // TODO : supprimer le département sélectionné dans dgvDepartements
            }
            else if (pageActive == panelProjets)
            {
                // TODO : supprimer le projet sélectionné dans dgvProjets
            }
            else if (pageActive == panelEmployesProjets)
            {
                // TODO : supprimer l'affectation sélectionnée dans dgvEmployesProjets
            }
        }

        private void btnRafraichir_Click(object sender, EventArgs e)
        {
            // TODO : recharger la table de pageActive
        }

        private void dgvTable_SelectionChanged(object sender, EventArgs e)
        {
            var grille = (DataGridView)sender;
            if (grille.CurrentRow == null)
                return;

            // TODO : remplir la fiche de pageActive avec grille.CurrentRow

            if (pageActive == panelEmployesProjets)
            {
                // La clé de employes_projets est (id_employe, id_projet) :
                // pour une affectation existante, seul le rôle peut être modifié.
                cboEmployeAffectation.Enabled = false;
                cboProjetAffectation.Enabled = false;
            }
        }

        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            if (pageActive == panelRoles)
            {
                // TODO : ajouter ou modifier un rôle
            }

            if (pageActive == panelEmployes)
            {
                // TODO : ajouter ou modifier un employé (rtbPrenom, rtbNom, ...)
            }
            else if (pageActive == panelDepartements)
            {
                // TODO : ajouter ou modifier un département
            }
            else if (pageActive == panelProjets)
            {
                // TODO : ajouter ou modifier un projet
            }
            else if (pageActive == panelEmployesProjets)
            {
                if (cboEmployeAffectation.Enabled)
                {
                    // Ajout : un employé ne peut avoir qu'un seul rôle par projet.
                    // TODO : si le couple (employé, projet) existe déjà dans employes_projets,
                    // afficher un message et ne pas ajouter :
                    // MessageBox.Show("Cet employé est déjà affecté à ce projet. Modifiez son rôle.");
                }
                else
                {
                    // Modification : changer seulement id_role de l'affectation sélectionnée
                }
            }
        }

        private void btnEnregistrerModifications_Click(object sender, EventArgs e)
        {
            // Enregistrer dans la base toutes les modifications en attente de la page active
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            // TODO : recharger la fiche à partir de la ligne sélectionnée
        }

        // Pagination (partagée par les 4 pages)

        private void btnAllerAuPremierBloc_Click(object sender, EventArgs e) { /* TODO */ }
        private void btnPrecedentDixMille_Click(object sender, EventArgs e) { /* TODO */ }

        // < : sélectionne la ligne précédente
        private void btnPrecedentUn_Click(object sender, EventArgs e)
        {
            SelectionnerLigne(-1);
        }

        // > : sélectionne la ligne suivante
        private void btnSuivantUn_Click(object sender, EventArgs e)
        {
            SelectionnerLigne(1);
        }

        private void btnSuivantDixMille_Click(object sender, EventArgs e) { /* TODO */ }
        private void btnAllerAuDernierBloc_Click(object sender, EventArgs e) { /* TODO */ }

        // Pages de relations

        private async void cboFiltreDepartement_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboFiltreDepartement.SelectedValue is not int idDepartement)
                return;

            DebutChargement(progressBarEmployesParDepartement, lblChargementEmployesParDepartement);

            try
            {
                using (var context = new PostgreSQLDbContext())
                {
                    var employes = await context.Employes
                        .Where(emp => emp.idDepartement == idDepartement)
                        .OrderBy(emp => emp.nom)
                        .ThenBy(emp => emp.prenom)
                        .ToListAsync();

                    dgvEmployesDuDepartement.AutoGenerateColumns = false;
                    dgvEmployesDuDepartement.DataSource = employes;

                    lblNbEmployesDuDepartement.Text = "Nombre d'employés : " + employes.Count;
                }
            }
            finally
            {
                FinChargement(progressBarEmployesParDepartement, lblChargementEmployesParDepartement);
            }
        }

        private void btnDeplacer_Click(object sender, EventArgs e)
        {
            // TODO : changer le département de l'employé sélectionné vers cboDepartementCible
        }

        private async void cboFiltreProjet_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboFiltreProjet.SelectedValue is not int idProjet)
                return;

            DebutChargement(progressBarEmployesParProjets, lblChargementEmployesParProjets);

            try
            {
                using (var context = new PostgreSQLDbContext())
                {
                    var assignes = await context.EmployesProjets
                        .Where(ep => ep.idProjet == idProjet)
                        .OrderBy(ep => ep.employe.nom)
                        .ThenBy(ep => ep.employe.prenom)
                        .Select(ep => new
                        {
                            ep.employe.idEmploye,
                            ep.employe.prenom,
                            ep.employe.nom,
                            role = ep.role.nomRole
                        })
                        .ToListAsync();

                    var disponibles = await context.Employes
                        .Where(emp => !emp.employesProjets.Any(ep => ep.idProjet == idProjet))
                        .OrderBy(emp => emp.nom)
                        .ThenBy(emp => emp.prenom)
                        .ToListAsync();

                    dgvEmployesAssignes.AutoGenerateColumns = false;
                    dgvEmployesAssignes.DataSource = assignes;
                    lblNbEmployesAssignes.Text = "Assignés : " + assignes.Count;
                }
            }
            finally
            {
                FinChargement(progressBarEmployesParProjets, lblChargementEmployesParProjets);
            }
        }

        private void btnAssignerEmploye_Click(object sender, EventArgs e)
        {
            // TODO : assigner l'employé sélectionné au projet (rôle : cboRoleEmployeProjet)
            // La liste « disponibles » ne contient que les employés pas encore affectés
            // à ce projet : on respecte ainsi un seul rôle par employé et par projet.
        }

        private void btnRetirerEmploye_Click(object sender, EventArgs e)
        {
            // TODO : retirer l'employé sélectionné du projet
        }

        private async void cboFiltreEmploye_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboFiltreEmploye.SelectedValue is not int idEmploye)
                return;

            DebutChargement(progressBarProjetsUnEmploye, lblChargementProjetsUnEmploye);

            try
            {
                using (var context = new PostgreSQLDbContext())
                {
                    var assignes = await context.EmployesProjets
                        .Where(ep => ep.idEmploye == idEmploye)
                        .OrderBy(ep => ep.projet.nomProjet)
                        .Select(ep => new
                        {
                            ep.projet.idProjet,
                            ep.projet.nomProjet,
                            ep.projet.dateDebut,
                            ep.projet.dateFin,
                            role = ep.role.nomRole
                        })
                        .ToListAsync();

                    var disponibles = await context.Projets
                        .Where(p => !p.employesProjets.Any(ep => ep.idEmploye == idEmploye))
                        .OrderBy(p => p.nomProjet)
                        .ToListAsync();

                    dgvProjetsAssignes.AutoGenerateColumns = false;
                    dgvProjetsAssignes.DataSource = assignes;
                    lblNbProjetsAssignes.Text = "Assignés : " + assignes.Count;
                }
            }
            finally
            {
                FinChargement(progressBarProjetsUnEmploye, lblChargementProjetsUnEmploye);
            }
        }

        // Recherche pendant la frappe : seulement 50 employés dans la liste à la fois
        private async void cboFiltreEmploye_TextUpdate(object sender, EventArgs e)
        {
            string texte = cboFiltreEmploye.Text;

            using (var context = new PostgreSQLDbContext())
            {
                var employes = await context.Employes
                    .Where(emp => (emp.prenom + " " + emp.nom).ToLower().Contains(texte.ToLower()))
                    .OrderBy(emp => emp.nom)
                    .ThenBy(emp => emp.prenom)
                    .Take(50)
                    .Select(emp => new { emp.idEmploye, nomComplet = emp.prenom + " " + emp.nom })
                    .ToListAsync();

                // L'utilisateur a tapé autre chose pendant la requête : on ignore ce résultat
                if (cboFiltreEmploye.Text != texte)
                    return;

                cboFiltreEmploye.DataSource = employes;
                cboFiltreEmploye.SelectedIndex = -1;
                cboFiltreEmploye.DroppedDown = true;
                cboFiltreEmploye.Text = texte;
                cboFiltreEmploye.SelectionStart = texte.Length;
                Cursor.Current = Cursors.Default;
            }
        }

        private void btnAssignerProjet_Click(object sender, EventArgs e)
        {
            // TODO : assigner le projet sélectionné à l'employé (rôle : cboRoleProjetEmploye)
            // La liste « disponibles » ne contient que les projets pas encore affectés
            // à cet employé : un seul rôle par employé et par projet.
        }

        private void btnRetirerProjet_Click(object sender, EventArgs e)
        {
            // TODO : retirer le projet sélectionné de l'employé
        }

        // Nouveaux boutons et sections (interface seulement)

        private void btnModifier_Click(object sender, EventArgs e)
        {
        }

        private void btnEffacer_Click(object sender, EventArgs e)
        {
        }

        private void btnRetirerEmployeDepartement_Click(object sender, EventArgs e)
        {
        }

        private void btnModifierRole_Click(object sender, EventArgs e)
        {
        }

        private void dgvEmployesDuDepartement_SelectionChanged(object sender, EventArgs e)
        {
        }

        private void dgvEmployesAssignes_SelectionChanged(object sender, EventArgs e)
        {
        }

        private void dgvProjetsAssignes_SelectionChanged(object sender, EventArgs e)
        {
        }

        private async void Form1_Shown(object sender, EventArgs e)
        {
            // Première requête faite en arrière-plan dès l'ouverture :
            // EF Core construit son modèle et ouvre la connexion à l'avance
            using (var context = new PostgreSQLDbContext())
            {
                await context.Employes.AnyAsync();
            }
        }
    }
}