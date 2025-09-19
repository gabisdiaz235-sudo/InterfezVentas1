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
    internal class GestionarCajerosViewModel : ViewModelBase
    {

        private readonly BD bd;
        private ObservableCollection<Cajero> _datos;
        private Cajero _dato;
        private Cajero _selectedRow;
        private string _buscarDato;


        public GestionarCajerosViewModel()
        {
            bd = new BD();
            _dato = new Cajero();
            _datos = bd.Get();
            _datos = new ObservableCollection<Cajero>(bd.Get().Where(c => c.CajeroID != -1 && c.CajeroID != -2));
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

        // Parte de UserViewModel Para editar Datos del cajero


        public Cajero SelectedRow
        {
            get { return _selectedRow; }
            set
            {
                if (_selectedRow != value)
                {
                    _selectedRow = value;
                    OnPropertyChanged(nameof(SelectedRow));
                    Debug.WriteLine($"SelectedRow changed. New value: {value?.ToString() ?? "null"}");
                    Dato = _selectedRow;
                    int CajeroRegis = Dato?.CajeroID ?? 0;
                    Debug.WriteLine(CajeroRegis.ToString());

                }
            }
        }

        public ICommand EditCommand
        {
            get
            {
                return new RelayCommand(EditExecute, EditCanExecute);
            }
        }

        private void EditExecute(Object cajero)
        {

            if (SelectedRow != null)
            {
                bd.Edit(SelectedRow);
                Datos = bd.Get();

            }

        }

        private bool EditCanExecute(Object cajero)
        {
            try
            {
                if (SelectedRow != null && SelectedRow.Usuario != null)
                {
                    ValidacionesProv();
                    // Verificar si el nombre o usuario ya existe en la lista
                    bool nombreExistente = Datos.Any(d => d.NombreCajero == SelectedRow.NombreCajero && d.CajeroID != SelectedRow.CajeroID);
                    bool usuarioExistente = Datos.Any(d => d.Usuario == SelectedRow.Usuario && d.CajeroID != SelectedRow.CajeroID);
                    // Verificar si algún campo es nulo
                    if (nombreExistente || usuarioExistente)
                    {
                        MessageBox.Show("Nombre o usuario repetido, verifique.", "Alerta", MessageBoxButton.OK, MessageBoxImage.Warning);

                        // Llamar a un método para limpiar campos específicos
                        LimpiarCampoNombre();

                        return false;

                    }

                    bd.Edit(SelectedRow);
                    Datos = new ObservableCollection<Cajero>(bd.Get().Where(c => c.CajeroID != -1 && c.CajeroID != -2));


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


        private void LimpiarCampoNombre()
        {
            Dato.NombreCajero = string.Empty;
            // Agrega otras propiedades de limpieza según sea necesario
        }



        // Parte de UserViewModel Para Eliminar Datos del cajero
        public ICommand DeletCommand
        {
            get
            {
                return new RelayCommand(DeletExecute, DeletCanExecute);
            }
        }

        private void DeletExecute(Object cajero)
        {
            if (SelectedRow != null)
            {
                bd.Delete(SelectedRow);
                Datos = new ObservableCollection<Cajero>(bd.Get().Where(c => c.CajeroID != -1 && c.CajeroID != -2));
            }
        }
        private bool DeletCanExecute(Object cajero)
        {
            return true;
        }





        // Parte de UserViewModel Para la barra de busqueda Boton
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
            var resultadosFiltrados = new ObservableCollection<Cajero>(bd.Get().Where(c => c.CajeroID != -1 && c.CajeroID != -2))
                .Where(cajero => cajero.NombreCajero.ToLower().Contains(_buscarDato.ToLower()))
                .ToList();

            // Actualiza la colección de datos
            Datos.Clear();
            foreach (var resultado in resultadosFiltrados)
            {
                Datos.Add(resultado);
            }
        }



        // Parte de UserViewModel boton regresar cajero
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
        private void LimpiarCampos()
        {
            // Restablece los campos de la clase Administrador o los valores utilizados en la interfaz de usuario
            _dato = new Cajero();  // Esto crea una nueva instancia de Administrador, asegurándose de que los campos estén vacíos
            OnPropertyChanged(nameof(Dato));  // Asegura que la interfaz de usuario se actualice con los nuevos valores
        }

        //Función de Validaciones

        private void ValidacionesProv()
        {
            //Validar Nombre
            // Validar Nombre (no puede estar vacío)
            if (!ValidarEntrada(Dato.NombreCajero, "Nombre", permitirVacio: true))
            {
                throw new Exception("Error Nombre. Asegúrate de que tenga un máximo de 20 caracteres y solo contengan letras.");
            }
            // Verificar el apellido, solo el primero puede estar vacio
            if ((!ValidarEntrada(Dato.AppPaternoCajero, "Apellido", permitirVacio: true)) || (!ValidarEntrada(Dato.AppMaternoCajero, "Apellido", permitirVacio: true)))
            {
                throw new Exception("Error Apellido. Asegúrate de que comience con Mayúscula, que tengan un máximo de 20 caracteres y solo contengan letras.");
            }
            if (!ValidarEntrada(Dato.Usuario, "Usuario", permitirVacio: true))
            {
                throw new Exception("Error Usuario. Asegúrate de que tenga un máximo de 20 caracteres y solo contengan letras y numeros.");
            }
            if (!ValidarEntrada(Dato.Contrasena, "contrasena", permitirVacio: true))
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
                    patron = @"^(?:[A-Z][a-záéíóúüñ]{0,19}(?: [A-Z][a-záéíóúüñ]{0,19})?)$";
                    break;
                case "Apellido":
                    // Expresión regular para validar apellido (máximo 20 caracteres y solo letras)
                    patron = @"^(?:[A-Z][a-záéíóúüñ]{0,19}(?: [A-Z][a-záéíóúüñ]{0,19})?)$";
                    break;
                case "Usuario":
                    // Expresión regular para validar la estructura de una calle
                    patron = @"^[A-Za-z0-9]{1,20}$";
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
      