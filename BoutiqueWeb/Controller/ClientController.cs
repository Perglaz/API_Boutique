using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Swashbuckle.AspNetCore.Annotations; // necesario para las anotaciónes

namespace ApiBoutique.Controllers;

[ApiController]
[Route("api/client")]
public class ClientController : ControllerBase
{
    private readonly BoutiqueContext _context;

    public ClientController(BoutiqueContext context)
    {
        _context = context;
    }


    // GET: api/client
    [HttpGet]
    [SwaggerOperation(Summary = "Get all clients", Description = "Returns all clients")]
    [SwaggerResponse(StatusCodes.Status200OK, "Clients found", typeof(Client))] // TODO tenter de mettre une liste ? 
    [SwaggerResponse(StatusCodes.Status404NotFound, "Clients not found")]

    public async Task<ActionResult<IEnumerable<ClientDTO>>> GetClients()
    {
        // Get clients
        var clients = _context.Clients.Select(x => new ClientDTO(x));
        return await clients.ToListAsync();
    }

    // GET: api/client/2
    [HttpGet("{id}")]
    [SwaggerOperation(Summary = "Get a client by id", Description = "Returns a specific client targeted by its identifier")]
    [SwaggerResponse(StatusCodes.Status200OK, "Client found", typeof(Client))]
    [SwaggerResponse(StatusCodes.Status404NotFound, "Client not found")]
    public async Task<ActionResult<ClientDTO>> GetClient([SwaggerParameter("The unique identifier of the client", Required = true)] int id)
    {
        // Find a specific client 
        // SingleAsync() throws an exception if no client is found (which is possible, depending on id)
        // SingleOrDefaultAsync() is a safer choice here
        var client = await _context.Clients.SingleOrDefaultAsync(t => t.Id == id);


        if (client == null)
            return NotFound();


        return new ClientDTO(client);
    }

    // POST: api/client
    [HttpPost]
    [SwaggerOperation(Summary = "Récupérer tous les clients", Description = "Renvoie la liste de tous clients ")]
    [SwaggerResponse(StatusCodes.Status201Created, "Client created")]
    public async Task<ActionResult<Client>> PostClient(ClientDTO clientDTO)
    {
        Client client = new(clientDTO);

        _context.Clients.Add(client);
        await _context.SaveChangesAsync();


        return CreatedAtAction(nameof(GetClient), new { id = client.Id }, new ClientDTO(client)); 
    }

    // PUT: api/client/2
    [HttpPut("{id}")]
    [SwaggerOperation(Summary = "Updates a client by id", Description = "Updates a specific client targeted by its identifier")]
    [SwaggerResponse(StatusCodes.Status204NoContent, "Client updated")]
    [SwaggerResponse(StatusCodes.Status404NotFound, "Client not found")]
    public async Task<ActionResult> PutClient([SwaggerParameter("The unique identifier of the client", Required = true)] int id, ClientDTO clientDTO)
    {   // In courseController, it's written "Task<IActionResult>" and not "Task<IActionResult<Course>>
        if (id != clientDTO.Id)
            return BadRequest();

        Client client = new(clientDTO);

        _context.Entry(client).State = EntityState.Modified; // es aquí que se modifica , con el "Entry(client)"


        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.Clients.Any(m => m.Id == id))
                return NotFound();
            else
                throw;
        }


        return NoContent();
    }

    // DELETE: api/client/2
    [HttpDelete("{id}")]
    [SwaggerOperation(Summary = "Deletes a client by id", Description = "Deletes a specific client targeted by its identifier")]
    [SwaggerResponse(StatusCodes.Status204NoContent, "Client deleted")]
    [SwaggerResponse(StatusCodes.Status404NotFound, "Client not found")]
    public async Task<ActionResult> DeleteClient([SwaggerParameter("The unique identifier of the client", Required = true)] int id)
    {
        var client = await _context.Clients.FindAsync(id);


        if (client == null)
            return NotFound();


        _context.Clients.Remove(client);
        await _context.SaveChangesAsync();


        return NoContent();
    }


}
