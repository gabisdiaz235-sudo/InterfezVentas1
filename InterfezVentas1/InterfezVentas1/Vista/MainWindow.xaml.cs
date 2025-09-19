using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;
using InterfezVentas1.Vista;
using InterfezVentas1.Navegacion;
using InterfezVentas1.WebService;




// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace InterfezVentas1
{
    /// <summary>
    /// An empty window that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class MainWindow : Window
    {
        private DispatcherTimer timer;
        private WS_InicioSesion inicioWS;
        private WS_Clientes cliente;
        private WS_Proveedores proveedores;
        private WS_Producto producto;
        private WS_Cajero cajero;
        public MainWindow()
        {
            this.InitializeComponent();
            NavegacionVistas.Inicializar(contentFrame);

            //Web Service Inicio
            inicioWS = new WS_InicioSesion();
            cliente = new WS_Clientes();
            proveedores = new WS_Proveedores();
            producto = new WS_Producto();
            cajero = new WS_Cajero();



            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(5); // Cambiar a la cantidad de segundos deseados
            //timer.Tick += Timer_Tick;
            timer.Start();
        }



        private void Timer_Tick(object sender, object e)
        {
            // Detener el temporizador para evitar que se ejecute múltiples veces
            timer.Stop();

            // Cambiar a la vista deseada después del tiempo especificado
            //NavegacionVistas.MostrarPagina(typeof(VistaInicioSesion));
        }

        private void nvSample_SelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
        {
            FrameNavigationOptions navOptions = new FrameNavigationOptions();
            navOptions.TransitionInfoOverride = args.RecommendedNavigationTransitionInfo;
            if (sender.PaneDisplayMode == NavigationViewPaneDisplayMode.Top)
            {
                navOptions.IsNavigationStackEnabled = false;
            }

            NavigationView nv = nvSample;
            Type pageType = typeof(Nullable);

            var selectedItem = (NavigationViewItem)args.SelectedItem;
            if (selectedItem.Name == InicioHome.Name)
            {
                nv.Header = "Inicio";
                pageType = typeof(VistaInicio);
            }
            else if (selectedItem.Name == NuevoCliente.Name)
            {
                nv.Header = "Catálogo de Clientes";
                pageType = typeof(VistaCliente);
            }
            else if (selectedItem.Name == NuevoProveedor.Name)
            {
                nv.Header = "Catálogo de Proveedores";
                pageType = typeof(VistaProveedor);
            }

            else if (selectedItem.Name == InicioHome.Name)
            {
                nv.Header = "Inicio";
                pageType = typeof(VistaInicio);
            }
            else if (selectedItem.Name == NuevoProducto.Name)
            {
                nv.Header = "Catálogo de Productos";
                pageType = typeof(VistaProductos);
            }
            
            else if (selectedItem.Name == VerServidor.Name)
            {
                nv.Header = "Menú Servidor";
                pageType = typeof(VistaMenuServidor);
            }
            else if (selectedItem.Name == VerDescuentosT.Name)
            {
                nv.Header = "Ticket" ;
                pageType = typeof(VistaTickets);
            }
            else if (selectedItem.Name == Informes.Name)
            {
                nv.Header = "Informes";
                pageType = typeof(VistaInformes);
            }
            else if (selectedItem.Name == Ventas.Name)
            {
                nv.Header = "Acumulado de ventas";
                pageType = typeof(VistaAcumuladoVentas);
            }
            else if (selectedItem.Name == ProductoVenta.Name)
            {
                nv.Header = "Agregar Producto de la Venta";
                pageType = typeof(AgregarProductoVenta);
            }
            else if (selectedItem.Name == BuscarProducto.Name)
            {
                nv.Header = "Buscar Producto por Nombre";
                pageType = typeof(VistaBuscarProductoNom);
            }
            else if (selectedItem.Name == GestionCajero.Name)
            {
                nv.Header = "Gestion de Cajeros";
                pageType = typeof(VistaGestionCajero);
            }
            else if (selectedItem.Name == AgregarCajero.Name)
            {
                nv.Header = "Agregar de Cajero";
                pageType = typeof(VistaAgregarCajero);
            }
            else if (selectedItem.Name == ActualizarAdmin.Name)
            {
                nv.Header = "Actualizar Administrador";
                pageType = typeof(VistaActualizarAdmin);
            }
            else if (selectedItem.Name == ActualizarGerente.Name)
            {
                nv.Header = "Actualizar Gerente";
                pageType = typeof(VistaActualizarGerente);
            }
            else if (selectedItem.Name == AdminContrasenas.Name)
            {
                nv.Header = "Administrar contraseñas";
                pageType = typeof(VistaAdministrarContraseñas);
            }
            else if (selectedItem.Name == Reportes.Name)
            {
                nv.Header = "Reportes";
                pageType = typeof(VistaTablaInformeCorteCaja);
            }
            else if (selectedItem.Name == Descuentos.Name)
            {
                nv.Header = "Descuentos";
                pageType = typeof(VistaDescuentos);
            }
            _ = contentFrame.Navigate(pageType);
        }
    }
}
