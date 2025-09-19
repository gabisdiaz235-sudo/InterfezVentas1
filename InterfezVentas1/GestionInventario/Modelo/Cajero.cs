using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionInventario.Modelo
{
    public class Cajero
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CajeroID { get; set; }

        [StringLength(20)]
        public string NombreCajero { get; set; }

        [StringLength(20)]
        public string AppPaternoCajero { get; set; }

        [StringLength(20)]
        public string AppMaternoCajero { get; set; }

        [StringLength(20)]
        public string Usuario { get; set; }

        [StringLength(10)]
        public string Contrasena { get; set; }

        public ICollection<Venta> Ventas { get; set; }


    }
}
