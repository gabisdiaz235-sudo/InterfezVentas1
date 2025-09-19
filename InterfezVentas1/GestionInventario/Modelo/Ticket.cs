using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace GestionInventario.Modelo
{
    public class Ticket
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int TicketID { get; set; }

        [StringLength(40)]
        public string? FraseInicial { get; set; }

        [StringLength(40)]
        public string NombreNegocio { get; set; }

        [StringLength(40)]
        public string DireccionNegocio { get; set; }

        [StringLength(40)]
        public string? FraseFinal { get; set; }
    }
}
