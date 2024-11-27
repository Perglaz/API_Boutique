
namespace ApiUniversity.Data;

public static class SeedData
{
    public static void Init()
    {
        using var context = new BoutiqueContext();
        // Look for existing content
        if (context.Clients.Any())
        {
            return;   // BDD déjà remplie 
        }

        // Add clients
        Client nicolas = new()
        {
            Nom = "lesp", // Attention aux commandes, ne pas vexer
            Prenom = "Nicolas",
            Adresse = "109 Av. Roul, 33400 Talence",
        };
        Client alonso = new()
        {
            Nom = "Meredith",
            Prenom = "Alonso",
            Adresse = "",
        };
        Client anand = new()
        {
            Nom = "Arturo",
            Prenom = "Anand",
            Adresse = "",
        };
        Client barzdukas = new()
        {
            Nom = "Gytis",
            Prenom = "Barzdukas",
            Adresse = "",
        };
        context.Clients.AddRange(
            nicolas,
            alonso,
            anand,
            barzdukas
        );

        // Add produits
        Produit ana = new()
        {
            Nom = "Ana ♥",
            Prix = Double.MaxValue,
            Type = TypeProduit.electronique
        };
        Produit microeconomics = new()
        {
            Nom = "Microeconomics",
            Prix = 3,
            Type = TypeProduit.mobilier

        };
        Produit macroeconmics = new()
        {
            Nom = "Macroeconomics",
            Prix = 3,
            Type = TypeProduit.mobilier

        };
        Produit calculus = new()
        {
            Nom = "Calculus",
            Prix = 4,
            Type = TypeProduit.mobilier

        };
        context.Produits.AddRange(
            ana,
            microeconomics,
            macroeconmics,
            calculus
        );

        // Add commandes
        context.Commandes.AddRange(
            new Commande
            {
                Client = nicolas,
                Produit = ana, 
                Quantite = 0,
                Date = DateTime.Parse("2018-09-01")
            },
            new Commande
            {
                Client = nicolas,
                Produit = ana ,
                Quantite = 0,
                Date = DateTime.Parse("2018-09-01")

            },
            new Commande
            {
                Client = alonso,
                Produit = ana ,
                Quantite = 0,
                Date = DateTime.Parse("2018-09-01")

            },
            new Commande
            {
                Client = anand,
                Produit = ana ,
                Quantite = 0,
                Date = DateTime.Parse("2018-09-01")
            },
            new Commande
            {
                Client = anand,
                Produit = ana ,
                Quantite = 0,
                Date = DateTime.Parse("2018-09-01")
            },
            new Commande
            {
                Client = barzdukas,
                Produit = ana,
                Quantite = 0,
                Date = DateTime.Parse("2018-09-01")
            }
        );

        // Commit changes into DB
        context.SaveChanges();
    }
}