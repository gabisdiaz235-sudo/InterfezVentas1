using GestionInventario.Modelo;
using InterfezVentas1.CarpetaSQL;
using InterfezVentas1.Navegacion;
using InterfezVentas1.Commands;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using System.Windows;
using System.Diagnostics;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Markup;
using InterfezVentas1.Vista;
using System.Windows.Threading;
using System.ComponentModel;
using System.Windows.Media;
using Microsoft.UI.Xaml.Input;
using Windows.System;
using Microsoft.UI.Xaml.Data;
using System.Reflection.Metadata;
using Microsoft.Extensions.Caching.Memory;
using System.Globalization;



namespace InterfezVentas1.VistaModelo
{
    internal class InformesViewModel : ViewModelBase
    {

        public InformesViewModel() 
        {
            MovimientoDatos.ventas = null;

        }



        public ICommand VentasDiaAcepCommand
        {
            get
            {
                return new RelayCommand(VentasDiaAcepExecute, VentasDiaAcepCanExecute);
            }
        }

        private void VentasDiaAcepExecute(Object informe)
        {
            NavegacionVistas.MostrarPagina(typeof(VistaTablaInformeCorteCaja));
        }
        private bool VentasDiaAcepCanExecute(Object informe)
        {
            return true;
        }





        public ICommand CorteParcialAcepCommand
        {
            get
            {
                return new RelayCommand(CorteParcialAcepExecute, CorteParcialAcepCanExecute);
            }
        }

        private void CorteParcialAcepExecute(Object informe)
        {
            NavegacionVistas.MostrarPagina(typeof(VistaAcumuladoVentas));
        }
        private bool CorteParcialAcepCanExecute(Object informe)
        {
            return true;
        }

        public ICommand HomeAcepCommand
        {
            get
            {
                return new RelayCommand(HomeAcepExecute, HomeAcepCanExecute);
            }
        }

        private void HomeAcepExecute(Object informe)
        {
            NavegacionVistas.MostrarPagina(typeof(VistaMenuServidor));
        }
        private bool HomeAcepCanExecute(Object informe)
        {
            return true;
        }





    }
}
