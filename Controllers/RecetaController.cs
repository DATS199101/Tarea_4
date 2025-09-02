
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using sistema_Recetas.Models;
using sistema_Resetas.Data;



namespace sistema_Recetas.Controllers
{
    public class RecetaController
    {
        [Route("api/[controller]")]
        [ApiController]
        public class RecetasController : ControllerBase
        {
            private readonly DatosDbContext _context;

            public RecetasController(DatosDbContext _context)
            {
                _context = context;
            }

            // GET: api/recetas
            [HttpGet]
            public async Task<ActionResult<IEnumerable<Receta>>> GetRecetas()
            {
                return await _context.Recetas
                    .Include(r => r.Ingredientes)
                    .ToListAsync();
            }

            // GET: api/recetas/5
            [HttpGet("{id}")]
            public async Task<ActionResult<Receta>> GetReceta(int id)
            {
                var receta = await _context.Recetas
                    .Include(r => r.Ingredientes)
                    .FirstOrDefaultAsync(r => r.RecetaId == id);

                if (receta == null)
                {
                    return NotFound();
                }

                return receta;
            }

            // POST: api/recetas
            [HttpPost]
            public async Task<ActionResult<Receta>> PostReceta(Receta receta)
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                _context.Recetas.Add(receta);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetReceta), new { id = receta.RecetaId }, receta);
            }

            // PUT: api/recetas/5
            [HttpPut("{id}")]
            public async Task<IActionResult> PutReceta(int id, Receta receta)
            {
                if (id != receta.RecetaId)
                {
                    return BadRequest();
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                _context.Entry(receta).State = EntityState.Modified;

                try
                {
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!RecetaExists(id))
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

            // DELETE: api/recetas/5
            [HttpDelete("{id}")]
            public async Task<IActionResult> DeleteReceta(int id)
            {
                var receta = await _context.Recetas.FindAsync(id);
                if (receta == null)
                {
                    return NotFound();
                }

                _context.Recetas.Remove(receta);
                await _context.SaveChangesAsync();

                return NoContent();
            }

            private bool RecetaExists(int id)
            {
                return _context.Recetas.Any(e => e.RecetaId == id);
            }

        }
}
