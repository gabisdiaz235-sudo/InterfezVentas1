using System;
using InterfezVentas1.CarpetaSQL;
using InterfezVentas1.Commands;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Input;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using GestionInventario.Modelo;
using System.Windows.Markup;
using System.ComponentModel;
using System.Diagnostics;
using InterfezVentas1.Navegacion;
using InterfezVentas1.Vista;
using System.Text.RegularExpressions;
using System.Windows;

namespace InterfezVentas1.VistaModelo
{
    class ActualizarAdminViewModel : ViewModelBase
    {

        private readonly BD bdAdmi;
        private ObservableCollection<Administrador> _admin;
        private Administrador _admi;
        private Administrador _selectedRowA;

        public ActualizarAdminViewModel()
        {
            bdAdmi = new BD();
            _admi = new Administrador();
            _admin = bdAdmi.GetAdministradors();
            // Obtén la lista de Administrador excluyendo al Administrador con AdminID igual a -1
            //_admin = new ObservableCollection<Administrador>(bdAdmi.GetAdministradors().Where(c => c.AdminID != -1));
        }

        public Administrador Admin
        {
            get => _admi;
            set
            {
                if (_admi != value)
                {
                    _admi = value;
                    OnPropertyChanged(nameof(Admin));
                }
            }
        }

        public ObservableCollection<Administrador> Admins
        {
            get => _admin;
            set
            {
                if (_admin != value)
                {
                    _admin = value;
                    OnPropertyChanged(nameof(Admins));
                }
            }
        }

        public ICommand AddCommandAdmin
        {
            get
            {
                return new RelayCommand(AddExecuteAdmin, AddCanExecuteAdmin);
            }
        }

        private void AddExecuteAdmin(Object admi)
        {

            try
            {
                //Aplicar validaciones de los campos
                ValidacionesProv();

                bdAdmi.ActualizarAdmin(Admin);
                Admins = bdAdmi.GetAdministradors();

            }
            catch (Exception ex)
            {
                // Manejar la excepción y mostrar el mensaje de error
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }
        private bool AddCanExecuteAdmin(Object admi)
        {
            return true;
        }

        public Administrador SelectedRowA
        {
            get { return _selectedRowA; }
            set
            {
                if (_selectedRowA != value)
                {
                    _selectedRowA = value;
                    OnPropertyChanged(nameof(SelectedRowA));
                    Debug.WriteLine($"SelectedRow changed. New value: {value?.ToString() ?? "null"}");
                    Admin = _selectedRowA;
                    int AdminRegis = Admin?.AdminID ?? 0;
                    Debug.WriteLine(AdminRegis.ToString());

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
            _admi = new Administrador();  // Esto crea una nueva instancia de Administrador, asegurándose de que los campos estén vacíos
            OnPropertyChanged(nameof(Admin));  // Asegura que la interfaz de usuario se actualice con los nuevos valores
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




        private void ValidacionesProv()
        {
            //Validar Nombre
            // Validar Nombre (no puede estar vacío)
            if (!ValidarEntrada(Admin.NombreAdmin, "Nombre", permitirVacio: true))
            {
                throw new Exception("Error Nombre. Asegúrate de que tenga un máximo de 20 caracteres y solo contengan letras.");
            }
            // Verificar el apellido, solo el primero puede estar vacio
            if ((!ValidarEntrada(Admin.AppMaternoAdmin, "Apellido", permitirVacio: true)) || (!ValidarEntrada(Admin.AppMaternoAdmin, "Apellido", permitirVacio: true)))
            {
                throw new Exception("Error Apellido. Asegúrate de que comience con Mayúscula, que tengan un máximo de 20 caracteres y solo contengan letras.");
            }
            if (Admin.Sexo == null)
            {
                throw new Exception("Error campo Sexo. Seleccione una opcion.");
            }
            // Verificar la validez del telefono
            string eda = Admin.Edad.ToString();
            string tel = Admin.Telefono.ToString();
            // Validar telefono1 (no puede estar vacío)
            if (!ValidarEntrada(eda, "Edad", permitirVacio: true))
            {
                throw new Exception("Error Edad. Asegúrate ser mayor de 18 años.");
            }
            if (!ValidarEntrada(tel, "Telefono", permitirVacio: true))
            {
                throw new Exception("Error Telefono. Asegúrate que sean 10 dígitos sin espacios y que no contenga letras.");
            }
            if (!ValidarEntrada(Admin.Correo, "Correo", permitirVacio: true))
            {
                throw new Exception("Error Correo. Verifique su correo");
            }
            if (!ValidarEntrada(Admin.Contrasena, "contrasena", permitirVacio: true))
            {
                throw new Exception("Error Contraseña. Asegúrate de que tenga un máximo de 10 caracteres, y minimo de 8.");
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
                    patron = @"^(?=.{0,19}$)(?:[A-Z][a-záéíóúüñ]+(?: [A-Z][a-záéíóúüñ]+)*)$";
                    break;
                case "Apellido":
                    // Expresión regular para validar apellido (máximo 20 caracteres y solo letras)
                    patron = @"^(?=.{0,19}$)(?:[A-Z][a-záéíóúüñ]+(?: [A-Z][a-záéíóúüñ]+)*)$";
                    break;
                case "Telefono":
                    // Expresión regular para validar un número telefonoco de 10 digitos, sin espacios
                    patron = @"^\d{10}$";
                    break;
                case "Edad":
                    // Expresión regular para validar el Código Postal de 5 digitos del 00000 al 99999
                    patron = @"^(1[8-9]|[2-9][0-9])$";
                    break;
                case "Correo":
                    //pueba-------------------------------------------------
                    patron = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,65}$";
                    break;
                case "contrasena":
                    // Expresión regular para validar Número de cuenta 
                    patron = @"^.{8,10}$";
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
