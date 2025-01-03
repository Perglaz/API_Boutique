public class GestionProduitDTO
{
    public int Id { get; set; }
    public string Nom { get; set; } = null!;
    public int Clients { get; set; } // nombre de clients
    public int Commandes { get; set; } // nombre de commandes
    public int Quantite { get; set; } // quantité totale commandée
    public string Derniere_commande { get; set; } = null!; // date de la dernière commande

    public GestionProduitDTO() { }

    public GestionProduitDTO(GestionProduit gestionProduit)
    {
        Id = gestionProduit.Id;
        Nom = gestionProduit.Nom;
        Clients = gestionProduit.Clients;
        Commandes = gestionProduit.Commandes;
        Quantite = gestionProduit.Quantite;
        Derniere_commande = gestionProduit.Derniere_commande.ToString("yyyy-MM-dd"); // faire un cas spécial s'il n'y a pas de commande ?
    }
}
