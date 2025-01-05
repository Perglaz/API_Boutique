public class GestionClientDTO
{
    public int Id { get; set; } // id du client
    public string Nom { get; set; } = null!; // nom du client
    public List<ProduitInfo> Produits { get; set; } = new(); // Liste des produits avec totaux

    public GestionClientDTO() { }

    public GestionClientDTO(GestionClient gestionClient)
    {
        Id = gestionClient.Id;
        Nom = gestionClient.Nom;

        // Transformation de ProduitInfo en ProduitInfoDTO
        Produits = gestionClient
            .Produits.Select(p => new ProduitInfo
            {
                Id = p.Id,
                Nom = p.Nom,
                Total = p.Total,
            })
            .ToList();
    }
}
