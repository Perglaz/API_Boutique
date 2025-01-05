public class ProduitDTO
{
    public int Id { get; set; }
    public string Nom { get; set; } = null!;
    public double Prix { get; set; }
    public string Type { get; set; } = null!; // mobilier, bureautique ou électronique

    public ProduitDTO() { }

    public ProduitDTO(Produit produit)
    {
        Id = produit.Id;
        Nom = produit.Nom;
        Prix = produit.Prix;
        Type = produit.Type.ToString();
    }
}
