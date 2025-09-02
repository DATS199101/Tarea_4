using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using sistema_Recetas;
using sistema_Recetas.Models.Entidades;
using sistema_Recetas.Models.Entidades.Base;

namespace sistema_Resetas.Models.Entidades
{
    public class IngredienteModel
    {
        [Table("TablaIngredientesModel")]

        public class IngredientesModel : BaseModel
        { }
        public int IngredienteId { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(20)]
        public string Unidad { get; set; } = "gramos";

        [Required]
        public decimal Cantidad { get; set; }
        [Required]
        public int Calorias { get; set; }

        // Relación muchos a muchos
        public List<RecetaIngredienteModel > RecetaIngredientes { get; set; } = new List<RecetaIngredienteModel>();
    }

 
}