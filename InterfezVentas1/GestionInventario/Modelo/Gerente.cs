using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionInventario.Modelo
{
    public class Gerente
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int GerenteID { get; set; }

        [StringLength(20)]
        public string NombreG { get; set; }

        [StringLength(20)]
        public string AppPaternoG { get; set; }

        [StringLength(20)]
        public string AppMaternoG { get; set; }

        [StringLength(10)]
        public string Sexo { get; set; }

        public int Edad { get; set; }

        public Int64 Telefono { get; set; }

        [StringLength(70)]
        public string Correo { get; set; }

        [StringLength(10)]
        public string Contrasena { get; set; }
    }
}
