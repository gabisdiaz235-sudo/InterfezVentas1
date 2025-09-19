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
using System.Reflection.Metadata;
using Microsoft.Extensions.Caching.Memory;


namespace InterfezVentas1.VistaModelo
{
    public class AgregarProductoVentaViewModel : ViewModelBase
    {
        private readonly BD bd;
        private ObservableCollection<Venta> _datoVs;
        public ObservableCollection<Producto> _productt;
        public ObservableCollection<Cliente> _clien;
        public ObservableCollection<DetalleDeVenta> _coleccionTablaDetalleVenta = new ObservableCollection<DetalleDeVenta>();
        private Venta _datoV;
        private Cajero _datoC;
        private Cliente _datoCliente;
        private Producto _datoProducto;
        private DispatcherTimer _timer;
        private DetalleDeVenta _selectedItem;
        private string _buscarDato;
        private string _buscarDatoCliente;
        private string _buscarDatoCodigoB;



        public AgregarProductoVentaViewModel()
        {
            bd = new BD();
            _datoV = new Venta();
            _datoC = new Cajero();
            _datoCliente = new Cliente();
            _datoV.FechaYHora = DateTime.Now;
            _productt = bd.GetProductos();
            _clien = bd.GetCliN();

            _datoC = MovimientoDatos.DatosCajero;

            // Configura y comienza el temporizador
            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromSeconds(1);
            _timer.Tick += Timer_Tick;
            _timer.Start();
        }

        // Lista para obtener los productos, busqueda
        public ObservableCollection<Producto> Produc
        {
            get => _productt;
            set
            {
                if (_productt != value)
                {
                    _productt = value;
                    OnPropertyChanged(nameof(Produc));
                }
            }
        }

