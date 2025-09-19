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
using System.Windows.Markup;


namespace InterfezVentas1.VistaModelo
{
    internal class BuscarProductoNombreViewModel : ViewModelBase
    {
        private readonly BD bd;
        private ObservableCollection<Producto> _productos;
        private Producto _product;
        private string _buscarDato;
        private string _buscarCodigo;


        public BuscarProductoNombreViewModel() 
        {
            bd = new BD();
            _product = new Producto();
            _productos = bd.GetProductos();
        }

        public Producto Product
        {
            get => _product;
            set
            {
                if (_product != value)
                {
                    _product = value;
                    OnPropertyChanged(nameof(Product));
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



        // Parte de UserViewModel Para la barra de busqueda por nombre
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
            var resultadosFiltrados = bd.GetProductos()
                .Where(producto => producto.NombreProducto.ToLower().Contains(_buscarDato.ToLower()))
                .ToList();

            // Actualiza la colección de datos
            Productos.Clear();
            foreach (var resultado in resultadosFiltrados)
            {
                Productos.Add(resultado);
            }
        }


        // Parte de UserViewModel Para la barra de busqueda Por codigo
        public string BuscarCodigo
        {
            get => _buscarCodigo;
            set
            {
                if (_buscarCodigo != value)
                {
                    _buscarCodigo = value;
                    OnPropertyChanged(nameof(BuscarCodigo));
                    ActualizarDatoCodigo();
                }
            }
        }
        private void ActualizarDatoCodigo()
        {
            // Filtra los resultados que coinciden con el término de búsqueda
            var resultadosFiltrados = bd.GetProductos()
                .Where(producto => producto.CodigoDeBarras.ToLower().Contains(_buscarCodigo.ToLower()))
                .ToList();

            // Actualiza la colección de datos
            Productos.Clear();
            foreach (var resultado in resultadosFiltrados)
            {
                Productos.Add(resultado);
                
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



        // Boton Limpiar

        public ICommand LimpiarCommand
        {
            get
            {
                return new RelayCommand(LimpiarExecute, LimpiarCanExecute);
            }
        }

        private void LimpiarExecute(Object producto)
        {
            // Limpiar los campo de precio
            LimpiarCampos();
            // Limpiar los campos de búsqueda
            BuscarDato = string.Empty;
            BuscarCodigo = string.Empty;

        }
        private bool LimpiarCanExecute(Object producto)
        {
            return true;
        }

        private void LimpiarCampos()
        {
            _product = new Producto();
            OnPropertyChanged(nameof(Product));  // Asegura que la interfaz de usuario se actualice con campos nulos
        }

    }
}
