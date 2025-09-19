using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using InterfezVentas1.CarpetaSQL;
using InterfezVentas1.Commands;
using System.Collections.ObjectModel;
using GestionInventario.Modelo;
using System.Windows.Input;
using Microsoft.WindowsAppSDK.Runtime.Packages;
using System.Diagnostics;
using InterfezVentas1.Navegacion;
using InterfezVentas1.Vista;
using System.Text.RegularExpressions;
using System.Windows;

namespace InterfezVentas1.VistaModelo
{
    class ActualizarGerenteViewModel : ViewModelBase
    {
        private readonly BD bd;
        private ObservableCollection<Gerente> _gerentes;
        private Gerente _gerente;
        private Gerente _selectedRowG;

        public ActualizarGerenteViewModel()
        {
            bd = new BD();
            _gerente = new Gerente();
            _gerentes = bd.GetGerente();

        }

        public Gerente Gerente
        {
            get => _gerente;
            set
            {
                if (_gerente != value)
                {
                    _gerente = value;
                    OnPropertyChanged(nameof(Gerente));
                }
            }
        }

        public ObservableCollection<Gerente> Gerentes
        {
            get => _gerentes;
            set
            {
                if (_gerentes != value)
                {
                    _gerentes = value;
                    OnPropertyChanged(nameof(Gerentes));
                }
            }
        }

        public ICommand AddCommandGerente
        {
            get
            {
                return new RelayCommand(AddExecuteG, AddCanExecuteG);
            }
        }

        private void AddExecuteG(Object ger)
        {

            try
            {
                //Aplicar validaciones de los campos
                ValidacionesProv();

                bd.ActualizarGerente(Gerente);
                Gerentes = bd.GetGerente();

            }
            catch (Exception ex)
            {
                // Manejar la excepción y mostrar el mensaje de error
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }
        private bool AddCanExecuteG(Object ger)
        {
            return true;
        }

        public Gerente SelectedRowGerente
        {
            get { return _selectedRowG; }
            set
            {
                if (_selectedRowG != value)
                {
                    _selectedRowG = value;
                    OnPropertyChanged(nameof(SelectedRowGerente));
                    Debug.WriteLine($"SelectedRow changed. New value: {value?.ToString() ?? "null"}");
                    Gerente = _selectedRowG;
                    int GeRegis = Gerente?.GerenteID ?? 0;
                    Debug.WriteLine(GeRegis.ToString());

                }
            }
        }



        private void ValidacionesProv()
        {
            //Validar Nombre
            // Validar Nombre (no puede estar vacío)
            if (!ValidarEntrada(Gerente.NombreG, "Nombre", permitirVacio: true))
            {
                throw new Exception("Error Nombre. Asegúrate de que tenga un máximo de 20 caracteres y solo contengan letras.");
            }
            // Verificar el apellido, solo el primero puede estar vacio
            if ((!ValidarEntrada(Gerente.AppPaternoG, "Apellido", permitirVacio: true)) || (!ValidarEntrada(Gerente.AppMaternoG, "Apellido", permitirVacio: true)))
            {
                throw new Exception("Error Apellido. Asegúrate de que comience con Mayúscula, que tengan un máximo de 20 caracteres y solo contengan letras.");
            }
            if (Gerente.Sexo == null)
            {
                throw new Exception("Error campo Sexo. Seleccione una opcion.");
            }
            // Verificar la validez del telefono
            string eda = Gerente.Edad.ToString();
            string tel = Gerente.Telefono.ToString();
            // Validar telefono1 (no puede estar vacío)
            if (!ValidarEntrada(eda, "Edad", permitirVacio: true))
            {
                throw new Exception("Error Edad. Asegúrate ser mayor de 18 años.");
            }
            if (!ValidarEntrada(tel, "Telefono", permitirVacio: true))
            {
                throw new Exception("Error Telefono. Asegúrate que sean 10 dígitos sin espacios y que no contenga letras.");
            }
            if (!ValidarEntrada(Gerente.Correo, "Correo", permitirVacio: true))
            {
                throw new Exception("Error Correo. Verifique su correo");
            }
            if (!ValidarEntrada(Gerente.Contrasena, "contrasena", permitirVacio: true))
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
            _gerente = new Gerente();  // Esto crea una nueva instancia de Administrador, asegurándose de que los campos estén vacíos
            OnPropertyChanged(nameof(Gerente));  // Asegura que la interfaz de usuario se actualice con los nuevos valores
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
