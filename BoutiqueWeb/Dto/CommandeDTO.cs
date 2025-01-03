public class CommandeDTO
{
    public int Id { get; set; }
    public int Client_id { get; set; }
    public int Produit_id { get; set; }
    public int Quantite { get; set; }
    public string Date { get; set; } = null!; // date format dans le DTO : “YYYY - MM - DD”

    public CommandeDTO() { }

    public CommandeDTO(Commande commande)
    {
        Id = commande.Id;
        Client_id = commande.Client.Id;
        Produit_id = commande.Produit.Id;
        Quantite = commande.Quantite;
        Date = commande.Date.ToString("yyyy-MM-dd"); // "2024-12-11T10:23:58.662Z" mauvais format, a modifier
    }
}
