public class GestionClient
    {
        public int Id { get; set; } // id du client
        public string Nom { get; set; } = null!; // nom du client
        public List<ProduitInfo> Produits { get; set; } = new(); // Liste des produits avec totaux

        // Constructeur basé sur les données issues de la base
        public GestionClient(Client client, List<Commande> commandes)
        {
            Id = client.Id;
            Nom = client.Nom;

            Produits = commandes
                .Where(c => c.Client.Id == Id) // Filtrer les commandes pour ce client
                .GroupBy(c => c.Produit) // Grouper par produit
                .Select(g => new ProduitInfo
                {
                    Id = g.Key.Id,
                    Nom = g.Key.Nom,
                    Total = g.Sum(cmd => cmd.Quantite * cmd.Produit.Prix)
                })
                .ToList();
        }
   
    public GestionClient() { }

     public GestionClient(GestionClientDTO gestionClienttDTO)
  {
    Id = gestionClienttDTO.Id;
    Nom = gestionClienttDTO.Nom;
 
  }


     }
    // Classe auxiliaire pour stocker les infos des produits
    public class ProduitInfo
    {
        public int Id { get; set; } // Id du produit
        public string Nom { get; set; } = string.Empty; // Nom du produit
        public double Total { get; set; } // Total commandé pour ce produit
    }
