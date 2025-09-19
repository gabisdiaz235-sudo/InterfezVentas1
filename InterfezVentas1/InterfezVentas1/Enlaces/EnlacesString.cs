using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterfezVentas1.Enlaces
{
    internal class EnlacesString
    {
        public static string Inicio_Gestion_Inventario { get; } = "https://3.138.116.88:7001/ControladorInventario/inicio-gestion-inventario";
        public static string Obtener_Datos_Inicio_Gestion_Inventario { get; } = "https://3.138.116.88:7001/ControladorInventario/obtener-datos-inicio-gestion-inventario";
        public static string Enviar_Datos_Admin { get; } = "https://3.138.116.88:7001/ControladorInventario/enviar-datos-admin";
        public static string idnombre_admin { get; } = "https://3.138.116.88:7001/ControladorInventario/IdNombre-Admin";
        public static string enviar_datos_cliente { get; } = "https://3.138.116.88:7001/ControladorInventario/enviar-datos-cliente";
        public static string enviar_datos_cajero { get; } = "https://3.138.116.88:7001/ControladorInventario/enviar-datos-cajero";
        public static string enviar_datos_producto { get; } = "https://3.138.116.88:7001/ControladorInventario/enviar-datos-producto";
        public static string enviar_datos_proveedor { get; } = "https://3.138.116.88:7001/ControladorInventario/enviar-datos-proveedor";

    }
}
