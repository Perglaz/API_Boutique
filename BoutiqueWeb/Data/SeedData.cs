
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
        Client Lea = new()
        {
            Nom = "Jourdan",
            Prenom = "Léa",
            Adresse = "Disneyland Paris",
        };
        
        Client charline = new()
        {
            Nom = "Montant",
            Prenom = "Charline",
            Adresse = "salle S110 ENSC",
        };
        Client barzdukas = new()
        {
            Nom = "Gytis",
            Prenom = "Barzdukas",
            Adresse = "",
        };
        context.Clients.AddRange(
            nicolas,
            Lea,
            charline,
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
            Prix = 212000000,
            Type = TypeProduit.electronique

        };
        Produit reliqueDeLaMort = new()
        {
            Nom = "Relique de la mort",
            Prix = 2,
            Type = TypeProduit.mobilier
        };

        Produit pcDeClaverie = new()
        {
            Nom = "Pc de Claverie",
            Prix = 348,     // penser à augmenter le prix pour les partiels , ou l'espionnage industrielle
            Type = TypeProduit.bureautique
        };
                Produit souris = new Produit()
        {
            Nom = "Souris informatique de l'ENSC",
            Prix = 5,
            Type = TypeProduit.bureautique
        };
        Produit papierToilette = new Produit()
        {
            Nom = "Papier toilette de l'ENSC",
            Prix = 0.5,
            Type = TypeProduit.mobilier
        };

        context.Produits.AddRange(
            ana,
            yearbook,
            saturne,
            ibm,
            reliqueDeLaMort,
            pcDeClaverie,
            souris,
            papierToilette

        );

        // Add commandes
        context.Commandes.AddRange(
            new Commande
            {
                Client = charline,
                Produit = ana,
                Quantite = 1,
                Date = DateTime.Parse("2018-09-01")
            },
            new Commande
            {
                Client = nicolas,
                Produit = yearbook,
                Quantite = 1,
                Date = DateTime.Parse("2018-09-01")

            },
            new Commande
            {
                Client = Lea,
                Produit = pcDeClaverie,
                Quantite = 3,
                Date = DateTime.Parse("2018-09-01")

            },
            new Commande
            {
                Client = charline,
                Produit = ibm,
                Quantite = 0,
                Date = DateTime.Parse("2018-09-01")
            },
            new Commande
            {
                Client = charline,
                Produit = saturne,
                Quantite = 1,
                Date = DateTime.Parse("2018-09-01")
            },
            new Commande
            {
                Client = barzdukas,
                Produit = reliqueDeLaMort,
                Quantite = 7,
                Date = DateTime.Parse("2018-09-01")
            }
        );

        // Commit changes into DB
        context.SaveChanges();
    }
}