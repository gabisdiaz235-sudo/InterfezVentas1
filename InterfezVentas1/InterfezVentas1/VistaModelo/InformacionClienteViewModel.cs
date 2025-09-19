using GestionInventario.Modelo;
using InterfezVentas1.CarpetaSQL;
using InterfezVentas1.Commands;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows.Input;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using InterfezVentas1.Navegacion;
using InterfezVentas1.Vista;




namespace InterfezVentas1.VistaModelo
{
    public class InformacionClienteViewModel : ViewModelBase
    {
        private readonly BD bd;
        private ObservableCollection<Cliente> _datoCs;
        private Cliente _datoC;
        private Cliente _selectedRow;
        private string _buscarDato;




        public InformacionClienteViewModel()
        {
            bd = new BD();
            _datoC = new Cliente();
            _datoCs = bd.GetClientes();
            // Obtén la lista de clientes excluyendo al cliente con ClienteID igual a -1
            _datoCs = new ObservableCollection<Cliente>(bd.GetClientes().Where(c => c.ClienteID != -1));
        }


        public Cliente DatoC
        {
            get => _datoC;
            set
            {
                if (_datoC != value)
                {
                    _datoC = value;
                    OnPropertyChanged(nameof(DatoC));
                }
            }
        }

        public ObservableCollection<Cliente> DatoCs
        {
            get => _datoCs;
            set
            {
                if (_datoCs != value)
                {
                    _datoCs = value;
                    OnPropertyChanged(nameof(DatoCs));
                }
            }
        }

        // Seleccion de filas clientes


        public Cliente SelectedRow
        {
            get { return _selectedRow; }
            set
            {
                if (_selectedRow != value)
                {
                    _selectedRow = value;
                    OnPropertyChanged(nameof(SelectedRow));
                    Debug.WriteLine($"SelectedRow changed. New value: {value?.ToString() ?? "null"}");
                    MovimientoDatos.MensajeGlobalCliente = value;
                    DatoC = _selectedRow;
                    int CajeroRegis = DatoC?.ClienteID ?? 0;
                    Debug.WriteLine(CajeroRegis.ToString());

                }
            }
        }



        // Boton aceptar y navegacion ala siguiente vista clientes
        public ICommand AcepCommand
        {
            get
            {
                return new RelayCommand(AcepExecute, AcepCanExecute);
            }
        }
        private void AcepExecute(object cliente)
        {
            NavegacionVistas.MostrarPaginaConParametro(typeof(VistaGestionarCliente), DatoC);
        }
        private bool AcepCanExecute(object cliente)
        {
            return true;
        }


        // Boton regresar clientes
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




        // Busqueda barra, la busqueda solo se realiza por nombre, comienza a detectar desde la primera letra agregada

        public string BuscarDato
        {
            get => _buscarDato;
            set
            {
                if (_buscarDato != value)
                {
                    _buscarDato = value;
                    OnPropertyChanged(nameof(BuscarDato));
                    ActualizarDato();
                }
            }
        }


        private void ActualizarDato()
        {
            // Filtra los resultados que coinciden con el término de búsqueda
            var resultadosFiltrados = bd.GetClientes()
                .Where(cliente => cliente.NombreCliente.ToLower().Contains(_buscarDato.ToLower()))
                .ToList();

            // Actualiza la colección de datos
            DatoCs.Clear();
            foreach (var resultado in resultadosFiltrados)
            {
                DatoCs.Add(resultado);
            }
        }






    }
}
