using System.ComponentModel.DataAnnotations;

using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace sistema_Resetas.Models.Entidades
{
    public class RecetaModel
    {


        public int RecetaId { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(500)]
        public string Descripcion { get; set; } = string.Empty;

        public int Cantidad { get; set; } 

        [StringLength(20)]
        public string Dificultad { get; set; } = "Media"; 


    }
}
