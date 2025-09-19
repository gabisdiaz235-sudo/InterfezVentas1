using System;
using InterfezVentas1.CarpetaSQL;
using InterfezVentas1.Commands;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using Catel.MVVM;
using Microsoft.UI.Xaml.Input;
using System.Collections.ObjectModel;
using GestionInventario.Modelo;
using System.Diagnostics;
using InterfezVentas1.Navegacion;
using InterfezVentas1.Vista;
using System.Windows;
using System.Text.RegularExpressions;

namespace InterfezVentas1.VistaModelo
{
    internal class GestionarProveedorViewModel : ViewModelBase
    {
        private readonly BD bd;
        private Proveedor _proveedor;
        private ObservableCollection<Proveedor> _prov;
        private Proveedor _selectedRowProv;
        private ObservableCollection<Proveedor> _proveedoreS;

        public GestionarProveedorViewModel()
        {
            bd = new BD();
            _proveedor = new Proveedor();
            _proveedoreS = bd.GetProveedores();
            _prov = bd.GetProv();
            _prov = new ObservableCollection<Proveedor>(bd.GetProv().Where(c => c.ProveedorID!= -1));
            _proveedoreS = new ObservableCollection<Proveedor>(bd.GetProveedores().Where(c => c.ProveedorID != -1));
        }

