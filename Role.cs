
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CorrigeEF;

[Table("roles", Schema = "entreprise")]
public class Role
{
	[Key]
	[Column("id_role")]
	public int idRole { get; set; }

	[Column("nom_role")]
	public required string nomRole { get; set; }

	// Relation avec EmployeProjet
	public ICollection<EmployeProjet> employesProjets { get; set; }
		= new List<EmployeProjet>();
}
