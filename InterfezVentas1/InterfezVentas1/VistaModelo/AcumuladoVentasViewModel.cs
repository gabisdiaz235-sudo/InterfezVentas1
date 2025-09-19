using GestionInventario.Modelo;
using InterfezVentas1.CarpetaSQL;
using InterfezVentas1.Commands;
using InterfezVentas1.Navegacion;
using InterfezVentas1.Vista;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace InterfezVentas1.VistaModelo
{
    internal class AcumuladoVentasViewModel : ViewModelBase
    {
        private readonly BD bd;
        private Venta _datoV;
        private Venta _selectedRow;
        private DateTimeOffset? _fechaInicial;
        private DateTimeOffset? _fechaFinal;
        public ObservableCollection<Venta> _ventas;
        public AcumuladoVentasViewModel()
        {
            bd = new BD();
            _datoV = new Venta();
            _fechaInicial = DateTimeOffset.Now.AddDays(-1).Date;

            // Establecer la FechaFinal en la fecha actual
            _fechaFinal = DateTimeOffset.Now.Date;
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

        public DateTimeOffset? FechaFinal
        {
            get => _fechaFinal;
            set
            {
                if (_fechaFinal != value)
                {
                    _fechaFinal = value;
                    OnPropertyChanged(nameof(FechaFinal));
                }
            }
        }

        public DateTimeOffset? FechaInicial
        {
            get => _fechaInicial;
            set
            {
                if (_fechaInicial != value)
                {
                    _fechaInicial = value;
                    OnPropertyChanged(nameof(FechaInicial));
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


        public ICommand CorteParcialAcepCommand
        {
            get
            {
                return new RelayCommand(CorteParcialAcepExecute, CorteParcialAcepCanExecute);
            }
        }

        private void CorteParcialAcepExecute(Object informe)
        {
            // Validar que FechaFinal sea menor o igual a la fecha actual
            if (FechaFinal.HasValue && FechaFinal > DateTimeOffset.Now)
            {
                // Muestra un mensaje de error en la consola o maneja el error de alguna manera
                System.Windows.MessageBox.Show("Error: La Fecha Final no puede ser mayor que la fecha actual.");
                return;
            }
            // Validar que FechaInicial no sea mayor que FechaFinal
            else if (FechaInicial.HasValue && FechaFinal.HasValue && FechaInicial > FechaFinal)
            {
                System.Windows.MessageBox.Show("Error: La Fecha Inicial no puede ser mayor que la Fecha Final.");
                return;
            }
            else
            {
                DateTime? fechaInicio = FechaInicial?.DateTime;
                DateTime fechaFin = FechaFinal?.DateTime ?? DateTime.MaxValue;
                Ventas = bd.GetVentasPorRangoFecha(fechaInicio, fechaFin);
                MovimientoDatos.ventas = Ventas;
                NavegacionVistas.MostrarPagina(typeof(VistaTablaInformeCorteCaja));
            }

            // Llamar a GetVentasPorRangoFecha solo si la validaciÃ³n pasa


        }
        private bool CorteParcialAcepCanExecute(Object informe)
        {
            return true;
        }




        // Boton Home 
        public ICommand HomeAcepCommand
        {
            get
            {
                return new RelayCommand(HomeAcepExecute, HomeAcepCanExecute);
            }
        }
        private void HomeAcepExecute(Object prove)
        {
            NavegacionVistas.MostrarPagina(typeof(VistaMenuServidor));
        }
        private bool HomeAcepCanExecute(Object prove)
        {
            return true;
        }







    }
}