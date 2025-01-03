public class Produit
{
    public int Id { get; set; }
    public string Nom { get; set; } = null!;
    public double Prix { get; set; }
    public TypeProduit Type { get; set; } // mobilier, bureautique ou électronique

    public Produit() { }

    public Produit(ProduitDTO produitDTO)
    {
        Id = produitDTO.Id;
        Nom = produitDTO.Nom;
        Prix = produitDTO.Prix;
        Type = (TypeProduit)Enum.Parse(typeof(TypeProduit), produitDTO.Type); //conversion string en enum pour exigence affichage
    }
}
