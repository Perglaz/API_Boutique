public class GestionClientDTO
{
    public int Id { get; set; } // id du client
    public string Nom { get; set; } = null!; // nom du client
    public List<ProduitInfo> Produits { get; set; } = new(); // Liste des produits avec totaux

    public GestionClientDTO() { }

    public GestionClientDTO(Client client, List<Commande> commandes)
    {
        Id = client.Id;
        Nom = client.Nom;

        // Génération des produits à partir des commandes
        Produits = commandes
            .Where(c => c.Client.Id == Id) // Filtrer les commandes pour ce client
            .GroupBy(c => c.Produit) // Grouper par produit
            .Select(g => new ProduitInfo
            {
                Id = g.Key.Id,
                Nom = g.Key.Nom,
                Total = g.Sum(cmd => cmd.Quantite * cmd.Produit.Prix),
            })
            .ToList();
    }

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
