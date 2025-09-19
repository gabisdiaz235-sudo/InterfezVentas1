using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionInventario.Modelo
{
    public class DetalleDeVenta
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int DetalleDeVentasID { get; set; }

        // Vinculación con Venta

        [ForeignKey("Venta")]
        public int VentasID { get; set; }
        public Venta Venta { get; set; }

        // Vinculación con Cliente
        [ForeignKey("Producto")]
        public int ProductoID { get; set; }
        public Producto Producto { get; set; }  // Nombre producto, precio Unitario, impuesto, 


        public int CantidadV { get; set; }

        public float Descuento { get; set; }


        public float Importe { get; set; }

        public bool ProductoEliminado { get; set; }

    }
}
