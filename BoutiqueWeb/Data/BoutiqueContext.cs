using Microsoft.EntityFrameworkCore;

public class BoutiqueContext : DbContext
{
    public DbSet<Client> Clients { get; set; } = null!;
    public DbSet<Produit> Produits { get; set; } = null!;
    public DbSet<GestionProduit> GestionProduits { get; set; } = null!; // peut être inutile
    public DbSet<GestionClient> GestionClients { get; set; } = null!; // peut être inutile

    public DbSet<Commande> Commandes { get; set; } = null!;

    public string DbPath { get; private set; }

    public BoutiqueContext()
    {
        // Path to SQLite database file
        DbPath = "BoutiqueWeb.db";
    }

    // The following configures EF to create a SQLite database file locally
    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        // Use SQLite as database
        options.UseSqlite($"Data Source={DbPath}");
        // Optional: log SQL queries to console
        //options.LogTo(Console.WriteLine, new[] { DbLoggerCategory.Database.Command.Name }, LogLevel.Information);
    }
}
