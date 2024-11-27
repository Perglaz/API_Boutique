public class Commande {
    public int Id {get;set;}
    public int Client_Id {get;set;}
    public int Produit_Id {get;set;}
    public int Quantite {get;set;}
    public string Date {get;set;}= null!; //modifier en datetime si besoin!!!
    //date format : “YYYY-MM-DD”
}