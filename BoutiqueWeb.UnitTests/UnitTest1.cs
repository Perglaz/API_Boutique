namespace BoutiqueWeb.UnitTests;

// Ecrire "dotnet test" dans ce dossier
[TestClass]
public class UnitTest1
{
    /*    public int CompterClients(List<Commande> commandes) utiliser distinct plutot
        public int CompterQuantite(List<Commande> commandes)
    public DateTime RechercheDerniereCommande(List<Commande> commandes)

    ?     public static List<GestionCommande> CreerResumeCommandes(
        IEnumerable<Commande> commandes,
        string? type,
        DateTime? apres
    )
Écrivez une dizaine de test sur du métier c'est à dire sur des méthodes qui font quelque chose
(un peu comme getPrix, et donc pas les get et set et les constructeurs).
    test dans clients ?
    

    
    */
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
