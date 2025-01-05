namespace BoutiqueWeb.UnitTests;

using FluentAssertions;

// Ecrire "dotnet test" dans ce dossier
[TestClass]
public class UnitTest1
{
    /*
        public int CompterQuantite(List<Commande> commandes)
    public DateTime RechercherDerniereCommande(List<Commande> commandes)

        public static List<GestionCommande> CreerResumeCommandes(
        IEnumerable<Commande> commandes,
        string? type,
        DateTime? apres
    )
Écrivez une dizaine de test sur du métier c'est à dire sur des méthodes qui font quelque chose
(un peu comme getPrix, et donc pas les get et set et les constructeurs).
    
    faire des tests de null ?
    

    */

    [TestMethod]
    public void TestRechercherDerniereCommande()
    {
        // Clients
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

        // Produits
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
        Produit ibm = new()
        {
            Nom = "IBM",
            Prix = 212000000,
            Type = TypeProduit.electronique,
        };
        Produit reliqueDeLaMort = new()
        {
            Nom = "Relique de la mort",
            Prix = 2,
            Type = TypeProduit.mobilier,
        };

        Produit pcDeClaverie = new()
        {
            Nom = "Pc de Claverie",
            Prix = 348, // penser à augmenter le prix pour les partiels , ou l'espionnage industrielle
            Type = TypeProduit.bureautique,
        };

        // Commandes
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
            Date = DateTime.Parse("2023-01-01"),
        };
        Commande com4 = new()
        {
            Client = lea,
            Produit = saturne,
            Quantite = 5,
            Date = DateTime.Parse("2024-05-01"),
        };
        Commande com5 = new()
        {
            Client = lea,
            Produit = pcDeClaverie,
            Quantite = 3,
            Date = DateTime.Parse("2024-12-21"),
        };
        Commande com6 = new()
        {
            Client = charline,
            Produit = ibm,
            Quantite = 0,
            Date = DateTime.Parse("2024-02-15"),
        };
        Commande com7 = new()
        {
            Client = lea,
            Produit = saturne,
            Quantite = 1,
            Date = DateTime.Parse("2024-10-04"),
        };
        Commande com8 = new()
        {
            Client = charline,
            Produit = reliqueDeLaMort,
            Quantite = 7,
            Date = DateTime.Parse("2018-09-01"),
        };

        Commande com9 = new()
        {
            Client = lea,
            Produit = reliqueDeLaMort,
            Quantite = 7,
            Date = DateTime.Parse("2026-09-01"),
        };

        List<Commande> commandes1 = new List<Commande>() { com1, com2, com3, com4 };
        DateTime derniereCommande1 = new DateTime(2025, 1, 1);

        List<Commande> commandes2 = new List<Commande>() { com5, com6, com7, com8 };
        DateTime derniereCommande2 = new DateTime(2024, 12, 21);

        List<Commande> commandes3 = new List<Commande>()
        {
            com1,
            com2,
            com3,
            com4,
            com5,
            com6,
            com7,
            com8,
            com9,
        };
        DateTime derniereCommande3 = new DateTime(2026, 9, 1);

        GestionProduit gestionProduit = new GestionProduit(); // sert juste à appeler RechercherDerniereCommande

        Assert.AreEqual(
            derniereCommande1,
            gestionProduit.RechercherDerniereCommande(commandes1),
            "La dernière commande n'est pas à la bonne date."
        );
        Assert.AreEqual(
            derniereCommande2,
            gestionProduit.RechercherDerniereCommande(commandes2),
            "La dernière commande n'est pas à la bonne date."
        );
        Assert.AreEqual(
            derniereCommande3,
            gestionProduit.RechercherDerniereCommande(commandes3),
            "La dernière commande n'est pas à la bonne date."
        );
    }

    [TestMethod]
    public void TestCompterQuantite()
    {
        // Clients
        Client lea = new()
        {
            Nom = "Jourdan",
            Prenom = "Léa",
            Adresse = "Disneyland Paris",
        };
        // Produits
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

        // Commandes
        Commande com1 = new()
        {
            Client = lea,
            Produit = ana,
            Quantite = 1,
            Date = DateTime.Parse("2025-01-01"),
        };

        Commande com2 = new()
        {
            Client = lea,
            Produit = ana,
            Quantite = 5,
            Date = DateTime.Parse("2024-01-09"),
        };

        Commande com3 = new()
        {
            Client = lea,
            Produit = ana,
            Quantite = 10,
            Date = DateTime.Parse("2023-01-01"),
        };
        Commande com4 = new()
        {
            Client = lea,
            Produit = yearbook,
            Quantite = 5,
            Date = DateTime.Parse("2024-05-01"),
        };
        Commande com5 = new()
        {
            Client = lea,
            Produit = yearbook,
            Quantite = 3,
            Date = DateTime.Parse("2024-12-21"),
        };
        Commande com6 = new()
        {
            Client = lea,
            Produit = yearbook,
            Quantite = 0,
            Date = DateTime.Parse("2024-02-15"),
        };
        Commande com7 = new()
        {
            Client = lea,
            Produit = saturne,
            Quantite = 1,
            Date = DateTime.Parse("2024-10-04"),
        };
        Commande com8 = new()
        {
            Client = lea,
            Produit = saturne,
            Quantite = 7,
            Date = DateTime.Parse("2018-09-01"),
        };

        Commande com9 = new()
        {
            Client = lea,
            Produit = saturne,
            Quantite = 7,
            Date = DateTime.Parse("2026-09-01"),
        };
        List<Commande> commandesAna1 = new List<Commande>() { com1, com2, com3 };
        int anaQuantite1 = 16;
        List<Commande> commandesAna2 = new List<Commande>() { com1, com2 };
        int anaQuantite2 = 6;

        List<Commande> commandesYearbook1 = new List<Commande>() { com4, com5, com6 };
        int yearbookQuantite1 = 8;
        List<Commande> commandesYearbook2 = new List<Commande>() { com4, com5 };
        int yearbookQuantite2 = 8;

        List<Commande> commandesSaturne1 = new List<Commande>() { com7, com8, com9 };
        int saturneQuantite1 = 15;
        List<Commande> commandesSaturne2 = new List<Commande>() { com7, com8 };
        int saturneQuantite2 = 8;

        GestionProduit gestionProduit = new GestionProduit(); // sert juste à appeler CompterQuantite
        Assert.AreEqual(
            anaQuantite1,
            gestionProduit.CompterQuantite(commandesAna1),
            "La quantité n'est pas la bonne"
        );
        Assert.AreEqual(
            anaQuantite2,
            gestionProduit.CompterQuantite(commandesAna2),
            "La quantité n'est pas la bonne"
        );
        Assert.AreEqual(
            yearbookQuantite1,
            gestionProduit.CompterQuantite(commandesYearbook1),
            "La quantité n'est pas la bonne"
        );
        Assert.AreEqual(
            yearbookQuantite2,
            gestionProduit.CompterQuantite(commandesYearbook2),
            "La quantité n'est pas la bonne"
        );
        Assert.AreEqual(
            saturneQuantite1,
            gestionProduit.CompterQuantite(commandesSaturne1),
            "La quantité n'est pas la bonne"
        );
        Assert.AreEqual(
            saturneQuantite2,
            gestionProduit.CompterQuantite(commandesSaturne2),
            "La quantité n'est pas la bonne"
        );
    }

    [TestMethod]
    public void TestCreerResumeCommandes
        public static List<GestionCommande> CreerResumeCommandes(

}
