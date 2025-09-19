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
using System.Text.RegularExpressions;
using System.Globalization;
// Librerias para el PDF
using System.Windows.Forms;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using System.IO;
using iText.Kernel.Pdf.Canvas.Draw;
using iText.Kernel.Colors;
using TextAlignment = iText.Layout.Properties.TextAlignment;
using System.Windows.Threading;
using System.Data;
using iText.Kernel.Geom;
using iText.Layout.Borders;
using System.Windows.Markup;
using System.Windows;

namespace InterfezVentas1.VistaModelo 
{
    internal class TicketsViewModel : ViewModelBase
    {

        private readonly BD bd;
        private ObservableCollection<Venta> _datoVs;
        public ObservableCollection<Producto> _productt;
        public ObservableCollection<Cliente> _clien;
        public ObservableCollection<Ticket> _datoTs;
        public ObservableCollection<DetalleDeVenta> _coleccionTablaDetalleVenta = new ObservableCollection<DetalleDeVenta>();
        private Venta _datoV;
        private Cajero _datoC;
        private Cliente _datoCliente;
        private DetalleDeVenta _selectedItem;
        //PDF
        private RelayCommandPDF _generatePdfCommand;
        private Ticket _datoT;


        public TicketsViewModel()
        {

            bd = new BD();
            _datoV = new Venta();
            _datoC = new Cajero();
            _datoT = new Ticket();
            _datoCliente = new Cliente();
            _datoV.FechaYHora = DateTime.Now;
            _productt = bd.GetProductos();
            _clien = bd.GetCliN();
            _datoVs = bd.GetVenta();
            _datoTs = bd.GetTickets();


           _datoC = MovimientoDatos.DatosCajero;

        }




        // Lista para obtener los productos, busqueda
        public ObservableCollection<Producto> Produc
        {
            get => _productt;
            set
            {
                if (_productt != value)
                {
                    _productt = value;
                    OnPropertyChanged(nameof(Produc));
                }
            }
        }

        // Lista para obtener los clientes, busqueda
        public ObservableCollection<Cliente> Client
        {
            get => _clien;
            set
            {
                if (_clien != value)
                {
                    _clien = value;
                    OnPropertyChanged(nameof(Client));
                }
            }
        }
        public ObservableCollection<Venta> DatoVs
        {
            get => _datoVs;
            set
            {
                if (_datoVs != value)
                {
                    _datoVs = value;
                    OnPropertyChanged(nameof(DatoVs));
                }
            }
        }

        public ObservableCollection<DetalleDeVenta> ColeccionTablaDetalleVenta
        {
            get => _coleccionTablaDetalleVenta;
            set
            {
                if (_coleccionTablaDetalleVenta != value)
                {
                    _coleccionTablaDetalleVenta = value;
                    OnPropertyChanged(nameof(ColeccionTablaDetalleVenta));
                }
            }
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
        public Cajero DatoC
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
        public Cliente DatoCliente
        {
            get => _datoCliente;
            set
            {
                if (_datoCliente != value)
                {
                    _datoCliente = value;
                    OnPropertyChanged(nameof(DatoCliente));
                }
            }
        }

        public DetalleDeVenta SelectedItem
        {
            get => _selectedItem;
            set
            {
                if (_selectedItem != value)
                {
                    _selectedItem = value;
                    OnPropertyChanged(nameof(SelectedItem));
                }
            }
        }

        public RelayCommandPDF GeneratePdfCommand
        {
            get
            {
                return _generatePdfCommand ??= new RelayCommandPDF(GeneratePdf);
            }
        }

        public Ticket DatoT
        {
            get => _datoT;
            set
            {
                if (_datoT != value)
                {
                    _datoT = value;
                    OnPropertyChanged(nameof(DatoT));
                }
            }
        }
        public ObservableCollection<Ticket> DatoTs
        {
            get => _datoTs;
            set
            {
                if (_datoTs != value)
                {
                    _datoTs = value;
                    OnPropertyChanged(nameof(DatoTs));
                }
            }
        }

        // Agregar datos del ticket
        public ICommand AddCommand
        {
            get
            {
                return new RelayCommand(AddExecute, AddCanExecute);
            }
        }

        private void AddExecute(Object cliente)
        {
            try
            {
                // Verificar si los campos están vacíos o nulos
                if (string.IsNullOrWhiteSpace(DatoT.FraseInicial) || string.IsNullOrWhiteSpace(DatoT.NombreNegocio))
                {
                    // Lanzar una excepción indicando que se deben completar todos los campos
                    throw new InvalidOperationException("Por favor. Complete los campos obligatorios *");
                }

                // Agregar datos si los campos están llenos
                bd.AddTicket(DatoT);
                DatoTs = bd.GetTickets();
            }
            catch (Exception ex)
            {
                // Manejar la excepción y mostrar el mensaje de error
                System.Windows.MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);

            }
        }


