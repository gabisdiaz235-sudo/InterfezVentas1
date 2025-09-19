using GestionInventario;
using GestionInventario.Modelo;
using InterfezVentas1.Vista;
using Microsoft.EntityFrameworkCore;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using Microsoft.UI.Xaml.Shapes;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.ApplicationModel;
using Windows.ApplicationModel.Activation;
using Windows.Foundation;
using Windows.Foundation.Collections;



// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace InterfezVentas1
{
    /// <summary>
    /// Provides application-specific behavior to supplement the default Application class.
    /// </summary>
    public partial class App : Application
    {
        /// <summary>
        /// Initializes the singleton application object.  This is the first line of authored code
        /// executed, and as such is the logical equivalent of main() or WinMain().
        /// </summary>
        public App()
        {
            this.InitializeComponent();
        }

        /// <summary>
        /// Invoked when the application is launched.
        /// </summary>
        /// <param name="args">Details about the launch request and process.</param>
        protected override void OnLaunched(Microsoft.UI.Xaml.LaunchActivatedEventArgs args)
        {
            //m_window = new MainWindow();
            //m_window.Activate();
            WindowInicioSesion sesion = new WindowInicioSesion();
            sesion.Activate();

            //Creación de la Base de datos 
            using (var context = new GestionInventarioContext())
            {
                context.Database.EnsureCreated();
                context.SaveChanges();

                CargarEstados();
            }

        }

        private Window m_window;

        public void CargarEstados()
        {
            GestionInventarioContext conexion = new GestionInventarioContext();
            string textconexion = conexion.MiString;

            // Look for any students.
            if (conexion.CatalogoEstados.Any())
            {
                return;   // DB has been seeded
            }

            var estados = new CatalogoEstados[]
            {
            new CatalogoEstados{Estado="Aguascalientes"},
            new CatalogoEstados{Estado="Baja California"},
            new CatalogoEstados{Estado="Baja California Sur"},
            new CatalogoEstados{Estado="Campeche"},
            new CatalogoEstados{Estado="Chiapas"},
            new CatalogoEstados{Estado="Chihuahua"},
            new CatalogoEstados{Estado="Ciudad de México"},
            new CatalogoEstados{Estado="Coahuila"},
            new CatalogoEstados{Estado="Colima"},
            new CatalogoEstados{Estado="Durango"},
            new CatalogoEstados{Estado="Estado de México"},
            new CatalogoEstados{Estado="Guanajuato"},
            new CatalogoEstados{Estado="Guerrero"},
            new CatalogoEstados{Estado="Hidalgo"},
            new CatalogoEstados{Estado="Jalisco"},
            new CatalogoEstados{Estado="Michoacán"},
            new CatalogoEstados{Estado="Morelos"},
            new CatalogoEstados{Estado="Nayarit"},
            new CatalogoEstados{Estado="Nuevo León"},
            new CatalogoEstados{Estado="Oaxaca"},
            new CatalogoEstados{Estado="Puebla"},
            new CatalogoEstados{Estado="Querétaro"},
            new CatalogoEstados{Estado="Quintana Roo"},
            new CatalogoEstados{Estado="San Luis Potosí"},
            new CatalogoEstados{Estado="Sinaloa"},
            new CatalogoEstados{Estado="Sonora"},
            new CatalogoEstados{Estado="Tabasco"},
            new CatalogoEstados{Estado="Tamaulipas"},
            new CatalogoEstados{Estado="Tlaxcala"},
            new CatalogoEstados{Estado="Veracruz"},
            new CatalogoEstados{Estado="Yucatán"},
            new CatalogoEstados{Estado="Zacatecas"},
            };
            foreach (CatalogoEstados es in estados)
            {
                conexion.CatalogoEstados.Add(es);
            }
            conexion.SaveChanges();
        }

    }
}
