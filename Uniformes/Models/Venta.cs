using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Uniformes.Models
{
    public class Venta
    {
        [Key]
        [DisplayName("Venta #")]
        public int Id_Vta { get; set; }
        public ICollection<DetalleVenta> DetallesVenta { get; set; }

        [Required]
        [ForeignKey("Cliente")]
        [DisplayName("Cliente #")]
        public int Cliente_Id { get; set; }
        public Cliente? Cliente { get; set; }

        [Required]
        public DateTime Fecha { get; set; } = DateTime.Now;

        [Required]
        [DisplayName("Total MXN $")]
        [Column(TypeName = "decimal(10,2)")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El total debe ser mayor a 0")]
        public decimal Total { get; set; }

        public ICollection<DetalleVenta>? Detalles { get; set; }
    }
}