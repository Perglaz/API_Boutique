namespace BoutiqueWeb.UnitTests;

using FluentAssertions;

[TestClass]
public class UnitTestGestionCommande
{
    [TestMethod]
    public void TestCreerResumeCommandesType()
    {
        // Clients
     /*   Client lea = new()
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
       
        List<GestionCommande> bureautiques1 = new List<GestionCommande>()
        {
            new GestionCommande(com3.Date, com3),
        };
        List<GestionCommande> bureautiques2 = new List<GestionCommande>()
        {
            new GestionCommande(com4.Date, com4),
        };
        List<GestionCommande> electronique1 = new List<GestionCommande>()
        {
            new GestionCommande(com1.Date, com1),
        };
        List<GestionCommande> electronique2 = new List<GestionCommande>()
        {
            new GestionCommande(com2.Date, com2),
        };
        List<GestionCommande> mobilier1 = new List<GestionCommande>()
        {
            new GestionCommande(com5.Date, com5),
        };
        List<GestionCommande> mobilier2 = new List<GestionCommande>()
        {
            new GestionCommande(com6.Date, com6),
        };


        List<GestionCommande> bureautique = new List<GestionCommande> () {bureautiques1,bureautiques2};
        List<GestionCommande> electronique = new List<GestionCommande> () {electronique1,electronique2};
        List<GestionCommande> mobilier = new List<GestionCommande> () {mobilier1,mobilier2};
        List<GestionCommande> commandes = new List<GestionCommande> () {bureautiques1,bureautiques2,electronique1,electronique2,mobilier1,mobilier2};
        
        
        CollectionAssert.AreEquivalent(bureautique, CreerResumeCommandes(
            commandes,
            "bureautique")); //On testait que le type était bien le bon

            //On comptait également tester que le filtrage de la date était correctement fait, mais nous avons pas réussi à régler nos erreurs de compilations à temps
   */       //Puis, on aurait voulu faire un dernier test avec le filtre par date et par type
    }
}
