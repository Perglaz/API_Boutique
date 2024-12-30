public class GestionProduitDTO
{
  public int Id { get; set; }
  public string Nom { get; set; } = null!;
  public int Commandes { get; set; }
  public string Derniere_commande { get; set; } = null!;

  public GestionProduitDTO() { }
  public GestionProduitDTO(GestionProduit gestionProduit)
  {
    Id = gestionProduit.Id;
    Nom = gestionProduit.Nom;
    Commandes = gestionProduit.Commandes;
    Derniere_commande = gestionProduit.Derniere_commande.ToString("yyyy-MM-dd");
  }

}