        public Proveedor Proveedor
        {
            get => _proveedor;
            set
            {
                if (_proveedor != value)
                {
                    _proveedor = value;
                    OnPropertyChanged(nameof(Proveedor));
                }
            }
        }
        public ObservableCollection<Proveedor> ProveedoreS
        {
            get => _proveedoreS;
            set
            {
                if (_proveedoreS != value)
                {
                    _proveedoreS = value;
                    OnPropertyChanged(nameof(ProveedoreS));
                }
            }
        }
        public ObservableCollection<Proveedor> Ps
        {
            get => _prov;
            set
            {
                if (_prov != value)
                {
                    _prov = value;
                    OnPropertyChanged(nameof(Ps));
                }
            }
        }
        //SELECTROWprov
        public Proveedor SelectedRowProv
        {
            get { return _selectedRowProv; }
            set
            {
                if (_selectedRowProv != value)
                {
                    _selectedRowProv = value;
                    OnPropertyChanged(nameof(SelectedRowProv));
                    Debug.WriteLine($"SelectedRow changed. New value: {value?.ToString() ?? "null"}");
                    Proveedor = _selectedRowProv;
                    int ProvRegis = Proveedor?.ProveedorID ?? 0;
                    Debug.WriteLine(ProvRegis.ToString());

                }
            }
        }
        //ADD
        public ICommand AddCommandProveedor
        {
            get
            {
                return new RelayCommand(AddExecuteProve, AddCanExecuteProve);
            }
        }
        private void AddExecuteProve(Object prove)
        {
            try
            {
                //Aplicar validaciones de los campos
                ValidacionesProv();

                bd.AddProveedor(Proveedor);
                ProveedoreS = new ObservableCollection<Proveedor>(bd.GetProveedores().Where(c => c.ProveedorID != -1));

            }
            catch (Exception ex)
            {
                // Manejar la excepción y mostrar el mensaje de error
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }
        private bool AddCanExecuteProve(Object prove)
        {
            return true;
        }

        //UPDATE
        public ICommand UpdateCommandProve
        {
            get
            {
                return new RelayCommand(UpExecuteProve, UpCanExecuteProve);
            }
        }

        // Dentro de UpExecuteProve
        private void UpExecuteProve(Object prov)
        {
            try
            {
                ValidacionesProv();
                bd.UpdateProveedor(Proveedor);
                ProveedoreS = new ObservableCollection<Proveedor>(bd.GetProveedores().Where(c => c.ProveedorID != -1));

            }
            catch (Exception ex)
            {
                // Manejar la excepción y mostrar el mensaje de error
                MessageBox.Show("Error al actualizar el proveedor: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool UpCanExecuteProve(Object prov)
        {
            return true;
        }

        //DELETE
        public ICommand DeleteCommandProve
        {
            get
            {
                return new RelayCommand(DelExecuteProve, DelCanExecuteProve);
            }
        }

        private void DelExecuteProve(Object pro)
        {
            try
            {
                if (SelectedRowProv != null)
                {
                    bd.DeleteProveedor(SelectedRowProv);
                    ProveedoreS = new ObservableCollection<Proveedor>(bd.GetProveedores().Where(c => c.ProveedorID != -1));

                }
                else
                {
                    throw new Exception("No se a seleccionado nada");
                }

            }
            catch (Exception ex)
            {
                // Manejar la excepción (puedes mostrar un mensaje de error, registrar el error, etc.)
                MessageBox.Show($"Error al eliminar proveedor: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private bool DelCanExecuteProve(Object prov)
        {
            return true;
        }
        // Regresar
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
        private void HomeAcepExecute(Object prove)
        {
            NavegacionVistas.MostrarPagina(typeof(VistaMenuServidor));
        }
        private bool HomeAcepCanExecute(Object prove)
        {
            return true;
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

        //Función de Validaciones
        private void LimpiarCampos()
        {
            // Restablece los campos de la clase Administrador o los valores utilizados en la interfaz de usuario
            _proveedor = new Proveedor();  // Esto crea una nueva instancia de Administrador, asegurándose de que los campos estén vacíos
            OnPropertyChanged(nameof(Proveedor));  // Asegura que la interfaz de usuario se actualice con los nuevos valores
        }

        private void ValidacionesProv()
        {
            //Validar Nombre
            // Validar Nombre (no puede estar vacío)
            if (!ValidarEntrada(Proveedor.NombreProv, "Nombre", permitirVacio: true))
            {
                throw new Exception("Error Nombre. Asegúrate de que tenga un máximo de 20 caracteres y solo contengan letras.");
            }
            // Verificar el apellido, solo el primero puede estar vacio
            if (!string.IsNullOrWhiteSpace(Proveedor.AppPaternoProv) && !ValidarEntrada(Proveedor.AppPaternoProv, "Apellido") || (!string.IsNullOrWhiteSpace(Proveedor.AppMaternoProv) && !ValidarEntrada(Proveedor.AppMaternoProv, "Apellido")))
            {
                throw new Exception("Error Apellido. Asegúrate de que comience con Mayúscula, que tengan un máximo de 20 caracteres y solo contengan letras.");
            }
            // Verificar la validez del telefono
            string tel = Proveedor.Telefono.ToString();
            // Validar telefono1 (no puede estar vacío)
            if (!ValidarEntrada(tel, "Telefono", permitirVacio: true))
            {
                throw new Exception("Error Telefono. Asegúrate que sean 10 dígitos sin espacios y que no contenga letras.");
            }
            // Validar correo (puede estar vacío)
            if (!ValidarEntrada(Proveedor.CorreoProveedor, "Correo", permitirVacio: true))
            {
                throw new Exception("Error Correo. Asegúrate de que tenga un máximo de 70 caracteres.");
            }
            string edadPro = Proveedor.Edad.ToString();
            // Validar telefono2 (puede estar vacío)
            if (!string.IsNullOrWhiteSpace(edadPro) && !ValidarEntrada(edadPro, "Edad") && !ValidarEntrada(edadPro, "TelefonoSolo") && !ValidarEntrada(edadPro, "Letras"))
            {
                throw new Exception("Error Edad. Asegúrate de que la edad sea de 18 en adelante.");
            }
            // Validar calle (puede estar vacío)
            if (!string.IsNullOrWhiteSpace(Proveedor.Calle) && !ValidarEntrada(Proveedor.Calle, "CalleColonia"))
            {
                throw new Exception("Error Calle. Asegúrate de que tenga un máximo de 30 caracteres.");
            }
            // Validar calle (puede estar vacío)
            string numEx = Proveedor.NumeroExterior.ToString();
            string numin = Proveedor.NumeroInterior.ToString();
            string numExFiscal = Proveedor.NumExteriorFiscal.ToString();
            string numixFiscal = Proveedor.NumInteriorFiscal.ToString();
            // Validar telefono2 (puede estar vacío)
            if (!string.IsNullOrWhiteSpace(numEx) && !ValidarEntrada(numEx, "NumExtIntoExt") && !ValidarEntrada(numEx, "TelefonoSolo") && !ValidarEntrada(numEx, "Letras"))
            {
                throw new Exception("Error Numero Exterior. Asegúrate que sean 4 dígitos como maximo, solo numeros.");
            }
            if (!string.IsNullOrWhiteSpace(numin) && !ValidarEntrada(numin, "NumExtIntoExt") && !ValidarEntrada(numin, "TelefonoSolo") && !ValidarEntrada(numin, "Letras"))
            {
                throw new Exception("Error Numero Interior. Asegúrate que sean 4 dígitos como maximo, solo numeros.");
            }
            if (!string.IsNullOrWhiteSpace(numExFiscal) && !ValidarEntrada(numExFiscal, "NumExtIntoExt") && !ValidarEntrada(numExFiscal, "TelefonoSolo") && !ValidarEntrada(numExFiscal, "Letras"))
            {
                throw new Exception("Error Numero Exterior Fiscal. Asegúrate que sean 4 dígitos como maximo, solo numeros.");
            }
            if (!string.IsNullOrWhiteSpace(numixFiscal) && !ValidarEntrada(numixFiscal, "NumExtIntoExt") && !ValidarEntrada(numixFiscal, "TelefonoSolo") && !ValidarEntrada(numixFiscal, "Letras"))
            {
                throw new Exception("Error Numero Interior Fiscal. Asegúrate que sean 4 dígitos como maximo, solo numeros.");
            }
            // Validar colonia (puede estar vacío)
            if (!string.IsNullOrWhiteSpace(Proveedor.Letra) && !ValidarEntrada(Proveedor.Letra, "Letra"))
            {
                throw new Exception("Error Letra. Asegúrate de que tenga un máximo de 10 caracteres. Y solo letras");
            }
            string codigoCli = Proveedor.CodigoPostal.ToString();
            // Validar Codigo postal (puede estar vacío)
            if (!string.IsNullOrWhiteSpace(codigoCli) && !ValidarEntrada(codigoCli, "CP") && !ValidarEntrada(codigoCli, "TelefonoSolo") && !ValidarEntrada(codigoCli, "Letras"))
            {
                throw new Exception("Error Codigo Postal. Asegúrate que sean 5 dígitos como maximo, solo numeros.");
            }
            // Validar colonia (puede estar vacío)
            if (!string.IsNullOrWhiteSpace(Proveedor.Colonia) && !ValidarEntrada(Proveedor.Colonia, "CalleColonia"))
            {
                throw new Exception("Error Colonia. Asegúrate de que tenga un máximo de 30 caracteres.");
            }
            if (!string.IsNullOrWhiteSpace(Proveedor.Localidad) && !ValidarEntrada(Proveedor.Localidad, "CalleColonia"))
            {
                throw new Exception("Error Localidad. Asegúrate de que tenga un máximo de 30 caracteres.");
            }
            if (!string.IsNullOrWhiteSpace(Proveedor.Referencias) && !ValidarEntrada(Proveedor.Referencias, "Referencias"))
            {
                throw new Exception("Error Referencia. Asegúrate de que tenga un máximo de 30 caracteres.");
            }
            if (!string.IsNullOrWhiteSpace(Proveedor.NombreComercial) && !ValidarEntrada(Proveedor.NombreComercial, "CalleColonia"))
            {
                throw new Exception("Error Nombre Comercial. Asegúrate de que tenga un máximo de 30 caracteres. ");
            }
            if (!string.IsNullOrWhiteSpace(Proveedor.Alias) && !ValidarEntrada(Proveedor.Alias, "CalleColonia"))
            {
                throw new Exception("Error Alias. Asegúrate de que tenga un máximo de 30 caracteres. ");
            }
            if (!string.IsNullOrWhiteSpace(Proveedor.RFC) && !ValidarEntrada(Proveedor.RFC, "RFCClienteFiscal"))
            {
                throw new Exception("Error RFC. Tres o cuatro letras iniciales(que pueden ser letras del alfabeto latino).Seis dígitos.Tres caracteres adicionales, que pueden ser letras o números.");
            }
            if (!string.IsNullOrWhiteSpace(Proveedor.RazonSocial) && !ValidarEntrada(Proveedor.RazonSocial, "RazonSocial"))
            {
                throw new Exception("Error Razon Social. Asegúrate de que tenga un máximo de 150 caracteres.");
            }
            if (!string.IsNullOrWhiteSpace(Proveedor.NumCuenta) && !ValidarEntrada(Proveedor.NumCuenta, "NumCuenta"))
            {
                throw new Exception("Error Numero De Cuenta Fiscal. Asegúrate que sean 9 dígitos como maximo, solo numeros.");
            }
            if (!string.IsNullOrWhiteSpace(Proveedor.CalleFiscal) && !ValidarEntrada(Proveedor.CalleFiscal, "CalleColonia"))
            {
                throw new Exception("Error Calle Fiscal. Asegúrate de que tenga un máximo de 30 caracteres. ");
            }
            // Validar colonia (puede estar vacío)
            if (!string.IsNullOrWhiteSpace(Proveedor.LetraFiscal) && !ValidarEntrada(Proveedor.LetraFiscal, "Letra"))
            {
                throw new Exception("Error Letra Fiscal. Asegúrate de que tenga un máximo de 10 caracteres. Y solo letras");
            }
            string codigoCliFiscal = Proveedor.CPFiscal.ToString();
            // Validar Codigo postal (puede estar vacío)
            if (!string.IsNullOrWhiteSpace(codigoCliFiscal) && !ValidarEntrada(codigoCliFiscal, "CP") && !ValidarEntrada(codigoCliFiscal, "TelefonoSolo") && !ValidarEntrada(codigoCliFiscal, "Letras"))
            {
                throw new Exception("Error Codigo Postal Fiscal. Asegúrate que sean 5 dígitos como maximo, solo numeros.");
            }
            if (!string.IsNullOrWhiteSpace(Proveedor.ColoniaFiscal) && !ValidarEntrada(Proveedor.ColoniaFiscal, "CalleColonia"))
            {
                throw new Exception("Error Colonia Fiscal. Asegúrate de que tenga un máximo de 30 caracteres.");
            }
            if (!string.IsNullOrWhiteSpace(Proveedor.LocalidaFiscal) && !ValidarEntrada(Proveedor.LocalidaFiscal, "CalleColonia"))
            {
                throw new Exception("Error Localidad Fiscal. Asegúrate de que tenga un máximo de 30 caracteres.");
            }
            if (!string.IsNullOrWhiteSpace(Proveedor.ReferenciaFiscal) && !ValidarEntrada(Proveedor.ReferenciaFiscal, "Referencias"))
            {
                throw new Exception("Error Referencia Fiscal. Asegúrate de que tenga un máximo de 30 caracteres.");

            }

        }

        // Validar campos del Proveedor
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
                case "Nombre":
                    // Expresión regular para validar nombre (máximo 20 caracteres y solo letras)
                    patron = @"^(?:[A-Z][a-záéíóúüñ]+(?: [A-Z][a-záéíóúüñ]+)*)$";
                    break;
                case "Apellido":
                    // Expresión regular para validar apellido (máximo 20 caracteres y solo letras)
                    patron = @"^(?:[A-Z][a-záéíóúüñ]{0,20})$";
                    break;
                case "Telefono":
                    // Expresión regular para validar un número telefonoco de 10 digitos, sin espacios
                    patron = @"^\d{10}$";
                    break;
                case "TelefonoSolo":
                    // Expresión regular para validar que solo sea el número 0
                    patron = @"^0$";
                    break;
                case "Correo":
                    //pueba-------------------------------------------------
                    patron = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,68}$";
                    break;
                case "CalleColonia":
                    // Expresión regular para validar la estructura de una calle
                    patron = @"^[a-zA-Z0-9\s.,\-/'&]{1,30}$";
                    break;
                case "NumExtIntoExt":
                    // Expresión regular para validar Número Interior y Exterior
                    patron = @"^\d{1,5}$";
                    break;
                case "Letra":
                    // Expresión regular para validar la letra en una dirección
                    patron = @"^[A-Z]{0,10}$";
                    break;
                case "CP":
                    // Expresión regular para validar el Código Postal de 5 digitos del 00000 al 99999
                    patron = @"^[0-9]{5}$";
                    break;
                case "Edad":
                    // Expresión regular para validar el Código Postal de 5 digitos del 00000 al 99999
                    patron = @"^(1[8-9]|[2-9][0-9])$";
                    break;
                case "RFCClienteFiscal":
                    // Expresión regular para validar RFC
                    //Tres o cuatro letras iniciales(que pueden ser letras del alfabeto latino).
                    //Seis dígitos.
                    //Tres caracteres adicionales, que pueden ser letras o números.
                    patron = @"^[A-Za-z]{3,4}[0-9]{6}[A-Za-z0-9]{3}$";
                    break;
                case "Referencias":
                    // Expresión regular para validar referencias
                    patron = @"^[a-zA-Z0-9\s.,\-/'&]{1,100}$";
                    break;
                case "RazonSocial":
                    // Expresión regular para validar razon social
                    patron = @"^[A-Za-z0-9\s.,\-/'&]{1,150}$";
                    break;
                case "NumCuenta":
                    // Expresión regular para validar Número de cuenta 
                    patron = @"^[0-9]{1,19}$";
                    break;
                case "Letras":
                    // Expresión regular para validar Número de cuenta 
                    patron = @"^[a-zA-Z]+$";
                    break;
                default:
                    // Tipo no reconocido
                    throw new ArgumentException("Tipo de entrada no reconocido.", nameof(tipo));
            }
            // Crear una instancia de Regex con el patrón
            Regex regex = new Regex(patron);

            // Verificar si la entrada coincide con el patrón
            return regex.IsMatch(entrada);

        }


    }
}
