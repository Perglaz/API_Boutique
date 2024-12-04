using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Swashbuckle.AspNetCore.Annotations;

[ApiController]
[Route("api/produit")]
public class ProduitController : ControllerBase
{
    private readonly BoutiqueContext _context;

    public ProduitController(BoutiqueContext context)
    {
        _context = context;
    }

    // GET: api/produit
    [HttpGet]
    [SwaggerOperation(Summary = "Récupérer tous les produits", Description = "Renvoie la liste de tous les produits")]
    [SwaggerResponse(StatusCodes.Status200OK, "Produit(s) trouvé(s)", typeof(ProduitDTO))]
    [SwaggerResponse(StatusCodes.Status404NotFound, "Pas de produit(s) trouvé(s)")]
    public async Task<ActionResult<IEnumerable<ProduitDTO>>> GetProduits()
    {
        //Récupère produits et la liste
        var produits = _context.Produits.Select(x => new ProduitDTO(x));
        return await produits.ToListAsync();
    }

    // GET: api/produit/2
    [HttpGet("{id}")]
    [SwaggerOperation(Summary = "Récupérer un produit avec son id", Description = "Renvoie un produit spécifique visé par son identifiant")]
    [SwaggerResponse(StatusCodes.Status200OK, "Produit trouvé", typeof(ProduitDTO))]
    [SwaggerResponse(StatusCodes.Status404NotFound, "Pas de produit trouvé")]
    public async Task<ActionResult<ProduitDTO>> GetProduit([SwaggerParameter("L'identifiant unique du produit", Required = true)]int id)
    {
        // Find produit and related list
        // SingleAsync() throws an exception if no produit is found (which is possible, depending on id)
        // SingleOrDefaultAsync() is a safer choice here
        var produit = await _context.Produits.SingleOrDefaultAsync(t => t.Id == id);

        if (produit == null)
        {
            return NotFound();
        }

        return new ProduitDTO(produit);
    }

    // POST: api/produit
    [HttpPost]
    [SwaggerOperation(Summary = "Créer un nouveau produit", Description = "Créé un nouveau produit")]
    [SwaggerResponse(StatusCodes.Status201Created, "Produit créé", typeof(ProduitDTO))]
    public async Task<ActionResult<Produit>> PostProduit(ProduitDTO produitDTO)
    {
        Produit produit = new(produitDTO);

        _context.Produits.Add(produit);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetProduit), new { id = produit.Id }, new ProduitDTO(produit));
    }

    // PUT: api/produit/2
    [HttpPut("{id}")] 
    [SwaggerOperation(Summary = "Mise à jour d'un produit avec son id", Description = "Met à jour un produit spécifique visé par son identifiant")]
    [SwaggerResponse(StatusCodes.Status204NoContent, "Produit mis à jour", typeof(ProduitDTO))]
    [SwaggerResponse(StatusCodes.Status404NotFound, "Produit pas trouvé")]
    public async Task<IActionResult> PutProduit([SwaggerParameter("L'identifiant unique du produit", Required = true)]int id, ProduitDTO produitDTO)
    {
        if (id != produitDTO.Id)
        {
            return BadRequest();
        }

        Produit produit = new(produitDTO);

        _context.Entry(produit).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.Produits.Any(m => m.Id == id))
                return NotFound();
            else
                throw;
        }

        return NoContent();
    }

    // DELETE: api/produit/2
    [HttpDelete("{id}")]
     [SwaggerOperation(Summary = "Supprime un produit avec son id", Description = "Supprime un produit spécifique visé par son identifiant")]
    [SwaggerResponse(StatusCodes.Status204NoContent, "Produit supprimé", typeof(ProduitDTO))]
    [SwaggerResponse(StatusCodes.Status404NotFound, "Produit pas trouvé")]
    public async Task<IActionResult> DeleteProduit([SwaggerParameter("L'identifiant unique du produit", Required = true)] int id)
    {
        var produit = await _context.Produits.FindAsync(id);

        if (produit == null)
        {
            return NotFound();
        }

        _context.Produits.Remove(produit);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}