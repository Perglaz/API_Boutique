using System.Globalization;

public class GestionProduit
{
  public int Id { get; set; }
  public string Nom { get; set; } = null!;
  public int Commandes { get; set; }
  public DateTime Derniere_commande { get; set; }

  public GestionProduit() { }
  public GestionProduit(GestionProduitDTO gestionProduitDTO)
  {
    Id = gestionProduitDTO.Id;
    Nom = gestionProduitDTO.Nom;
    Commandes = gestionProduitDTO.Commandes;
    CultureInfo provider = CultureInfo.InvariantCulture; // à vérifier, inutile de base
    Derniere_commande = DateTime.ParseExact(gestionProduitDTO.Derniere_commande, "yyyy-mm-dd", provider); // à vérifier, inutile de base
  }

}