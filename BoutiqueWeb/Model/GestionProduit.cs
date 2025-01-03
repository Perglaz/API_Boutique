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

    public GestionProduit(List<Commande> commandes)
    {
        Id = commandes[0].Produit.Id;
        Nom = commandes[0].Produit.Nom;
        Quantite = commandes.Count;
        Clients = CompterClients(commandes);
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
    { // j'ai pas encore testé la fonction
        // tester si c'est null/vide  ?
        List<Client> clients = [];
        foreach (Commande com in commandes)
        {
            if (true) // faut que je retrouve la fonction pour vérifier la présence d'un objet dans une lsite
            {
                clients.Add(com.Client);
            }
        }
        return clients.Count;
    }
}
