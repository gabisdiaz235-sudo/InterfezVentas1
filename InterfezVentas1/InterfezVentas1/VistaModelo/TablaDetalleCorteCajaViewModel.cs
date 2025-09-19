using GestionInventario.Modelo;
using InterfezVentas1.CarpetaSQL;
using InterfezVentas1.Commands;
using InterfezVentas1.Navegacion;
using InterfezVentas1.Vista;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace InterfezVentas1.VistaModelo
{
    class TablaDetalleCorteCajaViewModel : ViewModelBase
    {
        private readonly BD bd;
        private Venta _datoV;
        public ObservableCollection<DetalleDeVenta> _ventas;

        public TablaDetalleCorteCajaViewModel() 
        {
            bd = new BD();
            _datoV = new Venta();

            _datoV = MovimientoDatos.VentaGlobal;
            Ventas = bd.GetDetallesDeVentaByVentaId(MovimientoDatos.VentaGlobal);
        }

        public ObservableCollection<DetalleDeVenta> Ventas
        {
            get => _ventas;
            set
            {
                if (_ventas != value)
                {
                    _ventas = value;
                    OnPropertyChanged(nameof(Ventas));
                }
            }
        }

        public Venta DatoV
        {
            get { return _datoV; }
            set
            {
                if (_datoV != value)
                {
                    _datoV = value;
                    OnPropertyChanged(nameof(DatoV));
                }
            }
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










    }
}
