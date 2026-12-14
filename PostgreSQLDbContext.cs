using Microsoft.EntityFrameworkCore;

namespace CorrigeEF;

public class PostgreSQLDbContext : DbContext
{
    public DbSet<Employe> Employes { get; set; }
    public DbSet<Projet> Projets { get; set; }
    public DbSet<Role> Roles { get; set; }
    public DbSet<EmployeProjet> EmployesProjets { get; set; }

    public DbSet<Departement> Departements { get; set; }

	public static string? MotDePassePostgres =>
        Environment.GetEnvironmentVariable("MotDePasseBD");

    public PostgreSQLDbContext() : base(UsePostgreSqlServerOptions()) { }

    protected static DbContextOptions UsePostgreSqlServerOptions()
    {
        string chaineConnexion = "Host=localhost; Database=postgres; Username=postgres; Password=" + MotDePassePostgres;
        return new DbContextOptionsBuilder().UseNpgsql(chaineConnexion).Options;

    }
}
