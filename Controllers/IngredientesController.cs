using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using sistema_Recetas.Models;
using sistema_Resetas.Data;


namespace sistema_Recetas.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class IngredientesController : ControllerBase
    {
        private readonly DatosDbContext _context;

        public IngredientesController(DatosDbContext context)
        {
            _context = context;
        }

        // GET: api/ingredientes
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Ingrediente>>> GetIngredientes()
        {
            return await _context.Ingredientes.ToListAsync();
        }

        // GET: api/ingredientes/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Ingrediente>> GetIngrediente(int id)
        {
            var ingrediente = await _context.Ingredientes.FindAsync(id);

            if (ingrediente == null)
            {
                return NotFound();
            }

            return ingrediente;
        }

        // GET: api/ingredientes/receta/5
        [HttpGet("receta/{recetaId}")]
        public async Task<ActionResult<IEnumerable<Ingrediente>>> GetIngredientesByReceta(int recetaId)
        {
            var ingredientes = await _context.Ingredientes
                .Where(i => i.RecetaId == recetaId)
                .ToListAsync();

            if (ingredientes == null || !ingredientes.Any())
            {
                return NotFound();
            }

            return ingredientes;
        }

        // POST: api/ingredientes
        [HttpPost]
        public async Task<ActionResult<Ingrediente>> PostIngrediente(Ingrediente ingrediente)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Verificar que la receta existe
            if (!RecetaExists(ingrediente.RecetaId))
            {
                return BadRequest("La receta especificada no existe.");
            }

            _context.Ingredientes.Add(ingrediente);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetIngrediente), new { id = ingrediente.IngredienteId }, ingrediente);
        }

        // PUT: api/ingredientes/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutIngrediente(int id, Ingrediente ingrediente)
        {
            if (id != ingrediente.IngredienteId)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Verificar que la receta existe
            if (!RecetaExists(ingrediente.RecetaId))
            {
                return BadRequest("La receta especificada no existe.");
            }

            _context.Entry(ingrediente).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!IngredienteExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // DELETE: api/ingredientes/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteIngrediente(int id)
        {
            var ingrediente = await _context.Ingredientes.FindAsync(id);
            if (ingrediente == null)
            {
                return NotFound();
            }

            _context.Ingredientes.Remove(ingrediente);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool IngredienteExists(int id)
        {
            return _context.Ingredientes.Any(e => e.IngredienteId == id);
        }

        private bool RecetaExists(int id)
        {
            return _context.Recetas.Any(e => e.RecetaId == id);
        }


    }
}
