using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Windows.UI.Xaml;
using InterfezVentas1.Vista;
using InterfezVentas1.Navegacion;
using GestionInventario.Modelo;
using InterfezVentas1.CarpetaSQL;
using System.Collections.ObjectModel;
using InterfezVentas1.Commands;
using Microsoft.UI.Xaml.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Threading;
using Microsoft.Data.SqlClient;
using GestionInventario;

namespace InterfezVentas1.VistaModelo
{
    public class InicioSesionViewModel : ViewModelBase
    {
        private readonly BD bd;
        private readonly BD bdAdmi;
        private Gerente _datoG;
        public ObservableCollection<Venta> _ventas;
        private ObservableCollection<Cliente> _datoCs;
        private ObservableCollection<Administrador> _admin;
        private ObservableCollection<Proveedor> _proveedoreS;
        private ObservableCollection<Cajero> _datos;
        private Cajero _dato;
        private Cliente _datoC;
        private Administrador _admi;
        private Proveedor _proveedor;
        private ICommand _inicioSesionCommand;
        private DispatcherTimer _mensajeTimer;
        public event EventHandler OnInicioSesionExitosoCajero;
        public event EventHandler OnInicioSesionExitosoAdministrador;
        public event EventHandler OnInicioSesionExitosoGerente;


