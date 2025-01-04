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
        typeof(List<GestionCommandeDTO>)
    )]
    [SwaggerResponse(StatusCodes.Status404NotFound, "Pas de commande(s) trouvée(s)")]
    public async Task<ActionResult<IEnumerable<GestionCommandeDTO>>> GetCommandes(
        [FromQuery] string? type,
        [FromQuery] DateTime? apres
    )
    {
        var commandes = await _context
            .Commandes.Include(c => c.Client)
            .Include(c => c.Produit)
            .ToListAsync();

        if (!commandes.Any())
            return NotFound();

        // Générer le résumé des commandes
        var gestionCommandes = GestionCommande.CreerResumeCommandes(commandes, type, apres);

        // Convertir en DTO
        var gestionCommandesDTO = gestionCommandes
            .Select(gc => new GestionCommandeDTO(gc))
            .ToList();

        return gestionCommandesDTO;
    }
}
