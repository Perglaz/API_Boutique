public class GestionClient
{
  public int Id { get; set; } //id du client
  public string Nom { get; set; } = null!; //nom du client
public List<Produit> Produits {get;set;} //liste de produits achetés par client


  public GestionClient() { }

  public GestionClient(List<Client> clients)
  {
    Id = clients[0].Id; //id du client
    Nom = clients[0].Nom; //nom du client

  }

  public GestionClient(GestionclientDTO gestionClientDTO)
  {
    Id = gestionClientDTO.Id;
    Nom = gestionClientDTO.Nom;
   
  }}