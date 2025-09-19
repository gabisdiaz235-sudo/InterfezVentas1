using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionInventario.Modelo
{
    public class Venta
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int VentasID { get; set; }

        public DateTime FechaYHora { get; set; }

        public float Subtotal { get; set; }
        
        //ocupado
        public float DescuentoTotal { get; set; }

        public float PagoEfectivo { get; set; }

        public float Cambio { get; set; }

        public float TotalVenta { get; set; }

        //Pendiente ------------------------------
        public int NumFactura { get; set; }

        // Vinculación con Cliente
        [ForeignKey("Cliente")]
        public int? ClienteID { get; set; } // Nombre del cliente, Apellidos 
        public Cliente Cliente { get; set; }

        // Vinculación con Cliente
        [ForeignKey("Cajero")]
        public int CajeroID { get; set; }  // Nombre del cajero, Apellidos
        public Cajero Cajero { get; set; }

        public string Caja { get; set; }

        public bool ImpresionTicket { get; set;}

        public bool ReimpresionTicket { get; set; }
    }
}
