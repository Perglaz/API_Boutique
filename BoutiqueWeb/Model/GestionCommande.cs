using System.Globalization;
public class GestionCommandes {

    public DateTime Date { get; set; } // date format dans le DTO : “YYYY - MM - DD”
    public int NombreCommandes {get;set;} // nombre de commande ce jour
    public int NombreClients {get;set;} // nombre de client ce jour

    public double TotalCommande {get;set;} // total commandé en euros

public GestionCommandes(){}
 public static List<GestionCommandes> CreerResumeCommandes(IEnumerable<Commande> commandes, string? type, DateTime? apres)
    {
        // Filtrer les commandes par type si nécessaire
        if (!string.IsNullOrEmpty(type))
        {
            if (!Enum.TryParse(typeof(TypeProduit), type, true, out var typeProduit))
                throw new ArgumentException($"Type de produit invalide : {type}");

            commandes = commandes.Where(c => c.Produit.Type == (TypeProduit)typeProduit);
        }

        // Filtrer les commandes par date si nécessaire
        if (apres.HasValue)
        {
            commandes = commandes.Where(c => c.Date >= apres.Value);
        }

        // Agréger les données par date
        return commandes
            .GroupBy(c => c.Date.Date)
            .Select(g => new GestionCommandes
            {
                Date = g.Key,
                NombreCommandes = g.Count(),
                NombreClients = g.Select(c => c.Client.Id).Distinct().Count(),
                TotalCommande = g.Sum(c => c.Quantite * c.Produit.Prix)
            })
            .OrderByDescending(g => g.Date) // Trier par date décroissante
            .ToList();
    }
public GestionCommandes(GestionCommandesDTO gestionCommandesDTO){
        CultureInfo provider = CultureInfo.InvariantCulture; // à vérifier, inutile de base
        Date = DateTime.ParseExact(gestionCommandesDTO.Date, "yyyy-mm-dd", provider); // à vérifier, inutile de base
        NombreCommandes = gestionCommandesDTO.Nombre_commandes;
        NombreClients = gestionCommandesDTO.Nombre_clients;
        TotalCommande = gestionCommandesDTO.Total_commande;
}

}