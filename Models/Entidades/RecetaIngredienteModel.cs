using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace sistema_Recetas.Models.Entidades
{
    public class RecetaIngredienteModel

    {
        public int RecetaId { get; set; }

        [Required]
        public int IngredienteId { get; set; }

        [Display(Name ="Recetas")]
        [ForeignKey("IngredientesModel")]
        public  RecetaModel RecetaModel  { get; set; } = null!;
        public  Ingrediente Ingrediente { get; set; } = null!;

    }
}
