using System.Globalization;

public class Commande
{
    public int Id { get; set; }
    public Client Client { get; set; } = null!; // initié dans le controller
    public Produit Produit { get; set; } = null!; // initié dans le controller

    private int quantite;
    public int Quantite
    {
        get { return quantite; }
        set
        {
            if (value <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(value),
                    "La quantité ne doit pas être négative ou nulle."
                );
            }
            quantite = value;
        }
    }

    public DateTime Date { get; set; } // date format dans le DTO : “YYYY - MM - DD”

    public Commande() { }

    public Commande(CommandeDTO commandeDTO)
    {
        Id = commandeDTO.Id;
        // client et produit sont initialisés dans le controller
        Quantite = commandeDTO.Quantite;
        CultureInfo provider = CultureInfo.InvariantCulture; //Pour avoir le bon format pour la date
        Date = DateTime.ParseExact(commandeDTO.Date, "yyyy-mm-dd", provider); //Pour avoir le bon format pour la date
    }
}
