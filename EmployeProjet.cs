
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CorrigeEF;

[Table("employes_projets", Schema = "entreprise")]
[PrimaryKey(nameof(idEmploye), nameof(idProjet))]
public class EmployeProjet
{
	[Column("id_employe")]
	public int idEmploye { get; set; }

	[Column("id_projet")]
	public int idProjet { get; set; }

	[Column("id_role")]
	public int idRole { get; set; }

	// Relation avec Employe
	[ForeignKey(nameof(idEmploye))]
	public Employe employe { get; set; } = null!;

	// Relation avec Projet
	[ForeignKey(nameof(idProjet))]
	public Projet projet { get; set; } = null!;

	// Relation avec Role
	[ForeignKey(nameof(idRole))]
	public Role role { get; set; } = null!;
}
