using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UniformesEscolares.Models
{
    public class Venta
    {
        [Key]
        public int Id_Vta { get; set; }

        [Required]
        [ForeignKey("Cliente")]
        public int Cliente_Id { get; set; }
        public Cliente Cliente { get; set; }

        [Required]
        public DateTime Fecha { get; set; } = DateTime.Now;

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El total debe ser mayor a 0")]
        public decimal Total { get; set; }

        public ICollection<DetalleVenta> Detalles { get; set; }
    }
}