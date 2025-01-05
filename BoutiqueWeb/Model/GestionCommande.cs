using System.Globalization;

public class GestionCommande
{
    public DateTime Date { get; set; } // date format : “YYYY - MM - DD”
    public int NombreCommandes { get; set; } // nombre de commande ce jour
    public int NombreClients { get; set; } // nombre de client ce jour

    public double TotalCommande { get; set; } // total commandé en euros

    public GestionCommande() { }

    public GestionCommande(DateTime date, IEnumerable<Commande> commandes)
    {
        Date = date;
        NombreCommandes = commandes.Count(); // Nombre total de commandes
        NombreClients = commandes.Select(c => c.Client.Id).Distinct().Count(); // Nombre unique de clients
        TotalCommande = commandes.Sum(c => c.Quantite * c.Produit.Prix); // Total des commandes
    }

    public static List<GestionCommande> CreerResumeCommandes(
        IEnumerable<Commande> commandes,
        string? type,
        DateTime? apres
    )
    {
        // Filtrer par type si fourni
        if (!string.IsNullOrEmpty(type)) //on regarde si le type est fourni
        {
            if (!Enum.TryParse(typeof(TypeProduit), type, true, out var typeProduit))
                throw new ArgumentException($"Type de produit invalide : {type}"); //on lève une exception si le type écrit est inexistant

            commandes = commandes.Where(c => c.Produit.Type == (TypeProduit)typeProduit); //on prend toutes les commandes qui possèdent des produits du type choisi
        }

        // Filtrer par date si fourni
        if (apres.HasValue) //on regarde si la date est fourni
        {
            commandes = commandes.Where(c => c.Date >= apres.Value); //on prend toutes les commandes qui ont eu lieu après la date
        }

        // Grouper les commandes par date et générer les résumés
        return commandes
            .GroupBy(c => c.Date.Date)
            .Select(g => new GestionCommande(g.Key, g))
            .OrderByDescending(gc => gc.Date) // Trier par date décroissante
            .ToList();
    }

    public GestionCommande(GestionCommandeDTO gestionCommandeDTO)
    {
        CultureInfo provider = CultureInfo.InvariantCulture; //Pour avoir le bon format pour la date
        Date = DateTime.ParseExact(gestionCommandeDTO.Date, "yyyy-mm-dd", provider); //Pour avoir le bon format pour la date
        NombreCommandes = gestionCommandeDTO.Nombre_commandes;
        NombreClients = gestionCommandeDTO.Nombre_clients;
        TotalCommande = gestionCommandeDTO.Total_commande;
    }
}
