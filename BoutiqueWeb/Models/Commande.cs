public class Commande {
    public int Id {get;set;}
    public Client Client {get;set;} = null!; 
    public int ClientId {get;set;}
    public Produit Produit {get;set;} = null!;
    public int[] ProduitsId {get;set;} = null!; 
    public int Quantite {get;set;}
    public DateTime Date {get;set;} // date format dans le DTO : “YYYY - MM - DD”
}
    