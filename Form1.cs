/********************************************************************************
    Auteur : Joseph Legraciste Kamdem
    Projet : SGBD - Joseph
    Date de dernière mise à jour : 12 décembre 2026

    Description :
    Application Windows Forms (.NET 10) de gestion des données de l'entreprise
    (PostgreSQL, Entity Framework Core). Elle permet de consulter, ajouter,
    modifier et supprimer les employés, départements, projets, rôles et
    affectations, en respectant les contraintes de la base. Les changements
    sont envoyés à la base avec le bouton Enregistrer.
*********************************************************************************/

/*
    Choix de la programmation asynchrone (async / await)

    Les traitements longs de ce programme sont les requêtes envoyées à la base
    PostgreSQL. Pendant ces requêtes, le programme ne calcule rien : il attend
    seulement la réponse du serveur. C'est une attente d'entrée/sortie, pas un
    calcul qui occupe le processeur.

    Pourquoi async / await plutôt que du multithreading :

    - Avec await, l'attente ne bloque pas le thread de l'interface. La fenêtre
      reste réactive pendant le chargement : on peut cliquer, faire défiler, et
      la barre de chargement s'anime.

    - Aucun thread supplémentaire n'est créé pour attendre. Un thread ou un
      BackgroundWorker serait bloqué à ne rien faire pendant la requête.

    - Après un await, le code reprend sur le thread de l'interface. On peut
      donc remplir directement les DataGridView, les ComboBox et les labels,
      sans Invoke ni synchronisation entre threads.

    - EF Core fournit déjà les méthodes asynchrones nécessaires : ToListAsync,
      CountAsync, AnyAsync, FindAsync et SaveChangesAsync.

    - Le multithreading serait utile pour un gros calcul fait par le
      processeur, ce qui n'est pas le cas ici.

    Règles suivies dans le programme :

    - Les gestionnaires d'événements (clics, sélections) sont en async void,
      la seule forme permise pour un événement WinForms.

    - Un DbContext ne peut pas faire deux requêtes en même temps. Chaque
      chargement utilise donc son propre contexte (using), et un contexte
      séparé (contexteModifications) garde les ajouts, modifications et
      suppressions jusqu'au bouton Enregistrer.

    - DebutChargement et FinChargement, placés dans un try / finally, affichent
      la barre de chargement pendant chaque requête et l'arrêtent même en cas
      d'erreur.
*/

