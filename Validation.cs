using CorrigeEF;

namespace SGBDJOSEPH
{
    /*
        Logique métier : règles de validation des tables, d'après les contraintes de la base.

        Cette classe ne connaît pas l'interface graphique (aucun MessageBox, aucun contrôle).
        Quand une règle n'est pas respectée, elle appelle le délégué signalerErreur (Action<string>)
        reçu en paramètre. C'est l'interface qui décide quoi faire du message : dans Form1,
        chaque message est ajouté à une liste affichée ensuite dans un seul MessageBox.

        Chaque méthode retourne true si toutes les règles sont respectées.
    */
    public static class Validation
    {
        // Montant maximum d'une colonne numeric(12,2) : 10 chiffres avant la virgule, 2 après
        private const decimal SalaireMaximum = 9999999999.99m;

        // Texte obligatoire de type character varying(255)
        private static bool ValiderTexte(string valeur, string nomChamp, Action<string> signalerErreur)
        {
            if (string.IsNullOrWhiteSpace(valeur))
            {
                signalerErreur("Le champ « " + nomChamp + " » est obligatoire.");
                return false;
            }

            if (valeur.Length > 255)
            {
                signalerErreur("Le champ « " + nomChamp + " » contient " + valeur.Length + " caractères : le maximum est 255.");
                return false;
            }

            return true;
        }

        // Table employes
        public static bool ValiderEmploye(Employe employe, Action<string> signalerErreur)
        {
            bool valide = true;

            // prenom et nom : character varying(255), obligatoires
            if (!ValiderTexte(employe.prenom, "Prénom", signalerErreur))
                valide = false;
            if (!ValiderTexte(employe.nom, "Nom", signalerErreur))
                valide = false;

            // Règle logique : un emploi ne peut pas finir avant d'avoir commencé
            if (employe.dateFinEmploi != null && employe.dateFinEmploi < employe.dateEmbauche)
            {
                signalerErreur("La date de fin d'emploi (" + employe.dateFinEmploi.Value.ToShortDateString()
                    + ") est avant la date d'embauche (" + employe.dateEmbauche.ToShortDateString() + ").");
                valide = false;
            }

            // salaire : numeric(12,2)
            if (employe.salaire < 0)
            {
                signalerErreur("Le salaire ne peut pas être négatif.");
                valide = false;
            }
            else if (employe.salaire > SalaireMaximum)
            {
                signalerErreur("Le salaire dépasse le maximum permis (9 999 999 999,99).");
                valide = false;
            }

            return valide;
        }

        // Table departements
        public static bool ValiderDepartement(Departement departement, Action<string> signalerErreur)
        {
            // nom_departement : character varying(255), obligatoire
            return ValiderTexte(departement.nomDepartement, "Nom", signalerErreur);
        }

        // Table projets
        public static bool ValiderProjet(Projet projet, Action<string> signalerErreur)
        {
            // nom_projet : character varying(255), obligatoire
            bool valide = ValiderTexte(projet.nomProjet, "Nom", signalerErreur);

            // Règle logique : un projet ne peut pas finir avant d'avoir commencé
            if (projet.dateFin != null && projet.dateFin < projet.dateDebut)
            {
                signalerErreur("La date de fin (" + projet.dateFin.Value.ToShortDateString()
                    + ") est avant la date de début (" + projet.dateDebut.ToShortDateString() + ").");
                valide = false;
            }

            return valide;
        }

        // Table roles
        public static bool ValiderRole(Role role, Action<string> signalerErreur)
        {
            // nom_role : character varying(255), obligatoire
            return ValiderTexte(role.nomRole, "Nom", signalerErreur);
        }

        // Table employes_projets : les trois colonnes sont obligatoires (not null)
        public static bool ValiderAffectation(int? idEmploye, int? idProjet, int? idRole, Action<string> signalerErreur)
        {
            bool valide = true;

            if (idEmploye == null)
            {
                signalerErreur("Choisissez un employé dans la liste.");
                valide = false;
            }
            if (idProjet == null)
            {
                signalerErreur("Choisissez un projet dans la liste.");
                valide = false;
            }
            if (!ValiderChoixRole(idRole, signalerErreur))
                valide = false;

            return valide;
        }

        // Clé primaire (id_employe, id_projet) : un employé n'a qu'un seul rôle par projet
        public static bool ValiderAffectationUnique(bool dejaAffecte, int idEmploye, int idProjet, Action<string> signalerErreur)
        {
            if (dejaAffecte)
            {
                signalerErreur("L'employé " + idEmploye + " est déjà affecté au projet " + idProjet
                    + ". Un employé n'a qu'un seul rôle par projet : modifiez son rôle à la place.");
                return false;
            }
            return true;
        }

        // id_role : obligatoire (modification du rôle d'une affectation)
        public static bool ValiderChoixRole(int? idRole, Action<string> signalerErreur)
        {
            if (idRole == null)
            {
                signalerErreur("Choisissez un rôle dans la liste.");
                return false;
            }
            return true;
        }

        // Déplacement d'un employé : un département de destination différent de l'actuel
        public static bool ValiderDeplacement(int? idCible, int? idDepartementActuel, string nomCible, Action<string> signalerErreur)
        {
            if (idCible == null)
            {
                signalerErreur("Choisissez le département de destination dans « Déplacer vers ».");
                return false;
            }
            if (idCible == idDepartementActuel)
            {
                signalerErreur("L'employé est déjà dans le département " + nomCible + ".");
                return false;
            }
            return true;
        }

        // Contrainte d'unicité sur un nom (ex. projets.nom_projet).
        // L'interface cherche le nom dans la base et transmet le résultat.
        public static bool ValiderNomUnique(bool nomDejaUtilise, string element, string nom, Action<string> signalerErreur)
        {
            if (nomDejaUtilise)
            {
                signalerErreur(element + " porte déjà le nom « " + nom + " ». Ce nom doit être unique.");
                return false;
            }
            return true;
        }

        // Contrainte d'unicité sur le couple (prénom, nom) de la table employes (uq_nom_complet)
        public static bool ValiderNomCompletUnique(bool dejaUtilise, string element, string prenom, string nom, Action<string> signalerErreur)
        {
            if (dejaUtilise)
            {
                signalerErreur(element + " s'appelle déjà « " + prenom + " " + nom + " ». Le couple prénom et nom doit être unique.");
                return false;
            }
            return true;
        }

        // Clé étrangère : l'élément choisi doit encore exister dans sa table.
        // L'interface fait la recherche dans la base et transmet le résultat.
        public static bool ValiderExistence(bool existe, string elementChoisi, Action<string> signalerErreur)
        {
            if (!existe)
            {
                signalerErreur(elementChoisi + " n'existe plus. Rafraîchissez la page.");
                return false;
            }
            return true;
        }
    }
}
