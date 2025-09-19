using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GestionInventario.Modelo;

namespace InterfezVentas1.Navegacion
{
    public static class MovimientoDatos
    {
        public static Cliente MensajeGlobalCliente { get; set; }
        public static ObservableCollection<DetalleDeVenta> detalleDeVentas { get; set; }
        public static Venta VentaGlobal { get; set; }
        public static Cajero DatosCajero { get; set; }
        public static string ClaveUnica { get; set; }

        public static ObservableCollection<Venta> ventas { get; set; }



    }
}
