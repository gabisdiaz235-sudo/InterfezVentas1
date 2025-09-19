using GestionInventario.Modelo;
using InterfezVentas1.CarpetaSQL;
using InterfezVentas1.Navegacion;
using InterfezVentas1.Commands;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Markup;
using InterfezVentas1.Vista;
using System.Text.RegularExpressions;
using System.Windows;

namespace InterfezVentas1.VistaModelo
{
    public class GestionarClientesViewModel : ViewModelBase
    {
        private readonly BD bd;
        private ObservableCollection<Cliente> _datoCs;
        private Cliente _datoC;



        public GestionarClientesViewModel()
        {
            bd = new BD();
            _datoC = new Cliente();
            _datoCs = bd.GetClientes();
            _datoC = MovimientoDatos.MensajeGlobalCliente;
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



        // Parte de UserViewModel Para Eliminar Datos del cliente
        public ICommand EditCommand
        {
            get
            {
                return new RelayCommand(EditExecute, EditCanExecute);
            }
        }
        private void EditExecute(Object cliente)
        {
            try
            {
                // Validar los campos antes de agregar el cliente
                ValidacionesProv();

                // Si las validaciones son exitosas, agregar el cliente a la base de datos
                bd.Edit(_datoC);
                DatoCs = bd.GetClientes(); // Actualiza los datos después de la edición
            }
            catch (Exception ex)
            {
                // Manejar la excepción (puedes mostrar un mensaje de error, registrar el error, etc.)
                MessageBox.Show($"Error al agregar el cliente: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }
        private bool EditCanExecute(Object cliente)
        {
            return true;
        }


        // Parte de UserViewModel Para Eliminar Datos del cliente
        public ICommand DeletCommand
        {
            get
            {
                return new RelayCommand(DeletExecute, DeletCanExecute);
            }
        }
        private void DeletExecute(Object cliente)
        {
            if (_datoC != null)
            {
                bd.Delete(_datoC);
                DatoCs = bd.GetClientes();
                NavegacionVistas.Regresar();
            }
        }
        private bool DeletCanExecute(Object cliente)
        {
            return true;
        }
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






        private void ValidacionesProv()
        {
            //Validar Nombre
            // Validar Nombre (no puede estar vacío)
            if (!ValidarEntrada(DatoC.NombreCliente, "Nombre", permitirVacio: true))
            {
                throw new Exception("Error Nombre. Asegúrate de que comience con Mayúscula, que tengan un máximo de 20 caracteres y solo contengan letras.");
            }
            // Verificar el apellido, solo el primero puede estar vacio
            if (!string.IsNullOrWhiteSpace(DatoC.AppPaternoCliente) && !ValidarEntrada(DatoC.AppPaternoCliente, "Apellido") || (!string.IsNullOrWhiteSpace(DatoC.AppMaternoCliente) && !ValidarEntrada(DatoC.AppMaternoCliente, "Apellido")))
            {
                throw new Exception("Error Apellido. Asegúrate de que comience con Mayúscula, que tengan un máximo de 20 caracteres y solo contengan letras.");
            }
            // Verificar la validez del telefono
            string tel = DatoC.TelefonoCliente.ToString();
            string tel2 = DatoC.Telefono2Cliente.ToString();
            // Validar telefono1 (no puede estar vacío)
            if (!ValidarEntrada(tel, "Telefono", permitirVacio: true))
            {
                throw new Exception("Error Telefono. Asegúrate que sean 10 dígitos sin espacios y que no contenga letras.");
            }
            // Validar telefono2 (puede estar vacío)
            if (!string.IsNullOrWhiteSpace(tel2) && !ValidarEntrada(tel2, "Telefono") && !ValidarEntrada(tel2, "TelefonoSolo"))
            {
                throw new Exception("Error Telefono 2. Asegúrate que sean 10 dígitos sin espacios y que no contenga letras.");
            }
            // Validar correo (puede estar vacío)
            if (!ValidarEntrada(DatoC.CorreoCliente, "Correo", permitirVacio: true))
            {
                throw new Exception("Error Correo. Asegúrate de que tenga un máximo de 70 caracteres.");
            }
            // Validar calle (puede estar vacío)
            if (!string.IsNullOrWhiteSpace(DatoC.CalleCliente) && !ValidarEntrada(DatoC.CalleCliente, "CalleColonia"))
            {
                throw new Exception("Error Calle. Asegúrate de que tenga un máximo de 30 caracteres.");
            }
            // Validar calle (puede estar vacío)
            string numEx = DatoC.NumeroExCliente.ToString();
            string numin = DatoC.NumeroInCliente.ToString();
            string numExFiscal = DatoC.NumExFCliente.ToString();
            string numixFiscal = DatoC.NumInFCliente.ToString();
            // Validar telefono2 (puede estar vacío)
            if (!string.IsNullOrWhiteSpace(numEx) && !ValidarEntrada(numEx, "NumExtIntoExt") && !ValidarEntrada(numEx, "TelefonoSolo"))
            {
                throw new Exception("Error Numero Exterior. Asegúrate que sean 4 dígitos como maximo, solo numeros.");
            }
            if (!string.IsNullOrWhiteSpace(numin) && !ValidarEntrada(numin, "NumExtIntoExt") && !ValidarEntrada(numin, "TelefonoSolo"))
            {
                throw new Exception("Error Numero Interior. Asegúrate que sean 4 dígitos como maximo, solo numeros.");
            }
            if (!string.IsNullOrWhiteSpace(numExFiscal) && !ValidarEntrada(numExFiscal, "NumExtIntoExt") && !ValidarEntrada(numExFiscal, "TelefonoSolo"))
            {
                throw new Exception("Error Numero Exterior Fiscal. Asegúrate que sean 4 dígitos como maximo, solo numeros.");
            }
            if (!string.IsNullOrWhiteSpace(numixFiscal) && !ValidarEntrada(numixFiscal, "NumExtIntoExt") && !ValidarEntrada(numixFiscal, "TelefonoSolo"))
            {
                throw new Exception("Error Numero Interior Fiscal. Asegúrate que sean 4 dígitos como maximo, solo numeros.");
            }
            // Validar colonia (puede estar vacío)
            if (!string.IsNullOrWhiteSpace(DatoC.ColoniaCliente) && !ValidarEntrada(DatoC.ColoniaCliente, "CalleColonia"))
            {
                throw new Exception("Error Colonia. Asegúrate de que tenga un máximo de 30 caracteres.");
            }
            string codigoCli = DatoC.CPCliente.ToString();
            // Validar Codigo postal (puede estar vacío)
            if (!string.IsNullOrWhiteSpace(codigoCli) && !ValidarEntrada(codigoCli, "CP") && !ValidarEntrada(codigoCli, "TelefonoSolo"))
            {
                throw new Exception("Error Codigo Postal. Asegúrate que sean 5 dígitos como maximo, solo numeros.");
            }
            // Validar colonia (puede estar vacío)
            if (!string.IsNullOrWhiteSpace(DatoC.RFCFCliente) && !ValidarEntrada(DatoC.RFCFCliente, "RFCClienteFiscal"))
            {
                throw new Exception("Error RFC. Tres o cuatro letras iniciales(que pueden ser letras del alfabeto latino).Seis dígitos.Tres caracteres adicionales, que pueden ser letras o números.");
            }
            if (!string.IsNullOrWhiteSpace(DatoC.AliasFCliente) && !ValidarEntrada(DatoC.AliasFCliente, "CalleColonia"))
            {
                throw new Exception("Error Alias. Asegúrate de que tenga un máximo de 30 caracteres. ");
            }
            string codigoCliFiscal = DatoC.CPFCliente.ToString();
            // Validar Codigo postal (puede estar vacío)
            if (!string.IsNullOrWhiteSpace(codigoCliFiscal) && !ValidarEntrada(codigoCliFiscal, "CP") && !ValidarEntrada(codigoCliFiscal, "TelefonoSolo"))
            {
                throw new Exception("Error Codigo Postal Fiscal. Asegúrate que sean 5 dígitos como maximo, solo numeros.");
            }
            // Validar calle (puede estar vacío)
            if (!string.IsNullOrWhiteSpace(DatoC.LocalidadFCliiente) && !ValidarEntrada(DatoC.LocalidadFCliiente, "CalleColonia"))
            {
                throw new Exception("Error Localidad. Asegúrate de que tenga un máximo de 30 caracteres.");
            }
            if (!string.IsNullOrWhiteSpace(DatoC.NumCuentaFCliente) && !ValidarEntrada(DatoC.NumCuentaFCliente, "NumCuenta"))
            {
                throw new Exception("Error Numero De Cuenta Fiscal. Asegúrate que sean 9 dígitos como maximo, solo numeros.");
            }
            if (!string.IsNullOrWhiteSpace(DatoC.RazonSFCliente) && !ValidarEntrada(DatoC.RazonSFCliente, "RazonSocial"))
            {
                throw new Exception("Error Razon Social. Asegúrate de que tenga un máximo de 150 caracteres.");
            }
            if (!string.IsNullOrWhiteSpace(DatoC.CalleFCliente) && !ValidarEntrada(DatoC.CalleFCliente, "CalleColonia"))
            {
                throw new Exception("Error Calle Fiscal. Asegúrate de que tenga un máximo de 30 caracteres.");
            }
            if (!string.IsNullOrWhiteSpace(DatoC.ColoniaFCliente) && !ValidarEntrada(DatoC.ColoniaFCliente, "CalleColonia"))
            {
                throw new Exception("Error Colonia Fiscal. Asegúrate de que tenga un máximo de 30 caracteres.");
            }
            if (!string.IsNullOrWhiteSpace(DatoC.ReferenciaFCliente) && !ValidarEntrada(DatoC.ReferenciaFCliente, "Referencias"))
            {
                throw new Exception("Error Colonia Fiscal. Asegúrate de que tenga un máximo de 30 caracteres.");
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
                    patron = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
                    break;
                case "CalleColonia":
                    // Expresión regular para validar la estructura de una calle
                    patron = @"^[a-zA-Z0-9\s.,\-/'&]{1,30}$";
                    break;
                case "NumExtIntoExt":
                    // Expresión regular para validar Número Interior y Exterior
                    patron = @"^\d{1,4}$";
                    break;
                case "Letra":
                    // Expresión regular para validar la letra en una dirección
                    patron = @"^[A-Z]$";
                    break;
                case "CP":
                    // Expresión regular para validar el Código Postal de 5 digitos del 00000 al 99999
                    patron = @"^[0-9]{5}$";
                    break;
                case "RFCClienteFiscal":
                    // Expresión regular para validar RFC
                    //Tres o cuatro letras iniciales(que pueden ser letras del alfabeto latino).
                    //Seis dígitos.
                    //Tres caracteres adicionales, que pueden ser letras o números.
                    patron = @"^[A-Za-z]{4}[0-9]{6}[A-Za-z0-9]{3}$";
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
                    patron = @"^[0-9]{1,20}$";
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
