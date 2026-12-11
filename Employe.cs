
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CorrigeEF;

[Table("employes", Schema = "entreprise")]
public class Employe
{
	[Key]
	[Column("id_employe")]
	public int idEmploye { get; set; }

	public required string prenom { get; set; }
	public required string nom { get; set; }

    [Column("date_embauche", TypeName = "date")]
    public DateTime dateEmbauche { get; set; }

    [Column("date_fin_emploi", TypeName = "date")]
    public DateTime? dateFinEmploi { get; set; }

    [Column("id_departement")]
	public int? idDepartement { get; set; }

	public decimal? salaire { get; set; }

	// Relation avec Departement
	[ForeignKey(nameof(idDepartement))]
	public Departement? departement { get; set; }

	// Relation avec EmployeProjet
	public ICollection<EmployeProjet> employesProjets { get; set; }
		= new List<EmployeProjet>();
}
