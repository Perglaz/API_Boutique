public class Produit
{
    public int Id { get; set; }
    public string Nom { get; set; } = null!;
    private double prix;
    public double Prix
    {
        get { return prix; }
        set
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(value),
                    "Le prix ne doit pas être négatif."
                );
            }
            prix = value;
        }
    }
    public TypeProduit Type { get; set; } // mobilier, bureautique ou électronique

    public Produit() { }

    public Produit(ProduitDTO produitDTO)
    {
        Id = produitDTO.Id;
        Nom = produitDTO.Nom;
        Prix = produitDTO.Prix;
        Type = (TypeProduit)Enum.Parse(typeof(TypeProduit), produitDTO.Type); //conversion string en enum pour l'affichage
    }
}