using CorrigeEF;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace SGBDJOSEPH
{
    public partial class Form1 : Form
    {
        // Page actuellement affichée (null = accueil)
        private Panel? pageActive = null;

        // Pagination : la grille affiche au maximum 10 000 lignes à partir de la ligne "debut"
        private const int TaillePage = 10000;
        private int debut = 0;
        private int total = 0;

        // Recherche par ID : null = pas de recherche, toutes les lignes
        private const string TexteRecherche = "Rechercher par ID";
        private int? idRecherche = null;

        // Garde les ajouts (et plus tard modifications, suppressions) jusqu'au bouton Enregistrer
        private PostgreSQLDbContext contexteModifications = new PostgreSQLDbContext();

        // Employé de la ligne sélectionnée dans la grille (null après Vider)
        private Employe? employeSelectionne = null;

        // Élément de la ligne sélectionnée sur les autres pages de tables (null après Vider)
        private Departement? departementSelectionne = null;
        private Projet? projetSelectionne = null;
        private Role? roleSelectionne = null;
        private EmployeProjet? affectationSelectionnee = null;

        // Employé sélectionné sur la page Employés par département
        private Employe? employeSelectionneDep = null;

        // Noms affichés à côté des ID dans la grille Employés_Projets (« ID - Nom »)
        private Dictionary<int, string> nomsEmployesAffectation = new Dictionary<int, string>();
        private Dictionary<int, string> nomsProjetsAffectation = new Dictionary<int, string>();
        private Dictionary<int, string> nomsRolesAffectation = new Dictionary<int, string>();

        // Ligne sélectionnée sur les pages Employés par projet et Projets d'un employé
        private LigneAffectation? ligneEmployeProjetSel = null;
        private LigneAffectation? ligneProjetEmployeSel = null;

        // Une ligne des grilles Employés par projet et Projets d'un employé (une affectation avec ses noms)
        private class LigneAffectation
        {
            public int idEmploye { get; set; }
            public string prenom { get; set; } = "";
            public string nom { get; set; } = "";
            public int idProjet { get; set; }
            public string nomProjet { get; set; } = "";
            public DateTime dateDebut { get; set; }
            public DateTime? dateFin { get; set; }
            public int idRole { get; set; }
            public string role { get; set; } = "";
        }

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

        // Texte ajouté au compteur : lignes affichées dans la grille
        private string LignesAffichees(int nbLignes)
        {
            if (nbLignes == 0)
                return "";
            return "   (lignes " + (debut + 1) + " à " + (debut + nbLignes) + ")";
        }

        // Déplace la sélection de la grille affichée d'une ligne vers le haut ou le bas
        private void SelectionnerLigne(int deplacement)
        {
            DataGridView? grille = GrilleActive();
            if (grille == null)
                return;

            // Aucune ligne sélectionnée : on commence par la première
            int ligne = 0;
            if (grille.CurrentRow != null)
                ligne = grille.CurrentRow.Index + deplacement;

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

        private void btnEmployes_Click(object sender, EventArgs e)
        {
            if (!PeutQuitterPage(panelEmployes))
                return;

            AfficherPanel(panelEmployes);
            debut = 0;
            ViderRecherche(rtbRechercheEmployes);
            ChargerEmployes();
            ChargerListeDepartementsEmploye();
        }

        // Liste des départements de la fiche employé (clé étrangère id_departement)
        private async void ChargerListeDepartementsEmploye()
        {
            using (var context = new PostgreSQLDbContext())
            {
                cboDepartementEmploye.DisplayMember = "nomDepartement";
                cboDepartementEmploye.ValueMember = "idDepartement";
                cboDepartementEmploye.DataSource = await context.Set<Departement>()
                    .OrderBy(d => d.nomDepartement)
                    .ToListAsync();

                // Aucun département au départ : id_departement peut être vide
                cboDepartementEmploye.SelectedIndex = -1;
            }
        }

        private async void ChargerEmployes()
        {
            DebutChargement(progressBar1, lblChargementEmployes);

            try
            {
                using (var context = new PostgreSQLDbContext())
                {
                    var requete = context.Employes.AsQueryable();

                    if (idRecherche != null)
                        requete = requete.Where(emp => emp.idEmploye == idRecherche);

                    total = await requete.CountAsync();

                    var employes = await requete
                        .OrderBy(emp => emp.idEmploye)
                        .Skip(debut)
                        .Take(TaillePage)
                        .ToListAsync();

                    string lignes = LignesAffichees(employes.Count);

                    // Les ajouts en attente s'affichent à la fin de la grille (ID 0 tant qu'ils ne sont pas enregistrés)
                    var ajouts = AjoutsEnAttente<Employe>();
                    employes.AddRange(ajouts);

                    // Les employés modifiés et pas encore enregistrés s'affichent avec leurs nouvelles valeurs
                    AfficherModifies(employes, (a, b) => a.idEmploye == b.idEmploye);

                    // Les employés supprimés et pas encore enregistrés ne s'affichent plus
                    RetirerSupprimes(employes, (a, b) => a.idEmploye == b.idEmploye);

                    dgvEmployes.AutoGenerateColumns = false;
                    dgvEmployes.DataSource = employes;

                    lblNbEmployes.Text = "Nombre d'employés : " + total + lignes + TexteEnAttente(NombreChangementsEnAttente());
                }
            }
            finally
            {
                FinChargement(progressBar1, lblChargementEmployes);
            }
        }

        private void btnDepartements_Click(object sender, EventArgs e)
        {
            if (!PeutQuitterPage(panelDepartements))
                return;

            AfficherPanel(panelDepartements);
            debut = 0;
            ViderRecherche(rtbRechercheDepartements);
            ChargerDepartements();
        }

        private async void ChargerDepartements()
        {
            DebutChargement(progressBarDepartements, lblChargementDepartements);

            try
            {
                using (var context = new PostgreSQLDbContext())
                {
                    var requete = context.Set<Departement>().AsQueryable();

                    if (idRecherche != null)
                        requete = requete.Where(d => d.idDepartement == idRecherche);

                    total = await requete.CountAsync();

                    var departements = await requete
                        .OrderBy(d => d.idDepartement)
                        .Skip(debut)
                        .Take(TaillePage)
                        .ToListAsync();

                    dgvDepartements.AutoGenerateColumns = false;
                    string lignes = LignesAffichees(departements.Count);

                    // Les ajouts en attente s'affichent à la fin de la grille
                    var ajouts = AjoutsEnAttente<Departement>();
                    departements.AddRange(ajouts);

                    // Les lignes modifiées et pas encore enregistrées s'affichent avec leurs nouvelles valeurs
                    AfficherModifies(departements, (a, b) => a.idDepartement == b.idDepartement);

                    // Les lignes supprimées et pas encore enregistrées ne s'affichent plus
                    RetirerSupprimes(departements, (a, b) => a.idDepartement == b.idDepartement);

                    dgvDepartements.DataSource = departements;

                    lblNbDepartements.Text = "Nombre de départements : " + total + lignes + TexteEnAttente(NombreChangementsEnAttente());
                }
            }
            finally
            {
                FinChargement(progressBarDepartements, lblChargementDepartements);
            }
        }

        private void btnProjets_Click(object sender, EventArgs e)
        {
            if (!PeutQuitterPage(panelProjets))
                return;

            AfficherPanel(panelProjets);
            debut = 0;
            ViderRecherche(rtbRechercheProjets);
            ChargerProjets();
        }

        private async void ChargerProjets()
        {
            DebutChargement(progressBarProjets, lblChargementProjets);

            try
            {
                using (var context = new PostgreSQLDbContext())
                {
                    var requete = context.Projets.AsQueryable();

                    if (idRecherche != null)
                        requete = requete.Where(p => p.idProjet == idRecherche);

                    total = await requete.CountAsync();

                    var projets = await requete
                        .OrderBy(p => p.idProjet)
                        .Skip(debut)
                        .Take(TaillePage)
                        .ToListAsync();

                    dgvProjets.AutoGenerateColumns = false;
                    string lignes = LignesAffichees(projets.Count);

                    // Les ajouts en attente s'affichent à la fin de la grille
                    var ajouts = AjoutsEnAttente<Projet>();
                    projets.AddRange(ajouts);

                    // Les lignes modifiées et pas encore enregistrées s'affichent avec leurs nouvelles valeurs
                    AfficherModifies(projets, (a, b) => a.idProjet == b.idProjet);

                    // Les lignes supprimées et pas encore enregistrées ne s'affichent plus
                    RetirerSupprimes(projets, (a, b) => a.idProjet == b.idProjet);

                    dgvProjets.DataSource = projets;

                    lblNbProjets.Text = "Nombre de projets : " + total + lignes + TexteEnAttente(NombreChangementsEnAttente());
                }
            }
            finally
            {
                FinChargement(progressBarProjets, lblChargementProjets);
            }
        }

        private void btnRoles_Click(object sender, EventArgs e)
        {
            if (!PeutQuitterPage(panelRoles))
                return;

            AfficherPanel(panelRoles);
            debut = 0;
            ViderRecherche(rtbRechercheRoles);
            ChargerRoles();
        }

        private async void ChargerRoles()
        {
            DebutChargement(progressBarRoles, lblChargementRoles);

            try
            {
                using (var context = new PostgreSQLDbContext())
                {
                    var requete = context.Roles.AsQueryable();

                    if (idRecherche != null)
                        requete = requete.Where(r => r.idRole == idRecherche);

                    total = await requete.CountAsync();

                    var roles = await requete
                        .OrderBy(r => r.idRole)
                        .Skip(debut)
                        .Take(TaillePage)
                        .ToListAsync();

                    dgvRoles.AutoGenerateColumns = false;
                    string lignes = LignesAffichees(roles.Count);

                    // Les ajouts en attente s'affichent à la fin de la grille
                    var ajouts = AjoutsEnAttente<Role>();
                    roles.AddRange(ajouts);

                    // Les lignes modifiées et pas encore enregistrées s'affichent avec leurs nouvelles valeurs
                    AfficherModifies(roles, (a, b) => a.idRole == b.idRole);

                    // Les lignes supprimées et pas encore enregistrées ne s'affichent plus
                    RetirerSupprimes(roles, (a, b) => a.idRole == b.idRole);

                    dgvRoles.DataSource = roles;

                    lblNbRoles.Text = "Nombre de rôles : " + total + lignes + TexteEnAttente(NombreChangementsEnAttente());
                }
            }
            finally
            {
                FinChargement(progressBarRoles, lblChargementRoles);
            }
        }

        private void btnEmployesProjets_Click(object sender, EventArgs e)
        {
            if (!PeutQuitterPage(panelEmployesProjets))
                return;

            AfficherPanel(panelEmployesProjets);
            debut = 0;
            ViderRecherche(rtbRechercheEmployesProjets);
            ChargerEmployesProjets();
            ChargerListesAffectation();
        }

        // Listes de la fiche affectation, par ID comme la table : employés (50 à la fois), projets, rôles
        private async void ChargerListesAffectation()
        {
            using (var context = new PostgreSQLDbContext())
            {
                // Affichage « ID - Nom » : l'ID comme dans la table, le nom pour reconnaître l'élément
                cboEmployeAffectation.DisplayMember = "texte";
                cboEmployeAffectation.ValueMember = "idEmploye";
                cboEmployeAffectation.DataSource = await context.Employes
                    .OrderBy(emp => emp.idEmploye)
                    .Take(50)
                    .Select(emp => new { emp.idEmploye, texte = emp.idEmploye + " - " + emp.prenom + " " + emp.nom })
                    .ToListAsync();

                cboProjetAffectation.DisplayMember = "texte";
                cboProjetAffectation.ValueMember = "idProjet";
                cboProjetAffectation.DataSource = await context.Projets
                    .OrderBy(p => p.idProjet)
                    .Select(p => new { p.idProjet, texte = p.idProjet + " - " + p.nomProjet })
                    .ToListAsync();

                cboRoleAffectation.DisplayMember = "texte";
                cboRoleAffectation.ValueMember = "idRole";
                cboRoleAffectation.DataSource = await context.Roles
                    .OrderBy(r => r.idRole)
                    .Select(r => new { r.idRole, texte = r.idRole + " - " + r.nomRole })
                    .ToListAsync();

                ViderFicheAffectation();
            }
        }

        // Recherche pendant la frappe dans la liste des employés de la fiche affectation (par ID ou par nom)
        private async void cboEmployeAffectation_TextUpdate(object sender, EventArgs e)
        {
            string texte = cboEmployeAffectation.Text.Trim();

            using (var context = new PostgreSQLDbContext())
            {
                var employes = await context.Employes
                    .Where(emp => (emp.idEmploye.ToString() + " " + emp.prenom + " " + emp.nom).ToLower().Contains(texte.ToLower()))
                    .OrderBy(emp => emp.idEmploye)
                    .Take(50)
                    .Select(emp => new { emp.idEmploye, texte = emp.idEmploye + " - " + emp.prenom + " " + emp.nom })
                    .ToListAsync();

                // L'utilisateur a tapé autre chose pendant la requête : on ignore ce résultat
                if (cboEmployeAffectation.Text.Trim() != texte)
                    return;

                cboEmployeAffectation.DataSource = employes;
                cboEmployeAffectation.SelectedIndex = -1;
                cboEmployeAffectation.DroppedDown = true;
                cboEmployeAffectation.Text = texte;
                cboEmployeAffectation.SelectionStart = texte.Length;
                Cursor.Current = Cursors.Default;
            }
        }

        private async void ChargerEmployesProjets()
        {
            DebutChargement(progressBarEmployesProjets, lblChargementEmployesProjets);

            try
            {
                using (var context = new PostgreSQLDbContext())
                {
                    var requete = context.EmployesProjets.AsQueryable();

                    if (idRecherche != null)
                        requete = requete.Where(ep => ep.idEmploye == idRecherche || ep.idProjet == idRecherche);

                    total = await requete.CountAsync();

                    var affectations = await requete
                        .OrderBy(ep => ep.idEmploye)
                        .ThenBy(ep => ep.idProjet)
                        .Skip(debut)
                        .Take(TaillePage)
                        .ToListAsync();

                    dgvEmployesProjets.AutoGenerateColumns = false;
                    string lignes = LignesAffichees(affectations.Count);

                    // Les ajouts en attente s'affichent à la fin de la grille
                    var ajouts = AjoutsEnAttente<EmployeProjet>();
                    affectations.AddRange(ajouts);

                    // Les lignes modifiées et pas encore enregistrées s'affichent avec leurs nouvelles valeurs
                    AfficherModifies(affectations, (a, b) => a.idEmploye == b.idEmploye && a.idProjet == b.idProjet);

                    // Les lignes supprimées et pas encore enregistrées ne s'affichent plus
                    RetirerSupprimes(affectations, (a, b) => a.idEmploye == b.idEmploye && a.idProjet == b.idProjet);

                    // Noms des employés, projets et rôles des lignes affichées, pour afficher « ID - Nom »
                    var idsEmployes = affectations.Select(ep => ep.idEmploye).Distinct().ToList();
                    var idsProjets = affectations.Select(ep => ep.idProjet).Distinct().ToList();
                    var idsRoles = affectations.Select(ep => ep.idRole).Distinct().ToList();

                    nomsEmployesAffectation = await context.Employes
                        .Where(emp => idsEmployes.Contains(emp.idEmploye))
                        .ToDictionaryAsync(emp => emp.idEmploye, emp => emp.prenom + " " + emp.nom);
                    nomsProjetsAffectation = await context.Projets
                        .Where(p => idsProjets.Contains(p.idProjet))
                        .ToDictionaryAsync(p => p.idProjet, p => p.nomProjet);
                    nomsRolesAffectation = await context.Roles
                        .Where(r => idsRoles.Contains(r.idRole))
                        .ToDictionaryAsync(r => r.idRole, r => r.nomRole);

                    dgvEmployesProjets.DataSource = affectations;

                    lblNbEmployesProjets.Text = "Nombre d'affectations : " + total + lignes + TexteEnAttente(NombreChangementsEnAttente());
                }
            }
            finally
            {
                FinChargement(progressBarEmployesProjets, lblChargementEmployesProjets);
            }
        }

        private async void btnEmployesParDepartement_Click(object sender, EventArgs e)
        {
            if (!PeutQuitterPage(panelEmployesParDepartement))
                return;

            AfficherPanel(panelEmployesParDepartement);

            DebutChargement(progressBarEmployesParDepartement, lblChargementEmployesParDepartement);

            try
            {
                using (var context = new PostgreSQLDbContext())
                {
                    var departements = await context.Set<Departement>()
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
                    debut = 0;
                    total = 0;
                }
            }
            finally
            {
                FinChargement(progressBarEmployesParDepartement, lblChargementEmployesParDepartement);
            }
        }

        private async void btnEmployesParProjet_Click(object sender, EventArgs e)
        {
            if (!PeutQuitterPage(panelEmployesParProjets))
                return;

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

                    cboRoleAssignationEmploye.DisplayMember = "nomRole";
                    cboRoleAssignationEmploye.ValueMember = "idRole";
                    cboRoleAssignationEmploye.DataSource = await context.Roles
                        .OrderBy(r => r.nomRole)
                        .ToListAsync();
                    cboRoleAssignationEmploye.SelectedIndex = -1;
                    cboEmployesDisponibles.DataSource = null;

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
                    debut = 0;
                    total = 0;
                }
            }
            finally
            {
                FinChargement(progressBarEmployesParProjets, lblChargementEmployesParProjets);
            }
        }

        private async void btnProjetsEmploye_Click(object sender, EventArgs e)
        {
            if (!PeutQuitterPage(panelProjetsUnEmploye))
                return;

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

                    cboRoleAssignationProjet.DisplayMember = "nomRole";
                    cboRoleAssignationProjet.ValueMember = "idRole";
                    cboRoleAssignationProjet.DataSource = await context.Roles
                        .OrderBy(r => r.nomRole)
                        .ToListAsync();
                    cboRoleAssignationProjet.SelectedIndex = -1;
                    cboProjetsDisponibles.DataSource = null;

                    cboFiltreEmploye.DisplayMember = "nomComplet";
                    cboFiltreEmploye.ValueMember = "idEmploye";
                    cboFiltreEmploye.DataSource = await context.Employes
                        .OrderBy(emp => emp.nom)
                        .ThenBy(emp => emp.prenom)
                        .Take(50)
                        .Select(emp => new { emp.idEmploye, nomComplet = emp.idEmploye + " - " + emp.prenom + " " + emp.nom })
                        .ToListAsync();

                    // Aucun choix au départ : les projets se chargent quand l'utilisateur choisit un employé
                    cboRoleProjetEmploye.SelectedIndex = -1;
                    cboFiltreEmploye.SelectedIndex = -1;
                    dgvProjetsAssignes.DataSource = null;
                    lblNbProjetsAssignes.Text = "Choisissez un employé";
                    debut = 0;
                    total = 0;
                }
            }
            finally
            {
                FinChargement(progressBarProjetsUnEmploye, lblChargementProjetsUnEmploye);
            }
        }

        // Pages de tables (Employés, Départements, Projets, Employés_Projets)
        // Les boutons des 4 pages partagent ces méthodes : on regarde pageActive.

        // Recherche par ID : recharge la grille à chaque changement du texte
        private void txtRecherche_TextChanged(object sender, EventArgs e)
        {
            var rtb = (RichTextBox)sender;

            // Le placeholder n'est pas une recherche
            if (rtb.Text == TexteRecherche)
                return;

            string texte = rtb.Text.Trim();

            if (texte == "")
            {
                // Déjà sans recherche : rien à recharger
                if (idRecherche == null)
                    return;

                idRecherche = null;
            }
            else if (int.TryParse(texte, out int id))
            {
                idRecherche = id;
            }
            else
            {
                // Pas un nombre : on ne cherche pas
                return;
            }

            debut = 0;
            ChargerPageActive();
        }

        // Placeholder : disparaît quand on clique dans la barre de recherche
        private void rtbRecherche_Enter(object sender, EventArgs e)
        {
            var rtb = (RichTextBox)sender;

            if (rtb.Text == TexteRecherche)
            {
                rtb.Text = "";
                rtb.ForeColor = SystemColors.WindowText;
            }
        }

        // Placeholder : revient quand on quitte une barre de recherche vide
        private void rtbRecherche_Leave(object sender, EventArgs e)
        {
            var rtb = (RichTextBox)sender;

            if (rtb.Text.Trim() == "")
            {
                rtb.ForeColor = SystemColors.GrayText;
                rtb.Text = TexteRecherche;
            }
        }

        // Remet le placeholder et enlève la recherche (quand on arrive sur une page)
        private void ViderRecherche(RichTextBox rtb)
        {
            idRecherche = null;
            rtb.ForeColor = SystemColors.GrayText;
            rtb.Text = TexteRecherche;
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            if (pageActive == panelEmployes)
                AjouterEmploye();
            else if (pageActive == panelDepartements)
                AjouterDepartement();
            else if (pageActive == panelProjets)
                AjouterProjet();
            else if (pageActive == panelRoles)
                AjouterRole();
            else if (pageActive == panelEmployesProjets)
                AjouterAffectation();
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (pageActive == panelEmployes)
                SupprimerEmploye();
            else if (pageActive == panelDepartements)
                SupprimerDepartement();
            else if (pageActive == panelProjets)
                SupprimerProjet();
            else if (pageActive == panelRoles)
                SupprimerRole();
            else if (pageActive == panelEmployesProjets)
                SupprimerAffectation();
        }

        // Rafraîchir : relit les données de la page affichée dans la base.
        // La page de 10 000 lignes et la recherche restent les mêmes, et les changements
        // en attente (pas encore enregistrés) restent affichés.
        private void btnRafraichir_Click(object sender, EventArgs e)
        {
            ChargerPageActive();

            // Listes de choix de la page, qui ont pu changer dans la base
            if (pageActive == panelEmployes)
                ChargerListeDepartementsEmploye();
            else if (pageActive == panelEmployesProjets)
                ChargerListesAffectation();
            else if (pageActive == panelEmployesParProjets)
                ChargerEmployesDisponibles("", false);
            else if (pageActive == panelProjetsUnEmploye)
                ChargerProjetsDisponibles();
        }

        private void dgvTable_SelectionChanged(object sender, EventArgs e)
        {
            var grille = (DataGridView)sender;

            // Aucune ligne sélectionnée : la fiche est vide
            if (grille.CurrentRow == null || grille.SelectedCells.Count == 0)
            {
                ViderFichePageActive();
                return;
            }

            object? ligne = grille.CurrentRow.DataBoundItem;

            if (pageActive == panelEmployes && ligne is Employe employe)
                RemplirFicheEmploye(employe);
            else if (pageActive == panelDepartements && ligne is Departement departement)
                RemplirFicheDepartement(departement);
            else if (pageActive == panelProjets && ligne is Projet projet)
                RemplirFicheProjet(projet);
            else if (pageActive == panelRoles && ligne is Role role)
                RemplirFicheRole(role);
            else if (pageActive == panelEmployesProjets && ligne is EmployeProjet affectation)
                RemplirFicheAffectation(affectation);
        }

        // Vide la fiche de la page affichée
        private void ViderFichePageActive()
        {
            if (pageActive == panelEmployes)
                ViderFicheEmploye();
            else if (pageActive == panelDepartements)
                ViderFicheDepartement();
            else if (pageActive == panelProjets)
                ViderFicheProjet();
            else if (pageActive == panelRoles)
                ViderFicheRole();
            else if (pageActive == panelEmployesProjets)
                ViderFicheAffectation();
            else if (pageActive == panelEmployesParDepartement)
                ViderFicheEmployeDep();
            else if (pageActive == panelEmployesParProjets)
                ViderSelectionEmployeProjet();
            else if (pageActive == panelProjetsUnEmploye)
                ViderSelectionProjetEmploye();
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
            if (pageActive == panelEmployes)
                EnregistrerChangements(progressBar1, lblChargementEmployes);
            else if (pageActive == panelDepartements)
                EnregistrerChangements(progressBarDepartements, lblChargementDepartements);
            else if (pageActive == panelProjets)
                EnregistrerChangements(progressBarProjets, lblChargementProjets);
            else if (pageActive == panelRoles)
                EnregistrerChangements(progressBarRoles, lblChargementRoles);
            else if (pageActive == panelEmployesProjets)
                EnregistrerChangements(progressBarEmployesProjets, lblChargementEmployesProjets);
            else if (pageActive == panelEmployesParDepartement)
                EnregistrerChangements(progressBarEmployesParDepartement, lblChargementEmployesParDepartement);
            else if (pageActive == panelEmployesParProjets)
                EnregistrerChangements(progressBarEmployesParProjets, lblChargementEmployesParProjets);
            else if (pageActive == panelProjetsUnEmploye)
                EnregistrerChangements(progressBarProjetsUnEmploye, lblChargementProjetsUnEmploye);
        }

        // Texte ajouté au compteur quand des changements attendent le bouton Enregistrer
        private string TexteEnAttente(int nb)
        {
            if (nb == 0)
                return "";
            return "   |   " + nb + " changement(s) en attente : cliquez sur Enregistrer";
        }

        // Remplace dans la liste affichée les lignes modifiées par leur version en attente
        private void AfficherModifies<T>(List<T> liste, Func<T, T, bool> memeLigne) where T : class
        {
            var modifies = contexteModifications.ChangeTracker.Entries<T>()
                .Where(entree => entree.State == EntityState.Modified)
                .Select(entree => entree.Entity)
                .ToList();

            for (int i = 0; i < liste.Count; i++)
            {
                var modifie = modifies.FirstOrDefault(m => memeLigne(m, liste[i]));
                if (modifie != null)
                    liste[i] = modifie;
            }
        }

        // Enlève de la liste affichée les lignes supprimées en attente
        private void RetirerSupprimes<T>(List<T> liste, Func<T, T, bool> memeLigne) where T : class
        {
            var supprimes = contexteModifications.ChangeTracker.Entries<T>()
                .Where(entree => entree.State == EntityState.Deleted)
                .Select(entree => entree.Entity)
                .ToList();

            liste.RemoveAll(ligne => supprimes.Any(s => memeLigne(s, ligne)));
        }

        // Éléments ajoutés dans contexteModifications mais pas encore enregistrés (Employe, Projet, Role...)
        private List<T> AjoutsEnAttente<T>() where T : class
        {
            return contexteModifications.ChangeTracker.Entries<T>()
                .Where(entree => entree.State == EntityState.Added)
                .Select(entree => entree.Entity)
                .ToList();
        }

        // Envoie à la base tous les changements gardés dans contexteModifications
        private async void EnregistrerChangements(ProgressBar barre, Label lblChargement)
        {
            if (!contexteModifications.ChangeTracker.HasChanges())
            {
                MessageBox.Show("Aucune modification à enregistrer.", "Enregistrer",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DebutChargement(barre, lblChargement);

            try
            {
                // SaveChanges est une transaction : tout est enregistré, ou rien
                int nb = await contexteModifications.SaveChangesAsync();

                // Les changements sont dans la base : le context n'a plus besoin de les garder
                contexteModifications.ChangeTracker.Clear();

                MessageBox.Show("Vos changements ont été enregistrés (" + nb + ").", "Enregistrement réussi",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (DbUpdateException ex)
            {
                MessageBox.Show("Vos changements n'ont pas été enregistrés.\n\n" + MessageErreurEnregistrement(ex),
                                "Enregistrement impossible", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                FinChargement(barre, lblChargement);
            }

            ChargerPageActive();
        }

        // Traduit l'erreur renvoyée à l'enregistrement en message compréhensible pour l'utilisateur
        private string MessageErreurEnregistrement(DbUpdateException ex)
        {
            // Code d'erreur standard de PostgreSQL (SqlState)
            if (ex.InnerException is PostgresException erreur)
            {
                if (erreur.SqlState == "23505")
                    return "Un élément avec ces informations existe déjà. Modifiez les valeurs en double.";
                if (erreur.SqlState == "23503")
                    return "Un élément lié n'existe plus (par exemple le département choisi). Rafraîchissez la page et refaites votre choix.";
                if (erreur.SqlState == "23502")
                    return "Un champ obligatoire est vide. Remplissez tous les champs obligatoires.";
                if (erreur.SqlState == "22001")
                    return "Un texte est trop long. Raccourcissez-le.";
                if (erreur.SqlState == "23514")
                    return "Une valeur ne respecte pas les règles permises. Vérifiez les dates et les montants.";
            }

            return "Une erreur inattendue s'est produite. Vérifiez les informations saisies et réessayez.";
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            // TODO : recharger la fiche à partir de la ligne sélectionnée
        }

        // Pagination (partagée par les 8 pages)

        // |< : première page (10 000 premiers éléments)
        private void btnAllerAuPremierBloc_Click(object sender, EventArgs e)
        {
            // Déjà sur la première page
            if (debut == 0)
                return;

            debut = 0;
            ChargerPageActive();
        }

        // << : page des 10 000 éléments précédents
        private void btnPrecedentDixMille_Click(object sender, EventArgs e)
        {
            // Déjà sur la première page
            if (debut == 0)
                return;

            debut = Math.Max(0, debut - TaillePage);
            ChargerPageActive();
        }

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

        // >> : page des 10 000 éléments suivants
        private void btnSuivantDixMille_Click(object sender, EventArgs e)
        {
            // Déjà sur la dernière page
            if (debut + TaillePage >= total)
                return;

            debut += TaillePage;
            ChargerPageActive();
        }

        // >| : dernière page (10 000 derniers éléments)
        private void btnAllerAuDernierBloc_Click(object sender, EventArgs e)
        {
            // Début de la dernière page : le plus grand multiple de 10 000 avant total
            int dernierDebut = Math.Max(0, (total - 1) / TaillePage * TaillePage);

            // Déjà sur la dernière page
            if (debut == dernierDebut)
                return;

            debut = dernierDebut;
            ChargerPageActive();
        }

        // Recharge la grille de la page affichée à partir de la ligne "debut"
        private void ChargerPageActive()
        {
            if (pageActive == panelEmployes)
                ChargerEmployes();
            else if (pageActive == panelDepartements)
                ChargerDepartements();
            else if (pageActive == panelProjets)
                ChargerProjets();
            else if (pageActive == panelRoles)
                ChargerRoles();
            else if (pageActive == panelEmployesProjets)
                ChargerEmployesProjets();
            else if (pageActive == panelEmployesParDepartement)
                ChargerEmployesDuDepartement();
            else if (pageActive == panelEmployesParProjets)
                ChargerEmployesAssignes();
            else if (pageActive == panelProjetsUnEmploye)
                ChargerProjetsAssignes();
        }

        // Pages de relations

        private void cboFiltreDepartement_SelectedIndexChanged(object sender, EventArgs e)
        {
            debut = 0;
            ChargerEmployesDuDepartement();
        }

        private async void ChargerEmployesDuDepartement()
        {
            if (cboFiltreDepartement.SelectedValue is not int idDepartement)
                return;

            DebutChargement(progressBarEmployesParDepartement, lblChargementEmployesParDepartement);

            try
            {
                using (var context = new PostgreSQLDbContext())
                {
                    var requete = context.Employes
                        .Where(emp => emp.idDepartement == idDepartement);

                    total = await requete.CountAsync();

                    var employes = await requete
                        .OrderBy(emp => emp.nom)
                        .ThenBy(emp => emp.prenom)
                        .ThenBy(emp => emp.idEmploye)
                        .Skip(debut)
                        .Take(TaillePage)
                        .ToListAsync();

                    string lignes = LignesAffichees(employes.Count);

                    // Déplacements et retraits pas encore enregistrés :
                    // on affiche les nouvelles valeurs, on enlève ceux qui ont quitté ce département
                    // et on ajoute ceux qui y ont été déplacés
                    AfficherModifies(employes, (a, b) => a.idEmploye == b.idEmploye);
                    employes.RemoveAll(emp => emp.idDepartement != idDepartement);

                    var arrives = contexteModifications.ChangeTracker.Entries<Employe>()
                        .Where(entree => entree.State == EntityState.Modified && entree.Entity.idDepartement == idDepartement)
                        .Select(entree => entree.Entity)
                        .Where(emp => !employes.Contains(emp))
                        .ToList();
                    employes.AddRange(arrives);

                    dgvEmployesDuDepartement.AutoGenerateColumns = false;
                    dgvEmployesDuDepartement.DataSource = employes;

                    lblNbEmployesDuDepartement.Text = "Nombre d'employés : " + total + lignes + TexteEnAttente(NombreChangementsEnAttente());
                }
            }
            finally
            {
                FinChargement(progressBarEmployesParDepartement, lblChargementEmployesParDepartement);
            }
        }

        // Déplace l'employé sélectionné vers le département choisi dans « Déplacer vers »
        private async void btnDeplacer_Click(object sender, EventArgs e)
        {
            if (employeSelectionneDep == null)
            {
                AucuneSelection("un employé");
                return;
            }

            Employe employe = employeSelectionneDep;
            string nomComplet = employe.prenom + " " + employe.nom;

            int? choixCible = cboDepartementCible.SelectedValue as int?;

            List<string> erreurs = new List<string>();
            Validation.ValiderDeplacement(choixCible, employe.idDepartement, cboDepartementCible.Text,
                                          message => erreurs.Add("- " + message));

            if (AfficherErreurs("L'employé n'a pas été déplacé", erreurs))
                return;

            int idCible = choixCible ?? 0;

            // Clé étrangère employes.id_departement : le département de destination doit encore exister
            using (var context = new PostgreSQLDbContext())
            {
                bool existe = await context.Set<Departement>().AnyAsync(d => d.idDepartement == idCible);

                if (!Validation.ValiderExistence(existe, "Le département choisi", message => erreurs.Add("- " + message)))
                {
                    AfficherErreurs("L'employé n'a pas été déplacé", erreurs);
                    return;
                }
            }

            var cible = await contexteModifications.Employes.FindAsync(employe.idEmploye);
            if (cible == null)
            {
                ElementIntrouvable();
                return;
            }

            cible.idDepartement = idCible;

            if (ConfirmerModification(cible, "L'employé " + nomComplet + " a été déplacé vers le département "
                                             + cboDepartementCible.Text + "."))
            {
                ViderFicheEmployeDep();
                ChargerEmployesDuDepartement();
            }
        }

        // Remplit la section « Employé sélectionné »
        private void RemplirFicheEmployeDep(Employe employe)
        {
            employeSelectionneDep = employe;
            rtbIdEmployeSelDep.Text = employe.idEmploye.ToString();
            rtbPrenomEmployeSelDep.Text = employe.prenom;
            rtbNomEmployeSelDep.Text = employe.nom;
            rtbDepartementEmployeSelDep.Text = cboFiltreDepartement.Text;
        }

        private void ViderFicheEmployeDep()
        {
            employeSelectionneDep = null;
            rtbIdEmployeSelDep.Text = "";
            rtbPrenomEmployeSelDep.Text = "";
            rtbNomEmployeSelDep.Text = "";
            rtbDepartementEmployeSelDep.Text = "";
            cboDepartementCible.SelectedIndex = -1;
        }

        private void cboFiltreProjet_SelectedIndexChanged(object sender, EventArgs e)
        {
            debut = 0;
            ChargerEmployesAssignes();
            ChargerEmployesDisponibles("", false);
        }

        private async void ChargerEmployesAssignes()
        {
            if (cboFiltreProjet.SelectedValue is not int idProjet)
                return;

            DebutChargement(progressBarEmployesParProjets, lblChargementEmployesParProjets);

            try
            {
                using (var context = new PostgreSQLDbContext())
                {
                    var requete = context.EmployesProjets
                        .Where(ep => ep.idProjet == idProjet);

                    total = await requete.CountAsync();

                    var assignes = await requete
                        .OrderBy(ep => ep.employe.nom)
                        .ThenBy(ep => ep.employe.prenom)
                        .ThenBy(ep => ep.idEmploye)
                        .Skip(debut)
                        .Take(TaillePage)
                        .Select(ep => new LigneAffectation
                        {
                            idEmploye = ep.idEmploye,
                            prenom = ep.employe.prenom,
                            nom = ep.employe.nom,
                            idProjet = ep.idProjet,
                            idRole = ep.idRole,
                            role = ep.role.nomRole
                        })
                        .ToListAsync();

                    string lignes = LignesAffichees(assignes.Count);

                    // Changements en attente sur ce projet (assignations, retraits, rôles modifiés)
                    var enAttente = contexteModifications.ChangeTracker.Entries<EmployeProjet>()
                        .Where(entree => entree.Entity.idProjet == idProjet && entree.State != EntityState.Unchanged)
                        .ToList();

                    foreach (var entree in enAttente)
                    {
                        EmployeProjet ep = entree.Entity;
                        var ligne = assignes.FirstOrDefault(l => l.idEmploye == ep.idEmploye);

                        if (entree.State == EntityState.Deleted)
                        {
                            if (ligne != null)
                                assignes.Remove(ligne);
                            continue;
                        }

                        string nomRole = await context.Roles
                            .Where(r => r.idRole == ep.idRole)
                            .Select(r => r.nomRole)
                            .FirstOrDefaultAsync() ?? "";

                        if (ligne != null)
                        {
                            ligne.idRole = ep.idRole;
                            ligne.role = nomRole;
                        }
                        else if (entree.State == EntityState.Added)
                        {
                            var nouvelle = await context.Employes
                                .Where(emp => emp.idEmploye == ep.idEmploye)
                                .Select(emp => new LigneAffectation { idEmploye = emp.idEmploye, prenom = emp.prenom, nom = emp.nom })
                                .FirstOrDefaultAsync();

                            if (nouvelle != null)
                            {
                                nouvelle.idProjet = idProjet;
                                nouvelle.idRole = ep.idRole;
                                nouvelle.role = nomRole;
                                assignes.Add(nouvelle);
                            }
                        }
                    }

                    dgvEmployesAssignes.AutoGenerateColumns = false;
                    dgvEmployesAssignes.DataSource = assignes;
                    lblNbEmployesAssignes.Text = "Assignés : " + total + lignes + TexteEnAttente(NombreChangementsEnAttente());
                }
            }
            finally
            {
                FinChargement(progressBarEmployesParProjets, lblChargementEmployesParProjets);
            }
        }

        // Assigne l'employé choisi au projet affiché
        private void btnAssignerEmploye_Click(object sender, EventArgs e)
        {
            AssignerAffectation(cboEmployesDisponibles.SelectedValue as int?,
                                cboFiltreProjet.SelectedValue as int?,
                                cboRoleAssignationEmploye.SelectedValue as int?,
                                () =>
                                {
                                    ViderAssignationEmploye();
                                    ChargerEmployesAssignes();
                                });
        }

        // Retire l'employé sélectionné du projet affiché
        private void btnRetirerEmploye_Click(object sender, EventArgs e)
        {
            if (ligneEmployeProjetSel == null)
            {
                AucuneSelection("un employé");
                return;
            }

            RetirerAffectation(ligneEmployeProjetSel,
                               "Voulez-vous retirer l'employé " + ligneEmployeProjetSel.prenom + " " + ligneEmployeProjetSel.nom
                               + " du projet " + cboFiltreProjet.Text + " ?",
                               ChargerEmployesAssignes);
        }

        private void cboFiltreEmploye_SelectedIndexChanged(object sender, EventArgs e)
        {
            debut = 0;
            ChargerProjetsAssignes();
            ChargerProjetsDisponibles();
        }

        private async void ChargerProjetsAssignes()
        {
            if (cboFiltreEmploye.SelectedValue is not int idEmploye)
                return;

            DebutChargement(progressBarProjetsUnEmploye, lblChargementProjetsUnEmploye);

            try
            {
                using (var context = new PostgreSQLDbContext())
                {
                    var requete = context.EmployesProjets
                        .Where(ep => ep.idEmploye == idEmploye);

                    total = await requete.CountAsync();

                    var assignes = await requete
                        .OrderBy(ep => ep.projet.nomProjet)
                        .ThenBy(ep => ep.idProjet)
                        .Skip(debut)
                        .Take(TaillePage)
                        .Select(ep => new LigneAffectation
                        {
                            idEmploye = ep.idEmploye,
                            idProjet = ep.idProjet,
                            nomProjet = ep.projet.nomProjet,
                            dateDebut = ep.projet.dateDebut,
                            dateFin = ep.projet.dateFin,
                            idRole = ep.idRole,
                            role = ep.role.nomRole
                        })
                        .ToListAsync();

                    string lignes = LignesAffichees(assignes.Count);

                    // Changements en attente pour cet employé (assignations, retraits, rôles modifiés)
                    var enAttente = contexteModifications.ChangeTracker.Entries<EmployeProjet>()
                        .Where(entree => entree.Entity.idEmploye == idEmploye && entree.State != EntityState.Unchanged)
                        .ToList();

                    foreach (var entree in enAttente)
                    {
                        EmployeProjet ep = entree.Entity;
                        var ligne = assignes.FirstOrDefault(l => l.idProjet == ep.idProjet);

                        if (entree.State == EntityState.Deleted)
                        {
                            if (ligne != null)
                                assignes.Remove(ligne);
                            continue;
                        }

                        string nomRole = await context.Roles
                            .Where(r => r.idRole == ep.idRole)
                            .Select(r => r.nomRole)
                            .FirstOrDefaultAsync() ?? "";

                        if (ligne != null)
                        {
                            ligne.idRole = ep.idRole;
                            ligne.role = nomRole;
                        }
                        else if (entree.State == EntityState.Added)
                        {
                            var nouvelle = await context.Projets
                                .Where(p => p.idProjet == ep.idProjet)
                                .Select(p => new LigneAffectation { idProjet = p.idProjet, nomProjet = p.nomProjet, dateDebut = p.dateDebut, dateFin = p.dateFin })
                                .FirstOrDefaultAsync();

                            if (nouvelle != null)
                            {
                                nouvelle.idEmploye = idEmploye;
                                nouvelle.idRole = ep.idRole;
                                nouvelle.role = nomRole;
                                assignes.Add(nouvelle);
                            }
                        }
                    }

                    dgvProjetsAssignes.AutoGenerateColumns = false;
                    dgvProjetsAssignes.DataSource = assignes;
                    lblNbProjetsAssignes.Text = "Assignés : " + total + lignes + TexteEnAttente(NombreChangementsEnAttente());
                }
            }
            finally
            {
                FinChargement(progressBarProjetsUnEmploye, lblChargementProjetsUnEmploye);
            }
        }

        // Recherche pendant la frappe (par ID ou par nom) : seulement 50 employés dans la liste à la fois
        private async void cboFiltreEmploye_TextUpdate(object sender, EventArgs e)
        {
            string texte = cboFiltreEmploye.Text;

            using (var context = new PostgreSQLDbContext())
            {
                var employes = await context.Employes
                    .Where(emp => (emp.idEmploye.ToString() + " " + emp.prenom + " " + emp.nom).ToLower().Contains(texte.ToLower()))
                    .OrderBy(emp => emp.nom)
                    .ThenBy(emp => emp.prenom)
                    .Take(50)
                    .Select(emp => new { emp.idEmploye, nomComplet = emp.idEmploye + " - " + emp.prenom + " " + emp.nom })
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

        // Assigne le projet choisi à l'employé affiché
        private void btnAssignerProjet_Click(object sender, EventArgs e)
        {
            AssignerAffectation(cboFiltreEmploye.SelectedValue as int?,
                                cboProjetsDisponibles.SelectedValue as int?,
                                cboRoleAssignationProjet.SelectedValue as int?,
                                () =>
                                {
                                    ViderAssignationProjet();
                                    ChargerProjetsAssignes();
                                });
        }

        // Retire le projet sélectionné de l'employé affiché
        private void btnRetirerProjet_Click(object sender, EventArgs e)
        {
            if (ligneProjetEmployeSel == null)
            {
                AucuneSelection("un projet");
                return;
            }

            RetirerAffectation(ligneProjetEmployeSel,
                               "Voulez-vous retirer le projet " + ligneProjetEmployeSel.nomProjet
                               + " de l'employé " + cboFiltreEmploye.Text + " ?",
                               ChargerProjetsAssignes);
        }

        // Nouveaux boutons et sections (interface seulement)

        private void btnModifier_Click(object sender, EventArgs e)
        {
            if (pageActive == panelEmployes)
                ModifierEmploye();
            else if (pageActive == panelDepartements)
                ModifierDepartement();
            else if (pageActive == panelProjets)
                ModifierProjet();
            else if (pageActive == panelRoles)
                ModifierRole();
        }

        private void btnEffacer_Click(object sender, EventArgs e)
        {
            // Vider de la section « Assigner » : on ne touche pas à la ligne sélectionnée
            if (sender == btnEffacerAssignationEmploye)
            {
                ViderAssignationEmploye();
                return;
            }
            if (sender == btnEffacerAssignationProjet)
            {
                ViderAssignationProjet();
                return;
            }

            // On désélectionne aussi la ligne : la fiche sert alors à un nouvel élément
            DataGridView? grille = GrilleActive();
            if (grille != null)
            {
                grille.ClearSelection();
                grille.CurrentCell = null;
            }

            ViderFichePageActive();
        }

        // Ajout d'un employé : on vérifie la saisie, puis on le met en attente du bouton Enregistrer
        private async void AjouterEmploye()
        {
            // Un employé de la grille est sélectionné : la fiche montre un employé qui existe déjà
            if (employeSelectionne != null)
            {
                string qui = "Cet employé existe déjà";
                if (employeSelectionne.idEmploye != 0)
                    qui += " (ID " + employeSelectionne.idEmploye + ")";

                MessageBox.Show(qui + ".\n\nPour changer ses informations, cliquez sur Modifier.\n"
                                + "Pour ajouter un nouvel employé, cliquez d'abord sur Vider.",
                                "Employé existant", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (AfficherErreurs("L'employé n'a pas été ajouté", ErreursFicheEmploye()))
                return;

            // Clé étrangère : le département choisi doit encore exister
            if (cboDepartementEmploye.SelectedValue is int idDepartement)
            {
                using (var context = new PostgreSQLDbContext())
                {
                    bool existe = await context.Set<Departement>().AnyAsync(d => d.idDepartement == idDepartement);

                    List<string> erreurs = new List<string>();
                    if (!Validation.ValiderExistence(existe, "Le département choisi", message => erreurs.Add("- " + message)))
                    {
                        AfficherErreurs("L'employé n'a pas été ajouté", erreurs);
                        return;
                    }
                }
            }

            var employe = new Employe { prenom = "", nom = "" };
            CopierFicheDans(employe);

            // Contrainte d'unicité uq_nom_complet : le couple (prénom, nom) ne doit pas déjà exister
            using (var context = new PostgreSQLDbContext())
            {
                bool dejaPris = await context.Employes.AnyAsync(emp => emp.prenom == employe.prenom && emp.nom == employe.nom)
                                || ValeurEnAttente<Employe>(emp => emp.prenom == employe.prenom && emp.nom == employe.nom, emp => false);

                List<string> erreurs = new List<string>();
                if (!Validation.ValiderNomCompletUnique(dejaPris, "Un employé", employe.prenom, employe.nom, message => erreurs.Add("- " + message)))
                {
                    AfficherErreurs("L'employé n'a pas été ajouté", erreurs);
                    return;
                }
            }

            contexteModifications.Employes.Add(employe);

            ConfirmerAjout("L'employé " + employe.prenom + " " + employe.nom + " a été ajouté.");
            ViderFicheEmploye();
            ChargerEmployes();
        }

        // Modification de l'employé sélectionné : mise en attente du bouton Enregistrer
        private async void ModifierEmploye()
        {
            if (employeSelectionne == null)
            {
                MessageBox.Show("Sélectionnez d'abord un employé dans la liste.", "Aucun employé sélectionné",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (AfficherErreurs("L'employé n'a pas été modifié", ErreursFicheEmploye()))
                return;

            // Clé étrangère : le département choisi doit encore exister
            if (cboDepartementEmploye.SelectedValue is int idDepartement)
            {
                using (var context = new PostgreSQLDbContext())
                {
                    bool existe = await context.Set<Departement>().AnyAsync(d => d.idDepartement == idDepartement);

                    List<string> erreurs = new List<string>();
                    if (!Validation.ValiderExistence(existe, "Le département choisi", message => erreurs.Add("- " + message)))
                    {
                        AfficherErreurs("L'employé n'a pas été modifié", erreurs);
                        return;
                    }
                }
            }

            // Contrainte d'unicité uq_nom_complet : aucun autre employé ne doit avoir ce prénom et ce nom
            string prenom = rtbPrenom.Text.Trim();
            string nom = rtbNom.Text.Trim();
            using (var context = new PostgreSQLDbContext())
            {
                int idActuel = employeSelectionne.idEmploye;
                bool dejaPris = await context.Employes.AnyAsync(emp => emp.prenom == prenom && emp.nom == nom && emp.idEmploye != idActuel)
                                || ValeurEnAttente<Employe>(emp => emp.prenom == prenom && emp.nom == nom,
                                                           emp => emp == employeSelectionne || (idActuel != 0 && emp.idEmploye == idActuel));

                List<string> erreursNom = new List<string>();
                if (!Validation.ValiderNomCompletUnique(dejaPris, "Un autre employé", prenom, nom, message => erreursNom.Add("- " + message)))
                {
                    AfficherErreurs("L'employé n'a pas été modifié", erreursNom);
                    return;
                }
            }

            Employe cible;
            if (employeSelectionne.idEmploye == 0)
            {
                // Ajout pas encore enregistré : c'est déjà l'objet gardé par contexteModifications
                cible = employeSelectionne;
            }
            else
            {
                // FindAsync cherche d'abord dans contexteModifications, sinon dans la table
                var trouve = await contexteModifications.Employes.FindAsync(employeSelectionne.idEmploye);
                if (trouve == null)
                {
                    MessageBox.Show("Cet employé n'existe plus. Rafraîchissez la page.", "Modification impossible",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                cible = trouve;
            }

            CopierFicheDans(cible);

            // EF compare avec les valeurs d'origine : rien n'a changé ?
            if (contexteModifications.Entry(cible).State == EntityState.Unchanged)
            {
                MessageBox.Show("Aucune valeur n'a été changée.", "Modifier",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            MessageBox.Show("L'employé " + cible.prenom + " " + cible.nom + " a été modifié.\n\nCliquez sur Enregistrer pour conserver vos changements.",
                            "Modification en attente", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ChargerEmployes();
        }

        // Suppression de l'employé sélectionné : mise en attente du bouton Enregistrer
        private async void SupprimerEmploye()
        {
            if (employeSelectionne == null)
            {
                AucuneSelection("un employé");
                return;
            }

            Employe employe = employeSelectionne;
            string nomComplet = employe.prenom + " " + employe.nom;

            var reponse = MessageBox.Show("Voulez-vous supprimer l'employé " + nomComplet + TexteId(employe.idEmploye) + " ?",
                                          "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (reponse != DialogResult.Yes)
                return;

            // Ajout pas encore enregistré : on annule simplement l'ajout
            if (EstAjoutEnAttente(employe))
            {
                contexteModifications.Entry(employe).State = EntityState.Detached;

                MessageBox.Show("L'ajout de l'employé " + nomComplet + " a été annulé.", "Ajout annulé",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                ViderFicheEmploye();
                ChargerEmployes();
                return;
            }

            // Clé étrangère employes_projets.id_employe : l'employé ne doit plus être affecté à un projet
            int nbAffectations;
            using (var context = new PostgreSQLDbContext())
            {
                nbAffectations = await context.EmployesProjets.CountAsync(ep => ep.idEmploye == employe.idEmploye);
            }
            nbAffectations += AjoutsEnAttente<EmployeProjet>().Count(ep => ep.idEmploye == employe.idEmploye);

            if (nbAffectations > 0)
            {
                MessageBox.Show("L'employé " + nomComplet + " n'a pas été supprimé :\n\n"
                                + "- Il est affecté à " + nbAffectations + " projet(s).\n\n"
                                + "Retirez d'abord ses affectations (page Employés_Projets ou Projets d'un employé), puis réessayez.",
                                "Suppression impossible", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // FindAsync cherche d'abord dans contexteModifications (employé déjà modifié), sinon dans la table
            var cible = await contexteModifications.Employes.FindAsync(employe.idEmploye);
            if (cible == null)
            {
                ElementIntrouvable();
                return;
            }

            contexteModifications.Employes.Remove(cible);

            MessageBox.Show("L'employé " + nomComplet + " a été supprimé.\n\nCliquez sur Enregistrer pour conserver vos changements.",
                            "Suppression en attente", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ViderFicheEmploye();
            ChargerEmployes();
        }

        // Vérifie la fiche employé : les règles sont dans la classe métier Validation.
        // Le délégué (lambda) range chaque erreur signalée dans la liste affichée par l'interface.
        private List<string> ErreursFicheEmploye()
        {
            var saisie = new Employe { prenom = "", nom = "" };
            CopierFicheDans(saisie);

            List<string> erreurs = new List<string>();
            Validation.ValiderEmploye(saisie, message => erreurs.Add("- " + message));
            return erreurs;
        }

        // Copie les valeurs de la fiche dans un employé
        private void CopierFicheDans(Employe employe)
        {
            employe.prenom = rtbPrenom.Text.Trim();
            employe.nom = rtbNom.Text.Trim();
            employe.dateEmbauche = dtpDateEmbauche.Value.Date;

            if (dtpDateFinEmploi.Checked)
                employe.dateFinEmploi = dtpDateFinEmploi.Value.Date;
            else
                employe.dateFinEmploi = null;

            if (cboDepartementEmploye.SelectedValue is int idDepartement)
                employe.idDepartement = idDepartement;
            else
                employe.idDepartement = null;

            employe.salaire = nudSalaire.Value;
        }

        // Grille Employés_Projets : affiche « ID - Nom » au lieu de l'ID seul (la valeur reste l'ID)
        private void dgvEmployesProjets_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.Value is not int id)
                return;

            string colonne = dgvEmployesProjets.Columns[e.ColumnIndex].DataPropertyName;

            Dictionary<int, string>? noms = null;
            if (colonne == "idEmploye")
                noms = nomsEmployesAffectation;
            else if (colonne == "idProjet")
                noms = nomsProjetsAffectation;
            else if (colonne == "idRole")
                noms = nomsRolesAffectation;

            if (noms != null && noms.TryGetValue(id, out string? nom))
            {
                e.Value = id + " - " + nom;
                e.FormattingApplied = true;
            }
        }

        // Après chaque chargement : aucune ligne sélectionnée au départ (grilles des pages de tables)
        private void dgvSansSelection_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            var grille = (DataGridView)sender;
            grille.ClearSelection();
            grille.CurrentCell = null;
        }

        // Affiche dans la fiche l'employé choisi dans la grille
        private void RemplirFicheEmploye(Employe employe)
        {
            employeSelectionne = employe;

            // ID vide pour un ajout pas encore enregistré
            if (employe.idEmploye == 0)
                rtbIdEmploye.Text = "";
            else
                rtbIdEmploye.Text = employe.idEmploye.ToString();

            rtbPrenom.Text = employe.prenom;
            rtbNom.Text = employe.nom;
            dtpDateEmbauche.Value = employe.dateEmbauche;

            if (employe.dateFinEmploi != null)
            {
                dtpDateFinEmploi.Value = employe.dateFinEmploi.Value;
                dtpDateFinEmploi.Checked = true;
            }
            else
            {
                dtpDateFinEmploi.Value = DateTime.Today;
                dtpDateFinEmploi.Checked = false;
            }

            if (employe.idDepartement != null)
                cboDepartementEmploye.SelectedValue = employe.idDepartement.Value;
            else
                cboDepartementEmploye.SelectedIndex = -1;

            nudSalaire.Value = Math.Min(employe.salaire ?? 0, nudSalaire.Maximum);
        }

        // ID vide pour les lignes en attente : PostgreSQL ne leur a pas encore donné de numéro.
        // Sert pour Employés, Départements, Projets et Rôles (la 1re colonne est l'ID).
        private void dgvIdEnAttente_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == 0 && e.Value is int id && id == 0)
            {
                e.Value = "";
                e.FormattingApplied = true;
            }
        }

        // Bouton Vider : remet la fiche employé à vide
        private void ViderFicheEmploye()
        {
            employeSelectionne = null;
            rtbIdEmploye.Text = "";
            rtbPrenom.Text = "";
            rtbNom.Text = "";
            dtpDateEmbauche.Value = DateTime.Today;
            dtpDateFinEmploi.Value = DateTime.Today;
            dtpDateFinEmploi.Checked = false;
            cboDepartementEmploye.SelectedIndex = -1;
            nudSalaire.Value = 0;
        }

        // Affiche la liste des erreurs. Retourne true s'il y en a (l'ajout doit être bloqué).
        private bool AfficherErreurs(string titre, List<string> erreurs)
        {
            if (erreurs.Count == 0)
                return false;

            MessageBox.Show(titre + " :\n\n" + string.Join("\n", erreurs),
                            "Saisie invalide", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return true;
        }

        // Message après un ajout réussi dans contexteModifications
        private void ConfirmerAjout(string texte)
        {
            MessageBox.Show(texte + "\n\nCliquez sur Enregistrer pour conserver vos changements.",
                            "Ajout en attente", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ----- Départements

        private async void AjouterDepartement()
        {
            if (departementSelectionne != null)
            {
                BloquerAjout("Ce département existe déjà" + TexteId(departementSelectionne.idDepartement));
                return;
            }

            string nom = rtbNomDepartement.Text.Trim();

            List<string> erreurs = new List<string>();

            // Règles de la table departements : la classe Validation signale chaque erreur par le délégué
            Validation.ValiderDepartement(new Departement { nomDepartement = nom }, message => erreurs.Add("- " + message));

            if (AfficherErreurs("Le département n'a pas été ajouté", erreurs))
                return;

            // Contrainte d'unicité sur nom_departement
            using (var context = new PostgreSQLDbContext())
            {
                bool nomPris = await context.Set<Departement>().AnyAsync(d => d.nomDepartement == nom)
                               || ValeurEnAttente<Departement>(d => d.nomDepartement == nom, d => false);

                if (!Validation.ValiderNomUnique(nomPris, "Un département", nom, message => erreurs.Add("- " + message)))
                {
                    AfficherErreurs("Le département n'a pas été ajouté", erreurs);
                    return;
                }
            }

            contexteModifications.Set<Departement>().Add(new Departement { nomDepartement = nom });

            ConfirmerAjout("Le département " + nom + " a été ajouté.");
            ViderFicheDepartement();
            ChargerDepartements();
        }

        private void ViderFicheDepartement()
        {
            departementSelectionne = null;
            rtbIdDepartement.Text = "";
            rtbNomDepartement.Text = "";
        }

        // ----- Projets

        private async void AjouterProjet()
        {
            if (projetSelectionne != null)
            {
                BloquerAjout("Ce projet existe déjà" + TexteId(projetSelectionne.idProjet));
                return;
            }

            string nom = rtbNomProjet.Text.Trim();
            DateTime dateDebut = dtpDateDebutProjet.Value.Date;
            DateTime? dateFin = null;
            if (dtpDateFinProjet.Checked)
                dateFin = dtpDateFinProjet.Value.Date;

            List<string> erreurs = new List<string>();

            // Règles de la table projets : la classe Validation signale chaque erreur par le délégué
            Validation.ValiderProjet(new Projet { nomProjet = nom, dateDebut = dateDebut, dateFin = dateFin },
                                     message => erreurs.Add("- " + message));

            if (AfficherErreurs("Le projet n'a pas été ajouté", erreurs))
                return;

            // Contrainte d'unicité projets_nom_projet_key : le nom ne doit pas déjà être utilisé
            using (var context = new PostgreSQLDbContext())
            {
                bool nomPris = await context.Projets.AnyAsync(p => p.nomProjet == nom)
                               || ValeurEnAttente<Projet>(p => p.nomProjet == nom, p => false);

                if (!Validation.ValiderNomUnique(nomPris, "Un projet", nom, message => erreurs.Add("- " + message)))
                {
                    AfficherErreurs("Le projet n'a pas été ajouté", erreurs);
                    return;
                }
            }

            contexteModifications.Projets.Add(new Projet
            {
                nomProjet = nom,
                dateDebut = dateDebut,
                dateFin = dateFin
            });

            ConfirmerAjout("Le projet " + nom + " a été ajouté.");
            ViderFicheProjet();
            ChargerProjets();
        }

        // Contraintes d'unicité : un élément ajouté ou modifié, pas encore enregistré,
        // a-t-il déjà cette valeur ? estLuiMeme exclut l'élément qu'on est en train de modifier.
        private bool ValeurEnAttente<T>(Func<T, bool> memeValeur, Func<T, bool> estLuiMeme) where T : class
        {
            return contexteModifications.ChangeTracker.Entries<T>()
                .Where(entree => entree.State == EntityState.Added || entree.State == EntityState.Modified)
                .Select(entree => entree.Entity)
                .Any(element => !estLuiMeme(element) && memeValeur(element));
        }

        private void ViderFicheProjet()
        {
            projetSelectionne = null;
            rtbIdProjet.Text = "";
            rtbNomProjet.Text = "";
            dtpDateDebutProjet.Value = DateTime.Today;
            dtpDateFinProjet.Value = DateTime.Today;
            dtpDateFinProjet.Checked = false;
        }

        // ----- Rôles

        private async void AjouterRole()
        {
            if (roleSelectionne != null)
            {
                BloquerAjout("Ce rôle existe déjà" + TexteId(roleSelectionne.idRole));
                return;
            }

            string nom = rtbNomRole.Text.Trim();

            List<string> erreurs = new List<string>();

            // Règles de la table roles : la classe Validation signale chaque erreur par le délégué
            Validation.ValiderRole(new Role { nomRole = nom }, message => erreurs.Add("- " + message));

            if (AfficherErreurs("Le rôle n'a pas été ajouté", erreurs))
                return;

            // Contrainte d'unicité sur nom_role
            using (var context = new PostgreSQLDbContext())
            {
                bool nomPris = await context.Roles.AnyAsync(r => r.nomRole == nom)
                               || ValeurEnAttente<Role>(r => r.nomRole == nom, r => false);

                if (!Validation.ValiderNomUnique(nomPris, "Un rôle", nom, message => erreurs.Add("- " + message)))
                {
                    AfficherErreurs("Le rôle n'a pas été ajouté", erreurs);
                    return;
                }
            }

            contexteModifications.Roles.Add(new Role { nomRole = nom });

            ConfirmerAjout("Le rôle " + nom + " a été ajouté.");
            ViderFicheRole();
            ChargerRoles();
        }

        private void ViderFicheRole()
        {
            roleSelectionne = null;
            rtbIdRole.Text = "";
            rtbNomRole.Text = "";
        }

        // ----- Employés_Projets

        private async void AjouterAffectation()
        {
            if (affectationSelectionnee != null)
            {
                BloquerAjout("Cette affectation existe déjà (employé " + affectationSelectionnee.idEmploye
                             + ", projet " + affectationSelectionnee.idProjet + ")");
                return;
            }

            int? choixEmploye = cboEmployeAffectation.SelectedValue as int?;
            int? choixProjet = cboProjetAffectation.SelectedValue as int?;
            int? choixRole = cboRoleAffectation.SelectedValue as int?;

            List<string> erreurs = new List<string>();
            Validation.ValiderAffectation(choixEmploye, choixProjet, choixRole, message => erreurs.Add("- " + message));

            if (AfficherErreurs("L'affectation n'a pas été ajoutée", erreurs))
                return;

            int idEmploye = choixEmploye ?? 0;
            int idProjet = choixProjet ?? 0;
            int idRole = choixRole ?? 0;


            // Clé primaire (id_employe, id_projet) : déjà ajoutée et pas encore enregistrée ?
            bool dejaEnAttente = AjoutsEnAttente<EmployeProjet>()
                .Any(ep => ep.idEmploye == idEmploye && ep.idProjet == idProjet);

            using (var context = new PostgreSQLDbContext())
            {
                // Clé primaire : déjà présente dans la table ?
                bool dejaAffecte = dejaEnAttente
                    || await context.EmployesProjets.AnyAsync(ep => ep.idEmploye == idEmploye && ep.idProjet == idProjet);
                Validation.ValiderAffectationUnique(dejaAffecte, idEmploye, idProjet, message => erreurs.Add("- " + message));

                // Clés étrangères : l'employé, le projet et le rôle doivent encore exister
                bool employeExiste = await context.Employes.AnyAsync(emp => emp.idEmploye == idEmploye);
                bool projetExiste = await context.Projets.AnyAsync(p => p.idProjet == idProjet);
                bool roleExiste = await context.Roles.AnyAsync(r => r.idRole == idRole);
                Validation.ValiderExistence(employeExiste, "L'employé choisi", message => erreurs.Add("- " + message));
                Validation.ValiderExistence(projetExiste, "Le projet choisi", message => erreurs.Add("- " + message));
                Validation.ValiderExistence(roleExiste, "Le rôle choisi", message => erreurs.Add("- " + message));
            }

            if (AfficherErreurs("L'affectation n'a pas été ajoutée", erreurs))
                return;

            contexteModifications.EmployesProjets.Add(new EmployeProjet
            {
                idEmploye = idEmploye,
                idProjet = idProjet,
                idRole = idRole
            });

            ConfirmerAjout("L'employé " + idEmploye + " a été affecté au projet " + idProjet + " avec le rôle " + idRole + ".");
            ViderFicheAffectation();
            ChargerEmployesProjets();
        }

        private void ViderFicheAffectation()
        {
            affectationSelectionnee = null;
            cboEmployeAffectation.Enabled = true;
            cboProjetAffectation.Enabled = true;
            cboEmployeAffectation.SelectedIndex = -1;
            cboEmployeAffectation.Text = "";
            cboProjetAffectation.SelectedIndex = -1;
            cboRoleAffectation.SelectedIndex = -1;
        }

        // ----- Méthodes communes à la modification

        // " (ID 12)", ou rien pour un ajout pas encore enregistré
        private string TexteId(int id)
        {
            if (id == 0)
                return "";
            return " (ID " + id + ")";
        }

        // Ajouter alors qu'une ligne de la grille est sélectionnée
        private void BloquerAjout(string existeDeja)
        {
            MessageBox.Show(existeDeja + ".\n\nPour changer ses informations, cliquez sur Modifier.\n"
                            + "Pour ajouter un nouvel élément, cliquez d'abord sur Vider.",
                            "Élément existant", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        // Modifier sans ligne sélectionnée
        private void AucuneSelection(string quoi)
        {
            MessageBox.Show("Sélectionnez d'abord " + quoi + " dans la liste.", "Aucune sélection",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        // La ligne a été supprimée de la table depuis son affichage
        private void ElementIntrouvable()
        {
            MessageBox.Show("Cet élément n'existe plus. Rafraîchissez la page.", "Modification impossible",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        // true si l'objet est un ajout pas encore enregistré (il est déjà dans contexteModifications)
        private bool EstAjoutEnAttente(object element)
        {
            return contexteModifications.ChangeTracker.Entries()
                .Any(entree => entree.Entity == element && entree.State == EntityState.Added);
        }

        // Après la copie de la fiche : message de confirmation, ou "rien n'a changé".
        // Retourne true si la modification est en attente.
        private bool ConfirmerModification(object cible, string texte)
        {
            if (contexteModifications.Entry(cible).State == EntityState.Unchanged)
            {
                MessageBox.Show("Aucune valeur n'a été changée.", "Modifier",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }

            MessageBox.Show(texte + "\n\nCliquez sur Enregistrer pour conserver vos changements.",
                            "Modification en attente", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return true;
        }

        // ----- Méthodes communes à la suppression

        // Demande confirmation. Retourne true si l'utilisateur répond Oui.
        private bool ConfirmerSuppression(string question)
        {
            var reponse = MessageBox.Show(question, "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            return reponse == DialogResult.Yes;
        }

        // Supprimer un ajout pas encore enregistré : on annule simplement l'ajout
        private void AnnulerAjout(object element, string texte)
        {
            contexteModifications.Entry(element).State = EntityState.Detached;
            MessageBox.Show(texte, "Ajout annulé", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Suppression refusée à cause d'une clé étrangère
        private void BloquerSuppression(string titre, string raison, string conseil)
        {
            MessageBox.Show(titre + " :\n\n- " + raison + "\n\n" + conseil,
                            "Suppression impossible", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        // Suppression mise en attente du bouton Enregistrer
        private void ConfirmerSuppressionEnAttente(string texte)
        {
            MessageBox.Show(texte + "\n\nCliquez sur Enregistrer pour conserver vos changements.",
                            "Suppression en attente", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ----- Suppression d'un département

        private async void SupprimerDepartement()
        {
            if (departementSelectionne == null)
            {
                AucuneSelection("un département");
                return;
            }

            Departement departement = departementSelectionne;
            string nom = departement.nomDepartement;

            if (!ConfirmerSuppression("Voulez-vous supprimer le département " + nom + TexteId(departement.idDepartement) + " ?"))
                return;

            if (EstAjoutEnAttente(departement))
            {
                AnnulerAjout(departement, "L'ajout du département " + nom + " a été annulé.");
                ViderFicheDepartement();
                ChargerDepartements();
                return;
            }

            // Clé étrangère employes.id_departement : aucun employé ne doit être dans ce département
            int nbEmployes;
            using (var context = new PostgreSQLDbContext())
            {
                nbEmployes = await context.Employes.CountAsync(emp => emp.idDepartement == departement.idDepartement);
            }
            nbEmployes += AjoutsEnAttente<Employe>().Count(emp => emp.idDepartement == departement.idDepartement);

            if (nbEmployes > 0)
            {
                BloquerSuppression("Le département " + nom + " n'a pas été supprimé",
                                   "Il contient " + nbEmployes + " employé(s).",
                                   "Déplacez ou retirez d'abord ses employés (page Employés par département), puis réessayez.");
                return;
            }

            var cible = await contexteModifications.Set<Departement>().FindAsync(departement.idDepartement);
            if (cible == null)
            {
                ElementIntrouvable();
                return;
            }

            contexteModifications.Set<Departement>().Remove(cible);

            ConfirmerSuppressionEnAttente("Le département " + nom + " a été supprimé.");
            ViderFicheDepartement();
            ChargerDepartements();
        }

        // ----- Suppression d'un projet

        private async void SupprimerProjet()
        {
            if (projetSelectionne == null)
            {
                AucuneSelection("un projet");
                return;
            }

            Projet projet = projetSelectionne;
            string nom = projet.nomProjet;

            if (!ConfirmerSuppression("Voulez-vous supprimer le projet " + nom + TexteId(projet.idProjet) + " ?"))
                return;

            if (EstAjoutEnAttente(projet))
            {
                AnnulerAjout(projet, "L'ajout du projet " + nom + " a été annulé.");
                ViderFicheProjet();
                ChargerProjets();
                return;
            }

            // Clé étrangère employes_projets.id_projet : aucun employé ne doit être affecté au projet
            int nbAffectations;
            using (var context = new PostgreSQLDbContext())
            {
                nbAffectations = await context.EmployesProjets.CountAsync(ep => ep.idProjet == projet.idProjet);
            }
            nbAffectations += AjoutsEnAttente<EmployeProjet>().Count(ep => ep.idProjet == projet.idProjet);

            if (nbAffectations > 0)
            {
                BloquerSuppression("Le projet " + nom + " n'a pas été supprimé",
                                   nbAffectations + " employé(s) y sont affectés.",
                                   "Retirez d'abord ces affectations (page Employés_Projets ou Employés par projet), puis réessayez.");
                return;
            }

            var cible = await contexteModifications.Projets.FindAsync(projet.idProjet);
            if (cible == null)
            {
                ElementIntrouvable();
                return;
            }

            contexteModifications.Projets.Remove(cible);

            ConfirmerSuppressionEnAttente("Le projet " + nom + " a été supprimé.");
            ViderFicheProjet();
            ChargerProjets();
        }

        // ----- Suppression d'un rôle

        private async void SupprimerRole()
        {
            if (roleSelectionne == null)
            {
                AucuneSelection("un rôle");
                return;
            }

            Role role = roleSelectionne;
            string nom = role.nomRole;

            if (!ConfirmerSuppression("Voulez-vous supprimer le rôle " + nom + TexteId(role.idRole) + " ?"))
                return;

            if (EstAjoutEnAttente(role))
            {
                AnnulerAjout(role, "L'ajout du rôle " + nom + " a été annulé.");
                ViderFicheRole();
                ChargerRoles();
                return;
            }

            // Clé étrangère employes_projets.id_role : aucune affectation ne doit utiliser ce rôle
            int nbAffectations;
            using (var context = new PostgreSQLDbContext())
            {
                nbAffectations = await context.EmployesProjets.CountAsync(ep => ep.idRole == role.idRole);
            }
            nbAffectations += AjoutsEnAttente<EmployeProjet>().Count(ep => ep.idRole == role.idRole);

            if (nbAffectations > 0)
            {
                BloquerSuppression("Le rôle " + nom + " n'a pas été supprimé",
                                   "Il est utilisé dans " + nbAffectations + " affectation(s).",
                                   "Changez d'abord le rôle de ces affectations (page Employés_Projets), puis réessayez.");
                return;
            }

            var cible = await contexteModifications.Roles.FindAsync(role.idRole);
            if (cible == null)
            {
                ElementIntrouvable();
                return;
            }

            contexteModifications.Roles.Remove(cible);

            ConfirmerSuppressionEnAttente("Le rôle " + nom + " a été supprimé.");
            ViderFicheRole();
            ChargerRoles();
        }

        // ----- Suppression d'une affectation (aucune autre table ne dépend de employes_projets)

        private async void SupprimerAffectation()
        {
            if (affectationSelectionnee == null)
            {
                AucuneSelection("une affectation");
                return;
            }

            EmployeProjet affectation = affectationSelectionnee;
            string texte = "l'affectation de l'employé " + affectation.idEmploye + " au projet " + affectation.idProjet;

            if (!ConfirmerSuppression("Voulez-vous supprimer " + texte + " ?"))
                return;

            if (EstAjoutEnAttente(affectation))
            {
                AnnulerAjout(affectation, "L'ajout de " + texte + " a été annulé.");
                ViderFicheAffectation();
                ChargerEmployesProjets();
                return;
            }

            var cible = await contexteModifications.EmployesProjets.FindAsync(affectation.idEmploye, affectation.idProjet);
            if (cible == null)
            {
                ElementIntrouvable();
                return;
            }

            contexteModifications.EmployesProjets.Remove(cible);

            ConfirmerSuppressionEnAttente("L'affectation de l'employé " + affectation.idEmploye + " au projet "
                                          + affectation.idProjet + " a été supprimée.");
            ViderFicheAffectation();
            ChargerEmployesProjets();
        }

        // ----- Modification d'un département

        private void RemplirFicheDepartement(Departement departement)
        {
            departementSelectionne = departement;
            rtbIdDepartement.Text = departement.idDepartement == 0 ? "" : departement.idDepartement.ToString();
            rtbNomDepartement.Text = departement.nomDepartement;
        }

        private async void ModifierDepartement()
        {
            if (departementSelectionne == null)
            {
                AucuneSelection("un département");
                return;
            }

            string nom = rtbNomDepartement.Text.Trim();

            List<string> erreurs = new List<string>();

            // Règles de la table departements : la classe Validation signale chaque erreur par le délégué
            Validation.ValiderDepartement(new Departement { nomDepartement = nom }, message => erreurs.Add("- " + message));

            if (AfficherErreurs("Le département n'a pas été modifié", erreurs))
                return;

            // Contrainte d'unicité sur nom_departement : aucun autre département ne doit porter ce nom
            using (var context = new PostgreSQLDbContext())
            {
                int idActuel = departementSelectionne.idDepartement;
                bool nomPris = await context.Set<Departement>().AnyAsync(d => d.nomDepartement == nom && d.idDepartement != idActuel)
                               || ValeurEnAttente<Departement>(d => d.nomDepartement == nom,
                                                               d => d == departementSelectionne || (idActuel != 0 && d.idDepartement == idActuel));

                if (!Validation.ValiderNomUnique(nomPris, "Un autre département", nom, message => erreurs.Add("- " + message)))
                {
                    AfficherErreurs("Le département n'a pas été modifié", erreurs);
                    return;
                }
            }

            Departement? cible = departementSelectionne;
            if (!EstAjoutEnAttente(cible))
                cible = await contexteModifications.Set<Departement>().FindAsync(departementSelectionne.idDepartement);

            if (cible == null)
            {
                ElementIntrouvable();
                return;
            }

            cible.nomDepartement = nom;

            if (ConfirmerModification(cible, "Le département " + nom + " a été modifié."))
                ChargerDepartements();
        }

        // ----- Modification d'un projet

        private void RemplirFicheProjet(Projet projet)
        {
            projetSelectionne = projet;
            rtbIdProjet.Text = projet.idProjet == 0 ? "" : projet.idProjet.ToString();
            rtbNomProjet.Text = projet.nomProjet;
            dtpDateDebutProjet.Value = projet.dateDebut;

            if (projet.dateFin != null)
            {
                dtpDateFinProjet.Value = projet.dateFin.Value;
                dtpDateFinProjet.Checked = true;
            }
            else
            {
                dtpDateFinProjet.Value = DateTime.Today;
                dtpDateFinProjet.Checked = false;
            }
        }

        private async void ModifierProjet()
        {
            if (projetSelectionne == null)
            {
                AucuneSelection("un projet");
                return;
            }

            string nom = rtbNomProjet.Text.Trim();
            DateTime dateDebut = dtpDateDebutProjet.Value.Date;
            DateTime? dateFin = null;
            if (dtpDateFinProjet.Checked)
                dateFin = dtpDateFinProjet.Value.Date;

            List<string> erreurs = new List<string>();

            // Règles de la table projets : la classe Validation signale chaque erreur par le délégué
            Validation.ValiderProjet(new Projet { nomProjet = nom, dateDebut = dateDebut, dateFin = dateFin },
                                     message => erreurs.Add("- " + message));

            if (AfficherErreurs("Le projet n'a pas été modifié", erreurs))
                return;

            // Contrainte d'unicité projets_nom_projet_key : aucun autre projet ne doit porter ce nom
            using (var context = new PostgreSQLDbContext())
            {
                int idActuel = projetSelectionne.idProjet;
                bool nomPris = await context.Projets.AnyAsync(p => p.nomProjet == nom && p.idProjet != idActuel)
                               || ValeurEnAttente<Projet>(p => p.nomProjet == nom,
                                                          p => p == projetSelectionne || (idActuel != 0 && p.idProjet == idActuel));

                if (!Validation.ValiderNomUnique(nomPris, "Un autre projet", nom, message => erreurs.Add("- " + message)))
                {
                    AfficherErreurs("Le projet n'a pas été modifié", erreurs);
                    return;
                }
            }

            Projet? cible = projetSelectionne;
            if (!EstAjoutEnAttente(cible))
                cible = await contexteModifications.Projets.FindAsync(projetSelectionne.idProjet);

            if (cible == null)
            {
                ElementIntrouvable();
                return;
            }

            cible.nomProjet = nom;
            cible.dateDebut = dateDebut;
            cible.dateFin = dateFin;

            if (ConfirmerModification(cible, "Le projet " + nom + " a été modifié."))
                ChargerProjets();
        }

        // ----- Modification d'un rôle

        private void RemplirFicheRole(Role role)
        {
            roleSelectionne = role;
            rtbIdRole.Text = role.idRole == 0 ? "" : role.idRole.ToString();
            rtbNomRole.Text = role.nomRole;
        }

        private async void ModifierRole()
        {
            if (roleSelectionne == null)
            {
                AucuneSelection("un rôle");
                return;
            }

            string nom = rtbNomRole.Text.Trim();

            List<string> erreurs = new List<string>();

            // Règles de la table roles : la classe Validation signale chaque erreur par le délégué
            Validation.ValiderRole(new Role { nomRole = nom }, message => erreurs.Add("- " + message));

            if (AfficherErreurs("Le rôle n'a pas été modifié", erreurs))
                return;

            // Contrainte d'unicité sur nom_role : aucun autre rôle ne doit porter ce nom
            using (var context = new PostgreSQLDbContext())
            {
                int idActuel = roleSelectionne.idRole;
                bool nomPris = await context.Roles.AnyAsync(r => r.nomRole == nom && r.idRole != idActuel)
                               || ValeurEnAttente<Role>(r => r.nomRole == nom,
                                                        r => r == roleSelectionne || (idActuel != 0 && r.idRole == idActuel));

                if (!Validation.ValiderNomUnique(nomPris, "Un autre rôle", nom, message => erreurs.Add("- " + message)))
                {
                    AfficherErreurs("Le rôle n'a pas été modifié", erreurs);
                    return;
                }
            }

            Role? cible = roleSelectionne;
            if (!EstAjoutEnAttente(cible))
                cible = await contexteModifications.Roles.FindAsync(roleSelectionne.idRole);

            if (cible == null)
            {
                ElementIntrouvable();
                return;
            }

            cible.nomRole = nom;

            if (ConfirmerModification(cible, "Le rôle " + nom + " a été modifié."))
                ChargerRoles();
        }

        // ----- Modification d'une affectation (Employés_Projets)
        // La clé primaire (id_employe, id_projet) ne change pas : seul id_role peut être modifié.

        private async void RemplirFicheAffectation(EmployeProjet affectation)
        {
            affectationSelectionnee = affectation;

            cboProjetAffectation.SelectedValue = affectation.idProjet;
            cboRoleAffectation.SelectedValue = affectation.idRole;
            cboEmployeAffectation.Enabled = false;
            cboProjetAffectation.Enabled = false;

            // La liste des employés n'en contient que 50 : on écrit directement « ID - Prénom Nom »
            cboEmployeAffectation.SelectedIndex = -1;
            cboEmployeAffectation.Text = affectation.idEmploye.ToString();

            using (var context = new PostgreSQLDbContext())
            {
                string? nomComplet = await context.Employes
                    .Where(emp => emp.idEmploye == affectation.idEmploye)
                    .Select(emp => emp.prenom + " " + emp.nom)
                    .FirstOrDefaultAsync();

                // L'utilisateur a choisi une autre ligne pendant la requête : on ne change rien
                if (affectationSelectionnee == affectation && nomComplet != null)
                    cboEmployeAffectation.Text = affectation.idEmploye + " - " + nomComplet;
            }
        }

        private async void ModifierRoleAffectation()
        {
            if (affectationSelectionnee == null)
            {
                AucuneSelection("une affectation");
                return;
            }

            int? choixRole = cboRoleAffectation.SelectedValue as int?;

            List<string> erreurs = new List<string>();
            if (!Validation.ValiderChoixRole(choixRole, message => erreurs.Add("- " + message)))
            {
                AfficherErreurs("Le rôle n'a pas été modifié", erreurs);
                return;
            }

            int idRole = choixRole ?? 0;

            // Clé étrangère : le rôle choisi doit encore exister
            using (var context = new PostgreSQLDbContext())
            {
                bool existe = await context.Roles.AnyAsync(r => r.idRole == idRole);

                if (!Validation.ValiderExistence(existe, "Le rôle choisi", message => erreurs.Add("- " + message)))
                {
                    AfficherErreurs("Le rôle n'a pas été modifié", erreurs);
                    return;
                }
            }

            EmployeProjet? cible = affectationSelectionnee;
            if (!EstAjoutEnAttente(cible))
                cible = await contexteModifications.EmployesProjets.FindAsync(affectationSelectionnee.idEmploye, affectationSelectionnee.idProjet);

            if (cible == null)
            {
                ElementIntrouvable();
                return;
            }

            cible.idRole = idRole;

            if (ConfirmerModification(cible, "Le rôle de l'employé " + cible.idEmploye + " sur le projet "
                                             + cible.idProjet + " est maintenant le rôle " + idRole + "."))
                ChargerEmployesProjets();
        }

        // Retire l'employé sélectionné de son département (id_departement devient vide)
        private async void btnRetirerEmployeDepartement_Click(object sender, EventArgs e)
        {
            if (employeSelectionneDep == null)
            {
                AucuneSelection("un employé");
                return;
            }

            Employe employe = employeSelectionneDep;
            string nomComplet = employe.prenom + " " + employe.nom;

            if (!ConfirmerSuppression("Voulez-vous retirer l'employé " + nomComplet + " du département "
                                      + cboFiltreDepartement.Text + " ?\n\nIl restera dans la table Employés, sans département."))
                return;

            var cible = await contexteModifications.Employes.FindAsync(employe.idEmploye);
            if (cible == null)
            {
                ElementIntrouvable();
                return;
            }

            // id_departement peut être vide dans la table employes
            cible.idDepartement = null;

            if (ConfirmerModification(cible, "L'employé " + nomComplet + " a été retiré du département "
                                             + cboFiltreDepartement.Text + "."))
            {
                ViderFicheEmployeDep();
                ChargerEmployesDuDepartement();
            }
        }

        private void btnModifierRole_Click(object sender, EventArgs e)
        {
            if (pageActive == panelEmployesProjets)
                ModifierRoleAffectation();
            else if (pageActive == panelEmployesParProjets)
                ModifierRoleLigne(ligneEmployeProjetSel, cboRoleEmployeProjet, "un employé", ChargerEmployesAssignes);
            else if (pageActive == panelProjetsUnEmploye)
                ModifierRoleLigne(ligneProjetEmployeSel, cboRoleProjetEmploye, "un projet", ChargerProjetsAssignes);
        }

        private void dgvEmployesDuDepartement_SelectionChanged(object sender, EventArgs e)
        {
            // Aucune ligne sélectionnée : la section « Employé sélectionné » est vide
            if (dgvEmployesDuDepartement.CurrentRow == null || dgvEmployesDuDepartement.SelectedCells.Count == 0)
            {
                ViderFicheEmployeDep();
                return;
            }

            if (dgvEmployesDuDepartement.CurrentRow.DataBoundItem is Employe employe)
                RemplirFicheEmployeDep(employe);
        }

        private void dgvEmployesAssignes_SelectionChanged(object sender, EventArgs e)
        {
            // Aucune ligne sélectionnée : la section « Employé sélectionné » est vide
            if (dgvEmployesAssignes.CurrentRow == null || dgvEmployesAssignes.SelectedCells.Count == 0)
            {
                ViderSelectionEmployeProjet();
                return;
            }

            if (dgvEmployesAssignes.CurrentRow.DataBoundItem is LigneAffectation ligne)
            {
                ligneEmployeProjetSel = ligne;
                rtbIdEmployeSelProjet.Text = ligne.idEmploye.ToString();
                rtbPrenomEmployeSelProjet.Text = ligne.prenom;
                rtbNomEmployeSelProjet.Text = ligne.nom;
                cboRoleEmployeProjet.SelectedValue = ligne.idRole;
            }
        }

        private void dgvProjetsAssignes_SelectionChanged(object sender, EventArgs e)
        {
            // Aucune ligne sélectionnée : la section « Projet sélectionné » est vide
            if (dgvProjetsAssignes.CurrentRow == null || dgvProjetsAssignes.SelectedCells.Count == 0)
            {
                ViderSelectionProjetEmploye();
                return;
            }

            if (dgvProjetsAssignes.CurrentRow.DataBoundItem is LigneAffectation ligne)
            {
                ligneProjetEmployeSel = ligne;
                rtbIdProjetSel.Text = ligne.idProjet.ToString();
                rtbNomProjetSel.Text = ligne.nomProjet;
                cboRoleProjetEmploye.SelectedValue = ligne.idRole;
            }
        }

        private void ViderSelectionEmployeProjet()
        {
            ligneEmployeProjetSel = null;
            rtbIdEmployeSelProjet.Text = "";
            rtbPrenomEmployeSelProjet.Text = "";
            rtbNomEmployeSelProjet.Text = "";
            cboRoleEmployeProjet.SelectedIndex = -1;
        }

        private void ViderSelectionProjetEmploye()
        {
            ligneProjetEmployeSel = null;
            rtbIdProjetSel.Text = "";
            rtbNomProjetSel.Text = "";
            cboRoleProjetEmploye.SelectedIndex = -1;
        }

        private void ViderAssignationEmploye()
        {
            cboEmployesDisponibles.SelectedIndex = -1;
            cboEmployesDisponibles.Text = "";
            cboRoleAssignationEmploye.SelectedIndex = -1;
        }

        private void ViderAssignationProjet()
        {
            cboProjetsDisponibles.SelectedIndex = -1;
            cboRoleAssignationProjet.SelectedIndex = -1;
        }

        // Employés pas encore affectés au projet affiché, 50 à la fois (recherche par ID ou par nom)
        private async void ChargerEmployesDisponibles(string texte, bool ouvrirListe)
        {
            if (cboFiltreProjet.SelectedValue is not int idProjet)
                return;

            using (var context = new PostgreSQLDbContext())
            {
                var employes = await context.Employes
                    .Where(emp => !emp.employesProjets.Any(ep => ep.idProjet == idProjet))
                    .Where(emp => (emp.idEmploye.ToString() + " " + emp.prenom + " " + emp.nom).ToLower().Contains(texte.ToLower()))
                    .OrderBy(emp => emp.nom)
                    .ThenBy(emp => emp.prenom)
                    .Take(50)
                    .Select(emp => new { emp.idEmploye, nomComplet = emp.idEmploye + " - " + emp.prenom + " " + emp.nom })
                    .ToListAsync();

                // L'utilisateur a tapé autre chose pendant la requête : on ignore ce résultat
                if (ouvrirListe && cboEmployesDisponibles.Text != texte)
                    return;

                cboEmployesDisponibles.DisplayMember = "nomComplet";
                cboEmployesDisponibles.ValueMember = "idEmploye";
                cboEmployesDisponibles.DataSource = employes;
                cboEmployesDisponibles.SelectedIndex = -1;

                if (ouvrirListe)
                {
                    cboEmployesDisponibles.DroppedDown = true;
                    cboEmployesDisponibles.Text = texte;
                    cboEmployesDisponibles.SelectionStart = texte.Length;
                    Cursor.Current = Cursors.Default;
                }
            }
        }

        // Recherche pendant la frappe dans la liste des employés disponibles
        private void cboEmployesDisponibles_TextUpdate(object sender, EventArgs e)
        {
            ChargerEmployesDisponibles(cboEmployesDisponibles.Text, true);
        }

        // Projets pas encore affectés à l'employé affiché
        private async void ChargerProjetsDisponibles()
        {
            if (cboFiltreEmploye.SelectedValue is not int idEmploye)
                return;

            using (var context = new PostgreSQLDbContext())
            {
                cboProjetsDisponibles.DisplayMember = "nomProjet";
                cboProjetsDisponibles.ValueMember = "idProjet";
                cboProjetsDisponibles.DataSource = await context.Projets
                    .Where(p => !p.employesProjets.Any(ep => ep.idEmploye == idEmploye))
                    .OrderBy(p => p.nomProjet)
                    .ToListAsync();
                cboProjetsDisponibles.SelectedIndex = -1;
            }
        }

        // ----- Méthodes communes aux deux pages de relations avec les projets
        // Le délégué Action reçu dit quoi faire après le changement (vider la section, recharger la grille).

        // Ajoute une affectation en attente du bouton Enregistrer
        private async void AssignerAffectation(int? choixEmploye, int? choixProjet, int? choixRole, Action apresAjout)
        {
            List<string> erreurs = new List<string>();
            Validation.ValiderAffectation(choixEmploye, choixProjet, choixRole, message => erreurs.Add("- " + message));

            if (AfficherErreurs("L'assignation n'a pas été ajoutée", erreurs))
                return;

            int idEmploye = choixEmploye ?? 0;
            int idProjet = choixProjet ?? 0;
            int idRole = choixRole ?? 0;

            // Affectation déjà gardée par contexteModifications (même clé primaire) ?
            var dejaSuivie = contexteModifications.ChangeTracker.Entries<EmployeProjet>()
                .FirstOrDefault(entree => entree.Entity.idEmploye == idEmploye && entree.Entity.idProjet == idProjet);

            // Retirée puis assignée de nouveau avant d'enregistrer : on annule le retrait
            if (dejaSuivie != null && dejaSuivie.State == EntityState.Deleted)
            {
                dejaSuivie.State = EntityState.Unchanged;
                dejaSuivie.Entity.idRole = idRole;

                MessageBox.Show("Le retrait de cette affectation a été annulé.", "Assignation",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                apresAjout();
                return;
            }

            using (var context = new PostgreSQLDbContext())
            {
                // Clé primaire (id_employe, id_projet)
                bool dejaAffecte = dejaSuivie != null
                    || await context.EmployesProjets.AnyAsync(ep => ep.idEmploye == idEmploye && ep.idProjet == idProjet);
                Validation.ValiderAffectationUnique(dejaAffecte, idEmploye, idProjet, message => erreurs.Add("- " + message));

                // Clés étrangères
                bool employeExiste = await context.Employes.AnyAsync(emp => emp.idEmploye == idEmploye);
                bool projetExiste = await context.Projets.AnyAsync(p => p.idProjet == idProjet);
                bool roleExiste = await context.Roles.AnyAsync(r => r.idRole == idRole);
                Validation.ValiderExistence(employeExiste, "L'employé choisi", message => erreurs.Add("- " + message));
                Validation.ValiderExistence(projetExiste, "Le projet choisi", message => erreurs.Add("- " + message));
                Validation.ValiderExistence(roleExiste, "Le rôle choisi", message => erreurs.Add("- " + message));
            }

            if (AfficherErreurs("L'assignation n'a pas été ajoutée", erreurs))
                return;

            contexteModifications.EmployesProjets.Add(new EmployeProjet
            {
                idEmploye = idEmploye,
                idProjet = idProjet,
                idRole = idRole
            });

            ConfirmerAjout("L'employé " + idEmploye + " a été assigné au projet " + idProjet + ".");
            apresAjout();
        }

        // Retire une affectation (en attente du bouton Enregistrer)
        private async void RetirerAffectation(LigneAffectation ligne, string question, Action recharger)
        {
            if (!ConfirmerSuppression(question))
                return;

            // FindAsync cherche d'abord dans contexteModifications (y compris un ajout en attente)
            var cible = await contexteModifications.EmployesProjets.FindAsync(ligne.idEmploye, ligne.idProjet);
            if (cible == null)
            {
                ElementIntrouvable();
                return;
            }

            if (EstAjoutEnAttente(cible))
            {
                AnnulerAjout(cible, "L'assignation qui n'était pas encore enregistrée a été annulée.");
                recharger();
                return;
            }

            contexteModifications.EmployesProjets.Remove(cible);

            ConfirmerSuppressionEnAttente("L'affectation de l'employé " + ligne.idEmploye + " au projet " + ligne.idProjet + " a été retirée.");
            recharger();
        }

        // Modifie le rôle d'une affectation (en attente du bouton Enregistrer)
        private async void ModifierRoleLigne(LigneAffectation? ligne, ComboBox cboRole, string quoi, Action recharger)
        {
            if (ligne == null)
            {
                AucuneSelection(quoi);
                return;
            }

            int? choixRole = cboRole.SelectedValue as int?;

            List<string> erreurs = new List<string>();
            if (!Validation.ValiderChoixRole(choixRole, message => erreurs.Add("- " + message)))
            {
                AfficherErreurs("Le rôle n'a pas été modifié", erreurs);
                return;
            }

            int idRole = choixRole ?? 0;

            // Clé étrangère : le rôle choisi doit encore exister
            using (var context = new PostgreSQLDbContext())
            {
                bool existe = await context.Roles.AnyAsync(r => r.idRole == idRole);

                if (!Validation.ValiderExistence(existe, "Le rôle choisi", message => erreurs.Add("- " + message)))
                {
                    AfficherErreurs("Le rôle n'a pas été modifié", erreurs);
                    return;
                }
            }

            var cible = await contexteModifications.EmployesProjets.FindAsync(ligne.idEmploye, ligne.idProjet);
            if (cible == null)
            {
                ElementIntrouvable();
                return;
            }

            cible.idRole = idRole;

            if (ConfirmerModification(cible, "Le rôle de l'employé " + ligne.idEmploye + " sur le projet "
                                             + ligne.idProjet + " est maintenant " + cboRole.Text + "."))
                recharger();
        }

        // Changements gardés dans contexteModifications et pas encore enregistrés
        private int NombreChangementsEnAttente()
        {
            return contexteModifications.ChangeTracker.Entries()
                .Count(entree => entree.State != EntityState.Unchanged);
        }

        // Avertit avant de quitter la page s'il reste des changements non enregistrés.
        // Retourne false si l'utilisateur veut rester sur la page.
        private bool PeutQuitterPage(Panel destination)
        {
            // On reste sur la même page : rien n'est perdu
            if (destination == pageActive)
                return true;

            int nb = NombreChangementsEnAttente();
            if (nb == 0)
                return true;

            var reponse = MessageBox.Show("Vous avez " + nb + " changement(s) non enregistré(s).\n\n"
                                          + "Voulez-vous quitter la page sans enregistrer ? Vos changements seront perdus.",
                                          "Changements non enregistrés", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (reponse != DialogResult.Yes)
                return false;

            // L'utilisateur accepte de perdre ses changements
            contexteModifications.ChangeTracker.Clear();
            return true;
        }

        // Même avertissement quand on ferme l'application
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            int nb = NombreChangementsEnAttente();
            if (nb == 0)
                return;

            var reponse = MessageBox.Show("Vous avez " + nb + " changement(s) non enregistré(s).\n\n"
                                          + "Voulez-vous fermer l'application sans enregistrer ? Vos changements seront perdus.",
                                          "Changements non enregistrés", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (reponse != DialogResult.Yes)
                e.Cancel = true;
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