namespace BoutiqueWeb.UnitTests;

using FluentAssertions;

[TestClass]
public class UnitTestProduit
{
    [TestMethod]
    [ExpectedException(typeof(ArgumentOutOfRangeException))]
    public void CommandeQuantiteInvalide1()
    {
        Produit produit = new();

        produit.Prix = -1; // Quantité négative, ce qui doit déclencher une exception
    }
}
