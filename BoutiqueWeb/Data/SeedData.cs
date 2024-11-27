
namespace ApiUniversity.Data;

public static class SeedData
{
    public static void Init()
    {
        using var context = new BoutiqueContext();
        // Look for existing content
        if (context.Clients.Any())
        {
            return;   // DB already filled
        }

        // Add clients
        Client carson = new()
        {
            Nom = "Alexander",
            Prenom = "Carson",
            Adresse = "",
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
            carson,
            alonso,
            anand,
            barzdukas
        );

        // Add produits
        Produit chemistry = new()
        {
            Nom = "Chemistry",
            Prix = 3,
            Type = TypeProduit.mobilier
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
            chemistry,
            microeconomics,
            macroeconmics,
            calculus
        );

        // Add commandes
        context.Commandes.AddRange(
            new Commande
            {
                Client = carson,
                Produits = new List<Produit>{chemistry}, 
                Quantite = 0,
                Date = DateTime.Parse("2018-09-01")
            },
            new Commande
            {
                Client = carson,
                Produits = new List<Produit> { chemistry },
                Quantite = 0,
                Date = DateTime.Parse("2018-09-01")

            },
            new Commande
            {
                Client = alonso,
                Produits = new List<Produit> { chemistry },
                Quantite = 0,
                Date = DateTime.Parse("2018-09-01")

            },
            new Commande
            {
                Client = anand,
                Produits = new List<Produit> { chemistry },
                Quantite = 0,
                Date = DateTime.Parse("2018-09-01")
            },
            new Commande
            {
                Client = anand,
                Produits = new List<Produit> { chemistry },
                Quantite = 0,
                Date = DateTime.Parse("2018-09-01")
            },
            new Commande
            {
                Client = barzdukas,
                Produits = new List<Produit> { chemistry },
                Quantite = 0,
                Date = DateTime.Parse("2018-09-01")
            }
        );

        // Commit changes into DB
        context.SaveChanges();
    }
}