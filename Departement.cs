
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CorrigeEF;

[Table("departements", Schema = "entreprise")]
public class Departement
{
	[Key]
	[Column("id_departement")]
	public int idDepartement { get; set; }

	[Column("nom_departement")]
	public required string nomDepartement { get; set; }

	// Relation 1-N avec Employe
	public ICollection<Employe> employes { get; set; }
		= new List<Employe>();
}
