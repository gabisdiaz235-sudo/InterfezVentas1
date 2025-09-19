using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace GestionInventario.Modelo
{
    public class Producto
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ProductoID { get; set; }

        [StringLength(25)]
        public string CodigoDeBarras { get; set; }

        [StringLength(20)]
        public string NombreProducto { get; set; }

        [StringLength(150)]
        public string DescripcionProducto { get; set; }
        public float Costo { get; set; }
        public float Precio { get; set; }
        public float Impuesto { get; set; }

        public int CantidadStock { get; set; }

        public int MinimoProducto { get; set; }

        public int MaximoProducto { get; set; }

        [StringLength(50)]
        public string Marca { get; set; }

        [StringLength(50)]
        public string Categoria { get; set; }

        [StringLength(40)]
        public string Ubicacion { get; set; }

        public string Factura { get; set; }

        public string ActivoSiNo { get; set; }

        [ForeignKey("Proveedor")]
        public int ProveedorID { get; set; }
        public Proveedor Proveedor { get; set; }

        public float DescuentoProduc { get; set; }

        public int PiezaDescuento { get; set; }


    }
}
