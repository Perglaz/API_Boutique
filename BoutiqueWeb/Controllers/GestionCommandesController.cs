using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Swashbuckle.AspNetCore.Annotations;

namespace ApiBoutique.Controllers;

[ApiController]
[Route("api/gestion/commande")]
public class GestionCommandesController : ControllerBase
{
    private readonly BoutiqueContext _context;

    public GestionCommandesController(BoutiqueContext context)
    {
        _context = context;
    }

    // GET: api/gestion/commande
    [HttpGet]
    [SwaggerOperation(
        Summary = "Récupère toutes les commandes avec leurs détails ",
        Description = "Renvoie la liste de toutes les commandes avec leurs détails "
    )]
    [SwaggerResponse(
        StatusCodes.Status200OK,
        "Commande(s) trouvée(s)",
        typeof(List<GestionProduitDTO>)
    )]
    [SwaggerResponse(StatusCodes.Status404NotFound, "Pas de commande(s) trouvée(s)")]
    public async Task<ActionResult<IEnumerable<GestionProduitDTO>>> GetCommandes()
    {
        // Get gestion/produits
        var commandes = _context.Commandes.Include(c => c.Client).Include(c => c.Produit).ToList();
        var gestionproduits = _context.Produits.Select(p => new GestionProduit(p, commandes));

        var gestionProduitsDTO = gestionproduits
            .Select(p => new GestionProduitDTO(p))
            .ToListAsync();
        return await gestionProduitsDTO;
    }

    // GET: api/gestion/produit/2
    [HttpGet("{id}")]
    [SwaggerOperation(
        Summary = "Récupère un produit par son id, avec ses détails",
        Description = "Renvoie un produit spécifique visé par son identifiant, avec des détails"
    )]
    [SwaggerResponse(StatusCodes.Status200OK, "GestionProduit trouvé", typeof(GestionProduitDTO))]
    [SwaggerResponse(StatusCodes.Status404NotFound, "Pas de gestionproduit trouvé")]
    public async Task<ActionResult<GestionProduitDTO>> GetCommande(
        [SwaggerParameter("L'identifiant unique de la commande", Required = true)] int id
    )
    {
        // Find a specific gestionproduit

        var produit = await _context.Produits.SingleOrDefaultAsync(t => t.Id == id);

        if (produit == null)
            return NotFound();
        var commandes = _context.Commandes.Include(p => p.Client).Include(p => p.Produit).ToList();
        var gestionProduit = new GestionProduit(produit, commandes);
        return new GestionProduitDTO(gestionProduit);
    }
}