        // Lista para obtener los clientes, busqueda
        public ObservableCollection<Cliente> Client
        {
            get => _clien;
            set
            {
                if (_clien != value)
                {
                    _clien = value;
                    OnPropertyChanged(nameof(Client));
                }
            }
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

        public ObservableCollection<DetalleDeVenta> ColeccionTablaDetalleVenta
        {
            get => _coleccionTablaDetalleVenta;
            set
            {
                if (_coleccionTablaDetalleVenta != value)
                {
                    _coleccionTablaDetalleVenta = value;
                    OnPropertyChanged(nameof(ColeccionTablaDetalleVenta));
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
        public Cajero DatoC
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
        public Cliente DatoCliente
        {
            get => _datoCliente;
            set
            {
                if (_datoCliente != value)
                {
                    _datoCliente = value;
                    OnPropertyChanged(nameof(DatoCliente));
                }
            }
        }
        public Producto DatoProducto
        {
            get => _datoProducto;
            set
            {
                if (_datoProducto != value)
                {
                    _datoProducto = value;
                    OnPropertyChanged(nameof(DatoProducto));
                }
            }
        }

        public DetalleDeVenta SelectedItem
        {
            get => _selectedItem;
            set
            {
                if (_selectedItem != value)
                {
                    _selectedItem = value;
                    OnPropertyChanged(nameof(SelectedItem));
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

        //----------------------------------Busquedas-------------------------------------

        // Busqueda del nombre del producto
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
            // Filtra los resultados que coinciden con el término de búsqueda en el nombre del producto
            if (BuscarDato != null)
            {
                var resultadosFiltrados = bd.GetProdu()
                .Where(v => v.NombreProducto.ToLower().Contains(_buscarDato.ToLower()))
                .ToList();

                // Actualiza la colección de datos
                Produc.Clear();

                foreach (var resultado in resultadosFiltrados)
                {
                    Produc.Add(resultado);


                }
            }
        }


        // Busqueda del nombre del cliente
        public string BuscarDatoCliente
        {
            get => _buscarDatoCliente;
            set
            {
                if (_buscarDatoCliente != value)
                {
                    _buscarDatoCliente = value;
                    OnPropertyChanged(nameof(BuscarDatoCliente));
                    ActualizarDatoCliente();
                }
            }
        }

        private void ActualizarDatoCliente()
        {
            // Filtra los resultados que coinciden con el término de búsqueda en el nombre o apellido del cliente
            var resultadosFiltrados = bd.GetCliN()
                .Where(c =>
                    c.NombreCliente.ToLower().Contains(_buscarDatoCliente.ToLower()) ||
                    c.AppPaternoCliente.ToLower().Contains(_buscarDatoCliente.ToLower()) ||
                    c.AppMaternoCliente.ToLower().Contains(_buscarDatoCliente.ToLower()))
                .ToList();

            // Actualiza la colección de datos
            Client.Clear();
            foreach (var resultado in resultadosFiltrados)
            {
                Client.Add(resultado);
                DatoCliente.ClienteID = resultado.ClienteID;
            }
        }


        // Busqueda codigo de barras

        // Busqueda del nombre del producto
        public string BuscarDatoCodigoB
        {
            get => _buscarDatoCodigoB;
            set
            {
                if (_buscarDatoCodigoB != value || value != " ")
                {

                    _buscarDatoCodigoB = value;
                    OnPropertyChanged(nameof(BuscarDatoCodigoB));
                }

            }
        }


        public void ActualizarDatoCodigoB()
        {
            try
            {
                if (!string.IsNullOrEmpty(_buscarDatoCodigoB))
                {
                    var resultadoExacto = bd.GetProdu()
                        .FirstOrDefault(p => p.CodigoDeBarras.ToLower() == _buscarDatoCodigoB.ToLower());

                    LimpiarCampos();

                    if (resultadoExacto != null)
                    {
                        // Se encontró un resultado exacto
                        AgregarProductoAVenta(resultadoExacto);

                        // Notificar cambios en la propiedad local
                        ColeccionFiltrada = new ObservableCollection<DetalleDeVenta>(ColeccionTablaDetalleVenta.Where(item => !item.ProductoEliminado));
                        OnPropertyChanged(nameof(ColeccionFiltrada));
                        OnPropertyChanged(nameof(ColeccionTablaDetalleVenta));
                    }
                    else
                    {
                        ColeccionFiltrada = new ObservableCollection<DetalleDeVenta>(ColeccionTablaDetalleVenta.Where(item => !item.ProductoEliminado));
                        OnPropertyChanged(nameof(ColeccionFiltrada));
                        OnPropertyChanged(nameof(ColeccionTablaDetalleVenta));
                        foreach (DetalleDeVenta detalleVenta in ColeccionFiltrada)
                        {
                            DatoV.Subtotal += detalleVenta.Importe;
                        }
                        foreach (DetalleDeVenta detalleVenta in ColeccionFiltrada)
                        {
                            DatoV.DescuentoTotal += detalleVenta.Descuento;
                        }
                        DatoV.TotalVenta = DatoV.Subtotal - DatoV.DescuentoTotal;
                        // No se encontró un resultado exacto, mostrar mensaje en el debug
                        Debug.WriteLine("No se encontró ningún producto con el código de barras proporcionado.");
                    }
                }
            }
            catch (Exception ex)
            {

                // Manejar la excepción, por ejemplo, mostrar un mensaje en el debug
                Debug.WriteLine($"Error durante la búsqueda: {ex.Message}");
            }
        }



        // -------------------------------Agregar producxto a la lista ------------------------------------


        public void AgregarProductoAVenta(Producto producto)
        {
            var detalleExistente = _coleccionTablaDetalleVenta?.FirstOrDefault(detalle => detalle.Producto.ProductoID == producto.ProductoID);
            var productoDesdeColeccion = bd.GetProdu().FirstOrDefault(p => p.ProductoID == producto.ProductoID);
            if (detalleExistente != null)
            {
                //Proveedores - producto - clientes - cajeros

                if (detalleExistente.ProductoEliminado == true)
                {
                    detalleExistente.ProductoEliminado = false;
                    detalleExistente.CantidadV = 0;
                    detalleExistente.Importe = 0;
                    detalleExistente.Descuento = 0;
                }
                detalleExistente.Importe = 0;
                detalleExistente.Descuento = 0;
                // Si el producto ya está en la colección, incrementar la cantidad
                detalleExistente.CantidadV++;
                detalleExistente.Importe = detalleExistente.CantidadV * detalleExistente.Producto.Precio;

                if (detalleExistente.CantidadV >= productoDesdeColeccion.PiezaDescuento)
                {
                    detalleExistente.Descuento = (productoDesdeColeccion.DescuentoProduc / 100) * detalleExistente.Importe;
                }

                // Actualizar la colección en la variable global y asignarla de nuevo
                MovimientoDatos.detalleDeVentas = new ObservableCollection<DetalleDeVenta>(_coleccionTablaDetalleVenta);

                // Asignar la colección global a la propiedad local
                _coleccionTablaDetalleVenta = MovimientoDatos.detalleDeVentas;

            }
            else
            {
                // Si el producto no está en la colección, agregarlo con cantidad 1
                var nuevoDetalleDeVenta = new DetalleDeVenta
                {
                    Producto = producto,
                    ProductoID = producto.ProductoID,
                    VentasID = 0, // Asignar el VentaID obtenido
                    CantidadV = 1,
                    Importe = producto.Precio * 1,
                    ProductoEliminado = false,
                    // Otras propiedades según sea necesario
                };

                _coleccionTablaDetalleVenta.Add(nuevoDetalleDeVenta);
            }
            DatoV.Subtotal = 0;
            DatoV.DescuentoTotal = 0;
            foreach (DetalleDeVenta detalleVenta in ColeccionTablaDetalleVenta)
            {
                if (!detalleVenta.ProductoEliminado)
                {

                    DatoV.Subtotal += detalleVenta.Importe;
                }
            }

            foreach (DetalleDeVenta detalleVenta in ColeccionTablaDetalleVenta)
            {
                if (!detalleVenta.ProductoEliminado)
                {
                    DatoV.DescuentoTotal += detalleVenta.Descuento;
                }
            }

            DatoV.TotalVenta = DatoV.Subtotal - DatoV.DescuentoTotal;
        }

        //--------------------------------------Commands------------------------------------------------------
        public ICommand EnterProductoCommand
        {
            get
            {
                return new RelayCommand(EnterProductoExecute, EnterProductoCanExecute);
            }
        }

        private void EnterProductoExecute(Object boton)
        {
            if (boton is KeyRoutedEventArgs keyEventArgs && keyEventArgs.Key == VirtualKey.Enter && BuscarDato != " " && BuscarDato != null)
            {
                var productoEncontrado = bd.GetProdu().FirstOrDefault(p => p.NombreProducto.Equals(BuscarDato, StringComparison.OrdinalIgnoreCase));

                if (productoEncontrado != null)
                {
                    // Se encontró un resultado exacto
                    // Puedes mostrar un mensaje de confirmación al usuario
                    bool usuarioConfirma = MostrarConfirmacion($"¿Desea agregar '{productoEncontrado.NombreProducto}' a la venta?");

                    if (usuarioConfirma)
                    {
                        // El usuario confirmó, puedes agregar el producto a la venta
                        AgregarProductoAVenta(productoEncontrado);

                        // Notificar cambios en las propiedades locales
                        ColeccionFiltrada = new ObservableCollection<DetalleDeVenta>(ColeccionTablaDetalleVenta.Where(item => !item.ProductoEliminado));
                        OnPropertyChanged(nameof(ColeccionFiltrada));
                        OnPropertyChanged(nameof(ColeccionTablaDetalleVenta));
                    }
                    else
                    {
                        ColeccionFiltrada = new ObservableCollection<DetalleDeVenta>(ColeccionTablaDetalleVenta.Where(item => !item.ProductoEliminado));
                        OnPropertyChanged(nameof(ColeccionFiltrada));
                        OnPropertyChanged(nameof(ColeccionTablaDetalleVenta));
                        foreach (DetalleDeVenta detalleVenta in ColeccionFiltrada)
                        {
                            DatoV.Subtotal += detalleVenta.Importe;
                        }
                        foreach (DetalleDeVenta detalleVenta in ColeccionFiltrada)
                        {
                            DatoV.DescuentoTotal += detalleVenta.Descuento;
                        }
                        DatoV.TotalVenta = DatoV.Subtotal - DatoV.DescuentoTotal;
                        // El usuario no confirmó, puedes manejarlo según tus requisitos
                        MostrarMensaje("Operación cancelada por el usuario.");
                    }
                }
                else
                {
                    // No se encontró un resultado exacto, puedes mostrar un mensaje de error
                    MostrarMensaje("No se encontró un producto con el nombre especificado.");
                }
            }
        }
        private bool EnterProductoCanExecute(Object boton)
        {
            return true;
        }


        public ICommand EnterCommand
        {
            get
            {
                return new RelayCommand(EnterExecute, EnterCanExecute);
            }
        }

        private void EnterExecute(Object cliente)
        {
            if (cliente is KeyRoutedEventArgs keyEventArgs && keyEventArgs.Key == VirtualKey.Enter)
            {
                // Lógica a ejecutar cuando se presiona la tecla Enter
                ActualizarDatoCodigoB();
            }
        }
        private bool EnterCanExecute(Object cliente)
        {
            return true;
        }


        private void LimpiarCampos()
        {
            // Restablece los campos de la clase Cliente o los valores utilizados en la interfaz de usuario
            _datoV = new Venta();  // Esto crea una nueva instancia de ventas, asegurándose de que los campos estén vacíos
            OnPropertyChanged(nameof(DatoV));  // Asegura que la interfaz de usuario se actualice con los nuevos valores
        }

        public ICommand CobrarCommand
        {
            get
            {
                return new RelayCommand(CobrarExecute, CobrarCanExecute);
            }
        }

        private void CobrarExecute(Object cliente)
        {
            // Paso 1: Crear una nueva venta
            Venta nuevaVenta = new Venta();

            if (DatoCliente.ClienteID == 0)
            {


                nuevaVenta = new Venta
                {
                    FechaYHora = DateTime.Now,
                    TotalVenta = DatoV.TotalVenta,
                    Caja = "nose",
                    Subtotal = DatoV.Subtotal,
                    DescuentoTotal = DatoV.DescuentoTotal,
                    ClienteID = -1,
                    CajeroID = DatoC.CajeroID,
                    ReimpresionTicket = true,
                    NumFactura = GenerarNumeroAleatorioConFecha()
                };
            }
            else
            {
                nuevaVenta = new Venta
                {
                    FechaYHora = DateTime.Now,
                    TotalVenta = DatoV.TotalVenta,
                    Caja = "nose",
                    Subtotal = DatoV.Subtotal,
                    DescuentoTotal = DatoV.DescuentoTotal,
                    ClienteID = DatoCliente.ClienteID,
                    CajeroID = 1,
                    ReimpresionTicket = true,
                    NumFactura = GenerarNumeroAleatorioConFecha()
                };
            }

            //MovimientoDatos.VentaGlobal = nuevaVenta;

            // Paso 2: Guardar la venta en la base de datos para obtener el VentaID asignado automáticamente
            bd.AddVenta(nuevaVenta);

            // Obtener el VentaID asignado automáticamente después de guardar la venta
            Venta nuevoVentaID = bd.ObtenerVentaPorFechaYNumeroFactura(nuevaVenta.NumFactura);

            // Paso 3: Asignar el VentaID a cada detalle en la colección
            foreach (var detalleVenta in ColeccionTablaDetalleVenta)
            {
                detalleVenta.VentasID = nuevoVentaID.VentasID;
            }

            // Paso 4: Registrar cada detalle en la base de datos
            foreach (DetalleDeVenta detalleVenta in ColeccionTablaDetalleVenta)
            {
                bd.AddDetalleVenta(detalleVenta);

                // Restar la cantidad vendida del stock del producto correspondiente
                Producto producto = bd.GetProductos().FirstOrDefault(p => p.ProductoID == detalleVenta.ProductoID);
                if (producto != null)
                {
                    producto.CantidadStock -= detalleVenta.CantidadV;
                    bd.UpdateProductos(producto); // Asume que hay un método para actualizar el producto en la base de datos
                }
            }


            ColeccionTablaDetalleVenta.Clear();
            ColeccionFiltrada.Clear();
            MovimientoDatos.VentaGlobal = nuevoVentaID;
            NavegacionVistas.MostrarPagina(typeof(VistaRecibirPago));

        }

        private bool CobrarCanExecute(Object cliente)
        {
            return true;
        }

        //Quitar datos de la venta
        public ICommand DeleteItemCommand
        {
            get
            {
                return new RelayCommand(DeleteItemExecute, DeleteItemCanExecute);
            }
        }

        private void DeleteItemExecute(Object venta)
        {
            // Verifica si hay una fila seleccionada
            if (SelectedItem != null)
            {
                // Elimina el elemento seleccionado de la colección

                DatoV.DescuentoTotal -= SelectedItem.Descuento;
                DatoV.Subtotal -= SelectedItem.Importe;
                DatoV.TotalVenta = DatoV.Subtotal - DatoV.DescuentoTotal;


                SelectedItem.ProductoEliminado = true;

                ColeccionFiltrada = new ObservableCollection<DetalleDeVenta>(ColeccionTablaDetalleVenta.Where(item => !item.ProductoEliminado));
                // Limpia la selección después de eliminar
                SelectedItem = null;

                // Actualiza la interfaz de usuario
                OnPropertyChanged(nameof(ColeccionFiltrada));
                OnPropertyChanged(nameof(ColeccionTablaDetalleVenta));
            }

        }
        private bool DeleteItemCanExecute(Object venta)
        {
            return true;
        }
        //Busqueda avanzada

        public ICommand BusquedaCommand
        {
            get
            {
                return new RelayCommand(BusquedaExecute, BusquedaCanExecute);
            }
        }

        private void BusquedaExecute(Object venta)
        {
            NavegacionVistas.MostrarPagina(typeof(VistaBuscarProductoNom));
        }
        private bool BusquedaCanExecute(Object venta)
        {
            return true;
        }

        //Cancelar Venta
        public ICommand CancelarCommand
        {
            get
            {
                return new RelayCommand(CancelarExecute, CancelarCanExecute);
            }
        }

        private void CancelarExecute(Object venta)
        {
            ColeccionTablaDetalleVenta.Clear();
            ColeccionFiltrada.Clear();
            DatoV = new Venta();

        }
        private bool CancelarCanExecute(Object venta)
        {
            return true;
        }

        //-----------------------------------------Funciones---------------------------------------

        private int GenerarNumeroAleatorioConFecha()
        {
            // Obtener los primeros seis dígitos de la fecha actual (DDMMYY)
            string fechaActual = DateTime.Now.ToString("ddMMyy");

            // Generar un número aleatorio de cinco dígitos
            Random random = new Random();
            int numeroAleatorio = random.Next(100, 1000);

            // Tomar solo los últimos 9 dígitos y convertir a int
            string numeroCombinadoStr = fechaActual + numeroAleatorio.ToString();
            int numero = (int)Math.Abs(long.Parse(numeroCombinadoStr) % int.MaxValue);

            return numero;
        }

        private bool MostrarConfirmacion(string mensaje)
        {
            // Puedes utilizar MessageBox.Show o una biblioteca de diálogos más avanzada
            var result = MessageBox.Show(mensaje, "Confirmar", MessageBoxButton.YesNo, MessageBoxImage.Question);
            BuscarDato = null;
            return result == MessageBoxResult.Yes;
        }

        private void MostrarMensaje(string mensaje)
        {
            // Puedes utilizar MessageBox.Show o una biblioteca de diálogos más avanzada
            MessageBox.Show(mensaje, "Mensaje", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        private ObservableCollection<DetalleDeVenta> _coleccionFiltrada;

        public ObservableCollection<DetalleDeVenta> ColeccionFiltrada
        {
            get => _coleccionFiltrada;
            set
            {
                if (_coleccionFiltrada != value)
                {
                    _coleccionFiltrada = value;
                    OnPropertyChanged(nameof(ColeccionFiltrada));
                }
            }
        }
    }
}