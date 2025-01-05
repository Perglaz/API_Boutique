namespace BoutiqueWeb.UnitTests;

using FluentAssertions;

// Ecrire "dotnet test" dans ce dossier
[TestClass]
public class UnitTest1
{
    /*
        public int CompterQuantite(List<Commande> commandes)
    public DateTime RechercheDerniereCommande(List<Commande> commandes)

        public static List<GestionCommande> CreerResumeCommandes(
        IEnumerable<Commande> commandes,
        string? type,
        DateTime? apres
    )
Écrivez une dizaine de test sur du métier c'est à dire sur des méthodes qui font quelque chose
(un peu comme getPrix, et donc pas les get et set et les constructeurs).
    
    faire des tests de null ?
    

    */
    // csharpier soucis ?
    // Add clients


    [TestMethod]
    public void TestRechercheDerniereCommande()
    {
        Client lea = new()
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

        // Add produits
        Produit ana = new()
        {
            Nom = "Ana ♥",
            Prix = Double.MaxValue,
            Type = TypeProduit.electronique,
        };
        Produit yearbook = new()
        {
            Nom = "Yearbook",
            Prix = 12,
            Type = TypeProduit.bureautique,
        };
        Produit saturne = new()
        {
            Nom = "Saturne",
            Prix = 50,
            Type = TypeProduit.mobilier,
        };

        // Add commandes
        Commande com1 = new()
        {
            Client = charline,
            Produit = ana,
            Quantite = 1,
            Date = DateTime.Parse("2025-01-01"),
        };

        Commande com2 = new()
        {
            Client = charline,
            Produit = saturne,
            Quantite = 5,
            Date = DateTime.Parse("2024-01-09"),
        };

        Commande com3 = new()
        {
            Client = lea,
            Produit = yearbook,
            Quantite = 10,
            Date = DateTime.Parse("2024-01-01"),
        };
        Commande com4 = new()
        {
            Client = lea,
            Produit = saturne,
            Quantite = 5,
            Date = DateTime.Parse("2024-05-01"),
        };

        List<Commande> commandes1 = new List<Commande>() { com1, com2, com3, com4 };
        DateTime derniereCommande1 = new DateTime(2025, 1, 1);
        /*
        Assert.AreEqual(
            derniereCommande1,
            commandes1.RechercheDerniereCommande(commandes1),
            "La dernière commande n'est pas à la bonne date."
        );

        //new DateTime(1, 1, 1)
        */
    }

    [TestMethod]
    public void TestCompterQuantite()
    {
        Client nicolas = new()
        {
            Nom = "Lespiaucq", // Attention aux commandes, ne pas vexer
            Prenom = "Nicolas",
            Adresse = "109 Av. Roul, 33400 Talence", // ENSC
        };
        Client lea = new()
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

        // Add produits
        Produit ana = new()
        {
            Nom = "Ana ♥",
            Prix = Double.MaxValue,
            Type = TypeProduit.electronique,
        };
        Produit yearbook = new()
        {
            Nom = "Yearbook",
            Prix = 12,
            Type = TypeProduit.bureautique,
        };
        Produit saturne = new()
        {
            Nom = "Saturne",
            Prix = 50,
            Type = TypeProduit.mobilier,
        };

        // Add commandes
        Commande com1 = new()
        {
            Client = charline,
            Produit = ana,
            Quantite = 1,
            Date = DateTime.Parse("2025-01-01"),
        };
        //public int CompterQuantite(List<Commande> commandes)
    }

    [TestMethod]
    public void Liaison_CLient_Produit()
    {
        var client1 = new Client()
        {
            Id = 1,
            Nom = "Testeur",
            Prenom = "Testing",
            Adresse = "??",
        };

        var produit1 = new Produit()
        {
            Id = 2,
            Nom = "Chaise",
            Prix = 5.8, // attention a bien mettre "M"
            Type = TypeProduit.mobilier,
        };

        var commande = new Commande()
        {
            Id = 1,
            Client = client1,
            Produit = produit1,
            Quantite = 2,
            Date = DateTime.Parse("2024-12-24"),
        };

        Assert.AreEqual(
            produit1.Id,
            commande.Produit.Id,
            "L'ID du produit de la commande ne correspond pas."
        );
        Console.WriteLine("Le test d'ID du produit a réussi.");
        Assert.AreEqual(
            "qeazq", //produit1.Nom,
            commande.Produit.Nom,
            "Le nom du produit de la commande ne correspond pas."
        );
    }
}
