using GestionInventario.Modelo;
using InterfezVentas1.CarpetaSQL;
using InterfezVentas1.Navegacion;
using InterfezVentas1.Commands;
using InterfezVentas1.Ventanas;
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
    internal class MenuServidorViewModel : ViewModelBase
    {
        public MenuServidorViewModel() 
        {

        }
        // Boton productos ViewModel
        public ICommand ProductosAcepCommand
        {
            get
            {
                return new RelayCommand(ProductosAcepExecute, ProductosAcepCanExecute);
            }
        }

        private void ProductosAcepExecute(Object servidor)
        {
            NavegacionVistas.MostrarPagina(typeof(VistaProductos));
        }
        private bool ProductosAcepCanExecute(Object servidor)
        {
            return true;
        }

        // Boton Informe ViewModel

        public ICommand InformeAcepCommand
        {
            get
            {
                return new RelayCommand(InformeAcepExecute, InformeAcepCanExecute);
            }
        }

        private void InformeAcepExecute(Object informe)
        {
            NavegacionVistas.MostrarPagina(typeof(VistaInformes));
        }
        private bool InformeAcepCanExecute(Object informe)
        {
            return true;
        }

        // Boton Comprar ViewModel
        

        // Boton proveedores ViewModel
        public ICommand ProveedoresAcepCommand
        {
            get
            {
                return new RelayCommand(ProveedoresAcepExecute, ProveedoresAcepCanExecute);
            }
        }

        private void ProveedoresAcepExecute(Object informe)
        {
            NavegacionVistas.MostrarPagina(typeof(VistaProveedor));
        }
        private bool ProveedoresAcepCanExecute(Object informe)
        {
            return true;
        }


        // Boton cajero ViewModel

        public ICommand CajerosAcepCommand
        {
            get
            {
                return new RelayCommand(CajerosAcepExecute, CajerosAcepCanExecute);
            }
        }

        private void CajerosAcepExecute(Object cajero)
        {
            NavegacionVistas.MostrarPagina(typeof(VistaAgregarCajero));
        }
        private bool CajerosAcepCanExecute(Object cajero)
        {
            return true;
        }

        // Boton cajero ViewModel

        public ICommand AdminContraAcepCommand
        {
            get
            {
                return new RelayCommand(AdminContraAcepExecute, AdminContraAcepCanExecute);
            }
        }

        private void AdminContraAcepExecute(Object cajero)
        {
            NavegacionVistas.MostrarPagina(typeof(VistaAdministrarContraseñas));
        }
        private bool AdminContraAcepCanExecute(Object cajero)
        {
            return true;
        }

        // Boton administrador ViewModel

        public ICommand AdminAcepCommand
        {
            get
            {
                return new RelayCommand(AdminAcepExecute, AdminAcepCanExecute);
            }
        }

        private void AdminAcepExecute(Object cajero)
        {
            NavegacionVistas.MostrarPagina(typeof(VistaActualizarAdmin));
        }
        private bool AdminAcepCanExecute(Object cajero)
        {
            return true;
        }



        // Boton cajero ViewModel

        public ICommand GerentesAcepCommand
        {
            get
            {
                return new RelayCommand(GerentesAcepExecute, GerentesAcepCanExecute);
            }
        }

        private void GerentesAcepExecute(Object cajero)
        {
            NavegacionVistas.MostrarPagina(typeof(VistaActualizarGerente));
        }
        private bool GerentesAcepCanExecute(Object cajero)
        {
            return true;
        }


        // Boton cajero ViewModel

        public ICommand DescuentoAcepCommand
        {
            get
            {
                return new RelayCommand(DescuentoAcepExecute, DescuentoAcepCanExecute);
            }
        }

        private void DescuentoAcepExecute(Object descuento)
        {
            NavegacionVistas.MostrarPagina(typeof(VistaDescuentos));
        }
        private bool DescuentoAcepCanExecute(Object descuento)
        {
            return true;
        }




        // Boton Cliente ViewModel

        public ICommand ClientesAcepCommand
        {
            get
            {
                return new RelayCommand(ClientesAcepExecute, ClientesAcepCanExecute);
            }
        }

        private void ClientesAcepExecute(Object clientes)
        {
            NavegacionVistas.MostrarPagina(typeof(VistaCliente));
        }
        private bool ClientesAcepCanExecute(Object clientes)
        {
            return true;
        }



        // Boton Cliente ViewModel

        public ICommand CajaAcepCommand
        {
            get
            {
                return new RelayCommand(CajaAcepExecute, CajaAcepCanExecute);
            }
        }

        private void CajaAcepExecute(Object clientes)
        {
            NavegacionVistas.MostrarPagina(typeof(AgregarProductoVenta));
        }
        private bool CajaAcepCanExecute(Object clientes)
        {
            return true;
        }



        // Boton Ticket ViewModel

        public ICommand TicketAcepCommand
        {
            get
            {
                return new RelayCommand(TicketAcepExecute, TicketAcepCanExecute);
            }
        }

        private void TicketAcepExecute(Object cajero)
        {
            NavegacionVistas.MostrarPagina(typeof(VistaTickets));
        }
        private bool TicketAcepCanExecute(Object cajero)
        {
            return true;
        }

        // Boton inicio sesion ViewModel

        public ICommand InicioAcepCommand
        {
            get
            {
                return new RelayCommand(InicioAcepExecute, InicioAcepCanExecute);
            }
        }

        private void InicioAcepExecute(Object cajero)
        {
            NavegacionVistas.MostrarPagina(typeof(WindowInicioSesion));
        }
        private bool InicioAcepCanExecute(Object cajero)
        {
            return true;
        }






    }
}
