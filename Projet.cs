
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CorrigeEF;

[Table("projets", Schema = "entreprise")]
public class Projet
{
	[Key]
	[Column("id_projet")]
	public int idProjet { get; set; }

	[Column("nom_projet")]
	public required string nomProjet { get; set; }

    [Column("date_debut", TypeName = "date")]
    public DateTime dateDebut { get; set; }

    [Column("date_fin", TypeName = "date")]
    public DateTime? dateFin { get; set; }

    // Relation avec EmployeProjet
    public ICollection<EmployeProjet> employesProjets { get; set; }
		= new List<EmployeProjet>();
}
