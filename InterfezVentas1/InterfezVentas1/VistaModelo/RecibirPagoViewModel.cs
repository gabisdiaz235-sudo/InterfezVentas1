using GestionInventario.Modelo;
using InterfezVentas1.CarpetaSQL;
using InterfezVentas1.Commands;
using InterfezVentas1.Navegacion;
using InterfezVentas1.Vista;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace InterfezVentas1.VistaModelo
{
    internal class RecibirPagoViewModel : ViewModelBase
    {
        private readonly BD bd;
        private Venta _datoV;
        
        public RecibirPagoViewModel()
        {
            bd = new BD();
            _datoV = new Venta();
            DatoV = bd.ObtenerVentaPorFechaYNumeroFactura(MovimientoDatos.VentaGlobal.NumFactura);
        }

        public Venta DatoV
        {
            get => _datoV;
            set
            {
                if (_datoV != value)
                {
                    _datoV = value;
                    OnPropertyChanged(nameof(DatoV));
                }
            }
        }
        public float PagoEfectivo
        {
            get => _datoV.PagoEfectivo;
            set
            {
                if (_datoV.PagoEfectivo != value)
                {
                    _datoV.PagoEfectivo = value;
                    // Calcular el cambio cuando se actualiza PagoEfectivo
                    
                    OnPropertyChanged(nameof(DatoV.Cambio));
                    CalcularCambio();
                }
            }
        }

        // Otros setters para propiedades relevantes...

        private void CalcularCambio()
        {
            // Calcular el cambio y actualizar la propiedad
            DatoV.Cambio = Math.Max(0, DatoV.PagoEfectivo - DatoV.TotalVenta);
            OnPropertyChanged(nameof(DatoV));
        }



        public ICommand AceptarCommand
        {
            get
            {
                return new RelayCommand(AceptarExecute, AceptarCanExecute);
            }
        }

        private void AceptarExecute(Object cliente)
        {
            bd.UpdateVenta(DatoV);
            DatoV = new Venta();
            NavegacionVistas.Regresar();
            
        }

        private bool AceptarCanExecute(Object cliente)
        {
            return true;
        }

    }
}
