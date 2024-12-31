public class GestionClient
{
    public int Id { get; set; } //id du client
    public string Nom { get; set; } = null!; //nom du client
    public List<Produit> Produits {get;set;}= new(); //je suis pas sûre de ça
    //liste de produits achetés par client

    public GestionClient() { }

    public GestionClient(List<Client> clients, List<Commande> commandes)//a vérifier
    {
        Id = clients[0].Id; //id du client
        Nom = clients[0].Nom; //nom du client
        Produits = commandes //je sais pas si je peux ici 
                .Where(c => c.Client.Id == Id) // Filtrer les commandes pour ce client
                .GroupBy(c => c.Produit) // Grouper par produit
                .Select(g => new Produit
                {
                    Id = g.Key.Id, // Id du produit
                    Nom = g.Key.Nom, // Nom du produit
                    Prix = CompterTotal(commandes)
                   // Somme des montants pour ce produit
                })
                .ToList();
    }
     public double CompterTotal(List<Commande> commandes)
  {  // Vérification si la liste est nulle ou vide
       // if (commandes == null || commandes.Count == 0)
         //   return new List<string>();

        // Liste pour stocker les résultats
        double total=0;

        // Calcul des totaux
        foreach (var produit in Produits)
        {

            foreach (var commande in commandes)
            {
                if (commande.Client.Id == Id && commande.Produit.Id == produit.Id)
                {
                    total += commande.Quantite * commande.Produit.Prix;
                }
            }
        }
        return total;
    }

        public GestionClient(GestionClientDTO gestionClientDTO)
        {
            Id = gestionClientDTO.Id;
            Nom = gestionClientDTO.Nom;

            //je suis pas sûre à partir d'ici
          
    }}