namespace BoutiqueWeb.UnitTests;

using FluentAssertions;

[TestClass]
public class UnitTestGestionCommande
{
    [TestMethod]
    public void TestCreerResumeCommandes()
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
        Produit pcDeClaverie = new()
        {
            Nom = "Pc de Claverie",
            Prix = 348, // penser à augmenter le prix pour les partiels , ou l'espionnage industrielle
            Type = TypeProduit.bureautique,
        };
        Produit reliqueDeLaMort = new()
        {
            Nom = "Relique de la mort",
            Prix = 2,
            Type = TypeProduit.mobilier,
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
            Produit = ana,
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
            Produit = yearbook,
            Quantite = 5,
            Date = DateTime.Parse("2024-05-01"),
        };
        Commande com5 = new()
        {
            Client = lea,
            Produit = reliqueDeLaMort,
            Quantite = 3,
            Date = DateTime.Parse("2024-12-21"),
        };
        Commande com6 = new()
        {
            Client = charline,
            Produit = reliqueDeLaMort,
            Quantite = 1,
            Date = DateTime.Parse("2024-02-15"),
        };
        // types
        /*
        List<GestionCommande> bureautiques = new List<GestionCommande>()
        {
            new GestionCommande(com3.Date, com3),
        };
        
        List<GestionCommande> bureautiques = new List<GestionCommande>()
        {
            new GestionCommande(com3.Date, com3),
        };
        List<GestionCommande> bureautiques = new List<GestionCommande>()
        {
            new GestionCommande(com3.Date, com3),
        };*:

        /*
        List<GestionCommande> CreerResumeCommandes(
            IEnumerable<Commande> commandes,
            string? type,
            DateTime? apres
        );*/
    }
}
