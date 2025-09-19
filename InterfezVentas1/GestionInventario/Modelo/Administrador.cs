
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace GestionInventario.Modelo
{
    public class Administrador
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int AdminID { get; set; }

        [StringLength(20)]
        public string NombreAdmin { get; set; }

        [StringLength(20)]
        public string AppPaternoAdmin { get; set; }

        [StringLength(20)]
        public string AppMaternoAdmin { get; set; }

        [StringLength(10)]
        public string Sexo {  get; set; }

        public int Edad { get; set; }

        public Int64 Telefono { get; set; }

        [StringLength(70)]
        public string Correo { get; set; }

        [StringLength(10)]
        public string Contrasena {  get; set; }


    }
}
