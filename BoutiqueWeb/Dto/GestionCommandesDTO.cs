public class GestionCommandesDTO
{
    public string Date { get; set; } = null!; // date format dans le DTO : “YYYY - MM - DD”
    public int Nombre_commandes {get;set;}
    public int Nombre_clients {get;set;}
    public double Total_commande {get;set;}

    
    public GestionCommandesDTO() { }

    public GestionCommandesDTO(GestionCommandes gestionCommandes)
    {
        
        Date = gestionCommandes.Date.ToString("yyyy-MM-dd"); // "2024-12-11T10:23:58.662Z" mauvais format, a modifier
        Nombre_commandes = gestionCommandes.NombreCommandes;
        Nombre_clients = gestionCommandes.NombreClients;
        Total_commande = gestionCommandes.TotalCommande;
    }
}
