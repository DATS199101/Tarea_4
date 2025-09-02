
using Microsoft.EntityFrameworkCore;
using sistema_Recetas.Models.Entidades;
using sistema_Resetas.Models.Entidades;
namespace sistema_Resetas.Data
{
    public class DatosDbContext : DbContext

    {
        public DatosDbContext(DbContextOptions op) : base(op) { }

        public DbSet<UsuariosModel> Usuarios { get; set; }
        public DbSet<IngredienteModel> Ingredientes { get; set; }
        public DbSet<RecetaIngredienteModel> RecetasIngrediente { get; set; }
        public DbSet<RecetaModel> Recetas { get; set; }



    }
}
