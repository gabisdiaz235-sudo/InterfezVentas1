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
using Microsoft.UI.Xaml.Data;
using System.Reflection.Metadata;
using Microsoft.Extensions.Caching.Memory;
using System.Globalization;

namespace InterfezVentas1.VistaModelo
{
    class DescuentosViewModel : ViewModelBase
    {

        private readonly BD bd;
        private Producto _product;
        private ObservableCollection<Producto> _productos;
        public DescuentosViewModel() 
        {
            bd = new BD();
            _product = new Producto();
            _productos = bd.GetProductos();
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

        private void HomeAcepExecute(Object informe)
        {
            NavegacionVistas.MostrarPagina(typeof(VistaMenuServidor));
        }
        private bool HomeAcepCanExecute(Object informe)
        {
            return true;
        }


        public ObservableCollection<Producto> ProductosConDescuento
        {
            get
            {
                // Filtra la lista de productos para mostrar solo aquellos que tienen descuento
                return new ObservableCollection<Producto>(_productos.Where(p => p.DescuentoProduc > 0));
            }
        }





    }
}
