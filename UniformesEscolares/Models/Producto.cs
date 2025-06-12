using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UniformesEscolares.Models
{
    public class Producto
    {
        [Key]
        public int Id_Prod { get; set; }

        [Required(ErrorMessage = "La descripción es obligatoria")]
        [StringLength(100, ErrorMessage = "La descripción no puede exceder 100 caracteres")]
        public string Descripcion { get; set; }

        [Required(ErrorMessage = "El colegio es obligatorio")]
        [StringLength(50, ErrorMessage = "El colegio no puede exceder 50 caracteres")]
        public string Colegio { get; set; }

        [Required(ErrorMessage = "La talla es obligatoria")]
        [StringLength(10, ErrorMessage = "La talla no puede exceder 10 caracteres")]
        public string Talla { get; set; }

        [Required(ErrorMessage = "El precio es obligatorio")]
        [Column(TypeName = "decimal(10,2)")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El precio debe ser mayor a 0")]
        public decimal Precio { get; set; }

        [Required(ErrorMessage = "El stock es obligatorio")]
        [Range(0, int.MaxValue, ErrorMessage = "El stock no puede ser negativo")]
        public int Stock { get; set; }

        [Required(ErrorMessage = "El código de barras es obligatorio")]
        [StringLength(20, ErrorMessage = "El código de barras no puede exceder 20 caracteres")]
        public string CodigoBarras { get; set; }
    }
}