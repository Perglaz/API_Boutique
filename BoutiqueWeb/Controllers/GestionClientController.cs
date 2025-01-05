using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Swashbuckle.AspNetCore.Annotations;

namespace ApiBoutique.Controllers;

[ApiController]
[Route("api/gestion/client")]
public class GestionClientController : ControllerBase
{
    private readonly DataContext _context;

    public GestionClientController(DataContext context)
    {
        _context = context;
    }

    // GET: /api/gestion/client
    [HttpGet]
    [SwaggerOperation(
        Summary = "Récupère tous les clients avec leurs détails",
        Description = "Renvoie la liste de tous les clients et leurs produits agrégés"
    )]
    [SwaggerResponse(
        StatusCodes.Status200OK,
        "Client(s) trouvé(s)",
        typeof(List<GestionClientDTO>)
    )]
    [SwaggerResponse(StatusCodes.Status404NotFound, "Pas de client(s) trouvé(s)")]
    public async Task<ActionResult<IEnumerable<GestionClientDTO>>> GetClients()
    {
        var commandes = _context.Commandes.Include(c => c.Client).Include(c => c.Produit).ToList();
        var gestionClients = _context.Clients.Select(c => new GestionClient(c, commandes));

        var gestionClientsDTO = gestionClients
            .Select(c => new GestionClientDTO(c))
            .ToListAsync();
        return await gestionClientsDTO;
    }

    // GET: /api/gestion/client/{id}
    [HttpGet("{id}")]
    [SwaggerOperation(
        Summary = "Récupère un client par son id avec ses détails",
        Description = "Renvoie un client spécifique et ses produits agrégés"
    )]
    [SwaggerResponse(StatusCodes.Status200OK, "Client trouvé", typeof(GestionClient))]
    [SwaggerResponse(StatusCodes.Status404NotFound, "Pas de client trouvé")]
    public async Task<ActionResult<GestionClientDTO>> GetClient(int id)
    {
        var client = await _context.Clients.SingleOrDefaultAsync(t => t.Id == id);

        if (client == null)
            return NotFound();

        var commandes = _context.Commandes.Include(c => c.Client).Include(c => c.Produit).ToList();

        var gestionClient = new GestionClient(client, commandes); 
        return new GestionClientDTO(gestionClient);
    }
}
