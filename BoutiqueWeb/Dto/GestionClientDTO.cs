public class GestionClientDTO
{
  public int Id { get; set; } //id du client
  public string Nom { get; set; } = null!; //nom du client
  public List<Produit> Produits {get;set;} //liste de produits achetés par client


  public GestionClientDTO() { }
  public GestionClientDTO(GestionClient gestionClient)
        {
            Id = gestionClient.Id;
            Nom = gestionClient.Nom;

            //je suis pas sûre à partir d'ici
        }
    }