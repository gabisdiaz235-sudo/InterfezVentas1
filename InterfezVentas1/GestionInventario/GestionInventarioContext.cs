using GestionInventario.Modelo;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;




namespace GestionInventario
{
    public class GestionInventarioContext : DbContext
    {



        //Add-Migration InitialCreate
        //Update-Database

        // MADAI : Madai\SQLEXPRESS  User Id=sa;Password=@dmin
        // KIM : LAPTOP-T9K4G7GB
        public string conexion = @"Server=LAPTOP-T9K4G7GB;Database=GestionInventario;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True";
        public DbSet<Producto> Productos { get; set; }
        public DbSet<Venta> Ventas { get; set; }
        public DbSet<DetalleDeVenta> DetalleDeVentas { get; set; }
        public DbSet<Cajero> Cajeros { get; set; }
        public DbSet<Administrador> Administrador { get; set; }
        public DbSet<CatalogoEstados> CatalogoEstados { get; set; }
        public DbSet<Gerente> Gerente { get; set; }
        public DbSet<Proveedor> Proveedores { get; set; }
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Ticket> Tickets { get; set; }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                @"Server=LAPTOP-T9K4G7GB;Database=GestionInventario;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True");

        }


        public string MiString
        {
            get { return conexion; }
        }

    }
}