        public InicioSesionViewModel() 
        {
            bd = new BD();
            bdAdmi = new BD();
            _datoG = new Gerente();
            _datoC = new Cliente();
            _datoCs = bd.GetClientes();

            _dato = new Cajero();
            _datos = bd.Get();

            _admi = new Administrador();
            _admin = bdAdmi.GetAdministradors();

            _proveedor = new Proveedor();
            _proveedoreS = bd.GetProveedores();

            _mensajeTimer = new DispatcherTimer();
            _mensajeTimer.Tick += MensajeTimer_Tick;


            // Crear un cliente "invisible" con un ID negativo, por ejemplo, -1
            Cliente clienteInvisible = new Cliente
            {
                ClienteID = -1, // ID negativo para indicar que es un cliente fantasma
                NombreCliente = "-----",
                AppPaternoCliente = "-----",
                AppMaternoCliente = "-----",
                TelefonoCliente = 0,  // o algún valor ficticio
                Telefono2Cliente = 0, // o algún valor ficticio
                CorreoCliente = "-----",
                CalleCliente = "-----",
                NumeroExCliente = 0, // o algún valor ficticio
                NumeroInCliente = 0, // o algún valor ficticio
                ColoniaCliente = "-----",
                CPCliente = 0, // o algún valor ficticio
                PaisCliente = "-----",
                EstadoCliente = "-----",
                MunicipioCliente = "-----",
                SexoCliente = "-----",
                TipoCliente = "-----",
                RFCFCliente = "-----",
                AliasFCliente = "-----",
                NumExFCliente = 0, // o algún valor ficticio
                CPFCliente = 0, // o algún valor ficticio
                MunicipioFCliente = "-----",
                LocalidadFCliiente = "-----",
                NumCuentaFCliente = "-----", // o algún valor ficticio
                RegimenFCliente = "-----",
                RazonSFCliente = "-----", // o algún valor ficticio
                CalleFCliente = "-----",
                NumInFCliente = 0, // o algún valor ficticio
                EstadoFCliente = "-----",
                ColoniaFCliente = "-----",
                ReferenciaFCliente = "-----",
                PaisFCliente = "-----",
                CDFIFCliente = "-----"
                // Asigna otros valores necesarios
            };
            // Agregar el cliente invisible a la colección si no existe
            if (!bd.GetClientes().Any(c => c.ClienteID == clienteInvisible.ClienteID))
            {
                // Insertar el cliente invisible en la base de datos
                bd.InsertarClienteInvisibleEnBaseDeDatos(clienteInvisible);
            }

            // Crear un Admin "invisible" con un ID negativo, por ejemplo, -1
            Administrador AdminInvisible = new Administrador
            {
                AdminID = 1, // ID negativo para indicar que es un cliente fantasma
                NombreAdmin = "Admin",
                AppPaternoAdmin = "Admin",
                AppMaternoAdmin = "Admin",
                Sexo = "Admin",  // o algún valor ficticio
                Edad = 0, // o algún valor ficticio
                Telefono = 0,
                Correo = "Admin",
                Contrasena = "Admin" // o algún valor ficticio
                // Asigna otros valores necesarios
            };
            // Agregar el Admin invisible a la colección si no existe
            if (!bdAdmi.GetAdministradors().Any(c => c.AdminID == AdminInvisible.AdminID))
            {
                // Insertar el cliente invisible en la base de datos
                bdAdmi.InsertarAdminInvisibleEnBaseDeDatos(AdminInvisible);
            }

            // Crear un proveedor "invisible" con un ID negativo, por ejemplo, -1
            Proveedor ProveedorInvisible = new Proveedor
            {
                ProveedorID = -1, // ID negativo para indicar que es un proveedor fantasma
                NombreProv = "-----",
                AppPaternoProv = "-----",
                AppMaternoProv = "-----",
                Sexo = "---", // o algún valor ficticio
                Edad = 0, // o algún valor ficticio
                Telefono = 0,
                CorreoProveedor = "-----",
                Calle = "-----",
                NumeroInterior = 0,
                NumeroExterior = 0,
                Letra = "-",
                CodigoPostal = 0,
                Colonia = "-----",
                Municipio = "-----",
                Localidad = "-----",
                Estado = "-----",
                Pais = "-----",
                Referencias = "-----",
                NombreComercial = "-----",
                Alias = "-----",
                RFC = "-----",
                RazonSocial = "-----",
                UsoCFDI = "-----",
                RegimenFiscal = "-----",
                NumCuenta = "-----",
                CalleFiscal = "-----",
                NumInteriorFiscal = 0,
                NumExteriorFiscal = 0,
                LetraFiscal = "--",
                CPFiscal = 0,
                ColoniaFiscal = "-----",
                MunicipioFiscal = "-----",
                LocalidaFiscal = "-----",
                EstadoFiscal = "-----",
                PaisFiscal = "-----",
                ReferenciaFiscal = "-----",
                // Asigna otros valores necesarios
            };

            if (!bd.GetProveedores().Any(c => c.ProveedorID == ProveedorInvisible.ProveedorID))
            {
                // Insertar el cliente invisible en la base de datos
                bd.InsertarProvedorInvisibleEnBaseDeDatos(ProveedorInvisible);
            }
            // Crear un Admin "invisible" con un ID negativo, por ejemplo, -1
            Cajero CajeroInvisible = new Cajero
            {
                CajeroID = -1,
                NombreCajero = "AdminC",
                AppPaternoCajero = "AdminC",
                AppMaternoCajero = "AdminC",
                Usuario = "AdminC",  // o algún valor ficticio
                Contrasena = "AdminC"
                // o algún valor ficticio
                // Asigna otros valores necesarios
            };
            // Agregar el Admin invisible a la colección si no existe
            if (!bd.Get().Any(c => c.CajeroID == CajeroInvisible.CajeroID))
            {
                // Insertar el cliente invisible en la base de datos
                bd.InsertarCajeroInvisibleEnBaseDeDatos(CajeroInvisible);
            }

            Cajero CajeroInvisible2 = new Cajero
            {
                CajeroID = -2,
                NombreCajero = "AdminG",
                AppPaternoCajero = "AdminG",
                AppMaternoCajero = "AdminG",
                Usuario = "AdminG",  // o algún valor ficticio
                Contrasena = "AdminG"
                // o algún valor ficticio
                // Asigna otros valores necesarios
            };
            // Agregar el Admin invisible a la colección si no existe
            if (!bd.Get().Any(c => c.CajeroID == CajeroInvisible2.CajeroID))
            {
                // Insertar el cliente invisible en la base de datos
                bd.InsertarCajeroInvisibleEnBaseDeDatos(CajeroInvisible2);
            }



        }

