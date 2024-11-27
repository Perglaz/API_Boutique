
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
            Nom = "Lespiaucq", // Attention aux commandes, ne pas vexer
            Prenom = "Nicolas",
            Adresse = "109 Av. Roul, 33400 Talence", // ENSC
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
        Produit yearbook = new()
        {
            Nom = "Yearbook",
            Prix = 12,
            Type = TypeProduit.bureautique

        };
        Produit saturne = new() 
        {
            Nom = "Saturne",
            Prix = 50,
            Type = TypeProduit.mobilier

        };
        Produit ibm = new()
        {
            Nom = "IBM",
            Prix = 212 000 000  ,
            Type = TypeProduit.electronique

        };
        context.Produits.AddRange(
            ana,
            yearbook,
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