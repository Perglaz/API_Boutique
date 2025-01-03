using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Swashbuckle.AspNetCore.Annotations;

namespace ApiBoutique.Controllers;

[ApiController]
[Route("api/gestion/produit")]
public class GestionProduitController : ControllerBase
{
    private readonly BoutiqueContext _context;

    public GestionProduitController(BoutiqueContext context)
    {
        _context = context;
    }

    // GET: api/gestion/produit
    [HttpGet]
    [SwaggerOperation(
        Summary = "Récupère tous les gestionproduits",
        Description = "Renvoie la liste de tous gestionproduits "
    )]
    [SwaggerResponse(
        StatusCodes.Status200OK,
        "GestionProduit(s) trouvé(s)",
        typeof(List<GestionProduitDTO>)
    )]
    [SwaggerResponse(StatusCodes.Status404NotFound, "Pas de produit(s) trouvé(s)")]
    public async Task<ActionResult<IEnumerable<GestionProduitDTO>>> GetGestionProduits()
    {
        // Get gestion/produits
        var gestionproduits = _context.GestionProduits.Select(x => new GestionProduitDTO(x));
        return await gestionproduits.ToListAsync();
    }

    // GET: api/gestion/produit/2
    [HttpGet("{id}")]
    [SwaggerOperation(
        Summary = "Récupère un gestionproduit par son id",
        Description = "Renvoie un gestionproduit spécifique visé par son identifiant"
    )]
    [SwaggerResponse(StatusCodes.Status200OK, "GestionProduit trouvé", typeof(GestionProduitDTO))]
    [SwaggerResponse(StatusCodes.Status404NotFound, "Pas de gestionproduit trouvé")]
    public async Task<ActionResult<GestionProduitDTO>> GetGestionProduit(
        [SwaggerParameter("L'identifiant unique du gestionproduit", Required = true)] int id
    )
    {
        // Find a specific gestionproduit
        // SingleAsync() throws an exception if no gestionproduit is found (which is possible, depending on id)
        // SingleOrDefaultAsync() is a safer choice here
        var gestionproduit = await _context.GestionProduits.SingleOrDefaultAsync(t => t.Id == id);

        if (gestionproduit == null)
            return NotFound();

        return new GestionProduitDTO(gestionproduit);
    }
}
