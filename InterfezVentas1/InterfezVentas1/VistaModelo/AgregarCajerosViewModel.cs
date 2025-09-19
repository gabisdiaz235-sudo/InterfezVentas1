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
using InterfezVentas1.Navegacion;
using InterfezVentas1.Vista;
using System.Diagnostics;
using System.Windows;
using System.Text.RegularExpressions;
using System.Globalization;


namespace InterfezVentas1.VistaModelo
{
    public class AgregarCajerosViewModel : ViewModelBase
    {
        private readonly BD bd;
        private ObservableCollection<Cajero> _datos;
        private Cajero _dato;


        public AgregarCajerosViewModel()
        {
            bd = new BD();
            _dato = new Cajero();
            _datos = bd.Get();
        }

        public Cajero Dato
        {
            get => _dato;
            set
            {
                if (_dato != value)
                {
                    _dato = value;
                    OnPropertyChanged(nameof(Dato));
                }
            }
        }

        public ObservableCollection<Cajero> Datos
        {
            get => _datos;
            set
            {
                if (_datos != value)
                {
                    _datos = value;
                    OnPropertyChanged(nameof(Datos));
                }
            }
        }

        // Agregar cajero
        public ICommand AddCommand
        {
            get
            {
                return new RelayCommand(AddExecute, AddCanExecute);
            }
        }

        private void AddExecute(Object cajero)
        {

            try
            {

                // Verificar si algún campo es nulo
                CamposNulos(Dato);

                // Verificar la validez de la contraseña
                // Verificar la validez del nombre y apellido
                if (!ValidarEntrada(Dato.NombreCajero, "Nombre"))
                {
                    throw new Exception("Error nombre. Asegúrate de que tenga un máximo de 20 caracteres y solo contengan letras.");
                }
                if (!ValidarEntrada(Dato.AppPaternoCajero, "Apellido") || !ValidarEntrada(Dato.AppMaternoCajero, "Apellido"))
                {
                    throw new Exception("Error apellidos. Asegúrate de que tengan un máximo de 20 caracteres y solo contengan letras.");
                }
                if (!ValidarEntrada(Dato.Usuario, "Usuario"))
                {
                    throw new Exception("Error en usuario. Asegúrate de que tengan un máximo de 20 caracteres");
                }
                // Verificar la validez de la contraseña
                if (!ValidarEntrada(Dato.Contrasena, "Contrasena"))
                {
                    throw new Exception("La contraseña debe tener entre 8 y 10 caracteres, al menos una mayúscula y un número.");
                }

                // Agregar el cajero si todas las validaciones pasan
                bd.Add(Dato);
                Datos = bd.Get();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                // Manejar la excepción y mostrar el mensaje de error
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool AddCanExecute(Object cajero)
        {
            try
            {
                if (Dato != null && Dato.Usuario != null)
                {
                    // Verificar si el nombre o usuario ya existe en la lista
                    bool usuarioExistente = Datos.Any(d => d.Usuario == Dato.Usuario);


                    // Verificar si algún campo es nulo
                    if (usuarioExistente)
                    {
                        // Puedes mostrar un mensaje de error o realizar alguna acción adicional si lo deseas
                        throw new Exception("Usuario ya existe. Por favor, verifica los datos.");
                    }

                    string nombreMinusculas = Dato.NombreCajero.ToLower();
                    string appPaternoMinusculas = Dato.AppPaternoCajero.ToLower();
                    string appMaternoMinusculas = Dato.AppMaternoCajero.ToLower();

                    // Verificar si el nombre completo ya existe en la lista (ignorando mayúsculas/minúsculas)
                    bool nombreCompletoExistente = Datos.Any(d =>
                        d.NombreCajero.ToLower() == nombreMinusculas &&
                        d.AppPaternoCajero.ToLower() == appPaternoMinusculas &&
                        d.AppMaternoCajero.ToLower() == appMaternoMinusculas);

                    if (nombreCompletoExistente)
                    {
                        // Mostrar mensaje de alerta
                        MessageBox.Show("Ya hay un usuario con el mismo nombre. Por favor, verifica los datos.", "Alerta", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return false;
                    }

                }
                // Permitir la ejecución si la validación pasa
                return true;
            }
            catch (Exception ex)
            {
                // Manejar la excepción y mostrar el mensaje de error
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }



        // funcion de campos nulos 
        private void CamposNulos(Cajero cajero)
        {
            // Verificar si algún campo específico es nulo
            if (cajero.NombreCajero == null ||
                cajero.AppMaternoCajero == null ||
                cajero.AppPaternoCajero == null ||
                cajero.Usuario == null ||
                cajero.Contrasena == null)
            {
                throw new Exception("No se aceptan campos nulos");
            }
        }


        // Validar datos del cajero en los campos

        private bool ValidarEntrada(string entrada, string tipo)
        {
            string patron;

            switch (tipo)
            {
                case "Nombre":

                    // Expresión regular para validar nombre (máximo 20 caracteres y solo letras)
                    patron = @"^[A-Za-z\s]{1,20}$";
                    break;
                case "Apellido":

                    // Expresión regular para validar apellido (máximo 20 caracteres y solo letras)
                    patron = @"^[A-Za-z]{1,20}$";
                    break;
                case "Usuario":
                    // Expresión regular para validar user (máximo 20 caracteres y solo letras)
                    patron = @"^[A-Za-z0-9]{1,20}$";
                    break;
                case "Contrasena":
                    // Expresión regular para validar la contraseña
                    patron = @"^(?=.*[A-Z])(?=.*\d)[A-Za-z\d@$!%*?&]{8,10}$";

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


        // Boton para ir a la lista de cajeros

        public ICommand ListaAcepCommand
        {
            get
            {
                return new RelayCommand(ListaAcepExecute, ListaAcepCanExecute);
            }
        }

        private void ListaAcepExecute(Object cajero)
        {
            NavegacionVistas.MostrarPagina(typeof(VistaGestionCajero));
        }
        private bool ListaAcepCanExecute(Object cajero)
        {
            return true;
        }



        //Boton cancelar 

        public ICommand CancelarCommand
        {
            get
            {
                return new RelayCommand(CancelarExecute, CancelarCanExecute);
            }
        }

        private void CancelarExecute(Object cajero)
        {
            LimpiarCampos();
        }
        private bool CancelarCanExecute(Object cajero)
        {
            return true;
        }

        // Funcion limpiar campos cajeros

        private void LimpiarCampos()
        {
            // Restablece los campos de la clase Cliente o los valores utilizados en la interfaz de usuario
            _dato = new Cajero();  // Esto crea una nueva instancia de Cliente, asegurándose de que los campos estén vacíos
            OnPropertyChanged(nameof(Dato));  // Asegura que la interfaz de usuario se actualice con los nuevos valores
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
