using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Swashbuckle.AspNetCore.Annotations;

namespace ApiBoutique.Controllers;

[ApiController]
[Route("api/commande")]
public class CommandeController : ControllerBase
{
    private readonly BoutiqueContext _context;

    public CommandeController(BoutiqueContext context)
    {
        _context = context;
    }

    // GET: api/commande
    [HttpGet]
    [SwaggerOperation(
        Summary = "Récupère tous les commandes",
        Description = "Renvoie la liste de tous commandes "
    )]
    [SwaggerResponse(StatusCodes.Status200OK, "Commande(s) trouvée(s)", typeof(List<CommandeDTO>))]
    [SwaggerResponse(StatusCodes.Status404NotFound, "Pas de Commande(s) trouvée(s)")]
    public async Task<ActionResult<IEnumerable<CommandeDTO>>> GetCommandes()
    {
        // Get commandes
        var commandes = _context
            .Commandes.Include(x => x.Client)
            .Include(x => x.Produit)
            .Select(t => new CommandeDTO(t));

        return await commandes.ToListAsync();
    }

    // GET: api/commande/2
    [HttpGet("{id}")]
    [SwaggerOperation(
        Summary = "Récupère un commande par son id",
        Description = "Renvoie un commande spécifique visé par son identifiant"
    )]
    [SwaggerResponse(StatusCodes.Status200OK, "Commande trouvée", typeof(CommandeDTO))]
    [SwaggerResponse(StatusCodes.Status404NotFound, "Pas de commande trouvée")]
    public async Task<ActionResult<CommandeDTO>> GetCommande(
        [SwaggerParameter("L'identifiant unique de la commande", Required = true)] int id
    )
    {
        // Find a specific commande
        // SingleAsync() throws an exception if no commande is found (which is possible, depending on id)
        // SingleOrDefaultAsync() is a safer choice here
        var commande = await _context
            .Commandes.Include(x => x.Client)
            .Include(x => x.Produit)
            .SingleOrDefaultAsync(t => t.Id == id);

        if (commande == null)
            return NotFound();

        return new CommandeDTO(commande);
    }

    // POST: api/commande
    [HttpPost]
    [SwaggerOperation(
        Summary = "Crée une nouvelle commande",
        Description = "Crée une nouvelle commande "
    )]
    [SwaggerResponse(StatusCodes.Status201Created, "Commande créee", typeof(CommandeDTO))]
    public async Task<ActionResult<CommandeDTO>> PostCommande(CommandeDTO commandeDTO)
    {
        Commande commande = new(commandeDTO);
        var client = await _context.Clients.SingleOrDefaultAsync(t =>
            t.Id == commandeDTO.Client_id
        );
        if (client == null)
            return NotFound(); // TODO à tester
        var produit = await _context.Produits.SingleOrDefaultAsync(t =>
            t.Id == commandeDTO.Produit_id
        );
        if (produit == null)
            return NotFound(); // TODO à tester

        commande.Client = client;
        commande.Produit = produit;

        _context.Commandes.Add(commande);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetCommande),
            new { id = commande.Id },
            new CommandeDTO(commande)
        );
    }

    // PUT: api/commande/2
    [HttpPut("{id}")]
    [SwaggerOperation(
        Summary = "Mise à jour d'une commande avec son id",
        Description = "Met à jour une commande spécifique visée par son identifiant"
    )]
    [SwaggerResponse(StatusCodes.Status204NoContent, "Commande mis à jour")]
    [SwaggerResponse(StatusCodes.Status404NotFound, "Pas de commande trouvée")]
    public async Task<ActionResult> PutCommande(
        [SwaggerParameter("L'identifiant unique de la commande", Required = true)] int id,
        CommandeDTO commandeDTO
    )
    { // In courseController, it's written "Task<IActionResult>" and not "Task<IActionResult<Course>>
        if (id != commandeDTO.Id)
            return BadRequest();

        Commande commande = new(commandeDTO);

        var client = await _context.Clients.SingleOrDefaultAsync(t =>
            t.Id == commandeDTO.Client_id
        );
        if (client == null)
            return NotFound(); // TODO à tester
        var produit = await _context.Produits.SingleOrDefaultAsync(t =>
            t.Id == commandeDTO.Produit_id
        );
        if (produit == null)
            return NotFound(); // TODO à tester

        commande.Client = client;
        commande.Produit = produit;

        _context.Entry(commande).State = EntityState.Modified; // es aquí que se modifica , con el "Entry(commande)"

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.Commandes.Any(m => m.Id == id))
                return NotFound();
            else
                throw;
        }

        return NoContent();
    }

    // DELETE: api/commande/2
    [HttpDelete("{id}")]
    [SwaggerOperation(
        Summary = "Supprime une commande avec son id",
        Description = "Supprime une commande spécifique visée par son identifiant"
    )]
    [SwaggerResponse(StatusCodes.Status204NoContent, "Commande supprimée")]
    [SwaggerResponse(StatusCodes.Status404NotFound, "Pas de commande trouvée")]
    public async Task<ActionResult> DeleteCommande(
        [SwaggerParameter("L'identifiant unique de la commande", Required = true)] int id
    )
    {
        var commande = await _context.Commandes.FindAsync(id);

        if (commande == null)
            return NotFound();

        _context.Commandes.Remove(commande);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
