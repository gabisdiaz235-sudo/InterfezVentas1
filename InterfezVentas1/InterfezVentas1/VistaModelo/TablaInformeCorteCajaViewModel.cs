using GestionInventario.Modelo;
using InterfezVentas1.CarpetaSQL;
using InterfezVentas1.Commands;
using InterfezVentas1.Navegacion;
using InterfezVentas1.Vista;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace InterfezVentas1.VistaModelo
{


    internal class TablaInformeCorteCajaViewModel : ViewModelBase
    {
        private readonly BD bd;
        private Venta _datoV;
        public ObservableCollection<Venta> _ventas;
        private Venta _selectedRow;

        public TablaInformeCorteCajaViewModel()
        {
            bd = new BD();
            _datoV = new Venta();

            if (MovimientoDatos.ventas != null)
            {
                Ventas = MovimientoDatos.ventas;

            }
            else
            {
                Ventas = bd.GetVenta();
            }
        }

        public ObservableCollection<Venta> Ventas
        {
            get => _ventas;
            set
            {
                if (_ventas != value)
                {
                    _ventas = value;
                    OnPropertyChanged(nameof(Ventas));
                }
            }
        }

        public Venta SelectedRow
        {
            get { return _selectedRow; }
            set
            {
                if (_selectedRow != value)
                {
                    _selectedRow = value;
                    OnPropertyChanged(nameof(SelectedRow));
                    MovimientoDatos.VentaGlobal = value;
                    NavegacionVistas.MostrarPagina(typeof(VistaTablaDetalleCorteCaja));
                }
            }
        }





















        // Parte de UserViewModel boton regresar a la vista anterior
        public ICommand RegresarCommand
        {
            get
            {
                return new RelayCommandNoParam(Regresar);
            }
        }
        private void Regresar()
        {
            NavegacionVistas.Regresar();
        }

        // Boton Home 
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
