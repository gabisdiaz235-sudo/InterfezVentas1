using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestionInventario.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Administrador",
                columns: table => new
                {
                    AdminID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NombreAdmin = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    AppPaternoAdmin = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    AppMaternoAdmin = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Sexo = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Edad = table.Column<int>(type: "int", nullable: false),
                    Telefono = table.Column<long>(type: "bigint", nullable: false),
                    Correo = table.Column<string>(type: "nvarchar(70)", maxLength: 70, nullable: false),
                    Contrasena = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Administrador", x => x.AdminID);
                });

            migrationBuilder.CreateTable(
                name: "Cajeros",
                columns: table => new
                {
                    CajeroID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NombreCajero = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    AppPaternoCajero = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    AppMaternoCajero = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Usuario = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Contrasena = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cajeros", x => x.CajeroID);
                });

            migrationBuilder.CreateTable(
                name: "CatalogoEstados",
                columns: table => new
                {
                    EstadoID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Estado = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CatalogoEstados", x => x.EstadoID);
                });

            migrationBuilder.CreateTable(
                name: "Clientes",
                columns: table => new
                {
                    ClienteID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NombreCliente = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    AppPaternoCliente = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    AppMaternoCliente = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    TelefonoCliente = table.Column<long>(type: "bigint", nullable: false),
                    Telefono2Cliente = table.Column<long>(type: "bigint", nullable: false),
                    CorreoCliente = table.Column<string>(type: "nvarchar(70)", maxLength: 70, nullable: false),
                    CalleCliente = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    NumeroExCliente = table.Column<int>(type: "int", nullable: false),
                    NumeroInCliente = table.Column<int>(type: "int", nullable: false),
                    ColoniaCliente = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    CPCliente = table.Column<int>(type: "int", nullable: false),
                    PaisCliente = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    EstadoCliente = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    MunicipioCliente = table.Column<string>(type: "nvarchar(45)", maxLength: 45, nullable: false),
                    SexoCliente = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    TipoCliente = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    RFCFCliente = table.Column<string>(type: "nvarchar(12)", maxLength: 12, nullable: false),
                    AliasFCliente = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    NumExFCliente = table.Column<int>(type: "int", nullable: false),
                    CPFCliente = table.Column<int>(type: "int", nullable: false),
                    MunicipioFCliente = table.Column<string>(type: "nvarchar(45)", maxLength: 45, nullable: false),
                    LocalidadFCliiente = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    NumCuentaFCliente = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    RegimenFCliente = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    RazonSFCliente = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    CalleFCliente = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    NumInFCliente = table.Column<int>(type: "int", nullable: false),
                    EstadoFCliente = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ColoniaFCliente = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    ReferenciaFCliente = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    PaisFCliente = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CDFIFCliente = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Clientes", x => x.ClienteID);
                });

            migrationBuilder.CreateTable(
                name: "Gerente",
                columns: table => new
                {
                    GerenteID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NombreG = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    AppPaternoG = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    AppMaternoG = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Sexo = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Edad = table.Column<int>(type: "int", nullable: false),
                    Telefono = table.Column<long>(type: "bigint", nullable: false),
                    Correo = table.Column<string>(type: "nvarchar(70)", maxLength: 70, nullable: false),
                    Contrasena = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Gerente", x => x.GerenteID);
                });

            migrationBuilder.CreateTable(
                name: "Proveedores",
                columns: table => new
                {
                    ProveedorID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NombreProv = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    AppPaternoProv = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    AppMaternoProv = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Sexo = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Edad = table.Column<int>(type: "int", nullable: false),
                    Telefono = table.Column<long>(type: "bigint", nullable: false),
                    CorreoProveedor = table.Column<string>(type: "nvarchar(70)", maxLength: 70, nullable: false),
                    Calle = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    NumeroInterior = table.Column<int>(type: "int", nullable: false),
                    NumeroExterior = table.Column<int>(type: "int", nullable: false),
                    Letra = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    CodigoPostal = table.Column<int>(type: "int", nullable: false),
                    Colonia = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Municipio = table.Column<string>(type: "nvarchar(45)", maxLength: 45, nullable: false),
                    Localidad = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Pais = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Referencias = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NombreComercial = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Alias = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    RFC = table.Column<string>(type: "nvarchar(12)", maxLength: 12, nullable: false),
                    RazonSocial = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    UsoCFDI = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    RegimenFiscal = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NumCuenta = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CalleFiscal = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    NumInteriorFiscal = table.Column<int>(type: "int", nullable: false),
                    NumExteriorFiscal = table.Column<int>(type: "int", nullable: false),
                    LetraFiscal = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    CPFiscal = table.Column<int>(type: "int", nullable: false),
                    ColoniaFiscal = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    MunicipioFiscal = table.Column<string>(type: "nvarchar(45)", maxLength: 45, nullable: false),
                    LocalidaFiscal = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    EstadoFiscal = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    PaisFiscal = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ReferenciaFiscal = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Proveedores", x => x.ProveedorID);
                });

            migrationBuilder.CreateTable(
                name: "Tickets",
                columns: table => new
                {
                    TicketID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FraseInicial = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    NombreNegocio = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    DireccionNegocio = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    FraseFinal = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tickets", x => x.TicketID);
                });

            migrationBuilder.CreateTable(
                name: "Ventas",
                columns: table => new
                {
                    VentasID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FechaYHora = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Subtotal = table.Column<float>(type: "real", nullable: false),
                    DescuentoTotal = table.Column<float>(type: "real", nullable: false),
                    PagoEfectivo = table.Column<float>(type: "real", nullable: false),
                    Cambio = table.Column<float>(type: "real", nullable: false),
                    TotalVenta = table.Column<float>(type: "real", nullable: false),
                    NumFactura = table.Column<int>(type: "int", nullable: false),
                    ClienteID = table.Column<int>(type: "int", nullable: false),
                    CajeroID = table.Column<int>(type: "int", nullable: false),
                    Caja = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ImpresionTicket = table.Column<bool>(type: "bit", nullable: false),
                    ReimpresionTicket = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ventas", x => x.VentasID);
                    table.ForeignKey(
                        name: "FK_Ventas_Cajeros_CajeroID",
                        column: x => x.CajeroID,
                        principalTable: "Cajeros",
                        principalColumn: "CajeroID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Ventas_Clientes_ClienteID",
                        column: x => x.ClienteID,
                        principalTable: "Clientes",
                        principalColumn: "ClienteID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Productos",
                columns: table => new
                {
                    ProductoID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CodigoDeBarras = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: false),
                    NombreProducto = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    DescripcionProducto = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Costo = table.Column<float>(type: "real", nullable: false),
                    Precio = table.Column<float>(type: "real", nullable: false),
                    Impuesto = table.Column<float>(type: "real", nullable: false),
                    CantidadStock = table.Column<int>(type: "int", nullable: false),
                    MinimoProducto = table.Column<int>(type: "int", nullable: false),
                    MaximoProducto = table.Column<int>(type: "int", nullable: false),
                    Marca = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Categoria = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Ubicacion = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Factura = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ActivoSiNo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProveedorID = table.Column<int>(type: "int", nullable: false),
                    DescuentoProduc = table.Column<float>(type: "real", nullable: false),
                    PiezaDescuento = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Productos", x => x.ProductoID);
                    table.ForeignKey(
                        name: "FK_Productos_Proveedores_ProveedorID",
                        column: x => x.ProveedorID,
                        principalTable: "Proveedores",
                        principalColumn: "ProveedorID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DetalleDeVentas",
                columns: table => new
                {
                    DetalleDeVentasID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VentasID = table.Column<int>(type: "int", nullable: false),
                    ProductoID = table.Column<int>(type: "int", nullable: false),
                    CantidadV = table.Column<int>(type: "int", nullable: false),
                    Descuento = table.Column<float>(type: "real", nullable: false),
                    Importe = table.Column<float>(type: "real", nullable: false),
                    ProductoEliminado = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DetalleDeVentas", x => x.DetalleDeVentasID);
                    table.ForeignKey(
                        name: "FK_DetalleDeVentas_Productos_ProductoID",
                        column: x => x.ProductoID,
                        principalTable: "Productos",
                        principalColumn: "ProductoID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DetalleDeVentas_Ventas_VentasID",
                        column: x => x.VentasID,
                        principalTable: "Ventas",
                        principalColumn: "VentasID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DetalleDeVentas_ProductoID",
                table: "DetalleDeVentas",
                column: "ProductoID");

            migrationBuilder.CreateIndex(
                name: "IX_DetalleDeVentas_VentasID",
                table: "DetalleDeVentas",
                column: "VentasID");

            migrationBuilder.CreateIndex(
                name: "IX_Productos_ProveedorID",
                table: "Productos",
                column: "ProveedorID");

            migrationBuilder.CreateIndex(
                name: "IX_Ventas_CajeroID",
                table: "Ventas",
                column: "CajeroID");

            migrationBuilder.CreateIndex(
                name: "IX_Ventas_ClienteID",
                table: "Ventas",
                column: "ClienteID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Administrador");

            migrationBuilder.DropTable(
                name: "CatalogoEstados");

            migrationBuilder.DropTable(
                name: "DetalleDeVentas");

            migrationBuilder.DropTable(
                name: "Gerente");

            migrationBuilder.DropTable(
                name: "Tickets");

            migrationBuilder.DropTable(
                name: "Productos");

            migrationBuilder.DropTable(
                name: "Ventas");

            migrationBuilder.DropTable(
                name: "Proveedores");

            migrationBuilder.DropTable(
                name: "Cajeros");

            migrationBuilder.DropTable(
                name: "Clientes");
        }
    }
}
