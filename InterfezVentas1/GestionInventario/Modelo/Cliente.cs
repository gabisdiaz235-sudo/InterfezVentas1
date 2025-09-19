using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionInventario.Modelo
{
    public class Cliente
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ClienteID { get; set; }


        [StringLength(20)]
        public string NombreCliente { get; set; }

        [StringLength(20)]
        public string AppPaternoCliente { get; set; }

        [StringLength(20)]
        public string AppMaternoCliente { get; set; }
        public Int64 TelefonoCliente { get; set; }
        public Int64 Telefono2Cliente { get; set; }

        [StringLength(70)]
        public string CorreoCliente { get; set; }

        [StringLength(30)]
        public string CalleCliente { get; set; }
        public int NumeroExCliente { get; set; }
        public int NumeroInCliente { get; set; }

        [StringLength(30)]
        public string ColoniaCliente { get; set; }

        public int CPCliente { get; set; }

        [StringLength(20)]
        public string PaisCliente { get; set; }

        [StringLength(20)]
        public string EstadoCliente { get; set; }

        [StringLength(45)]
        public string MunicipioCliente { get; set; }

        [StringLength(10)]
        public string SexoCliente { get; set; }

        [StringLength(20)]
        public string TipoCliente { get; set; }

        // Datos fiscales del cliente

        [StringLength(20)]
        public string RFCFCliente { get; set; }

        [StringLength(30)]
        public string AliasFCliente { get; set; }

        public int NumExFCliente { get; set; }

        public int CPFCliente { get; set; }

        [StringLength(45)]
        public string MunicipioFCliente { get; set; }

        [StringLength(40)]
        public string LocalidadFCliiente { get; set; }

        [StringLength(20)]
        public string NumCuentaFCliente { get; set; }

        [StringLength(100)]
        public string RegimenFCliente { get; set; }

        [StringLength(150)]
        public string RazonSFCliente { get; set; }

        [StringLength(30)]
        public string CalleFCliente { get; set; }

        public int NumInFCliente { get; set; }

        [StringLength(20)]
        public string EstadoFCliente { get; set; }


        [StringLength(30)]
        public string ColoniaFCliente { get; set; }

        [StringLength(30)]
        public string ReferenciaFCliente { get; set; }

        [StringLength(20)]
        public string PaisFCliente { get; set; }

        [StringLength(50)]
        public string CDFIFCliente { get; set; }

        public virtual ICollection<Venta> Venta { get; set; }







    }
}