        private bool AddCanExecute(Object cliente)
        {
            return true;
        }



        // TICKET AQUI-------------------------------------------------------------------------------------------------------------------------------------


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


        public void GeneratePdf()
        {

            Color textColor = new DeviceRgb(36, 64, 100);
            try
            {
                // Ruta del archivo PDF
                string filePath = @"C:\\Users\\LENOVO\\Downloads\\TicketDelHongo.pdf";

                // Configura el documento PDF
                using (PdfWriter writer = new PdfWriter(filePath))
                {
                    var pageSize = PageSize.B7;

                    using (PdfDocument pdf = new PdfDocument(writer))
                    {
                        var document = new Document(pdf, pageSize);
                        document.SetMargins(10, 10, 10, 10);
                        Ticket datoTicket = DatoTs.FirstOrDefault(t => t.TicketID == 1);
                        // Agrega el contenido del ticket
                        if (datoTicket != null)
                        {
                            // Agrega el contenido del ticket
                            document.Add(new Paragraph(datoTicket.FraseInicial).SetFontSize(8).SetTextAlignment(TextAlignment.CENTER));
                            document.Add(new Paragraph(datoTicket.NombreNegocio).SetFontSize(6).SetTextAlignment(TextAlignment.CENTER));
                            document.Add(new Paragraph(datoTicket.DireccionNegocio).SetFontSize(6).SetTextAlignment(TextAlignment.CENTER));
                            document.Add(new LineSeparator(new SolidLine()));
                            // Resto del contenido del documento...
                        }
                        else
                        {
                            // Muestra un mensaje o realiza alguna acción si el TicketID 1 no se encuentra
                            System.Windows.MessageBox.Show("Oh no!!!! Aun no hay datos en tu ticket");
                        }
                        

                        foreach (var venta in DatoVs)
                        {
                            document.Add(new Paragraph($"{venta.FechaYHora}").SetFontSize(8).SetTextAlignment(TextAlignment.RIGHT).SetFontSize(6));

                            // Crear una tabla con 2 celdas
                            Table table = new Table(2);

                            // Configurar el estilo de borde de la tabla y las celdas
                            table.SetBorder(Border.NO_BORDER);

                            // Configurar la alineación horizontal de la tabla al centro
                            table.SetWidth(UnitValue.CreatePercentValue(100));
                            table.SetHorizontalAlignment(iText.Layout.Properties.HorizontalAlignment.CENTER);

                            // Agregar las celdas a la tabla sin bordes
                            Cell cellCaja = new Cell().Add(new Paragraph($"Caja: {venta.Caja}").SetFontSize(6)).SetBorder(Border.NO_BORDER);
                            Cell cellNumeroTicket = new Cell().Add(new Paragraph($"Número de Ticket: {venta.VentasID}").SetFontSize(6)).SetBorder(Border.NO_BORDER);
                            table.AddCell(cellCaja);
                            table.AddCell(cellNumeroTicket);

                            // Agregar la tabla al documento
                            document.Add(table);

                            document.Add(new Paragraph($"Cajero: {venta.Cajero.NombreCajero} {venta.Cajero.AppPaternoCajero} {venta.Cajero.AppMaternoCajero}").SetFontSize(6));

                            // Agregar la tabla de productos-----------------------------------------------------------------------------------------------

                            Table tableProductos = new Table(4);

                            // Configurar el borde de la tabla para que sea transparente
                            tableProductos.SetBorder(new SolidBorder(ColorConstants.WHITE, 1f)); // Configurar el grosor del borde

                            // Configurar la alineación horizontal de la tabla al centro
                            tableProductos.SetWidth(UnitValue.CreatePercentValue(100));
                            tableProductos.SetHorizontalAlignment(iText.Layout.Properties.HorizontalAlignment.CENTER);
                            document.Add(new LineSeparator(new DottedLine()).SetMarginTop(5).SetMarginBottom(5));

                            // Agregar la fila de encabezados
                            Cell cellCodigo = new Cell().Add(new Paragraph("Código").SetBold().SetFontColor(ColorConstants.BLACK)).SetTextAlignment(TextAlignment.CENTER).SetFontSize(6);
                            Cell cellProducto = new Cell().Add(new Paragraph("Producto").SetBold().SetFontColor(ColorConstants.BLACK)).SetTextAlignment(TextAlignment.CENTER).SetFontSize(6);
                            Cell cellCantidad = new Cell().Add(new Paragraph("Cant.").SetBold().SetFontColor(ColorConstants.BLACK)).SetTextAlignment(TextAlignment.CENTER).SetFontSize(6);
                            Cell cellImporte = new Cell().Add(new Paragraph("Importe").SetBold().SetFontColor(ColorConstants.BLACK)).SetTextAlignment(TextAlignment.CENTER).SetFontSize(6);

                            // Establecer el borde de las celdas como transparente
                            cellCodigo.SetBorderBottom(new SolidBorder(ColorConstants.WHITE, 1f));
                            cellProducto.SetBorderBottom(new SolidBorder(ColorConstants.WHITE, 1f));
                            cellCantidad.SetBorderBottom(new SolidBorder(ColorConstants.WHITE, 1f));
                            cellImporte.SetBorderBottom(new SolidBorder(ColorConstants.WHITE, 1f));
                            // Agregar celdas a la tabla
                            tableProductos.AddCell(cellCodigo);
                            tableProductos.AddCell(cellProducto);
                            tableProductos.AddCell(cellCantidad);
                            tableProductos.AddCell(cellImporte);

                            Venta venta1 = venta;

                            // Agregar las filas de productos
                            foreach (var detalleProducto in bd.GetDetallesDeVentaByVentaId(venta))
                            {
                                // Configurar tamaño de fuente y espaciado para cada celda
                                Cell codigoCell = new Cell().Add(new Paragraph(detalleProducto.Producto.CodigoDeBarras.ToString())).SetTextAlignment(TextAlignment.CENTER).SetFontSize(6).SetBorder(Border.NO_BORDER);

                                // Concatenar el nombre y la descripción del producto
                                string nombreConDescripcion = $"{detalleProducto.Producto.NombreProducto}\n{detalleProducto.Producto.DescripcionProducto}";
                                Cell productoCell = new Cell().Add(new Paragraph(nombreConDescripcion)).SetFontSize(6).SetBorder(Border.NO_BORDER);

                                Cell cantidadCell = new Cell().Add(new Paragraph(detalleProducto.CantidadV.ToString())).SetTextAlignment(TextAlignment.CENTER).SetFontSize(6).SetBorder(Border.NO_BORDER);
                                Cell importeCell = new Cell().Add(new Paragraph(detalleProducto.Importe.ToString())).SetTextAlignment(TextAlignment.CENTER).SetFontSize(6).SetBorder(Border.NO_BORDER);

                                // Agregar celdas a la tabla
                                tableProductos.AddCell(codigoCell);
                                tableProductos.AddCell(productoCell);
                                tableProductos.AddCell(cantidadCell);
                                tableProductos.AddCell(importeCell);
                            }

                            document.Add(tableProductos);
                            // Agregar el resumen de la venta
                            document.Add(new Paragraph("\n"));

                            // Crear la tabla para los encabezados y el contenido------------------------------------------------------
                            Table tableResumenVenta = new Table(2);

                            // Configurar el ancho de la tabla
                            tableResumenVenta.SetWidth(UnitValue.CreatePercentValue(25));

                            // Configurar la alineación de la tabla a la derecha
                            tableResumenVenta.SetHorizontalAlignment(iText.Layout.Properties.HorizontalAlignment.RIGHT);

                            // Configurar las celdas para los encabezados
                            Cell cellEncabezadoIzquierdo = new Cell().Add(new Paragraph("TOTAL").SetFontSize(4));
                            cellEncabezadoIzquierdo.SetBorder(Border.NO_BORDER);

                            Cell cellEncabezadoDerecho = new Cell().Add(new Paragraph($" {venta.TotalVenta}").SetFontSize(4));
                            cellEncabezadoDerecho.SetBorder(Border.NO_BORDER);

                            // Configurar las celdas para el contenido
                            Cell cellContenidoIzquierdo = new Cell().Add(new Paragraph("EFECTIVO").SetFontSize(4));
                            cellContenidoIzquierdo.SetBorder(Border.NO_BORDER);

                            Cell cellContenidoDerecho = new Cell().Add(new Paragraph($" {venta.PagoEfectivo}").SetFontSize(4));
                            cellContenidoDerecho.SetBorder(Border.NO_BORDER);

                            // Configurar las celdas para el contenido de Cambio
                            Cell cellContenidoCambioIzquierdo = new Cell().Add(new Paragraph("CAMBIO").SetFontSize(4));
                            cellContenidoCambioIzquierdo.SetBorder(Border.NO_BORDER);

                            Cell cellContenidoCambioDerecho = new Cell().Add(new Paragraph($" {venta.Cambio}").SetFontSize(4));
                            cellContenidoCambioDerecho.SetBorder(Border.NO_BORDER);

                            // Agregar las celdas a la tabla
                            tableResumenVenta.AddCell(cellEncabezadoIzquierdo);
                            tableResumenVenta.AddCell(cellEncabezadoDerecho);
                            tableResumenVenta.AddCell(cellContenidoIzquierdo);
                            tableResumenVenta.AddCell(cellContenidoDerecho);
                            tableResumenVenta.AddCell(cellContenidoCambioIzquierdo);
                            tableResumenVenta.AddCell(cellContenidoCambioDerecho);

                            // Agregar la tabla al documento
                            document.Add(tableResumenVenta);
                            document.Add(new Paragraph($"Numero de Factura {venta.NumFactura}").SetTextAlignment(TextAlignment.CENTER).SetFontSize(4));
                            // Agregar un separador punteado
                            document.Add(new LineSeparator(new SolidLine()));

                        }
                        //Corregir mañana-----------------------------------------------------------------

                        // Agrega el contenido del ticket
                        if (datoTicket != null)
                        {
                            // Agrega el contenido del ticket
                            document.Add(new Paragraph(datoTicket.FraseFinal).SetFontSize(6).SetTextAlignment(TextAlignment.CENTER));
                            // Resto del contenido del documento...
                        }
                        else
                        {
                            // Muestra un mensaje o realiza alguna acción si el TicketID 1 no se encuentra
                            System.Windows.MessageBox.Show("No hay registros");
                        }
                    }
                }

                System.Windows.MessageBox.Show("PDF generado correctamente.");
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error al generar el PDF: {ex.Message}");
            }
        }






    }

}
