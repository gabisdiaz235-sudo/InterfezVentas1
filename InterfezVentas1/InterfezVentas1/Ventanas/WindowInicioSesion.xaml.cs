using InterfezVentas1.CarpetaSQL;
using InterfezVentas1.Navegacion;
using InterfezVentas1.VistaModelo;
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
using System.Security.Claims;
using System.Windows.Controls;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace InterfezVentas1.Vista
{
    /// <summary>
    /// An empty window that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class WindowInicioSesion : Window
    {
        private DispatcherTimer timer;
        public VistaInicioSesion vistaInicio;

        private Window _main;
        private InicioSesionViewModel model;


        public WindowInicioSesion()
        {
            this.InitializeComponent();
            model = new InicioSesionViewModel();
            border.DataContext = model;

            if (model != null)
            {
                model.OnInicioSesionExitosoCajero += ViewModel_OnInicioSesionExitosoCajero;
                model.OnInicioSesionExitosoGerente += ViewModel_OnInicioSesionExitosoGerente;
                model.OnInicioSesionExitosoAdministrador += ViewModel_OnInicioSesionExitosoAdministrador;
            }
        }

        private void ViewModel_OnInicioSesionExitosoCajero(object sender, EventArgs e)
        {
            // Cerrar la ventana actual
            WindowCajero _main = new WindowCajero(MovimientoDatos.DatosCajero);
            _main.Activate();
            Close();

        }
        private void ViewModel_OnInicioSesionExitosoGerente(object sender, EventArgs e)
        {
            // Cerrar la ventana actual
            _main = new MainWindow();
            _main.Activate();

            Close();

        }
        private void ViewModel_OnInicioSesionExitosoAdministrador(object sender, EventArgs e)
        {
            // Cerrar la ventana actual
            _main = new MainWindow();
            _main.Activate();

            Close();

        }
    }
}
