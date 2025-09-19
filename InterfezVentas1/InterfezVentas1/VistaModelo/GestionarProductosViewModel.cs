using InterfezVentas1.CarpetaSQL;
using GestionInventario.Modelo;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.WinUI.UI.Controls;
using InterfezVentas1.Commands;
using System.Diagnostics;
using System.Windows.Input;
using InterfezVentas1.Navegacion;
using System.Text.RegularExpressions;
using System.Windows;
using InterfezVentas1.Vista;

namespace InterfezVentas1.VistaModelo
{
    class GestionarProductosViewModel:ViewModelBase
    {
        private readonly BD bd;
        private Producto _product;
        private Producto _selectedRowProduc;
        public ObservableCollection<Producto> _productt;
        private ObservableCollection<Producto> _productos;

        public GestionarProductosViewModel()
        {
            bd = new BD();
            _product = new Producto();
            _productos = bd.GetProductos();
            _productt = bd.GetProdu();
        }

        public Producto Producto
        {
            get => _product;
            set
            {
                if (_product != value)
                {
                    _product = value;
                    OnPropertyChanged(nameof(Producto));
                }
            }
        }
        public ObservableCollection<Producto> Productos
        {
            get => _productos;
            set
            {
                if (_productos != value)
                {
                    _productos = value;
                    OnPropertyChanged(nameof(Productos));
                }
            }
        }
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

        //ADD
        public ICommand AddCommandProducto
        {
            get
            {
                return new RelayCommand(AddExecuteProduc, AddCanExecuteProduc);
            }
        }

