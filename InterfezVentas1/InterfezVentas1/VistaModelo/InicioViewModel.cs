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
    internal class InicioViewModel : ViewModelBase
    {
        private readonly BD bd;
        private ObservableCollection<Venta> _datoVs;
        private Venta _datoV;
        private DispatcherTimer _timer;
        private string fechaFormateada;


        public InicioViewModel()
        {
            bd = new BD();
            _datoV = new Venta();
            _datoV.FechaYHora = DateTime.Now;


            // Configura y comienza el temporizador
            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromSeconds(1);
            _timer.Tick += Timer_Tick;
            _timer.Start();
            fechaFormateada = DatoV.FechaYHora.ToString("dddd d 'de' MMMM 'del' yyyy", new CultureInfo("es-ES"));

        }

        public ObservableCollection<Venta> DatoVs
        {
            get => _datoVs;
            set
            {
                if (_datoVs != value)
                {
                    _datoVs = value;
                    OnPropertyChanged(nameof(DatoVs));
                }
            }
        }

        public Venta DatoV
        {
            get => _datoV;
            set
            {
                if (_datoV != value)
                {
                    _datoV = value;
                    OnPropertyChanged(nameof(DatoV));
                }
            }
        }

        public string FechaFormateada
        {
            get => fechaFormateada;
            set
            {
                if (fechaFormateada != value)
                {
                    fechaFormateada = value;
                    OnPropertyChanged(nameof(FechaFormateada));
                }
            }
        }

        //----------------------Fecha y hora --------------------------------------------
        private void Timer_Tick(object sender, EventArgs e)
        {

            // Actualiza la fecha y hora en tiempo real cada segundo
            DatoV.FechaYHora = DateTime.Now;
            OnPropertyChanged(nameof(DatoV));

        }

        public ICommand EmpezarAcepCommand
        {
            get
            {
                return new RelayCommand(EmpezarAcepExecute, EmpezarAcepCanExecute);
            }
        }

        private void EmpezarAcepExecute(Object inicio)
        {
            NavegacionVistas.MostrarPagina(typeof(VistaMenuServidor));
        }
        private bool EmpezarAcepCanExecute(Object inicio)
        {
            return true;
        } 















    }
}
