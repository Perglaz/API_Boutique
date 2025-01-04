using System.Globalization;

public class GestionProduit
{
    public int Id { get; set; }
    public string Nom { get; set; } = null!;
    public int Clients { get; set; } // nombre de clients
    public int Commandes { get; set; } // nombre de commandes
    public int Quantite { get; set; } // quantité totale commandée
    public DateTime Derniere_commande { get; set; } // date de la dernière commande

    public GestionProduit() { }

    public GestionProduit(Produit produit, List<Commande> commandes)
    {
        Id = produit.Id;
        Nom = produit.Nom;

        List<Commande> commandesProduit = commandes.Where(c => c.Produit.Id == Id).ToList(); // filtre le produit qu'on veut
        Clients = commandesProduit.Select(c => c.Client.Id).Distinct().Count(); // Nombre unique de clients
        Commandes = commandesProduit.Count;
        Quantite = CompterQuantite(commandesProduit);
        Derniere_commande = RechercheDerniereCommande(commandesProduit);
    }

    public GestionProduit(GestionProduitDTO gestionProduitDTO)
    {
        Id = gestionProduitDTO.Id;
        Nom = gestionProduitDTO.Nom;
        Clients = gestionProduitDTO.Clients;
        Commandes = gestionProduitDTO.Commandes;
        Quantite = gestionProduitDTO.Quantite;
        CultureInfo provider = CultureInfo.InvariantCulture; // à vérifier, inutile de base
        Derniere_commande = DateTime.ParseExact(
            gestionProduitDTO.Derniere_commande,
            "yyyy-mm-dd",
            provider
        ); // à vérifier, inutile de base
    }

    public int CompterClients(List<Commande> commandes)
    {
        // tester si c'est null/vide  ?
        List<Client> clients = [];
        foreach (Commande com in commandes)
        {
            if (!clients.Contains(com.Client))
            {
                clients.Add(com.Client);
            }
        }
        return clients.Count;
    }

    public int CompterQuantite(List<Commande> commandes)
    {
        int quantite = 0;
        foreach (Commande com in commandes)
        {
            quantite += com.Quantite;
        }
        return quantite;
    }

    public DateTime RechercheDerniereCommande(List<Commande> commandes)
    {
        if (commandes.Count == 0)
        {
            return new DateTime(1, 1, 1);
        }
        DateTime derniere_commande = commandes[0].Date;

        foreach (Commande com in commandes)
        {
            if (DateTime.Compare(derniere_commande, com.Date) > 0) // Si la date derniere_commande est ultérieure
            {
                derniere_commande = com.Date;
            }
        }
        return derniere_commande;
    }
}
