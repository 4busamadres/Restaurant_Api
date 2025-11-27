using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Restaurant_Api.Models
{
    public class Factura
    {
        [Key]
        [Column("id_factura")] // Mapeo a minúscula
        public int IdFactura { get; set; }

        [Column("id_reserva")] // Mapeo a minúscula
        public int IdReserva { get; set; }

        [ForeignKey("IdReserva")]
        public virtual Reserva? Reserva { get; set; }

        [Column("fecha_emision")] // Mapeo a minúscula
        public DateTime FechaEmision { get; set; } = DateTime.Now;

        [Column("total", TypeName = "decimal(18,2)")] // Mapeo a minúscula
        public decimal Total { get; set; }

        [Column("metodo_pago")] // Mapeo a minúscula
        public string MetodoPago { get; set; } = "Efectivo";
    }
}