        private void AddExecuteProduc(Object produc)
        {
            try
            {
                // Validar si ya existe un producto con el mismo código de barras
                if (Productos.Any(p => p.CodigoDeBarras == Producto.CodigoDeBarras))
                {
                    // Mostrar mensaje de advertencia
                    MessageBox.Show("Ya existe un producto con el mismo código de barras. Verifique los datos.");
                    return;
                }
                // Validar los campos antes de agregar el cliente
                ValidacionesProduc();
                // Si las validaciones son exitosas, agregar el cliente a la base de datos
                bd.AddProductos(Producto);
                Productos = bd.GetProductos();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                // Manejar la excepción (puedes mostrar un mensaje de error, registrar el error, etc.)
                MessageBox.Show($"Error al agregar el producto: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private bool AddCanExecuteProduc(Object produc)
        {
            return true;
        }

        //UPDATE
        public ICommand UpdateCommandProduc
        {
            get
            {
                return new RelayCommand(UpExecuteProduc, UpCanExecuteProduc);
            }
        }

        private void UpExecuteProduc(Object prod)
        {

            if (SelectedRowProduct != null)
            {
     

                try
                {

                    // Validar si ya existe otro producto con el mismo código de barras
                    if (Productos.Any(p => p.CodigoDeBarras == Producto.CodigoDeBarras && p.ProductoID != SelectedRowProduct.ProductoID))
                    {
                        // Mostrar mensaje de advertencia
                        MessageBox.Show("Ya existe otro producto con el mismo código de barras. No se puede guardar.");
                        return;
                    }


                    // Validar los campos antes de agregar el cliente
                    ValidacionesProduc();

                    // Si las validaciones son exitosas, agregar el cliente a la base de datos
                    bd.UpdateProductos(SelectedRowProduct);
                    Productos = bd.GetProductos();
                }
                catch (Exception ex)
                {
                    // Manejar la excepción (puedes mostrar un mensaje de error, registrar el error, etc.)
                    MessageBox.Show($"Error al agregar el cliente: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }



            }
           
        }
        private bool UpCanExecuteProduc(Object prod)
        {
            return true;
        }

        //DELETE
        public ICommand DeleteCommandProduc
        {
            get
            {
                return new RelayCommand(DelExecuteProduc, DelCanExecuteProduc);
            }
        }

        private void DelExecuteProduc(Object produc)
        {
            bd.DeleteProducto(Producto);
            Productos = bd.GetProductos();
        }
        private bool DelCanExecuteProduc(Object produc)
        {
            return true;
        }


        //SELECTROWprov
        public Producto SelectedRowProduct
        {
            get { return _selectedRowProduc; }
            set
            {
                if (_selectedRowProduc != value)
                {
                    _selectedRowProduc = value;
                    OnPropertyChanged(nameof(_selectedRowProduc));
                    Debug.WriteLine($"SelectedRow changed. New value: {value?.ToString() ?? "null"}");
                    Producto = _selectedRowProduc;
                    int ProducRegis = Producto?.ProductoID ?? 0;
                    Debug.WriteLine(ProducRegis.ToString());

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

        // Validar campos del Proveedor
        private void ValidacionesProduc()
        {
            //Validar Nombre
            // Validar Nombre (no puede estar vacío)
            if (!ValidarEntrada(Producto.CodigoDeBarras, "CodigoBarras", permitirVacio: true))
            {
                throw new Exception("Error Codigo De Barras. Asegúrate de que tenga un máximo de 25 caracteres y un minimo de 4.");
            }
            if (!ValidarEntrada(Producto.NombreProducto, "Nombre", permitirVacio: true))
            {
                throw new Exception("Error Nombre. Asegúrate de que tenga un máximo de 20 caracteres.");
            }
            if (!ValidarEntrada(Producto.DescripcionProducto, "Descripcion", permitirVacio: true))
            {
                throw new Exception("Error Descripcion. Asegúrate de que tenga un máximo de 150 caracteres.");
            }
            string costoPro = Producto.Costo.ToString();
            if (!ValidarEntrada(costoPro, "Flotante", permitirVacio: true))
            {
                throw new Exception("Error Costo. Solo se aceptan numeros mayores a 0.");
            }
            string PrecioPro = Producto.Precio.ToString();
            if (!ValidarEntrada(PrecioPro, "Flotante", permitirVacio: true))
            {
                throw new Exception("Error Precio. Solo se aceptan numeros mayores a 0.");
            }
            //Area de verificacion de datos Costo y Precio
            if (Producto.Costo >= Producto.Precio)
            {
                throw new Exception("El costo unitario del producto es mayor o igual al precio.");
            }
            string cantStock = Producto.CantidadStock.ToString();
            if (!ValidarEntrada(cantStock, "Int", permitirVacio: true))
            {
                throw new Exception("Error Cantidad De Stock. Solo se aceptan numeros mayores a 0.");
            }
            string MinStock = Producto.MinimoProducto.ToString();
            if (!ValidarEntrada(MinStock, "Int", permitirVacio: true))
            {
                throw new Exception("Error Minimo En Stock. Solo se aceptan numeros mayores a 0.");
            }
            string MaxStock = Producto.MaximoProducto.ToString();
            if (!ValidarEntrada(MaxStock, "Int", permitirVacio: true))
            {
                throw new Exception("Error Maximo En Stock. Solo se aceptan numeros mayores a 0.");
            }
            //Area de verificacion de datos STOCK
            if (Producto.CantidadStock == Producto.MinimoProducto)
            {
                throw new Exception("Advertencia: La cantidad en stock es igual al mínimo en Stock.");
            }
           
            if (Producto.CantidadStock > Producto.MaximoProducto)
            {
                MessageBoxResult result = MessageBox.Show("La cantidad en stock es mayor a la cantidad máxima de stock. ¿Desea continuar?", "Advertencia", MessageBoxButton.YesNo, MessageBoxImage.Warning);

                if (result == MessageBoxResult.No)
                {
                    throw new Exception("Verifique el dato de Cantidad de Stock");
                }

            }

            if (Producto.Categoria == null)
            {
                throw new Exception("Error Categoria. Asegúrate de seleccionar algo en categoria");
            }
            string impuestoPro = Producto.Impuesto.ToString();
            if (!string.IsNullOrWhiteSpace(impuestoPro) && !ValidarEntrada(impuestoPro, "Flotante2") && !ValidarEntrada(impuestoPro, "Unico"))
            {
                throw new Exception("Error Impuesto. Solo se aceptan numeros.");
            }
            if (!string.IsNullOrWhiteSpace(Producto.Marca) && !ValidarEntrada(Producto.Marca, "Marca"))
            {
                throw new Exception("Error Marca. Verifica tus datos.");
            }
            if (!string.IsNullOrWhiteSpace(Producto.Ubicacion) && !ValidarEntrada(Producto.Ubicacion, "Ubica"))
            {
                throw new Exception("Error Ubicacion. Verifica tus datos.");
            }
            //Si no se ingresa alguno de los dos campos requeridos para el descuento
            string descuentoPro = Producto.DescuentoProduc.ToString();
            string desPiezas = Producto.PiezaDescuento.ToString();
            if (((!ValidarEntrada(desPiezas, "Unico")) && (!ValidarEntrada(descuentoPro, "Flotante"))) || ((!ValidarEntrada(descuentoPro, "Unico")) && (!ValidarEntrada(desPiezas, "Int"))))
            {
                // Mostrar mensaje de error
                throw new Exception("Ambos campos de descuento deben estar llenos o ambos deben estar vacíos.");

            }


        }


        // Funcion para validar campos del Proveedor con expreciones reguñares
        private bool ValidarEntrada(string entrada, string tipo, bool permitirVacio = false)
        {
            // Verificar si la entrada es nula o solo contiene espacios en blanco
            if (!permitirVacio && string.IsNullOrWhiteSpace(entrada))
            {
                throw new ArgumentException($"El campo {tipo} no puede estar vacío");
            }
            string patron;
            switch (tipo)
            {
                case "CodigoBarras":
                    // Expresión regular para validar nombre (máximo 20 caracteres y solo letras)
                    patron = @"^.{4,25}$";
                    break;
                case "Nombre":
                    // Expresión regular para validar la estructura de una calle
                    patron = @"^.{1,19}$";
                    break;
                case "Descripcion":
                    // Expresión regular para validar referencias
                    patron = @"^.{1,140}$";
                    break;
                case "Flotante":
                    patron = @"^(0\.[1-9]\d*|0\.\d*[1-9]\d*|[1-9]\d{0,9}(\.\d+)?)$";
                    break;
                case "Flotante2":
                    patron = @"^(0\.[1-9]\d*|0\.\d*[1-9]\d*|[1-9]\d{0,9}(\.\d+)?)$";
                    break;
                case "Unico":
                    // Expresión regular para validar un número telefonoco de 10 digitos, sin espacios
                    patron = @"^0$";
                    break;
                case "Int":
                    // Expresión regular para validar que solo sea el número 0
                    patron = @"^[1-9]\d{0,8}$";
                    break;
                case "Marca":
                    // Expresión regular para validar la estructura de una calle
                    patron = @"^[a-zA-Z0-9\s.,\-/'&]{1,39}$";
                    break;
                case "Ubica":
                    // Expresión regular para validar la estructura de una calle
                    patron = @"^[a-zA-Z0-9\s.,\-/'&]{1,39}$";
                    break;
                case "EnBlanco":
                    // Expresión regular para validar la estructura de una calle
                    patron = @"^\s*$";
                    break;
                default:
                    // Tipo no reconocido
                    throw new ArgumentException("Tipo de entrada no reconocido.");
            }
            // Crear una instancia de Regex con el patrón
            Regex regex = new Regex(patron);

            // Verificar si la entrada coincide con el patrón
            return regex.IsMatch(entrada);

        }


        //Limpia los campos en la vista Boton
        public ICommand LimpiarCommandProduc
        {
            get
            {
                return new RelayCommand(LimpiarExecuteProduc, LimpiarCanExecuteProduc);
            }
        }

        private void LimpiarExecuteProduc(Object produc)
        {
            LimpiarCampos();
        }
        private bool LimpiarCanExecuteProduc(Object produc)
        {
            return true;
        }

        //Funcion de limpieza
        private void LimpiarCampos()
        {
            // Restablece los campos de la clase Administrador o los valores utilizados en la interfaz de usuario
            _product = new Producto();  // Esto crea una nueva instancia de Administrador, asegurándose de que los campos estén vacíos
            OnPropertyChanged(nameof(Producto));  // Asegura que la interfaz de usuario se actualice con los nuevos valores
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
