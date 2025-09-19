using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using GestionInventario.Modelo;
using InterfezVentas1.Navegacion;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace InterfezVentas1.Vista
{
    /// <summary>
    /// An empty window that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class WindowCajero : Window
    {

        public WindowCajero(Cajero dato)
        {
            this.InitializeComponent();
            NavegacionVistas.Inicializar(ContentFrame);
            MovimientoDatos.DatosCajero = dato;
            ContentFrame.Navigate(typeof(AgregarProductoVenta));
        }
    }
}