        private void MensajeTimer_Tick(object sender, EventArgs e)
        {
            Mensaje = ""; // Limpiar el mensaje después de cierto tiempo
            _mensajeTimer.Stop(); // Detener el temporizador
        }

        public Gerente DatoG
        {
            get { return _datoG; }
            set
            {
                if (_datoG != value)
                {
                    _datoG = value;
                    OnPropertyChanged(nameof(DatoG));
                }
            }
        }

        public ICommand InicioSesionCommand
        {
            get
            {
                return new RelayCommand(InicioSesionExecute, InicioSesionCanExecute);
            }
        }

        private void InicioSesionExecute(Object venta)
        {
            if (DatosNull(DatoG))
            {

                if (Seleccion != null)
                {
                    if (Seleccion == "Gerente")
                    {
                        if (bd.ValidarCredencialesGerente(DatoUsuario, DatoContrasena))
                        {
                            OnInicioSesionExitosoGerente.Invoke(this, EventArgs.Empty);
                        }
                        else
                        {
                            Mensaje = "No existe un registro con esos datos";
                            _mensajeTimer.Interval = TimeSpan.FromSeconds(5);
                            _mensajeTimer.Start();
                        }
                    }
                    else if (Seleccion == "Administrador")
                    {
                        if (bd.ValidarCredencialesAdministrador(DatoUsuario, DatoContrasena))
                        {
                            OnInicioSesionExitosoAdministrador.Invoke(this, EventArgs.Empty);
                        }
                        else
                        {
                            Mensaje = "No existe un registro con esos datos";
                            _mensajeTimer.Interval = TimeSpan.FromSeconds(5);
                            _mensajeTimer.Start();
                        }
                    }
                    else if (Seleccion == "Cajero")
                    {
                        if (bd.ObtenerDetallesCajero(DatoUsuario, DatoContrasena))
                        {
                            
                            OnInicioSesionExitosoCajero.Invoke(this, EventArgs.Empty); // Activa evento
                        }
                        else
                        {
                            Mensaje = "No existe Cajero con esos datos";
                            _mensajeTimer.Interval = TimeSpan.FromSeconds(5);
                            _mensajeTimer.Start();
                        }
                    }
                }
                else
                {
                    Mensaje = "Seleccione un tipo de usuario";
                    _mensajeTimer.Interval = TimeSpan.FromSeconds(5);
                    _mensajeTimer.Start();
                }
                Mensaje = "Campos en blanco";
                _mensajeTimer.Interval = TimeSpan.FromSeconds(5);
                _mensajeTimer.Start();
            }
        }
        private bool InicioSesionCanExecute(Object venta)
        {
            return true;
        }

        public bool DatosNull(Gerente dato)
        {
            if (DatoUsuario == null && DatoContrasena == null)
            {
                Mensaje = "Campos vacios";
                _mensajeTimer.Interval = TimeSpan.FromSeconds(5);
                _mensajeTimer.Start();
                return false;
            }
            return true;
        }

        private string _datoContrasena;
        public string DatoContrasena
        {
            get { return _datoContrasena; }
            set
            {
                _datoContrasena = value;
                OnPropertyChanged(nameof(DatoContrasena));
            }
        }

        private string _datoUsuario;
        public string DatoUsuario
        {
            get { return _datoUsuario; }
            set
            {
                _datoUsuario = value;
                OnPropertyChanged(nameof(DatoUsuario));
            }
        }

        private string _seleccion;
        public string Seleccion
        {
            get { return _seleccion; }
            set
            {
                _seleccion = value;
                OnPropertyChanged(nameof(Seleccion));
            }
        }
        private string _mensaje;
        public string Mensaje
        {
            get { return _mensaje; }
            set
            {
                _mensaje = value;
                OnPropertyChanged(nameof(Mensaje));
            }
        }


    }
}
