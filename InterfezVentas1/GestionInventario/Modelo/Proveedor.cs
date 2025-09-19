using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionInventario.Modelo
{
    public class Proveedor
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ProveedorID { get; set; }

        [StringLength(20)]
        public string NombreProv { get; set; }

        [StringLength(20)]
        public string AppPaternoProv { get; set; }

        [StringLength(20)]
        public string AppMaternoProv { get; set;}

        [StringLength(10)]
        public string Sexo { get; set; }
        public int Edad {  get; set; }
        public Int64 Telefono { get; set; }

        [StringLength(70)]
        public string CorreoProveedor { get; set; }

        [StringLength(30)]
        public string Calle { get; set; }
        public int NumeroInterior { get; set; }
        public int NumeroExterior { get; set; }

        [StringLength(10)]
        public string Letra { get; set; }
        public int CodigoPostal { get; set; }

        [StringLength(30)]
        public string Colonia { get; set; }

        [StringLength(45)]
        public string Municipio { get; set; }

        [StringLength(30)]
        public string Localidad { get; set; }

        [StringLength(20)]
        public string Estado { get; set; }

        [StringLength(20)]
        public string Pais { get; set; }

        [StringLength(100)]
        public string Referencias { get; set; }

        //DATOS FISCALES
        public string NombreComercial {  get; set; }

        [StringLength(20)]
        public string Alias { get; set; }

        [StringLength(20)]
        public string RFC { get; set; }

        [StringLength(150)]
        public string RazonSocial { get; set; }
        [StringLength(50)]
        public string UsoCFDI { get; set; }

        [StringLength(100)]
        public string RegimenFiscal { get; set; }

        [StringLength(20)]
        public string NumCuenta { get; set; }

        //DIRECCIÓN FISCAL

        [StringLength(30)]
        public string CalleFiscal { get; set; }

        public int NumInteriorFiscal { get; set; }
        public int NumExteriorFiscal { get; set; }

        [StringLength(10)]
        public string LetraFiscal { get; set; }
        public int CPFiscal { get; set; }

        [StringLength(30)]
        public string ColoniaFiscal { get; set; }

        [StringLength(45)]
        public string MunicipioFiscal { get; set; }

        [StringLength(30)]
        public string LocalidaFiscal { get; set; }

        [StringLength(20)]
        public string EstadoFiscal { get; set; }

        [StringLength(20)]
        public string PaisFiscal { get; set; }

        [StringLength(100)]
        public string ReferenciaFiscal { get; set; }




    }
}
