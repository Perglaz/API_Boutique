using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Swashbuckle.AspNetCore.Annotations; 

namespace ApiBoutique.Controllers;

[ApiController]
[Route("api/gestion/client")]
public class GestionClientController : ControllerBase
{
    private readonly BoutiqueContext _context;

    public GestionClientController(BoutiqueContext context)
    {
        _context = context;
    }


    // GET: api/gestion/client
    [HttpGet]
    [SwaggerOperation(Summary = "Récupère tous les clients", Description = "Renvoie la liste de tous les clients ")]
    [SwaggerResponse(StatusCodes.Status200OK, "Client(s) trouvé(s)", typeof(List<GestionClientDTO>))]
    [SwaggerResponse(StatusCodes.Status404NotFound, "Pas de client(s) trouvé(s)")]

    public async Task<ActionResult<IEnumerable<GestionClientDTO>>> GetGestionClients()
    {
        // Get gestion/clients
        var gestionClients = _context.GestionClients.Select(x => new GestionClientDTO(x));
        return await gestionClients.ToListAsync();
    }

    // GET: api/gestion/client/2
    [HttpGet("{id}")]
    [SwaggerOperation(Summary = "Récupère un client par son id", Description = "Renvoie un client spécifique visé par son identifiant")]
    [SwaggerResponse(StatusCodes.Status200OK, "Client trouvé", typeof(GestionClientDTO))]
    [SwaggerResponse(StatusCodes.Status404NotFound, "Pas de client trouvé")]
    public async Task<ActionResult<GestionClientDTO>> GetGestionClient([SwaggerParameter("L'identifiant unique du gestionproduit", Required = true)] int id)
    {
        // Find a specific client
        // SingleAsync() throws an exception if no client is found (which is possible, depending on id)
        // SingleOrDefaultAsync() is a safer choice here
        var gestionClient = await _context.GestionClients.SingleOrDefaultAsync(t => t.Id == id);


        if (gestionClient == null)
            return NotFound();


        return new GestionClientDTO(gestionClient);
    }
}