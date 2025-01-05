namespace BoutiqueWeb.UnitTests;

using FluentAssertions;

[TestClass]
public class UnitTestCommande
{
    [TestMethod]
    [ExpectedException(typeof(ArgumentOutOfRangeException))]
    public void CommandeQuantiteInvalide1()
    {
        Commande commande = new();

        commande.Quantite = 0; // Quantité nulle, ce qui doit déclencher une exception
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentOutOfRangeException))]
    public void CommandeQuantiteInvalide2()
    {
        Commande commande = new();

        commande.Quantite = -1; // Quantité négative, ce qui doit déclencher une exception
    }
}
