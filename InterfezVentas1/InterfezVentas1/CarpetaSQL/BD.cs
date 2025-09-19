using Microsoft.Data.SqlClient;
using System;
using GestionInventario.Modelo;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows;
using System.Threading.Tasks;
using InterfezVentas1.Commands;
using Microsoft.Win32;
using System.Windows.Input;
using GestionInventario;
using System.Drawing;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using Catel.Linq;
using Catel.Collections;
using Microsoft.EntityFrameworkCore;
using Windows.UI;
using ColorCode.Compilation.Languages;
using CommunityToolkit.WinUI.UI.Controls;
using System.Diagnostics;
using Microsoft.Extensions.Caching.Memory;
using InterfezVentas1.Navegacion;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using System.Windows.Forms;

namespace InterfezVentas1.CarpetaSQL
{
    internal class BD
    {
        // CAJERO -----------------------------------------------------------------------------------------------
        internal ObservableCollection<Cajero> Get()
        {
            GestionInventarioContext conexion = new GestionInventarioContext();
            string textconexion = conexion.MiString;

            ObservableCollection<Cajero> lstResult = new ObservableCollection<Cajero>();
            string query = "SELECT * FROM Cajeros";
            using (SqlConnection cn = new SqlConnection(textconexion))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand(query, cn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lstResult.Add(new Cajero()
                    {
                        CajeroID = (int)reader["CajeroID"],
                        NombreCajero = (string)reader["NombreCajero"],
                        AppPaternoCajero = (string)reader["AppPaternoCajero"],
                        AppMaternoCajero = (string)reader["AppMaternoCajero"],
                        Usuario = (string)reader["Usuario"],
                        Contrasena = (string)reader["Contrasena"]

                    });
                }
                reader.Close();
                cn.Close();
            }
            return lstResult;

        }
        private bool nuevo = true;
        internal void Add(Cajero dato)
        {
            GestionInventarioContext conexion = new GestionInventarioContext();
            string textconexion = conexion.MiString;
            if (nuevo)
            {
                // Definir la consulta SQL de inserción
                string sql = "INSERT INTO Cajeros (NombreCajero, AppPaternoCajero, AppMaternoCajero, Usuario, Contrasena)"

                             + "VALUES (@NombreCajero, @AppPaternoCajero, @AppMaternoCajero, @Usuario, @Contrasena)";

                // Establecer la conexión a la base de datos
                using (SqlConnection con = new SqlConnection(textconexion))
                {
                    // Crear un objeto SqlCommand para ejecutar la consulta SQL
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        // Especificar el tipo de comando como texto
                        cmd.CommandType = CommandType.Text;

                        // Configurar los parámetros de la consulta SQL
                        cmd.Parameters.AddWithValue("@NombreCajero", dato.NombreCajero);
                        cmd.Parameters.AddWithValue("@AppPaternoCajero", dato.AppPaternoCajero);
                        cmd.Parameters.AddWithValue("@AppMaternoCajero", dato.AppMaternoCajero);
                        cmd.Parameters.AddWithValue("@Usuario", dato.Usuario);
                        cmd.Parameters.AddWithValue("@Contrasena", dato.Contrasena);

                        // Abrir la conexión a la base de datos
                        con.Open();

                        try
                        {
                            // Ejecutar la consulta SQL y obtener el número de filas afectadas
                            int i = cmd.ExecuteNonQuery();

                            // Verificar si se insertó al menos una fila
                            if (i > 0)

                                System.Windows.MessageBox.Show("Registro ingresado correctamente !");

                        }
                        catch (Exception ex)
                        {
                            // Mostrar un mensaje en caso de error
                            System.Windows.MessageBox.Show("Error: " + ex.ToString());
                        }
                    }
                }
            }
        }
        internal void Edit(Cajero dato)
        {
            GestionInventarioContext conexion = new GestionInventarioContext();
            string textconexion = conexion.MiString;
            // Definir la consulta SQL de actualización
            string sql = "UPDATE Cajeros SET NombreCajero = @NombreCajero, AppPaternoCajero = @AppPaternoCajero, AppMaternoCajero = @AppMaternoCajero, Contrasena = @Contrasena, Usuario = @Usuario  WHERE CajeroID = @CajeroID;";

            // Establecer la conexión a la base de datos
            using (SqlConnection con = new SqlConnection(textconexion))
            {
                // Crear un objeto SqlCommand para ejecutar la consulta SQL
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    // Especificar el tipo de comando como texto
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue("@CajeroID", dato.CajeroID);
                    cmd.Parameters.AddWithValue("@NombreCajero", dato.NombreCajero);
                    cmd.Parameters.AddWithValue("@AppPaternoCajero", dato.AppPaternoCajero);
                    cmd.Parameters.AddWithValue("@AppMaternoCajero", dato.AppMaternoCajero);
                    cmd.Parameters.AddWithValue("@Usuario", dato.Usuario);
                    cmd.Parameters.AddWithValue("@Contrasena", dato.Contrasena);

                    // Abrir la conexión a la base de datos
                    con.Open();

                    try
                    {
                        // Ejecutar la consulta SQL y obtener el número de filas afectadas
                        int filasActualizadas = cmd.ExecuteNonQuery();

                        if (filasActualizadas > 0)
                        {
                            System.Windows.MessageBox.Show("Registro actualizado correctamente.");
                        }
                        else
                        {
                            System.Windows.MessageBox.Show("No se encontró ningún registro con el ID especificado.");
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Windows.MessageBox.Show("Error: " + ex.ToString());
                    }
                }
            }
        }
        internal void Delete(Cajero dato)
        {
            // Preguntar al usuario si está seguro de eliminar el registro
            MessageBoxResult result = System.Windows.MessageBox.Show("¿Está seguro de que desea eliminar este cajero?", "Confirmar eliminación", MessageBoxButton.YesNo, MessageBoxImage.Question);

            // Verificar la respuesta del usuario
            if (result == MessageBoxResult.Yes)
            {
                GestionInventarioContext conexion = new GestionInventarioContext();
                string textconexion = conexion.MiString;

                // Definir la consulta SQL de eliminación
                string sql = "DELETE FROM Cajeros WHERE CajeroID = @CajeroID";

                using (SqlConnection con = new SqlConnection(textconexion))
                {
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("@CajeroID", dato.CajeroID);

                        con.Open();

                        try
                        {
                            int rowsAffected = cmd.ExecuteNonQuery();
                            if (rowsAffected > 0)
                                System.Windows.MessageBox.Show("Registro eliminado correctamente !");
                            else
                                System.Windows.MessageBox.Show("No se encontró un registro con el ID proporcionado.");
                        }
                        catch (Exception ex)
                        {
                            System.Windows.MessageBox.Show("Error: " + ex.ToString());
                        }
                    }
                }
            }
            else
            {
                // El usuario ha cancelado la operación
                System.Windows.MessageBox.Show("Operación de eliminación cancelada por el usuario.", "Cancelado", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
        internal void InsertarCajeroInvisibleEnBaseDeDatos(Cajero dato)
        {
            GestionInventarioContext conexion = new GestionInventarioContext();
            string textconexion = conexion.MiString;

            using (SqlConnection con = new SqlConnection(textconexion))
            {
                con.Open();

                // Habilitar la inserción de valores explícitos en la columna de identidad
                using (SqlCommand enableIdentityInsertCmd = new SqlCommand("SET IDENTITY_INSERT dbo.Cajeros ON", con))
                {
                    enableIdentityInsertCmd.ExecuteNonQuery();
                }

                // Insertar el cliente invisible
                using (SqlCommand cmd = new SqlCommand("INSERT INTO Cajeros (CajeroID, NombreCajero, AppPaternoCajero, AppMaternoCajero, Usuario, Contrasena)"
                    + "VALUES (@CajeroID, @NombreCajero, @AppPaternoCajero, @AppMaternoCajero, @Usuario, @Contrasena)", con))
                {
                    cmd.Parameters.AddWithValue("@CajeroID", dato.CajeroID);
                    cmd.Parameters.AddWithValue("@NombreCajero", dato.NombreCajero);
                    cmd.Parameters.AddWithValue("@AppPaternoCajero", dato.AppPaternoCajero);
                    cmd.Parameters.AddWithValue("@AppMaternoCajero", dato.AppMaternoCajero);
                    cmd.Parameters.AddWithValue("@Usuario", dato.Usuario);
                    cmd.Parameters.AddWithValue("@Contrasena", dato.Contrasena);
                    // Agrega otros parámetros según sea necesario

                    cmd.ExecuteNonQuery();
                }

                // Deshabilitar la inserción de valores explícitos en la columna de identidad
                using (SqlCommand disableIdentityInsertCmd = new SqlCommand("SET IDENTITY_INSERT dbo.Cajeros OFF", con))
                {
                    disableIdentityInsertCmd.ExecuteNonQuery();
                }
            }
        }

        //ESTADOS -----------------------------------------------------------------------------------------------
        internal List<CatalogoEstados> GetEstados()
        {
            GestionInventarioContext conexion = new GestionInventarioContext();
            string textconexion = conexion.MiString;

            List<CatalogoEstados> lstEstados = new List<CatalogoEstados>();
            string query = "SELECT Estado FROM CatalogoEstados";
            using (SqlConnection cn = new SqlConnection(textconexion))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand(query, cn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lstEstados.Add(new CatalogoEstados()
                    {
                        //EstadoID = (int)reader["EstadoID"],
                        Estado = (string)reader["Estado"],

                    });
                }
                reader.Close();
                cn.Close();
            }
            return lstEstados;

        }

        //ADMINISTRADOR -----------------------------------------------------------------------------------------
        internal ObservableCollection<Administrador> GetAdministradors()
        {
            GestionInventarioContext conexion = new GestionInventarioContext();
            string textconexion = conexion.MiString;

            ObservableCollection<Administrador> lstResult2 = new ObservableCollection<Administrador>();
            string query = "SELECT * FROM Administrador";
            using (SqlConnection cn = new SqlConnection(textconexion))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand(query, cn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lstResult2.Add(new Administrador()
                    {
                        AdminID = (int)reader["AdminID"],
                        NombreAdmin = (string)reader["NombreAdmin"],
                        AppPaternoAdmin = (string)reader["AppPaternoAdmin"],
                        AppMaternoAdmin = (string)reader["AppMaternoAdmin"],
                        Sexo = (string)reader["Sexo"],
                        Edad = (int)reader["Edad"],
                        Telefono = (Int64)reader["Telefono"],
                        Correo = (string)reader["Correo"],
                        Contrasena = (string)reader["Contrasena"],

                    });
                }
                reader.Close();
                cn.Close();
            }
            return lstResult2;

        }
        public Administrador ObtenerInformacionAdministrador(string correoAdmin, string contraseñaHashAdmin)
        {
            GestionInventarioContext conexion = new GestionInventarioContext();
            string textConexion = conexion.MiString;

            if (correoAdmin != null)
            {
                using (SqlConnection connection = new SqlConnection(textConexion))
                {
                    connection.Open();

                    // Consulta SQL parametrizada para verificar si el correo existe
                    string consultaCorreo = "SELECT AdminID, NombreAdmin, AppPaternoAdmin, AppMaternoAdmin FROM Administrador WHERE Correo = @Correo";

                    using (SqlCommand correoCommand = new SqlCommand(consultaCorreo, connection))
                    {
                        // Agregar parámetro de correo
                        correoCommand.Parameters.AddWithValue("@Correo", correoAdmin);

                        // Ejecutar la consulta para verificar si el correo existe
                        using (SqlDataReader correoReader = correoCommand.ExecuteReader())
                        {
                            if (correoReader.Read())
                            {
                                // Si el correo existe, verificar la contraseña
                                string contraseñaConsulta = "SELECT AdminID, NombreAdmin, AppPaternoAdmin, AppMaternoAdmin FROM Administrador WHERE Correo = @Correo AND Contrasena = @Contraseña";

                                using (SqlCommand contraseñaCommand = new SqlCommand(contraseñaConsulta, connection))
                                {
                                    // Agregar parámetros de correo y contraseña
                                    contraseñaCommand.Parameters.AddWithValue("@Correo", correoAdmin);
                                    contraseñaCommand.Parameters.AddWithValue("@Contraseña", contraseñaHashAdmin);

                                    // Ejecutar la consulta para verificar la contraseña
                                    using (SqlDataReader contraseñaReader = contraseñaCommand.ExecuteReader())
                                    {
                                        if (contraseñaReader.Read())
                                        {
                                            string NombreCompleto = contraseñaReader.GetString(contraseñaReader.GetOrdinal("NombreAdmin")) + " " + contraseñaReader.GetString(contraseñaReader.GetOrdinal("AppPaternoAdmin")) + " " + contraseñaReader.GetString(contraseñaReader.GetOrdinal("AppMaternoAdmin"));
                                            // Crear y devolver un objeto Administrador con la información necesaria
                                            return new Administrador
                                            {
                                                AdminID = contraseñaReader.GetInt32(contraseñaReader.GetOrdinal("AdminID")),
                                                NombreAdmin = NombreCompleto,
                                                // Agregar otros campos según sea necesario
                                            };
                                        }
                                        else
                                        {
                                            // Devolver null si la contraseña es inválida
                                            return new Administrador
                                            {
                                                AdminID = 0,
                                                NombreAdmin = "Contraseña incorrecta"
                                            };
                                        }
                                    }
                                }
                            }
                            else
                            {
                                // Devolver null si el correo no está reconocido
                                return new Administrador
                                {
                                    AdminID = 0,
                                    NombreAdmin = "Correo no reconocido"
                                };
                            }
                        }
                    }
                }
            }

            // Devolver null si no se proporcionó un correo válido
            return new Administrador
            {
                AdminID = 0,
                NombreAdmin = "Correo no reconocido"
            };
        }
        internal void ActualizarAdmin(Administrador admi)
        {

            GestionInventarioContext conex = new GestionInventarioContext();
            VistaModelo.LimpiarCamposViewModel limpiar = new VistaModelo.LimpiarCamposViewModel();

            string txtconex = conex.MiString;
            string sql2 = "UPDATE Administrador SET NombreAdmin=@NombreAdmin, AppPaternoAdmin=@AppPaternoAdmin, " +
                                "AppMaternoAdmin=@AppMaternoAdmin, Sexo=@Sexo, Edad=@Edad, Telefono=@Telefono, " +
                                "Correo=@Correo, Contrasena=@Contrasena WHERE AdminID=@AdmiID";
            string sql3 = "INSERT INTO Administrador (NombreAdmin, AppPaternoAdmin, AppMaternoAdmin, Sexo, Edad, Telefono, Correo, Contrasena)" +
                "VALUES (@NombreAdmin, @AppPaternoAdmin, @AppMaternoAdmin, @Sexo, @Edad, @Telefono, @Correo, @Contrasena)";

            //Devulve el primer elemento de la secuencia que cumple con una condición específica o el valor predeterminado de tipo si la secuencia está vacía.
            var elementoExistente = conex.Administrador.FirstOrDefault(e => e.AdminID == 1);

            // Establecer la conexión a la base de datos
            using (SqlConnection con2 = new SqlConnection(txtconex))
            {
                if (elementoExistente == null)
                {
                    // Crear un objeto SqlCommand para ejecutar la consulta SQL
                    using (SqlCommand cmd3 = new SqlCommand(sql3, con2))
                    {
                        // Especificar el tipo de comando como texto
                        cmd3.CommandType = CommandType.Text;

                        // Configurar los parámetros de la consulta SQL
                        cmd3.Parameters.AddWithValue("@NombreAdmin", admi.NombreAdmin);
                        cmd3.Parameters.AddWithValue("@AppPaternoAdmin", admi.AppPaternoAdmin);
                        cmd3.Parameters.AddWithValue("@AppMaternoAdmin", admi.AppMaternoAdmin);
                        cmd3.Parameters.AddWithValue("@Sexo", admi.Sexo);
                        cmd3.Parameters.AddWithValue("@Edad", admi.Edad);
                        cmd3.Parameters.AddWithValue("@Telefono", admi.Telefono);
                        cmd3.Parameters.AddWithValue("@Correo", admi.Correo);
                        cmd3.Parameters.AddWithValue("@Contrasena", admi.Contrasena);
                        con2.Open();
                        try
                        {
                            // Ejecutar la consulta SQL y obtener el número de filas afectadas
                            int i = cmd3.ExecuteNonQuery();

                            // Verificar si se insertó al menos una fila
                            if (i > 0)

                                System.Windows.MessageBox.Show("Se ha añadido correctamente !");
                            //limpiar.LimpiarCamposAdmin();

                        }
                        catch (Exception ex)
                        {
                            // Mostrar un mensaje en caso de error
                            System.Windows.MessageBox.Show("Error: " + ex.ToString());
                        }
                        con2.Close();
                    }
                }
                else
                {
                    // Crear un objeto SqlCommand para ejecutar la consulta SQL
                    using (SqlCommand cmd2 = new SqlCommand(sql2, con2))
                    {
                        // Especificar el tipo de comando como texto
                        cmd2.CommandType = CommandType.Text;

                        // Configurar los parámetros de la consulta SQL
                        cmd2.Parameters.AddWithValue("@AdmiID", 1);
                        cmd2.Parameters.AddWithValue("@NombreAdmin", admi.NombreAdmin);
                        cmd2.Parameters.AddWithValue("@AppPaternoAdmin", admi.AppPaternoAdmin);
                        cmd2.Parameters.AddWithValue("@AppMaternoAdmin", admi.AppMaternoAdmin);
                        cmd2.Parameters.AddWithValue("@Sexo", admi.Sexo);
                        cmd2.Parameters.AddWithValue("@Edad", admi.Edad);
                        cmd2.Parameters.AddWithValue("@Telefono", admi.Telefono);
                        cmd2.Parameters.AddWithValue("@Correo", admi.Correo);
                        cmd2.Parameters.AddWithValue("@Contrasena", admi.Contrasena);
                        con2.Open();
                        try
                        {
                            // Ejecutar la consulta SQL y obtener el número de filas afectadas
                            int i = cmd2.ExecuteNonQuery();

                            // Verificar si se insertó al menos una fila
                            if (i > 0)

                                System.Windows.MessageBox.Show("Se ha actualizado correctamente !");
                            //limpiar.LimpiarCamposAdmin();

                        }
                        catch (Exception ex)
                        {
                            // Mostrar un mensaje en caso de error
                            System.Windows.MessageBox.Show("Error: " + ex.ToString());
                        }
                        con2.Close();
                    }
                }

            }
        }
        internal void InsertarAdminInvisibleEnBaseDeDatos(Administrador datoAdmin)
        {
            GestionInventarioContext conexion = new GestionInventarioContext();
            string textconexion = conexion.MiString;

            using (SqlConnection con = new SqlConnection(textconexion))
            {
                con.Open();

                // Habilitar la inserción de valores explícitos en la columna de identidad
                using (SqlCommand enableIdentityInsertCmd = new SqlCommand("SET IDENTITY_INSERT dbo.Administrador ON", con))
                {
                    enableIdentityInsertCmd.ExecuteNonQuery();
                }

                // Insertar el cliente invisible
                using (SqlCommand cmd = new SqlCommand("INSERT INTO Administrador (AdminID, NombreAdmin, AppPaternoAdmin, AppMaternoAdmin, Sexo, Edad, Telefono, Correo, Contrasena)"
                    + "VALUES (@AdminID, @NombreAdmin, @AppPaternoAdmin, @AppMaternoAdmin, @Sexo, @Edad, @Telefono, @Correo, @Contrasena)", con))
                {
                    cmd.Parameters.AddWithValue("@AdminID", datoAdmin.AdminID);
                    cmd.Parameters.AddWithValue("@NombreAdmin", datoAdmin.NombreAdmin);
                    cmd.Parameters.AddWithValue("@AppPaternoAdmin", datoAdmin.AppPaternoAdmin);
                    cmd.Parameters.AddWithValue("@AppMaternoAdmin", datoAdmin.AppMaternoAdmin);
                    cmd.Parameters.AddWithValue("@Sexo", datoAdmin.Sexo);
                    cmd.Parameters.AddWithValue("@Edad", datoAdmin.Edad);
                    cmd.Parameters.AddWithValue("@Telefono", datoAdmin.Telefono);
                    cmd.Parameters.AddWithValue("@Correo", datoAdmin.Correo);
                    cmd.Parameters.AddWithValue("@Contrasena", datoAdmin.Contrasena);
                    // Agrega otros parámetros según sea necesario

                    cmd.ExecuteNonQuery();
                }

                // Deshabilitar la inserción de valores explícitos en la columna de identidad
                using (SqlCommand disableIdentityInsertCmd = new SqlCommand("SET IDENTITY_INSERT dbo.Administrador OFF", con))
                {
                    disableIdentityInsertCmd.ExecuteNonQuery();
                }
            }
        }

        //PROVEEDORES -------------------------------------------------------------------------------------------
        internal ObservableCollection<Proveedor> GetProv()
        {
            GestionInventarioContext conexion = new GestionInventarioContext();
            string textconexion = conexion.MiString;
            ObservableCollection<Proveedor> lstResultP = new ObservableCollection<Proveedor>();
            string query = "SELECT ProveedorID, NombreProv, AppPaternoProv, AppMaternoProv FROM Proveedores";
            using (SqlConnection cn = new SqlConnection(textconexion))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand(query, cn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lstResultP.Add(new Proveedor()
                    {
                        ProveedorID = (int)reader["ProveedorID"],
                        NombreProv = (string)reader["NombreProv"],
                        AppPaternoProv = (string)reader["AppPaternoProv"],
                        AppMaternoProv = (string)reader["AppMaternoProv"],



                    });
                }
                reader.Close();
                cn.Close();
            }
            return lstResultP;

        }
        internal ObservableCollection<Proveedor> GetProveedores()
        {
            GestionInventarioContext conexion = new GestionInventarioContext();
            string textconexion = conexion.MiString;

            ObservableCollection<Proveedor> lstResultP = new ObservableCollection<Proveedor>();
            string query = "SELECT * FROM Proveedores";
            using (SqlConnection cn = new SqlConnection(textconexion))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand(query, cn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lstResultP.Add(new Proveedor()
                    {
                        ProveedorID = (int)reader["ProveedorID"],
                        NombreProv = (string)reader["NombreProv"],
                        AppPaternoProv = (string)reader["AppPaternoProv"],
                        AppMaternoProv = (string)reader["AppMaternoProv"],
                        Sexo = (string)reader["Sexo"],
                        Edad = (int)reader["Edad"],
                        Telefono = (Int64)reader["Telefono"],
                        CorreoProveedor = (string)reader["CorreoProveedor"],
                        Calle = (string)reader["Calle"],
                        NumeroInterior = (int)reader["NumeroInterior"],
                        NumeroExterior = (int)reader["NumeroExterior"],
                        Letra = (string)reader["Letra"],
                        CodigoPostal = (int)reader["CodigoPostal"],
                        Colonia = (string)reader["Colonia"],
                        Municipio = (string)reader["Municipio"],
                        Localidad = (string)reader["Localidad"],
                        Estado = (string)reader["Estado"],
                        Pais = (string)reader["Pais"],
                        Referencias = (string)reader["Referencias"],
                        // Datos fiscales del proveedor
                        NombreComercial = (string)reader["NombreComercial"],
                        Alias = (string)reader["Alias"],
                        RFC = (string)reader["RFC"],
                        RazonSocial = (string)reader["RazonSocial"],
                        UsoCFDI = (string)reader["UsoCFDI"],
                        RegimenFiscal = (string)reader["RegimenFiscal"],
                        NumCuenta = (string)reader["NumCuenta"],
                        CalleFiscal = (string)reader["CalleFiscal"],
                        NumInteriorFiscal = (int)reader["NumInteriorFiscal"],
                        NumExteriorFiscal = (int)reader["NumExteriorFiscal"],
                        LetraFiscal = (string)reader["LetraFiscal"],
                        CPFiscal = (int)reader["CPFiscal"],
                        ColoniaFiscal = (string)reader["ColoniaFiscal"],
                        MunicipioFiscal = (string)reader["MunicipioFiscal"],
                        LocalidaFiscal = (string)reader["LocalidaFiscal"],
                        EstadoFiscal = (string)reader["EstadoFiscal"],
                        PaisFiscal = (string)reader["PaisFiscal"],
                        ReferenciaFiscal = (string)reader["ReferenciaFiscal"],

                    });
                }
                reader.Close();
                cn.Close();
            }
            return lstResultP;

        }
        internal void AddProveedor(Proveedor prove)
        {
            GestionInventarioContext conexion = new GestionInventarioContext();
            string textconexion = conexion.MiString;
            if (nuevo)
            {
                // Definir la consulta SQL de inserción
                string sql = "INSERT INTO Proveedores (NombreProv, AppPaternoProv, AppMaternoProv, Sexo, Edad, Telefono, CorreoProveedor," +
                    "Calle, NumeroInterior, NumeroExterior, Letra, CodigoPostal, Colonia, Municipio, Localidad, " +
                    "Estado, Pais, Referencias, NombreComercial, Alias, RFC, RazonSocial, UsoCFDI, " +
                    "RegimenFiscal, NumCuenta, CalleFiscal, NumInteriorFiscal, NumExteriorFiscal, " +
                    "LetraFiscal, CPFiscal, ColoniaFiscal, MunicipioFiscal, LocalidaFiscal, EstadoFiscal, PaisFiscal, ReferenciaFiscal)"

                             + "VALUES (@NombreProv, @AppPaternoProv, @AppMaternoProv, @Sexo, @Edad, @Telefono, @CorreoProveedor," +
                             "@Calle, @NumeroInterior, @NumeroExterior, @Letra, @CodigoPostal, @Colonia, @Municipio, @Localidad, " +
                             "@Estado, @Pais, @Referencias, @NombreComercial, @Alias, @RFC, @RazonSocial, @UsoCFDI," +
                             "@RegimenFiscal, @NumCuenta, @CalleFiscal, @NumInteriorFiscal, @NumExteriorFiscal, " +
                             "@LetraFiscal, @CPFiscal, @ColoniaFiscal, @MunicipioFiscal, @LocalidaFiscal, @EstadoFiscal, @PaisFiscal, @ReferenciaFiscal)";

                //Devulve el primer elemento de la secuencia que cumple con una condición específica o el valor predeterminado de tipo si la secuencia está vacía.


                string AppPaternoProv = prove.AppPaternoProv ?? "";
                string AppMaternoProv = prove.AppMaternoProv ?? "";
                string Sexo = prove.Sexo ?? "";
                int Edad = prove.Edad;
                string Calle = prove.Calle ?? "";
                int NumeroInterior = prove.NumeroInterior;
                int NumeroExterior = prove.NumeroExterior;
                string Letra = prove.Letra ?? "";
                int CodigoPostal = prove.CodigoPostal;
                string Colonia = prove.Colonia ?? "";
                string Municipio = prove.Municipio ?? "";
                string Localidad = prove.Localidad ?? "";
                string Estado = prove.Estado ?? "";
                string Pais = prove.Pais ?? "";
                string Referencias = prove.Referencias ?? "";
                string NombreComercial = prove.NombreComercial ?? "";
                string Alias = prove.Alias ?? "";
                string RFC = prove.RFC ?? "";
                string RazonSocial = prove.RazonSocial ?? "";
                string NumCuenta = prove.NumCuenta ?? "";
                string UsoCFDI = prove.UsoCFDI ?? "";
                string RegimenFiscal = prove.RegimenFiscal ?? "";
                string CalleFiscal = prove.CalleFiscal ?? "";
                int NumInteriorFiscal = prove.NumInteriorFiscal;
                int NumExteriorFiscal = prove.NumExteriorFiscal;
                string LetraFiscal = prove.LetraFiscal ?? "";
                int CPFiscal = prove.CPFiscal;
                string ColoniaFiscal = prove.ColoniaFiscal ?? "";
                string MunicipioFiscal = prove.MunicipioFiscal ?? "";
                string LocalidaFiscal = prove.LocalidaFiscal ?? "";
                string EstadoFiscal = prove.EstadoFiscal ?? "";
                string PaisFiscal = prove.PaisFiscal ?? "";
                string ReferenciaFiscal = prove.ReferenciaFiscal ?? "";


                // Establecer la conexión a la base de datos
                using (SqlConnection con = new SqlConnection(textconexion))
                {
                    
                        // Crear un objeto SqlCommand para ejecutar la consulta SQL
                        using (SqlCommand cmd = new SqlCommand(sql, con))
                        {
                            // Especificar el tipo de comando como texto
                            cmd.CommandType = CommandType.Text;

                            // Configurar los parámetros de la consulta SQL
                            cmd.Parameters.AddWithValue("@NombreProv", prove.NombreProv);
                            cmd.Parameters.AddWithValue("@AppPaternoProv", AppPaternoProv);
                            cmd.Parameters.AddWithValue("@AppMaternoProv", AppMaternoProv);
                            cmd.Parameters.AddWithValue("@Sexo", Sexo);
                            cmd.Parameters.AddWithValue("@Edad", Edad);
                            cmd.Parameters.AddWithValue("@Telefono", prove.Telefono);
                            cmd.Parameters.AddWithValue("@CorreoProveedor", prove.CorreoProveedor);
                            cmd.Parameters.AddWithValue("@Calle", Calle);
                            cmd.Parameters.AddWithValue("@NumeroInterior", NumeroInterior);
                            cmd.Parameters.AddWithValue("@NumeroExterior", NumeroExterior);
                            cmd.Parameters.AddWithValue("@Letra", Letra);
                            cmd.Parameters.AddWithValue("@CodigoPostal", CodigoPostal);
                            cmd.Parameters.AddWithValue("@Colonia", Colonia);
                            cmd.Parameters.AddWithValue("@Municipio", Municipio);
                            cmd.Parameters.AddWithValue("@Localidad", Localidad);
                            cmd.Parameters.AddWithValue("@Estado", Estado);
                            cmd.Parameters.AddWithValue("@Pais", Pais);
                            cmd.Parameters.AddWithValue("@Referencias", Referencias);
                            cmd.Parameters.AddWithValue("@NombreComercial", NombreComercial);
                            cmd.Parameters.AddWithValue("@Alias", Alias);
                            cmd.Parameters.AddWithValue("@RFC", RFC);
                            cmd.Parameters.AddWithValue("@RazonSocial", RazonSocial);
                            cmd.Parameters.AddWithValue("@UsoCFDI", UsoCFDI);
                            cmd.Parameters.AddWithValue("@RegimenFiscal", RegimenFiscal);
                            cmd.Parameters.AddWithValue("@NumCuenta", NumCuenta);
                            cmd.Parameters.AddWithValue("@CalleFiscal", CalleFiscal);
                            cmd.Parameters.AddWithValue("@NumInteriorFiscal", NumInteriorFiscal);
                            cmd.Parameters.AddWithValue("@NumExteriorFiscal", NumExteriorFiscal);
                            cmd.Parameters.AddWithValue("@LetraFiscal", LetraFiscal);
                            cmd.Parameters.AddWithValue("@CPFiscal", CPFiscal);
                            cmd.Parameters.AddWithValue("@ColoniaFiscal", ColoniaFiscal);
                            cmd.Parameters.AddWithValue("@MunicipioFiscal", MunicipioFiscal);
                            cmd.Parameters.AddWithValue("@LocalidaFiscal", LocalidaFiscal);
                            cmd.Parameters.AddWithValue("@EstadoFiscal", EstadoFiscal);
                            cmd.Parameters.AddWithValue("@PaisFiscal", PaisFiscal);
                            cmd.Parameters.AddWithValue("@ReferenciaFiscal", ReferenciaFiscal);

                            // Abrir la conexión a la base de datos
                            con.Open();

                            try
                            {
                                // Ejecutar la consulta SQL y obtener el número de filas afectadas
                                int i = cmd.ExecuteNonQuery();

                                // Verificar si se insertó al menos una fila
                                if (i > 0)

                                    System.Windows.MessageBox.Show("Registro ingresado correctamente !");

                            }
                            catch (Exception ex)
                            {
                                // Mostrar un mensaje en caso de error
                                System.Windows.MessageBox.Show("Error: " + ex.ToString());
                            }
                        }
                  
                }
            }
        }
        internal void UpdateProveedor(Proveedor prove)
        {
            GestionInventarioContext conexion = new GestionInventarioContext();
            string textconexion = conexion.MiString;
            // Definir la consulta SQL de actualización
            string sql = "UPDATE Proveedores SET NombreProv = @NombreProv, AppPaternoProv = @AppPaternoProv, AppMaternoProv = @AppMaternoProv, " +
                "Sexo = @Sexo, Edad = @Edad,  Telefono = @Telefono, CorreoProveedor = @CorreoProveedor, Calle = @Calle, NumeroInterior = @NumeroInterior, NumeroExterior = @NumeroExterior, " +
                "Letra = @Letra, CodigoPostal = @CodigoPostal, Colonia = @Colonia, Municipio = @Municipio, Localidad = @Localidad, Estado = @Estado, " +
                "Pais = @Pais, Referencias = @Referencias, NombreComercial = @NombreComercial, Alias = @Alias, RFC = @RFC, RazonSocial = @RazonSocial, " +
                "UsoCFDI = @UsoCFDI, RegimenFiscal = @RegimenFiscal, NumCuenta = @NumCuenta, CalleFiscal = @CalleFiscal, NumInteriorFiscal = @NumInteriorFiscal, " +
                "NumExteriorFiscal = @NumExteriorFiscal, LetraFiscal = @LetraFiscal, CPFiscal = @CPFiscal, ColoniaFiscal = @ColoniaFiscal, MunicipioFiscal = @MunicipioFiscal, " +
                "LocalidaFiscal = @LocalidaFiscal, EstadoFiscal = @EstadoFiscal, PaisFiscal = @PaisFiscal, ReferenciaFiscal = @ReferenciaFiscal " +
                "WHERE ProveedorID = @ProveedorID";




            string AppPaternoProv = prove.AppPaternoProv ?? "";
            string AppMaternoProv = prove.AppMaternoProv ?? "";
            string Sexo = prove.Sexo ?? "";
            int Edad = prove.Edad;
            string Calle = prove.Calle ?? "";
            int NumeroInterior = prove.NumeroInterior;
            int NumeroExterior = prove.NumeroExterior;
            string Letra = prove.Letra ?? "";
            int CodigoPostal = prove.CodigoPostal;
            string Colonia = prove.Colonia ?? "";
            string Municipio = prove.Municipio ?? "";
            string Localidad = prove.Localidad ?? "";
            string Estado = prove.Estado ?? "";
            string Pais = prove.Pais ?? "";
            string Referencias = prove.Referencias ?? "";
            string NombreComercial = prove.NombreComercial ?? "";
            string Alias = prove.Alias ?? "";
            string RFC = prove.RFC ?? "";
            string RazonSocial = prove.RazonSocial ?? "";
            string NumCuenta = prove.NumCuenta ?? "";
            string UsoCFDI = prove.UsoCFDI ?? "";
            string RegimenFiscal = prove.RegimenFiscal ?? "";
            string CalleFiscal = prove.CalleFiscal ?? "";
            int NumInteriorFiscal = prove.NumInteriorFiscal;
            int NumExteriorFiscal = prove.NumExteriorFiscal;
            string LetraFiscal = prove.LetraFiscal ?? "";
            int CPFiscal = prove.CPFiscal;
            string ColoniaFiscal = prove.ColoniaFiscal ?? "";
            string MunicipioFiscal = prove.MunicipioFiscal ?? "";
            string LocalidaFiscal = prove.LocalidaFiscal ?? "";
            string EstadoFiscal = prove.EstadoFiscal ?? "";
            string PaisFiscal = prove.PaisFiscal ?? "";
            string ReferenciaFiscal = prove.ReferenciaFiscal ?? "";



            // Establecer la conexión a la base de datos
            using (SqlConnection con = new SqlConnection(textconexion))
            {
                // Crear un objeto SqlCommand para ejecutar la consulta SQL
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    // Especificar el tipo de comando como texto
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue("@ProveedorID", prove.ProveedorID);
                    cmd.Parameters.AddWithValue("@NombreProv", prove.NombreProv);
                    cmd.Parameters.AddWithValue("@AppPaternoProv", AppPaternoProv);
                    cmd.Parameters.AddWithValue("@AppMaternoProv", AppMaternoProv);
                    cmd.Parameters.AddWithValue("@Sexo", Sexo);
                    cmd.Parameters.AddWithValue("@Edad", Edad);
                    cmd.Parameters.AddWithValue("@Telefono", prove.Telefono);
                    cmd.Parameters.AddWithValue("@CorreoProveedor", prove.CorreoProveedor);
                    cmd.Parameters.AddWithValue("@Calle", Calle);
                    cmd.Parameters.AddWithValue("@NumeroInterior", NumeroInterior);
                    cmd.Parameters.AddWithValue("@NumeroExterior", NumeroExterior);
                    cmd.Parameters.AddWithValue("@Letra", Letra);
                    cmd.Parameters.AddWithValue("@CodigoPostal", CodigoPostal);
                    cmd.Parameters.AddWithValue("@Colonia", Colonia);
                    cmd.Parameters.AddWithValue("@Municipio", Municipio);
                    cmd.Parameters.AddWithValue("@Localidad", Localidad);
                    cmd.Parameters.AddWithValue("@Estado", Estado);
                    cmd.Parameters.AddWithValue("@Pais", Pais);
                    cmd.Parameters.AddWithValue("@Referencias", Referencias);
                    cmd.Parameters.AddWithValue("@NombreComercial", NombreComercial);
                    cmd.Parameters.AddWithValue("@Alias", Alias);
                    cmd.Parameters.AddWithValue("@RFC", RFC);
                    cmd.Parameters.AddWithValue("@RazonSocial", RazonSocial);
                    cmd.Parameters.AddWithValue("@UsoCFDI", UsoCFDI);
                    cmd.Parameters.AddWithValue("@RegimenFiscal", RegimenFiscal);
                    cmd.Parameters.AddWithValue("@NumCuenta", NumCuenta);
                    cmd.Parameters.AddWithValue("@CalleFiscal", CalleFiscal);
                    cmd.Parameters.AddWithValue("@NumInteriorFiscal", NumInteriorFiscal);
                    cmd.Parameters.AddWithValue("@NumExteriorFiscal", NumExteriorFiscal);
                    cmd.Parameters.AddWithValue("@LetraFiscal", LetraFiscal);
                    cmd.Parameters.AddWithValue("@CPFiscal", CPFiscal);
                    cmd.Parameters.AddWithValue("@ColoniaFiscal", ColoniaFiscal);
                    cmd.Parameters.AddWithValue("@MunicipioFiscal", MunicipioFiscal);
                    cmd.Parameters.AddWithValue("@LocalidaFiscal", LocalidaFiscal);
                    cmd.Parameters.AddWithValue("@EstadoFiscal", EstadoFiscal);
                    cmd.Parameters.AddWithValue("@PaisFiscal", PaisFiscal);
                    cmd.Parameters.AddWithValue("@ReferenciaFiscal", ReferenciaFiscal);


                    // Abrir la conexión a la base de datos
                    con.Open();

                    try
                    {
                        // Ejecutar la consulta SQL y obtener el número de filas afectadas
                        int filasActualizadas = cmd.ExecuteNonQuery();

                        if (filasActualizadas > 0)
                        {
                            System.Windows.MessageBox.Show("Registro actualizado correctamente.");
                        }
                        else
                        {
                            System.Windows.MessageBox.Show("No se encontró ningún registro con el ID especificado.");
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Windows.MessageBox.Show("Error: " + ex.ToString());
                    }
                }
            }
        }
        internal void DeleteProveedor(Proveedor prove)
        {
            // Preguntar al usuario si está seguro de eliminar el registro
            DialogResult result = (DialogResult)System.Windows.MessageBox.Show("¿Está seguro de que desea eliminar este proveedor?", "Confirmar eliminación", (MessageBoxButton)MessageBoxButtons.YesNo, (MessageBoxImage)MessageBoxIcon.Question);

            // Verificar la respuesta del usuario
            if (result == DialogResult.Yes)
            {
                GestionInventarioContext conexion = new GestionInventarioContext();
                string textconexion = conexion.MiString;

                // Definir la consulta SQL de eliminación
                string sql = "DELETE FROM Proveedores WHERE ProveedorID = @ProveedorID";

                using (SqlConnection con = new SqlConnection(textconexion))
                {
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.CommandType = CommandType.Text;

                        // Configurar el parámetro para el ID a eliminar
                        cmd.Parameters.AddWithValue("@ProveedorID", prove.ProveedorID);

                        con.Open();

                        try
                        {
                            int rowsAffected = cmd.ExecuteNonQuery();
                            if (rowsAffected > 0)
                                System.Windows.MessageBox.Show("Registro eliminado correctamente !");
                            else
                                System.Windows.MessageBox.Show("No se encontró un registro con el ID proporcionado.");
                        }
                        catch (Exception ex)
                        {
                            System.Windows.MessageBox.Show("Error: " + ex.ToString());
                        }
                    }
                }
            }
            else
            {
                // El usuario ha cancelado la operación
                System.Windows.MessageBox.Show("Operación de eliminación cancelada por el usuario.", "Cancelado", (MessageBoxButton)MessageBoxButtons.OK, (MessageBoxImage)MessageBoxIcon.Information);
            }
        }
        internal void InsertarProvedorInvisibleEnBaseDeDatos(Proveedor prove)
        {
            GestionInventarioContext conexion = new GestionInventarioContext();
            string textconexion = conexion.MiString;

            using (SqlConnection con = new SqlConnection(textconexion))
            {
                con.Open();

                // Habilitar la inserción de valores explícitos en la columna de identidad
                using (SqlCommand enableIdentityInsertCmd = new SqlCommand("SET IDENTITY_INSERT dbo.Proveedores ON", con))
                {
                    enableIdentityInsertCmd.ExecuteNonQuery();
                }

                // Insertar el cliente invisible
                using (SqlCommand cmd = new SqlCommand("INSERT INTO Proveedores (ProveedorID, NombreProv, AppPaternoProv, AppMaternoProv, Sexo, Edad, Telefono, CorreoProveedor, Calle, NumeroInterior, NumeroExterior, Letra, CodigoPostal, Colonia, Municipio, Localidad, Estado, Pais, Referencias, NombreComercial, Alias, RFC, RazonSocial, UsoCFDI, RegimenFiscal, NumCuenta, CalleFiscal, NumInteriorFiscal, NumExteriorFiscal, LetraFiscal, CPFiscal, ColoniaFiscal, MunicipioFiscal, LocalidaFiscal, EstadoFiscal, PaisFiscal, ReferenciaFiscal)"
                    + "VALUES (@ProveedorID, @NombreProv, @AppPaternoProv, @AppMaternoProv, @Sexo, @Edad, @Telefono, @CorreoProveedor, @Calle, @NumeroInterior, @NumeroExterior, @Letra, @CodigoPostal, @Colonia, @Municipio, @Localidad, @Estado, @Pais, @Referencias, @NombreComercial, @Alias, @RFC, @RazonSocial, @UsoCFDI, @RegimenFiscal, @NumCuenta, @CalleFiscal, @NumInteriorFiscal, @NumExteriorFiscal, @LetraFiscal, @CPFiscal, @ColoniaFiscal, @MunicipioFiscal, @LocalidaFiscal, @EstadoFiscal, @PaisFiscal, @ReferenciaFiscal)", con))
                {
                    cmd.Parameters.AddWithValue("@ProveedorID", prove.ProveedorID);
                    cmd.Parameters.AddWithValue("@NombreProv", prove.NombreProv);
                    cmd.Parameters.AddWithValue("@AppPaternoProv", prove.AppPaternoProv);
                    cmd.Parameters.AddWithValue("@AppMaternoProv", prove.AppMaternoProv);
                    cmd.Parameters.AddWithValue("@Sexo", prove.Sexo);
                    cmd.Parameters.AddWithValue("@Edad", prove.Edad);
                    cmd.Parameters.AddWithValue("@Telefono", prove.Telefono);
                    cmd.Parameters.AddWithValue("@CorreoProveedor", prove.CorreoProveedor);
                    cmd.Parameters.AddWithValue("@Calle", prove.Calle);
                    cmd.Parameters.AddWithValue("@NumeroInterior", prove.NumeroInterior);
                    cmd.Parameters.AddWithValue("@NumeroExterior", prove.NumeroExterior);
                    cmd.Parameters.AddWithValue("@Letra", prove.Letra);
                    cmd.Parameters.AddWithValue("@CodigoPostal", prove.CodigoPostal);
                    cmd.Parameters.AddWithValue("@Colonia", prove.Colonia);
                    cmd.Parameters.AddWithValue("@Municipio", prove.Municipio);
                    cmd.Parameters.AddWithValue("@Localidad", prove.Localidad);
                    cmd.Parameters.AddWithValue("@Estado", prove.Estado);
                    cmd.Parameters.AddWithValue("@Pais", prove.Pais);
                    cmd.Parameters.AddWithValue("@Referencias", prove.Referencias);
                    cmd.Parameters.AddWithValue("@NombreComercial", prove.NombreComercial);
                    cmd.Parameters.AddWithValue("@Alias", prove.Alias);
                    cmd.Parameters.AddWithValue("@RFC", prove.RFC);
                    cmd.Parameters.AddWithValue("@RazonSocial", prove.RazonSocial);
                    cmd.Parameters.AddWithValue("@UsoCFDI", prove.UsoCFDI);
                    cmd.Parameters.AddWithValue("@RegimenFiscal", prove.RegimenFiscal);
                    cmd.Parameters.AddWithValue("@NumCuenta", prove.NumCuenta);
                    cmd.Parameters.AddWithValue("@CalleFiscal", prove.CalleFiscal);
                    cmd.Parameters.AddWithValue("@NumInteriorFiscal", prove.NumInteriorFiscal);
                    cmd.Parameters.AddWithValue("@NumExteriorFiscal", prove.NumExteriorFiscal);
                    cmd.Parameters.AddWithValue("@LetraFiscal", prove.LetraFiscal);
                    cmd.Parameters.AddWithValue("@CPFiscal", prove.CPFiscal);
                    cmd.Parameters.AddWithValue("@ColoniaFiscal", prove.ColoniaFiscal);
                    cmd.Parameters.AddWithValue("@MunicipioFiscal", prove.MunicipioFiscal);
                    cmd.Parameters.AddWithValue("@LocalidaFiscal", prove.LocalidaFiscal);
                    cmd.Parameters.AddWithValue("@EstadoFiscal", prove.EstadoFiscal);
                    cmd.Parameters.AddWithValue("@PaisFiscal", prove.PaisFiscal);
                    cmd.Parameters.AddWithValue("@ReferenciaFiscal", prove.ReferenciaFiscal);

                    try
                    {
                        // Ejecutar la consulta SQL y obtener el número de filas afectadas
                        int i = cmd.ExecuteNonQuery();

                        // Verificar si se insertó al menos una fila
                        if (i > 0)
                        {
                            Debug.WriteLine("-----------------------------------------------.");
                            Debug.WriteLine("Proveedor invisible insertado correctamente.");

                        }
                        else
                        {
                            Debug.WriteLine("-----------------------------------------------.");
                            Debug.WriteLine("No se pudo insertar el proveedor invisible.");
                        }
                    }
                    catch (Exception ex)
                    {
                        // Mostrar un mensaje en caso de error
                        Debug.WriteLine("Error: " + ex.ToString());
                    }
                }

                // Deshabilitar la inserción de valores explícitos en la columna de identidad
                using (SqlCommand disableIdentityInsertCmd = new SqlCommand("SET IDENTITY_INSERT dbo.Proveedores OFF", con))
                {
                    disableIdentityInsertCmd.ExecuteNonQuery();
                }
            }
        }


        //GESTIÓN DE CONTRASEÑAS --------------------------------------------------------------------------------
        internal ObservableCollection<Gerente> GetGerente()
        {
            GestionInventarioContext conexion = new GestionInventarioContext();
            string textconexion = conexion.MiString;

            ObservableCollection<Gerente> lstResult = new ObservableCollection<Gerente>();
            string query = "SELECT * FROM Gerente";
            using (SqlConnection cn = new SqlConnection(textconexion))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand(query, cn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lstResult.Add(new Gerente()
                    {
                        GerenteID = (int)reader["GerenteID"],
                        NombreG = (string)reader["NombreG"],
                        AppPaternoG = (string)reader["AppPaternoG"],
                        AppMaternoG = (string)reader["AppMaternoG"],
                        Sexo = (string)reader["Sexo"],
                        Edad = (int)reader["Edad"],
                        Telefono = (Int64)reader["Telefono"],
                        Correo = (string)reader["Correo"],
                        Contrasena = (string)reader["Contrasena"],

                    });
                }
                reader.Close();
                cn.Close();
            }
            return lstResult;

        }
        internal void ActualizarGerente(Gerente gerente)
        {

            GestionInventarioContext conex = new GestionInventarioContext();

            string txtconex = conex.MiString;
            string sql2 = "UPDATE Gerente SET NombreG=@NombreG, AppPaternoG=@AppPaternoG, " +
                                "AppMaternoG=@AppMaternoG, Sexo=@Sexo, Edad=@Edad, Telefono=@Telefono, " +
                                "Correo=@Correo, Contrasena=@Contrasena WHERE GerenteID=@GerenteID";
            string sql3 = "INSERT INTO Gerente (NombreG, AppPaternoG, AppMaternoG, Sexo, Edad, Telefono, Correo, Contrasena)" +
                "VALUES (@NombreG, @AppPaternoG, @AppMaternoG, @Sexo, @Edad, @Telefono, @Correo, @Contrasena)";

            //Devulve el primer elemento de la secuencia que cumple con una condición específica o el valor predeterminado de tipo si la secuencia está vacía.
            var elementoExistente = conex.Gerente.FirstOrDefault(e => e.GerenteID == 1);

            // Establecer la conexión a la base de datos
            using (SqlConnection con2 = new SqlConnection(txtconex))
            {
                if (elementoExistente == null)
                {
                    // Crear un objeto SqlCommand para ejecutar la consulta SQL
                    using (SqlCommand cmd3 = new SqlCommand(sql3, con2))
                    {
                        // Especificar el tipo de comando como texto
                        cmd3.CommandType = CommandType.Text;

                        // Configurar los parámetros de la consulta SQL
                        cmd3.Parameters.AddWithValue("@NombreG", gerente.NombreG);
                        cmd3.Parameters.AddWithValue("@AppPaternoG", gerente.AppPaternoG);
                        cmd3.Parameters.AddWithValue("@AppMaternoG", gerente.AppMaternoG);
                        cmd3.Parameters.AddWithValue("@Sexo", gerente.Sexo);
                        cmd3.Parameters.AddWithValue("@Edad", gerente.Edad);
                        cmd3.Parameters.AddWithValue("@Telefono", gerente.Telefono);
                        cmd3.Parameters.AddWithValue("@Correo", gerente.Correo);
                        cmd3.Parameters.AddWithValue("@Contrasena", gerente.Contrasena);
                        con2.Open();
                        try
                        {
                            // Ejecutar la consulta SQL y obtener el número de filas afectadas
                            int i = cmd3.ExecuteNonQuery();

                            // Verificar si se insertó al menos una fila
                            if (i > 0)

                                System.Windows.MessageBox.Show("Se ha añadido correctamente !");
                            //limpiar.LimpiarCamposAdmin();

                        }
                        catch (Exception ex)
                        {
                            // Mostrar un mensaje en caso de error
                            System.Windows.MessageBox.Show("Error: " + ex.ToString());
                        }
                        con2.Close();
                    }
                }
                else
                {
                    // Crear un objeto SqlCommand para ejecutar la consulta SQL
                    using (SqlCommand cmd2 = new SqlCommand(sql2, con2))
                    {
                        // Especificar el tipo de comando como texto
                        cmd2.CommandType = CommandType.Text;

                        // Configurar los parámetros de la consulta SQL
                        cmd2.Parameters.AddWithValue("@GerenteID", 1);
                        cmd2.Parameters.AddWithValue("@NombreG", gerente.NombreG);
                        cmd2.Parameters.AddWithValue("@AppPaternoG", gerente.AppPaternoG);
                        cmd2.Parameters.AddWithValue("@AppMaternoG", gerente.AppMaternoG);
                        cmd2.Parameters.AddWithValue("@Sexo", gerente.Sexo);
                        cmd2.Parameters.AddWithValue("@Edad", gerente.Edad);
                        cmd2.Parameters.AddWithValue("@Telefono", gerente.Telefono);
                        cmd2.Parameters.AddWithValue("@Correo", gerente.Correo);
                        cmd2.Parameters.AddWithValue("@Contrasena", gerente.Contrasena);
                        con2.Open();
                        try
                        {
                            // Ejecutar la consulta SQL y obtener el número de filas afectadas
                            int i = cmd2.ExecuteNonQuery();

                            // Verificar si se insertó al menos una fila
                            if (i > 0)

                                System.Windows.MessageBox.Show("Se ha actualizado correctamente !");
                            //limpiar.LimpiarCamposAdmin();

                        }
                        catch (Exception ex)
                        {
                            // Mostrar un mensaje en caso de error
                            System.Windows.MessageBox.Show("Error: " + ex.ToString());
                        }
                        con2.Close();
                    }
                }

            }
        }

        //GESTIÓN DE PRODUCTOS ----------------------------------------------------------------------------------
        internal ObservableCollection<Producto> GetProdu()
        {
            GestionInventarioContext conexion = new GestionInventarioContext();
            string textconexion = conexion.MiString;
            ObservableCollection<Producto> lstResultP = new ObservableCollection<Producto>();
            string query = "SELECT ProductoID, NombreProducto, CodigoDeBarras, Precio FROM Productos";
            using (SqlConnection cn = new SqlConnection(textconexion))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand(query, cn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lstResultP.Add(new Producto()
                    {
                        ProductoID = (int)reader["ProductoID"],
                        NombreProducto = (string)reader["NombreProducto"],
                        CodigoDeBarras = (string)reader["CodigoDeBarras"],
                        Precio = (float)reader["Precio"]



                    });
                }
                reader.Close();
                cn.Close();
            }
            return lstResultP;

        }
        internal ObservableCollection<Producto> GetProductos()
        {
            GestionInventarioContext conexion = new GestionInventarioContext();
            string textconexion = conexion.MiString;

            ObservableCollection<Producto> lstResult = new ObservableCollection<Producto>();
            string query = "SELECT P.*, PN.NombreProv, PN.AppPaternoProv, PN.AppMaternoProv FROM Productos P INNER JOIN Proveedores PN ON P.ProveedorID = PN.ProveedorID JOIN Productos PR ON P.ProductoID = PR.ProductoID";
            using (SqlConnection cn = new SqlConnection(textconexion))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand(query, cn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lstResult.Add(new Producto()
                    {
                        ProductoID = (int)reader["ProductoID"],
                        CodigoDeBarras = (string)reader["CodigoDeBarras"],
                        NombreProducto = (string)reader["NombreProducto"],
                        DescripcionProducto = (string)reader["DescripcionProducto"],
                        Costo = (float)reader["Costo"],
                        Precio = (float)reader["Precio"],
                        Impuesto = (float)reader["Impuesto"],
                        CantidadStock = (int)reader["CantidadStock"],
                        MinimoProducto = (int)reader["MinimoProducto"],
                        MaximoProducto = (int)reader["MaximoProducto"],
                        Marca = (string)reader["Marca"],
                        Categoria = (string)reader["Categoria"],
                        Ubicacion = (string)reader["Ubicacion"],
                        Factura = (string)reader["Factura"],
                        ActivoSiNo = (string)reader["ActivoSiNo"],
                        ProveedorID = (int)reader["ProveedorID"],
                        DescuentoProduc = (float)reader["DescuentoProduc"],
                        PiezaDescuento = (int)reader["PiezaDescuento"],
                        Proveedor = new Proveedor
                        {
                            NombreProv = (string)reader["NombreProv"],
                            AppPaternoProv = (string)reader["AppPaternoProv"],
                            AppMaternoProv = (string)reader["AppMaternoProv"]
                        }

                    });
                }
                reader.Close();
                cn.Close();
            }
            return lstResult;

        }
        internal void AddProductos(Producto produc)
        {
            GestionInventarioContext conexion = new GestionInventarioContext();
            string textconexion = conexion.MiString;
            if (nuevo)
            {
                // Definir la consulta SQL de inserción
                string sql = "INSERT INTO Productos (CodigoDeBarras, NombreProducto, DescripcionProducto, Costo, " +
                    "Precio, Impuesto, CantidadStock, MinimoProducto, MaximoProducto, Marca, Categoria, " +
                    "Ubicacion, Factura, ActivoSiNo, ProveedorID, DescuentoProduc, PiezaDescuento)"

                             + "VALUES (@CodigoDeBarras, @NombreProducto, @DescripcionProducto, @Costo, @Precio, " +
                             "@Impuesto, @CantidadStock, @MinimoProducto, @MaximoProducto, @Marca, @Categoria, " +
                             "@Ubicacion, @Factura, @ActivoSiNo, @ProveedorID, @DescuentoProduc, @PiezaDescuento)";

                string Factura = produc.Factura ?? "";
                float Impuesto = produc.Impuesto;
                string Marca = produc.Marca ?? "";
                string Ubicacion = produc.Ubicacion ?? "";
                string ActivoSiNo = produc.ActivoSiNo ?? "";
                int ProveedorID = produc.ProveedorID -1;
                float DescuentoProduc = produc.DescuentoProduc;
                int PiezaDescuento = produc.PiezaDescuento;


                // Establecer la conexión a la base de datos
                using (SqlConnection con = new SqlConnection(textconexion))
                {
                    // Crear un objeto SqlCommand para ejecutar la consulta SQL
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        // Especificar el tipo de comando como texto
                        cmd.CommandType = CommandType.Text;

                        // Configurar los parámetros de la consulta SQL
                        cmd.Parameters.AddWithValue("@CodigoDeBarras", produc.CodigoDeBarras);
                        cmd.Parameters.AddWithValue("@NombreProducto", produc.NombreProducto);
                        cmd.Parameters.AddWithValue("@DescripcionProducto", produc.DescripcionProducto);
                        cmd.Parameters.AddWithValue("@Costo", produc.Costo);
                        cmd.Parameters.AddWithValue("@Precio", produc.Precio);
                        cmd.Parameters.AddWithValue("@CantidadStock", produc.CantidadStock);
                        cmd.Parameters.AddWithValue("@MinimoProducto", produc.MinimoProducto);
                        cmd.Parameters.AddWithValue("@MaximoProducto", produc.MaximoProducto);
                        cmd.Parameters.AddWithValue("@Categoria", produc.Categoria);
                        cmd.Parameters.AddWithValue("@Impuesto", Impuesto);
                        cmd.Parameters.AddWithValue("@Marca", Marca);
                        cmd.Parameters.AddWithValue("@Ubicacion", Ubicacion);
                        cmd.Parameters.AddWithValue("@Factura", Factura);
                        cmd.Parameters.AddWithValue("@ActivoSiNo", ActivoSiNo);
                        cmd.Parameters.AddWithValue("@ProveedorID", ProveedorID);
                        cmd.Parameters.AddWithValue("@DescuentoProduc", DescuentoProduc);
                        cmd.Parameters.AddWithValue("@PiezaDescuento", PiezaDescuento);

                        // Abrir la conexión a la base de datos
                        con.Open();

                        try
                        {
                            // Ejecutar la consulta SQL y obtener el número de filas afectadas
                            int i = cmd.ExecuteNonQuery();

                            // Verificar si se insertó al menos una fila
                            if (i > 0)

                                System.Windows.MessageBox.Show("Registro ingresado correctamente !");

                        }
                        catch (Exception ex)
                        {
                            // Mostrar un mensaje en caso de error
                            System.Windows.MessageBox.Show("Error: " + ex.ToString());
                        }
                    }
                }
            }
        }
        internal void UpdateProductos(Producto produc)
        {
            GestionInventarioContext conexion = new GestionInventarioContext();
            string textconexion = conexion.MiString;
            // Definir la consulta SQL de actualización
            string sql = "UPDATE Productos SET CodigoDeBarras = @CodigoDeBarras, NombreProducto = @NombreProducto, DescripcionProducto = @DescripcionProducto, Costo = @Costo, Precio = @Precio, Impuesto = @Impuesto, " +
                "CantidadStock = @CantidadStock, MinimoProducto = @MinimoProducto, MaximoProducto = @MaximoProducto, Marca = @Marca, " +
                "Categoria = @Categoria, Ubicacion = @Ubicacion, Factura = @Factura, ActivoSiNo = @ActivoSiNo, DescuentoProduc = @DescuentoProduc, PiezaDescuento = @PiezaDescuento, ProveedorID =@ProveedorID WHERE ProductoID = @ProductoID";

            string Marca = produc.Marca ?? "";
            float Impuesto = produc.Impuesto;
            string Ubicacion = produc.Ubicacion ?? "";
            string Factura = produc.Factura ?? "";
            string ActivoSiNo = produc.ActivoSiNo ?? "";
            int ProveedorID = produc.ProveedorID;
            float DescuentoProduc = produc.DescuentoProduc;
            int PiezaDescuento = produc.PiezaDescuento;



            // Establecer la conexión a la base de datos
            using (SqlConnection con = new SqlConnection(textconexion))
            {
                // Crear un objeto SqlCommand para ejecutar la consulta SQL
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    // Especificar el tipo de comando como texto
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue("@ProductoID", produc.ProductoID);
                    cmd.Parameters.AddWithValue("@CodigoDeBarras", produc.CodigoDeBarras);
                    cmd.Parameters.AddWithValue("@NombreProducto", produc.NombreProducto);
                    cmd.Parameters.AddWithValue("@DescripcionProducto", produc.DescripcionProducto);
                    cmd.Parameters.AddWithValue("@Costo", produc.Costo);
                    cmd.Parameters.AddWithValue("@Precio", produc.Precio);
                    cmd.Parameters.AddWithValue("@CantidadStock", produc.CantidadStock);
                    cmd.Parameters.AddWithValue("@MinimoProducto", produc.MinimoProducto);
                    cmd.Parameters.AddWithValue("@MaximoProducto", produc.MaximoProducto);
                    cmd.Parameters.AddWithValue("@Categoria", produc.Categoria);
                    cmd.Parameters.AddWithValue("@Impuesto", Impuesto);
                    cmd.Parameters.AddWithValue("@Marca", Marca);
                    cmd.Parameters.AddWithValue("@Ubicacion", Ubicacion);
                    cmd.Parameters.AddWithValue("@Factura", Factura);
                    cmd.Parameters.AddWithValue("@ActivoSiNo", ActivoSiNo);
                    cmd.Parameters.AddWithValue("@ProveedorID", ProveedorID);
                    cmd.Parameters.AddWithValue("@DescuentoProduc", DescuentoProduc);
                    cmd.Parameters.AddWithValue("@PiezaDescuento", PiezaDescuento);

                    // Abrir la conexión a la base de datos
                    con.Open();

                    try
                    {
                        // Ejecutar la consulta SQL y obtener el número de filas afectadas
                        int filasActualizadas = cmd.ExecuteNonQuery();

                        if (filasActualizadas > 0)
                        {
                            System.Windows.MessageBox.Show("Registro actualizado correctamente.");
                        }
                        else
                        {
                            System.Windows.MessageBox.Show("No se encontró ningún registro con el ID especificado.");
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Windows.MessageBox.Show("Error: " + ex.ToString());
                    }
                }
            }
        }
        internal void DeleteProducto(Producto produc)
        {
            // Preguntar al usuario si está seguro de eliminar el registro
            MessageBoxResult result = System.Windows.MessageBox.Show("¿Está seguro de que desea eliminar este producto?", "Confirmar eliminación", MessageBoxButton.YesNo, MessageBoxImage.Question);

            // Verificar la respuesta del usuario
            if (result == MessageBoxResult.Yes)
            {
                GestionInventarioContext conexion = new GestionInventarioContext();
                string textconexion = conexion.MiString;

                // Definir la consulta SQL de eliminación
                string sql = "DELETE FROM Productos WHERE ProductoID = @ProductoID";

                using (SqlConnection con = new SqlConnection(textconexion))
                {
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.CommandType = CommandType.Text;

                        // Configurar el parámetro para el ID a eliminar
                        cmd.Parameters.AddWithValue("@ProductoID", produc.ProductoID);

                        con.Open();

                        try
                        {
                            int rowsAffected = cmd.ExecuteNonQuery();
                            if (rowsAffected > 0)
                                System.Windows.MessageBox.Show("Registro eliminado correctamente !");
                            else
                                System.Windows.MessageBox.Show("No se encontró un registro con el ID proporcionado.");
                        }
                        catch (Exception ex)
                        {
                            System.Windows.MessageBox.Show("Error: " + ex.ToString());
                        }
                    }
                }
            }
            else
            {
                // El usuario ha cancelado la operación
                System.Windows.MessageBox.Show("Operación de eliminación cancelada por el usuario.", "Cancelado", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        // CLIENTE --------------------------------------------------------------------------------------------
        internal ObservableCollection<Cliente> GetCliN()
        {
            GestionInventarioContext conexion = new GestionInventarioContext();
            string textconexion = conexion.MiString;

            ObservableCollection<Cliente> lstResult = new ObservableCollection<Cliente>();

            // Modifica la consulta para excluir el cliente con ClienteID igual a -1
            string query = "SELECT ClienteID, NombreCliente, AppPaternoCliente, AppMaternoCliente FROM Clientes WHERE ClienteID != -1";

            using (SqlConnection cn = new SqlConnection(textconexion))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand(query, cn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    // Combina los campos NombreCliente, AppPaternoCliente y AppMaternoCliente en uno solo
                    string nombreCompleto = $"{(string)reader["NombreCliente"]} {(string)reader["AppPaternoCliente"]} {(string)reader["AppMaternoCliente"]}";

                    lstResult.Add(new Cliente()
                    {
                        ClienteID = (int)reader["ClienteID"],
                        NombreCliente = nombreCompleto,
                        AppPaternoCliente = (string)reader["AppPaternoCliente"],
                        AppMaternoCliente = (string)reader["AppMaternoCliente"],
                    });
                }

                reader.Close();
                cn.Close();
            }

            return lstResult;
        }
        internal ObservableCollection<Cliente> GetClientes()
        {
            GestionInventarioContext conexion = new GestionInventarioContext();
            string textconexion = conexion.MiString;

            ObservableCollection<Cliente> lstResult = new ObservableCollection<Cliente>();
            string query = "SELECT * FROM Clientes";
            using (SqlConnection cn = new SqlConnection(textconexion))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand(query, cn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lstResult.Add(new Cliente()
                    {
                        ClienteID = (int)reader["ClienteID"],
                        NombreCliente = (string)reader["NombreCliente"],
                        AppPaternoCliente = (string)reader["AppPaternoCliente"],
                        AppMaternoCliente = (string)reader["AppMaternoCliente"],
                        TelefonoCliente = (Int64)reader["TelefonoCliente"],
                        Telefono2Cliente = (Int64)reader["Telefono2Cliente"],
                        CorreoCliente = (string)reader["CorreoCliente"],
                        CalleCliente = (string)reader["CalleCliente"],
                        NumeroExCliente = (int)reader["NumeroExCliente"],
                        NumeroInCliente = (int)reader["NumeroInCliente"],
                        ColoniaCliente = (string)reader["ColoniaCliente"],
                        CPCliente = (int)reader["CPCliente"],
                        PaisCliente = (string)reader["PaisCliente"],
                        EstadoCliente = (string)reader["EstadoCliente"],
                        MunicipioCliente = (string)reader["MunicipioCliente"],
                        SexoCliente = (string)reader["SexoCliente"],
                        TipoCliente = (string)reader["TipoCliente"],
                        // Datos fiscales del cliente
                        RFCFCliente = (string)reader["RFCFCliente"],
                        AliasFCliente = (string)reader["AliasFCliente"],
                        NumExFCliente = (int)reader["NumExFCliente"],
                        CPFCliente = (int)reader["CPFCliente"],
                        MunicipioFCliente = (string)reader["MunicipioFCliente"],
                        LocalidadFCliiente = (string)reader["LocalidadFCliiente"],
                        NumCuentaFCliente = (string)reader["NumCuentaFCliente"],
                        RegimenFCliente = (string)reader["RegimenFCliente"],
                        RazonSFCliente = (string)reader["RazonSFCliente"],
                        CalleFCliente = (string)reader["CalleFCliente"],
                        NumInFCliente = (int)reader["NumInFCliente"],
                        EstadoFCliente = (string)reader["EstadoFCliente"],
                        ColoniaFCliente = (string)reader["ColoniaFCliente"],
                        ReferenciaFCliente = (string)reader["ReferenciaFCliente"],
                        PaisFCliente = (string)reader["PaisFCliente"],
                        CDFIFCliente = (string)reader["CDFIFCliente"]

                    });
                }
                reader.Close();
                cn.Close();
            }
            return lstResult;

        }
        private bool nuevoCliente = true;
        internal void Add(Cliente datoC)
        {
            GestionInventarioContext conexion = new GestionInventarioContext();
            string textconexion = conexion.MiString;
            if (nuevo)
            {
                // Definir la consulta SQL de inserción
                string sql = "INSERT INTO Clientes (NombreCliente, AppPaternoCliente, AppMaternoCliente, TelefonoCliente, Telefono2Cliente, CorreoCliente, CalleCliente, NumeroExCliente, NumeroInCliente, ColoniaCliente, CPCliente, PaisCliente, EstadoCliente, MunicipioCliente, SexoCliente, TipoCliente, RFCFCliente, AliasFCliente, NumExFCliente, CPFCliente, MunicipioFCliente, LocalidadFCliiente, NumCuentaFCliente, RegimenFCliente, RazonSFCliente, CalleFCliente, NumInFCliente, EstadoFCliente, ColoniaFCliente, ReferenciaFCliente, PaisFCliente, CDFIFCliente)"
                    + "VALUES (@NombreCliente, @AppPaternoCliente, @AppMaternoCliente, @TelefonoCliente, @Telefono2Cliente, @CorreoCliente, @CalleCliente, @NumeroExCliente, @NumeroInCliente, @ColoniaCliente, @CPCliente, @PaisCliente, @EstadoCliente, @MunicipioCliente, @SexoCliente, @TipoCliente, @RFCFCliente, @AliasFCliente, @NumExFCliente, @CPFCliente, @MunicipioFCliente, @LocalidadFCliiente, @NumCuentaFCliente, @RegimenFCliente, @RazonSFCliente, @CalleFCliente, @NumInFCliente, @EstadoFCliente, @ColoniaFCliente, @ReferenciaFCliente, @PaisFCliente, @CDFIFCliente)";

                string AppPaternoCliente = datoC.AppPaternoCliente ?? "";
                string AppMaternoCliente = datoC.AppMaternoCliente ?? "";
                long Telefono2Cliente = datoC.Telefono2Cliente;
                string CalleCliente = datoC.CalleCliente ?? "";
                int NumeroExCliente = datoC.NumeroExCliente;
                int NumeroInCliente = datoC.NumeroInCliente;
                string ColoniaCliente = datoC.ColoniaCliente ?? "";
                int CPCliente = datoC.CPCliente;
                string PaisCliente = datoC.PaisCliente ?? "";
                string EstadoCliente = datoC.EstadoCliente ?? "";
                string MunicipioCliente = datoC.MunicipioCliente ?? "";
                string SexoCliente = datoC.SexoCliente ?? "";
                string TipoCliente = datoC.TipoCliente ?? "";
                string RFCFCliente = datoC.RFCFCliente ?? "";
                string AliasFCliente = datoC.AliasFCliente ?? "";
                int NumExFCliente = datoC.NumExFCliente;
                int CPFCliente = datoC.CPFCliente;
                string MunicipioFCliente = datoC.MunicipioFCliente ?? "";
                string LocalidadFCliiente = datoC.LocalidadFCliiente ?? "";
                string NumCuentaFCliente = datoC.NumCuentaFCliente ?? "";
                string RegimenFCliente = datoC.RegimenFCliente ?? "";
                string RazonSFCliente = datoC.RazonSFCliente ?? "";
                string CalleFCliente = datoC.CalleFCliente ?? "";
                int NumInFCliente = datoC.NumInFCliente;
                string EstadoFCliente = datoC.EstadoFCliente ?? "";
                string ColoniaFCliente = datoC.ColoniaFCliente ?? "";
                string ReferenciaFCliente = datoC.ReferenciaFCliente ?? "";
                string PaisFCliente = datoC.PaisFCliente ?? "";
                string CDFIFCliente = datoC.CDFIFCliente ?? "";


                // Establecer la conexión a la base de datos
                using (SqlConnection con = new SqlConnection(textconexion))
                {
                    // Crear un objeto SqlCommand para ejecutar la consulta SQL
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        // Especificar el tipo de comando como texto
                        cmd.CommandType = CommandType.Text;

                        // Configurar los parámetros de la consulta SQL
                        cmd.Parameters.AddWithValue("@NombreCliente", datoC.NombreCliente);
                        cmd.Parameters.AddWithValue("@AppPaternoCliente", AppPaternoCliente);
                        cmd.Parameters.AddWithValue("@AppMaternoCliente", AppMaternoCliente);
                        cmd.Parameters.AddWithValue("@TelefonoCliente", datoC.TelefonoCliente);
                        cmd.Parameters.AddWithValue("@Telefono2Cliente", Telefono2Cliente);
                        cmd.Parameters.AddWithValue("@CorreoCliente", datoC.CorreoCliente);
                        cmd.Parameters.AddWithValue("@CalleCliente", CalleCliente);
                        cmd.Parameters.AddWithValue("@NumeroExCliente", NumeroExCliente);
                        cmd.Parameters.AddWithValue("@NumeroInCliente", NumeroInCliente);
                        cmd.Parameters.AddWithValue("@ColoniaCliente", ColoniaCliente);
                        cmd.Parameters.AddWithValue("@CPCliente", CPCliente);
                        cmd.Parameters.AddWithValue("@PaisCliente", PaisCliente);
                        cmd.Parameters.AddWithValue("@EstadoCliente", EstadoCliente);
                        cmd.Parameters.AddWithValue("@MunicipioCliente", MunicipioCliente);
                        cmd.Parameters.AddWithValue("@SexoCliente", SexoCliente);
                        cmd.Parameters.AddWithValue("@TipoCliente", TipoCliente);
                        cmd.Parameters.AddWithValue("@RFCFCliente", RFCFCliente);
                        cmd.Parameters.AddWithValue("@AliasFCliente", AliasFCliente);
                        cmd.Parameters.AddWithValue("@NumExFCliente", NumExFCliente);
                        cmd.Parameters.AddWithValue("@CPFCliente", CPFCliente);
                        cmd.Parameters.AddWithValue("@MunicipioFCliente", MunicipioFCliente);
                        cmd.Parameters.AddWithValue("@LocalidadFCliiente", LocalidadFCliiente);
                        cmd.Parameters.AddWithValue("@NumCuentaFCliente", NumCuentaFCliente);
                        cmd.Parameters.AddWithValue("@RegimenFCliente", RegimenFCliente);
                        cmd.Parameters.AddWithValue("@RazonSFCliente", RazonSFCliente);
                        cmd.Parameters.AddWithValue("@CalleFCliente", CalleFCliente);
                        cmd.Parameters.AddWithValue("@NumInFCliente", NumInFCliente);
                        cmd.Parameters.AddWithValue("@EstadoFCliente", EstadoFCliente);
                        cmd.Parameters.AddWithValue("@ColoniaFCliente", ColoniaFCliente);
                        cmd.Parameters.AddWithValue("@ReferenciaFCliente", ReferenciaFCliente);
                        cmd.Parameters.AddWithValue("@PaisFCliente", PaisFCliente);
                        cmd.Parameters.AddWithValue("@CDFIFCliente", CDFIFCliente);


                        // Abrir la conexión a la base de datos
                        con.Open();

                        try
                        {
                            // Ejecutar la consulta SQL y obtener el número de filas afectadas
                            int i = cmd.ExecuteNonQuery();

                            // Verificar si se insertó al menos una fila
                            if (i > 0)

                                System.Windows.MessageBox.Show("Registro ingresado correctamente !");

                        }
                        catch (Exception ex)
                        {
                            // Mostrar un mensaje en caso de error
                            System.Windows.MessageBox.Show("Error: " + ex.ToString());
                        }
                    }
                }
            }
        }
        internal void InsertarClienteInvisibleEnBaseDeDatos(Cliente datoC)
        {
            GestionInventarioContext conexion = new GestionInventarioContext();
            string textconexion = conexion.MiString;

            using (SqlConnection con = new SqlConnection(textconexion))
            {
                con.Open();

                // Habilitar la inserción de valores explícitos en la columna de identidad
                using (SqlCommand enableIdentityInsertCmd = new SqlCommand("SET IDENTITY_INSERT dbo.Clientes ON", con))
                {
                    enableIdentityInsertCmd.ExecuteNonQuery();
                }

                // Insertar el cliente invisible
                using (SqlCommand cmd = new SqlCommand("INSERT INTO Clientes (ClienteID, NombreCliente, AppPaternoCliente, AppMaternoCliente, TelefonoCliente, Telefono2Cliente, CorreoCliente, CalleCliente, NumeroExCliente, NumeroInCliente, ColoniaCliente, CPCliente, PaisCliente, EstadoCliente, MunicipioCliente, SexoCliente, TipoCliente, RFCFCliente, AliasFCliente, NumExFCliente, CPFCliente, MunicipioFCliente, LocalidadFCliiente, NumCuentaFCliente, RegimenFCliente, RazonSFCliente, CalleFCliente, NumInFCliente, EstadoFCliente, ColoniaFCliente, ReferenciaFCliente, PaisFCliente, CDFIFCliente)"
                    + "VALUES (@ClienteID, @NombreCliente, @AppPaternoCliente, @AppMaternoCliente, @TelefonoCliente, @Telefono2Cliente, @CorreoCliente, @CalleCliente, @NumeroExCliente, @NumeroInCliente, @ColoniaCliente, @CPCliente, @PaisCliente, @EstadoCliente, @MunicipioCliente, @SexoCliente, @TipoCliente, @RFCFCliente, @AliasFCliente, @NumExFCliente, @CPFCliente, @MunicipioFCliente, @LocalidadFCliiente, @NumCuentaFCliente, @RegimenFCliente, @RazonSFCliente, @CalleFCliente, @NumInFCliente, @EstadoFCliente, @ColoniaFCliente, @ReferenciaFCliente, @PaisFCliente, @CDFIFCliente)", con))
                {
                    cmd.Parameters.AddWithValue("@ClienteID", datoC.ClienteID);
                    cmd.Parameters.AddWithValue("@NombreCliente", datoC.NombreCliente);
                    cmd.Parameters.AddWithValue("@AppPaternoCliente", datoC.AppPaternoCliente);
                    cmd.Parameters.AddWithValue("@AppMaternoCliente", datoC.AppMaternoCliente);
                    cmd.Parameters.AddWithValue("@TelefonoCliente", datoC.TelefonoCliente);
                    cmd.Parameters.AddWithValue("@Telefono2Cliente", datoC.Telefono2Cliente);
                    cmd.Parameters.AddWithValue("@CorreoCliente", datoC.CorreoCliente);
                    cmd.Parameters.AddWithValue("@CalleCliente", datoC.CalleCliente);
                    cmd.Parameters.AddWithValue("@NumeroExCliente", datoC.NumeroExCliente);
                    cmd.Parameters.AddWithValue("@NumeroInCliente", datoC.NumeroInCliente);
                    cmd.Parameters.AddWithValue("@ColoniaCliente", datoC.ColoniaCliente);
                    cmd.Parameters.AddWithValue("@CPCliente", datoC.CPCliente);
                    cmd.Parameters.AddWithValue("@PaisCliente", datoC.PaisCliente);
                    cmd.Parameters.AddWithValue("@EstadoCliente", datoC.EstadoCliente);
                    cmd.Parameters.AddWithValue("@MunicipioCliente", datoC.MunicipioCliente);
                    cmd.Parameters.AddWithValue("@SexoCliente", datoC.SexoCliente);
                    cmd.Parameters.AddWithValue("@TipoCliente", datoC.TipoCliente);
                    cmd.Parameters.AddWithValue("@RFCFCliente", datoC.RFCFCliente);
                    cmd.Parameters.AddWithValue("@AliasFCliente", datoC.AliasFCliente);
                    cmd.Parameters.AddWithValue("@NumExFCliente", datoC.NumExFCliente);
                    cmd.Parameters.AddWithValue("@CPFCliente", datoC.CPFCliente);
                    cmd.Parameters.AddWithValue("@MunicipioFCliente", datoC.MunicipioFCliente);
                    cmd.Parameters.AddWithValue("@LocalidadFCliiente", datoC.LocalidadFCliiente);
                    cmd.Parameters.AddWithValue("@NumCuentaFCliente", datoC.NumCuentaFCliente);
                    cmd.Parameters.AddWithValue("@RegimenFCliente", datoC.RegimenFCliente);
                    cmd.Parameters.AddWithValue("@RazonSFCliente", datoC.RazonSFCliente);
                    cmd.Parameters.AddWithValue("@CalleFCliente", datoC.CalleFCliente);
                    cmd.Parameters.AddWithValue("@NumInFCliente", datoC.NumInFCliente);
                    cmd.Parameters.AddWithValue("@EstadoFCliente", datoC.EstadoFCliente);
                    cmd.Parameters.AddWithValue("@ColoniaFCliente", datoC.ColoniaFCliente);
                    cmd.Parameters.AddWithValue("@ReferenciaFCliente", datoC.ReferenciaFCliente);
                    cmd.Parameters.AddWithValue("@PaisFCliente", datoC.PaisFCliente);
                    cmd.Parameters.AddWithValue("@CDFIFCliente", datoC.CDFIFCliente);
                    // Agrega otros parámetros según sea necesario

                    cmd.ExecuteNonQuery();
                }

                // Deshabilitar la inserción de valores explícitos en la columna de identidad
                using (SqlCommand disableIdentityInsertCmd = new SqlCommand("SET IDENTITY_INSERT dbo.Clientes OFF", con))
                {
                    disableIdentityInsertCmd.ExecuteNonQuery();
                }
            }
        }
        internal void Edit(Cliente datoC)
        {
            GestionInventarioContext conexion = new GestionInventarioContext();
            string textconexion = conexion.MiString;
            // Definir la consulta SQL de actualización
            string sql = "UPDATE Clientes SET NombreCliente = @NombreCliente,   AppPaternoCliente = @AppPaternoCliente,  AppMaternoCliente = @AppMaternoCliente, TelefonoCliente = @TelefonoCliente, Telefono2Cliente = @Telefono2Cliente,  CorreoCliente = @CorreoCliente,  CalleCliente = @CalleCliente,  NumeroExCliente = @NumeroExCliente,  NumeroInCliente = @NumeroInCliente,  ColoniaCliente = @ColoniaCliente, CPCliente = @CPCliente, PaisCliente = @PaisCliente, EstadoCliente = @EstadoCliente, MunicipioCliente = @MunicipioCliente, SexoCliente = @SexoCliente,  TipoCliente = @TipoCliente,   RFCFCliente = @RFCFCliente,  AliasFCliente = @AliasFCliente,  NumExFCliente = @NumExFCliente, CPFCliente = @CPFCliente,  MunicipioFCliente = @MunicipioFCliente,   LocalidadFCliiente = @LocalidadFCliiente,   NumCuentaFCliente = @NumCuentaFCliente,  RegimenFCliente = @RegimenFCliente,   RazonSFCliente = @RazonSFCliente,  CalleFCliente = @CalleFCliente,  NumInFCliente = @NumInFCliente,   EstadoFCliente = @EstadoFCliente,  ColoniaFCliente = @ColoniaFCliente,  ReferenciaFCliente = @ReferenciaFCliente,   PaisFCliente = @PaisFCliente, CDFIFCliente = @CDFIFCliente WHERE ClienteID = @ClienteID;";

            string AppPaternoCliente = datoC.AppPaternoCliente ?? "";
            string AppMaternoCliente = datoC.AppMaternoCliente ?? "";
            long Telefono2Cliente = datoC.Telefono2Cliente;
            string CalleCliente = datoC.CalleCliente ?? "";
            int NumeroExCliente = datoC.NumeroExCliente;
            int NumeroInCliente = datoC.NumeroInCliente;
            string ColoniaCliente = datoC.ColoniaCliente ?? "";
            int CPCliente = datoC.CPCliente;
            string PaisCliente = datoC.PaisCliente ?? "";
            string EstadoCliente = datoC.EstadoCliente ?? "";
            string MunicipioCliente = datoC.MunicipioCliente ?? "";
            string SexoCliente = datoC.SexoCliente ?? "";
            string TipoCliente = datoC.TipoCliente ?? "";
            string RFCFCliente = datoC.RFCFCliente ?? "";
            string AliasFCliente = datoC.AliasFCliente ?? "";
            int NumExFCliente = datoC.NumExFCliente;
            int CPFCliente = datoC.CPFCliente;
            string MunicipioFCliente = datoC.MunicipioFCliente ?? "";
            string LocalidadFCliiente = datoC.LocalidadFCliiente ?? "";
            string NumCuentaFCliente = datoC.NumCuentaFCliente ?? "";
            string RegimenFCliente = datoC.RegimenFCliente ?? "";
            string RazonSFCliente = datoC.RazonSFCliente ?? "";
            string CalleFCliente = datoC.CalleFCliente ?? "";
            int NumInFCliente = datoC.NumInFCliente;
            string EstadoFCliente = datoC.EstadoFCliente ?? "";
            string ColoniaFCliente = datoC.ColoniaFCliente ?? "";
            string ReferenciaFCliente = datoC.ReferenciaFCliente ?? "";
            string PaisFCliente = datoC.PaisFCliente ?? "";
            string CDFIFCliente = datoC.CDFIFCliente ?? "";




            // Establecer la conexión a la base de datos
            using (SqlConnection con = new SqlConnection(textconexion))
            {
                // Crear un objeto SqlCommand para ejecutar la consulta SQL
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    // Especificar el tipo de comando como texto
                    cmd.CommandType = CommandType.Text;
                    // Configurar los parámetros de la consulta SQL
                    cmd.Parameters.AddWithValue("@ClienteID", datoC.ClienteID);
                    cmd.Parameters.AddWithValue("@NombreCliente", datoC.NombreCliente);
                    cmd.Parameters.AddWithValue("@AppPaternoCliente", AppPaternoCliente);
                    cmd.Parameters.AddWithValue("@AppMaternoCliente", AppMaternoCliente);
                    cmd.Parameters.AddWithValue("@TelefonoCliente", datoC.TelefonoCliente);
                    cmd.Parameters.AddWithValue("@Telefono2Cliente", Telefono2Cliente);
                    cmd.Parameters.AddWithValue("@CorreoCliente", datoC.CorreoCliente);
                    cmd.Parameters.AddWithValue("@CalleCliente", CalleCliente);
                    cmd.Parameters.AddWithValue("@NumeroExCliente", NumeroExCliente);
                    cmd.Parameters.AddWithValue("@NumeroInCliente", NumeroInCliente);
                    cmd.Parameters.AddWithValue("@ColoniaCliente", ColoniaCliente);
                    cmd.Parameters.AddWithValue("@CPCliente", CPCliente);
                    cmd.Parameters.AddWithValue("@PaisCliente", PaisCliente);
                    cmd.Parameters.AddWithValue("@EstadoCliente", EstadoCliente);
                    cmd.Parameters.AddWithValue("@MunicipioCliente", MunicipioCliente);
                    cmd.Parameters.AddWithValue("@SexoCliente", SexoCliente);
                    cmd.Parameters.AddWithValue("@TipoCliente", TipoCliente);
                    cmd.Parameters.AddWithValue("@RFCFCliente", RFCFCliente);
                    cmd.Parameters.AddWithValue("@AliasFCliente", AliasFCliente);
                    cmd.Parameters.AddWithValue("@NumExFCliente", NumExFCliente);
                    cmd.Parameters.AddWithValue("@CPFCliente", CPFCliente);
                    cmd.Parameters.AddWithValue("@MunicipioFCliente", MunicipioFCliente);
                    cmd.Parameters.AddWithValue("@LocalidadFCliiente", LocalidadFCliiente);
                    cmd.Parameters.AddWithValue("@NumCuentaFCliente", NumCuentaFCliente);
                    cmd.Parameters.AddWithValue("@RegimenFCliente", RegimenFCliente);
                    cmd.Parameters.AddWithValue("@RazonSFCliente", RazonSFCliente);
                    cmd.Parameters.AddWithValue("@CalleFCliente", CalleFCliente);
                    cmd.Parameters.AddWithValue("@NumInFCliente", NumInFCliente);
                    cmd.Parameters.AddWithValue("@EstadoFCliente", EstadoFCliente);
                    cmd.Parameters.AddWithValue("@ColoniaFCliente", ColoniaFCliente);
                    cmd.Parameters.AddWithValue("@ReferenciaFCliente", ReferenciaFCliente);
                    cmd.Parameters.AddWithValue("@PaisFCliente", PaisFCliente);
                    cmd.Parameters.AddWithValue("@CDFIFCliente", CDFIFCliente);

                    // Abrir la conexión a la base de datos
                    con.Open();

                    try
                    {
                        // Ejecutar la consulta SQL y obtener el número de filas afectadas
                        int filasActualizadas = cmd.ExecuteNonQuery();

                        if (filasActualizadas > 0)
                        {
                            System.Windows.MessageBox.Show("Registro actualizado correctamente.");
                        }
                        else
                        {
                            System.Windows.MessageBox.Show("No se encontró ningún registro con el ID especificado.");
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Windows.MessageBox.Show("Error: " + ex.ToString());
                    }
                }
            }
        }
        internal void Delete(Cliente datoC)
        {
            // Preguntar al usuario si está seguro de eliminar el registro
            MessageBoxResult result = System.Windows.MessageBox.Show("¿Está seguro de que desea eliminar este cliente?", "Confirmar eliminación", MessageBoxButton.YesNo, MessageBoxImage.Question);

            // Verificar la respuesta del usuario
            if (result == MessageBoxResult.Yes)
            {
                GestionInventarioContext conexion = new GestionInventarioContext();
                string textconexion = conexion.MiString;

                // Definir la consulta SQL de eliminación
                string sql = "DELETE FROM Clientes WHERE ClienteID = @ClienteID";

                using (SqlConnection con = new SqlConnection(textconexion))
                {
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("@ClienteID", datoC.ClienteID);

                        con.Open();

                        try
                        {
                            int rowsAffected = cmd.ExecuteNonQuery();
                            if (rowsAffected > 0)
                                System.Windows.MessageBox.Show("Registro eliminado correctamente !");
                            else
                                System.Windows.MessageBox.Show("No se encontró un registro con el ID proporcionado.");
                        }
                        catch (Exception ex)
                        {
                            System.Windows.MessageBox.Show("Error: " + ex.ToString());
                        }
                    }
                }
            }
            else
            {
                // El usuario ha cancelado la operación
                System.Windows.MessageBox.Show("Operación de eliminación cancelada por el usuario.", "Cancelado", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        // VENTA ---------------------------------------------------------------------------------------------
        internal ObservableCollection<Venta> GetVenta()
        {
            GestionInventarioContext conexion = new GestionInventarioContext();
            string textconexion = conexion.MiString;

            ObservableCollection<Venta> lstResult = new ObservableCollection<Venta>();
            string query = "SELECT V.*, C.NombreCajero, C.AppPaternoCajero, C.AppMaternoCajero, CL.NombreCliente, CL.AppPaternoCliente, CL.AppMaternoCliente FROM Ventas \r\n  V JOIN Cajeros C ON V.CajeroID = C.CajeroID JOIN Clientes CL ON V.ClienteID = CL.ClienteID";
            using (SqlConnection cn = new SqlConnection(textconexion))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand(query, cn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lstResult.Add(new Venta()
                    {
                        VentasID = (int)reader["VentasID"],
                        // Aquí debes ajustar las propiedades según la estructura real de tu tabla Ventas
                        FechaYHora = (DateTime)reader["FechaYHora"],
                        Subtotal = (float)reader["Subtotal"],
                        DescuentoTotal = (float)reader["DescuentoTotal"],
                        PagoEfectivo = (float)reader["PagoEfectivo"],
                        Cambio = (float)reader["Cambio"],
                        TotalVenta = (float)reader["TotalVenta"],
                        NumFactura = (int)reader["NumFactura"],
                        ClienteID = (int)reader["ClienteID"],
                        CajeroID = (int)reader["CajeroID"],
                        Caja = (string)reader["Caja"],




                        // Añade  datos de la llave foranea Cliente
                        Cliente = new Cliente
                        {
                            NombreCliente = (string)reader["NombreCliente"],
                            AppPaternoCliente = (string)reader["AppPaternoCliente"],
                            AppMaternoCliente = (string)reader["AppMaternoCliente"]
                        },


                        // Añade  datos de la llave foranea Cajero
                        Cajero = new Cajero
                        {
                            NombreCajero = (string)reader["NombreCajero"],
                            AppPaternoCajero = (string)reader["AppPaternoCajero"],
                            AppMaternoCajero = (string)reader["AppMaternoCajero"]
                        }


                    });
                }
                reader.Close();
                cn.Close();
            }
            return lstResult;

        }
        private bool nuevaVenta = true;
        internal void AddVenta(Venta datoV)
        {
            GestionInventarioContext conexion = new GestionInventarioContext();
            string textconexion = conexion.MiString;
            if (nuevo)
            {
                // Definir la consulta SQL de inserción
                string sql = "INSERT INTO Ventas (FechaYHora, TotalVenta, NumFactura, ClienteID, CajeroID, Caja, Subtotal, DescuentoTotal, PagoEfectivo, Cambio, ReimpresionTicket, ImpresionTicket)"
                    + "VALUES (@FechaYHora, @TotalVenta, @NumFactura, @ClienteID, @CajeroID, @Caja, @Subtotal, @DescuentoTotal, @PagoEfectivo, @Cambio, @ReimpresionTicket, @ImpresionTicket)";


                // Establecer la conexión a la base de datos
                using (SqlConnection con = new SqlConnection(textconexion))
                {
                    // Crear un objeto SqlCommand para ejecutar la consulta SQL
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        // Especificar el tipo de comando como texto
                        cmd.CommandType = CommandType.Text;

                        // Ajusta estos valores con los que desees insertar desde el objeto Venta (datoV)

                        cmd.Parameters.AddWithValue("@FechaYHora", datoV.FechaYHora);
                        cmd.Parameters.AddWithValue("@TotalVenta", datoV.TotalVenta);
                        cmd.Parameters.AddWithValue("@NumFactura", datoV.NumFactura);
                        cmd.Parameters.AddWithValue("@ClienteID", datoV.ClienteID);
                        cmd.Parameters.AddWithValue("@CajeroID", datoV.CajeroID);
                        cmd.Parameters.AddWithValue("@Caja", datoV.Caja);
                        cmd.Parameters.AddWithValue("@Subtotal", datoV.Subtotal);
                        cmd.Parameters.AddWithValue("@DescuentoTotal", datoV.DescuentoTotal);
                        cmd.Parameters.AddWithValue("@PagoEfectivo", datoV.PagoEfectivo);
                        cmd.Parameters.AddWithValue("@Cambio", datoV.Cambio);
                        cmd.Parameters.AddWithValue("@ImpresionTicket", 1);

                        if (datoV.ReimpresionTicket == true)
                        {
                            cmd.Parameters.AddWithValue("@ReimpresionTicket", 1);
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@ReimpresionTicket", 0);
                        }

                        // Abrir la conexión a la base de datos
                        con.Open();

                        try
                        {
                            // Ejecutar la consulta SQL y obtener el número de filas afectadas
                            int i = cmd.ExecuteNonQuery();

                            // Verificar si se insertó al menos una fila
                            if (i > 0)

                                System.Windows.MessageBox.Show("Registro ingresado correctamente !");

                        }
                        catch (Exception ex)
                        {
                            // Mostrar un mensaje en caso de error
                            Debug.WriteLine("Error: " + ex.ToString());
                            System.Windows.MessageBox.Show("Error: " + ex.ToString());
                        }
                    }
                }
            }
        }
        internal void UpdateVenta(Venta datoV)
        {
            GestionInventarioContext conexion = new GestionInventarioContext();
            string textconexion = conexion.MiString;

            // Definir la consulta SQL de actualización
            string sql = "UPDATE Ventas SET FechaYHora = @FechaYHora, TotalVenta = @TotalVenta, ClienteID = @ClienteID, CajeroID = @CajeroID, Caja = @Caja, PagoEfectivo = @PagoEfectivo, Cambio = @Cambio WHERE VentasID = @VentasID";

            // Establecer la conexión a la base de datos
            using (SqlConnection con = new SqlConnection(textconexion))
            {
                // Crear un objeto SqlCommand para ejecutar la consulta SQL
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    // Especificar el tipo de comando como texto
                    cmd.CommandType = CommandType.Text;

                    // Ajusta estos valores con los que desees actualizar desde el objeto Venta (datoV)
                    cmd.Parameters.AddWithValue("@VentasID", datoV.VentasID);
                    cmd.Parameters.AddWithValue("@FechaYHora", datoV.FechaYHora);
                    cmd.Parameters.AddWithValue("@TotalVenta", datoV.TotalVenta);
                    cmd.Parameters.AddWithValue("@ClienteID", datoV.ClienteID);
                    cmd.Parameters.AddWithValue("@CajeroID", datoV.CajeroID);
                    cmd.Parameters.AddWithValue("@Caja", datoV.Caja);
                    cmd.Parameters.AddWithValue("@PagoEfectivo", datoV.PagoEfectivo);
                    cmd.Parameters.AddWithValue("@Cambio", datoV.Cambio);

                    // Abrir la conexión a la base de datos
                    con.Open();

                    try
                    {
                        // Ejecutar la consulta SQL y obtener el número de filas afectadas
                        int i = cmd.ExecuteNonQuery();

                        // Verificar si se actualizó al menos una fila
                        if (i > 0)
                            System.Windows.MessageBox.Show("Registro actualizado correctamente !");
                        else
                            System.Windows.MessageBox.Show("No se encontró el registro con el ID especificado.");

                    }
                    catch (Exception ex)
                    {
                        // Mostrar un mensaje en caso de error
                        Debug.WriteLine("Error: " + ex.ToString());
                        System.Windows.MessageBox.Show("Error: " + ex.ToString());
                    }
                }
            }
        }
        public Venta ObtenerVentaPorFechaYNumeroFactura(int numFactura)
        {
            Venta venta = null;

            GestionInventarioContext conexion = new GestionInventarioContext();
            string textConexion = conexion.MiString;

            // Definir la consulta SQL para obtener todos los campos de la venta por FechaYHora y NumFactura
            string sql = "SELECT * FROM Ventas WHERE NumFactura = @NumFactura";

            // Establecer la conexión a la base de datos
            using (SqlConnection con = new SqlConnection(textConexion))
            {
                // Crear un objeto SqlCommand para ejecutar la consulta SQL
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    // Especificar el tipo de comando como texto
                    cmd.CommandType = CommandType.Text;

                    // Ajustar estos valores con los que desees buscar
                    cmd.Parameters.AddWithValue("@NumFactura", numFactura);

                    // Abrir la conexión a la base de datos
                    con.Open();

                    try
                    {
                        // Ejecutar la consulta SQL y obtener un SqlDataReader para leer los resultados
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            // Verificar si hay resultados
                            if (reader.Read())
                            {
                                // Crear un objeto Venta y asignar valores desde el SqlDataReader
                                venta = new Venta
                                {
                                    VentasID = Convert.ToInt32(reader["VentasID"]),
                                    FechaYHora = Convert.ToDateTime(reader["FechaYHora"]),
                                    TotalVenta = (float)Convert.ToDecimal(reader["TotalVenta"]),
                                    NumFactura = Convert.ToInt32(reader["NumFactura"]),
                                    ClienteID = (int)reader["ClienteID"],
                                    CajeroID = (int)reader["CajeroID"],
                                    Caja = (string)reader["Caja"],
                                    // Otros campos según tu estructura de base de datos
                                };
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        // Manejar el error según tus necesidades
                        Console.WriteLine("Error al obtener la venta: " + ex.ToString());
                    }
                }
            }

            return venta;
        }


        internal ObservableCollection<Venta> GetVentasPorRangoFecha(DateTime? fechaInicio, DateTime fechaFin)
        {
            GestionInventarioContext conexion = new GestionInventarioContext();
            string textconexion = conexion.MiString;

            ObservableCollection<Venta> lstResult = new ObservableCollection<Venta>();

            string query = "SELECT V.*, C.NombreCajero, C.AppPaternoCajero, C.AppMaternoCajero, CL.NombreCliente, CL.AppPaternoCliente, CL.AppMaternoCliente FROM Ventas \r\n  V JOIN Cajeros C ON V.CajeroID = C.CajeroID JOIN Clientes CL ON V.ClienteID = CL.ClienteID WHERE CAST(V.FechaYHora AS DATE) BETWEEN @FechaInicio AND @FechaFin";

            using (SqlConnection cn = new SqlConnection(textconexion))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand(query, cn);

                // Agregar parámetros para el rango de fechas
                cmd.Parameters.AddWithValue("@FechaInicio", fechaInicio);
                cmd.Parameters.AddWithValue("@FechaFin", fechaFin);

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lstResult.Add(new Venta()
                    {
                        // Resto del código...


                        VentasID = (int)reader["VentasID"],
                        // Aquí debes ajustar las propiedades según la estructura real de tu tabla Ventas
                        FechaYHora = (DateTime)reader["FechaYHora"],
                        Subtotal = (float)reader["Subtotal"],
                        DescuentoTotal = (float)reader["DescuentoTotal"],
                        PagoEfectivo = (float)reader["PagoEfectivo"],
                        Cambio = (float)reader["Cambio"],
                        TotalVenta = (float)reader["TotalVenta"],
                        NumFactura = (int)reader["NumFactura"],
                        ClienteID = (int)reader["ClienteID"],
                        CajeroID = (int)reader["CajeroID"],
                        Caja = (string)reader["Caja"],




                        // Añade  datos de la llave foranea Cliente
                        Cliente = new Cliente
                        {
                            NombreCliente = (string)reader["NombreCliente"],
                            AppPaternoCliente = (string)reader["AppPaternoCliente"],
                            AppMaternoCliente = (string)reader["AppMaternoCliente"]
                        },


                        // Añade  datos de la llave foranea Cajero
                        Cajero = new Cajero
                        {
                            NombreCajero = (string)reader["NombreCajero"],
                            AppPaternoCajero = (string)reader["AppPaternoCajero"],
                            AppMaternoCajero = (string)reader["AppMaternoCajero"]
                        }


                        // Resto del código...
                    });
                }

                reader.Close();
                cn.Close();
            }

            return lstResult;
        }
















        // DETALLE VENTA  ------------------------------------------------------------------------------------
        internal void AddDetalleVenta(DetalleDeVenta detalle)
        {
            GestionInventarioContext conexion = new GestionInventarioContext();
            string textConexion = conexion.MiString;

            // Definir la consulta SQL de inserción
            string sql = "INSERT INTO DetalleDeVentas (productoID, VentasID, CantidadV, Importe, Descuento, ProductoEliminado)"
                       + "VALUES (@ProductoID, @VentasID, @CantidadV, @Importe, @Descuento, @ProductoEliminado)";

            // Establecer la conexión a la base de datos
            using (SqlConnection con = new SqlConnection(textConexion))
            {
                // Crear un objeto SqlCommand para ejecutar la consulta SQL
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    // Especificar el tipo de comando como texto
                    cmd.CommandType = CommandType.Text;

                    // Ajustar estos valores con los que desees insertar desde el objeto DetalleDeVenta (detalle)
                    cmd.Parameters.AddWithValue("@ProductoID", detalle.ProductoID);
                    cmd.Parameters.AddWithValue("@VentasID", detalle.VentasID);
                    cmd.Parameters.AddWithValue("@CantidadV", detalle.CantidadV);
                    cmd.Parameters.AddWithValue("@Importe", detalle.Importe);
                    cmd.Parameters.AddWithValue("@Descuento", detalle.Descuento);
                    if (detalle.ProductoEliminado == true)
                    {
                        cmd.Parameters.AddWithValue("@ProductoEliminado", 1);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@ProductoEliminado", 0);
                    }



                    // Abrir la conexión a la base de datos
                    con.Open();

                    try
                    {
                        // Ejecutar la consulta SQL y obtener el número de filas afectadas
                        int i = cmd.ExecuteNonQuery();

                        // Verificar si se insertó al menos una fila
                        if (i > 0)
                            System.Windows.MessageBox.Show("Detalle de venta ingresado correctamente !");
                    }
                    catch (Exception ex)
                    {
                        // Mostrar un mensaje en caso de error
                        Debug.WriteLine("Error: " + ex.ToString());
                        System.Windows.MessageBox.Show("Error: " + ex.ToString());

                    }
                }
            }
        }
        internal ObservableCollection<DetalleDeVenta> GetDetallesDeVentaByVentaId(Venta ventasId)
        {
            GestionInventarioContext conexion = new GestionInventarioContext();
            string textConexion = conexion.MiString;

            ObservableCollection<DetalleDeVenta> lstResult = new ObservableCollection<DetalleDeVenta>();

            // Ajusta la consulta SQL para incluir el JOIN con la tabla Productos
            string query = "SELECT D.*, P.CodigoDeBarras, P.NombreProducto, P.Precio, P.DescripcionProducto FROM DetalleDeVentas D " +
                           "JOIN Productos P ON D.ProductoID = P.ProductoID " +
                           "WHERE D.VentasID = @VentasID";

            using (SqlConnection cn = new SqlConnection(textConexion))
            {
                cn.Open();

                // Utiliza SqlCommand con parámetros para evitar posibles problemas de seguridad
                using (SqlCommand cmd = new SqlCommand(query, cn))
                {
                    cmd.Parameters.AddWithValue("@VentasID", ventasId.VentasID);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lstResult.Add(new DetalleDeVenta()
                            {
                                DetalleDeVentasID = (int)reader["DetalleDeVentasID"],
                                VentasID = (int)reader["VentasID"],
                                ProductoID = (int)reader["ProductoID"],
                                CantidadV = (int)reader["CantidadV"],
                                Importe = (float)reader["Importe"],
                                Descuento = (float)reader["Descuento"],
                                ProductoEliminado = (bool)reader["ProductoEliminado"],
                                // Propiedades de la tabla Productos
                                Producto = new Producto
                                {
                                    CodigoDeBarras = (string)reader["CodigoDeBarras"],
                                    NombreProducto = (string)reader["NombreProducto"],
                                    DescripcionProducto = (string)reader["DescripcionProducto"],
                                    Precio = (float)reader["Precio"]
                                }


                            });
                        }
                    }
                }

                cn.Close();
            }

            return lstResult;
        }

        // INICIOS DE SESION ---------------------------------------------------------------------------------
        public bool ValidarCredencialesGerente(string correoGerente, string contraseñaHashGerente)
        {
            GestionInventarioContext conexion = new GestionInventarioContext();
            string textConexion = conexion.MiString;

            if (correoGerente != null || contraseñaHashGerente != null)
            {
                using (SqlConnection connection = new SqlConnection(textConexion))
                {
                    connection.Open();

                    // Consulta SQL parametrizada para prevenir inyección SQL
                    string consulta = "SELECT COUNT(*) FROM Gerente WHERE Correo = @Correo AND Contrasena = @Contrasena";

                    using (SqlCommand command = new SqlCommand(consulta, connection))
                    {
                        // Agregar parámetros
                        command.Parameters.AddWithValue("@Correo", correoGerente);
                        command.Parameters.AddWithValue("@Contrasena", contraseñaHashGerente);

                        // Ejecutar la consulta y obtener el resultado
                        int resultado = (int)command.ExecuteScalar();

                        // Si el resultado es mayor que cero, las credenciales son válidas
                        return resultado > 0;
                    }
                }
            }
            else
            {
                return false;
            }
        }
        public bool ObtenerDetallesCajero(string usuarioCajero, string contraseñaCajero)
        {
            GestionInventarioContext conexion = new GestionInventarioContext();
            string textConexion = conexion.MiString;

            if (usuarioCajero != null && contraseñaCajero != null)
            {
                using (SqlConnection connection = new SqlConnection(textConexion))
                {
                    connection.Open();

                    // Consulta SQL parametrizada para prevenir inyección SQL
                    string consultaCredenciales = "SELECT COUNT(*) FROM Cajeros WHERE Usuario = @Usuario AND Contrasena = @Contrasena";

                    using (SqlCommand commandCredenciales = new SqlCommand(consultaCredenciales, connection))
                    {
                        // Agregar parámetros
                        commandCredenciales.Parameters.AddWithValue("@Usuario", usuarioCajero);
                        commandCredenciales.Parameters.AddWithValue("@Contrasena", contraseñaCajero);

                        // Ejecutar la consulta y obtener el resultado
                        int resultado = (int)commandCredenciales.ExecuteScalar();

                        // Si el resultado es mayor que cero, las credenciales son válidas
                        if (resultado > 0)
                        {
                            // Consulta para obtener detalles del cajero
                            string consultaDetalles = "SELECT * FROM Cajeros WHERE Usuario = @Usuario";

                            using (SqlCommand commandDetalles = new SqlCommand(consultaDetalles, connection))
                            {
                                // Agregar parámetro
                                commandDetalles.Parameters.AddWithValue("@Usuario", usuarioCajero);

                                // Leer los detalles del cajero
                                using (SqlDataReader reader = commandDetalles.ExecuteReader())
                                {
                                    if (reader.Read())
                                    {
                                        // Crear un objeto Cajero con los detalles
                                        Cajero cajero = new Cajero
                                        {
                                            // Ajustar estos campos según la estructura real de tu tabla Cajeros
                                            CajeroID = (int)reader["CajeroID"],
                                            NombreCajero = (string)reader["NombreCajero"],
                                            AppPaternoCajero = (string)reader["AppPaternoCajero"],
                                            AppMaternoCajero = (string)reader["AppMaternoCajero"],
                                            // Otros campos del cajero...
                                        };
                                        MovimientoDatos.DatosCajero = cajero;
                                        return true;
                                    }
                                }
                            }
                        }
                    }
                }
            }

            // Si las credenciales no son válidas o son nulas, o si ocurre algún error, devuelve null
            return false;
        }
        public bool ValidarCredencialesAdministrador(string correoAdmin, string contraseñaAdmin)
        {
            GestionInventarioContext conexion = new GestionInventarioContext();
            string textConexion = conexion.MiString;

            if (correoAdmin != null || contraseñaAdmin != null)
            {
                using (SqlConnection connection = new SqlConnection(textConexion))
                {
                    connection.Open();

                    // Consulta SQL parametrizada para prevenir inyección SQL
                    string consulta = "SELECT COUNT(*) FROM Administrador WHERE Correo = @Correo AND Contrasena = @Contrasena";

                    using (SqlCommand command = new SqlCommand(consulta, connection))
                    {
                        // Agregar parámetros
                        command.Parameters.AddWithValue("@Correo", correoAdmin);
                        command.Parameters.AddWithValue("@Contrasena", contraseñaAdmin);

                        // Ejecutar la consulta y obtener el resultado
                        int resultado = (int)command.ExecuteScalar();

                        // Si el resultado es mayor que cero, las credenciales son válidas
                        return resultado > 0;
                    }
                }
            }
            else
            {
                return false;
            }
        }

        // TICKET  ------------------------------------------------------------------------------------

        internal ObservableCollection<Ticket> GetTickets()
        {
            GestionInventarioContext conexion = new GestionInventarioContext();
            string textconexion = conexion.MiString;

            ObservableCollection<Ticket> lstResult = new ObservableCollection<Ticket>();
            string query = "SELECT * FROM Tickets";
            using (SqlConnection cn = new SqlConnection(textconexion))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand(query, cn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lstResult.Add(new Ticket()
                    {
                        TicketID = (int)reader["TicketID"],
                        FraseInicial = (string)reader["FraseInicial"],
                        NombreNegocio = (string)reader["NombreNegocio"],
                        DireccionNegocio = (string)reader["DireccionNegocio"],
                        FraseFinal = (string)reader["FraseFinal"]

                    });
                }
                reader.Close();
                cn.Close();
            }
            return lstResult;

        }
        internal void AddTicket(Ticket datoT)
        {
            GestionInventarioContext conexion = new GestionInventarioContext();
            string textconexion = conexion.MiString;

            // Verificar si ya existe un registro con el TicketID específico
            bool existeRegistro = TicketExists(1);

            // Definir la consulta SQL
            string sql;

            if (existeRegistro)
            {
                // Si ya existe un registro con el TicketID, realizar una actualización
                sql = "UPDATE Tickets SET FraseInicial = @FraseInicial, NombreNegocio = @NombreNegocio, DireccionNegocio = @DireccionNegocio, FraseFinal = @FraseFinal WHERE TicketID = 1";
            }
            else
            {
                // Si no existe un registro con el TicketID, realizar una inserción
                sql = "INSERT INTO Tickets (FraseInicial, NombreNegocio, DireccionNegocio, FraseFinal) VALUES (@FraseInicial, @NombreNegocio, @DireccionNegocio, @FraseFinal)";
            }

            // Ajustar los valores con los que desees insertar o actualizar desde el objeto Ticket (datoT)
            string fraseInicial = datoT.FraseInicial ?? "";
            string fraseFinal = datoT.FraseFinal ?? "";

            // Establecer la conexión a la base de datos
            using (SqlConnection con = new SqlConnection(textconexion))
            {
                // Crear un objeto SqlCommand para ejecutar la consulta SQL
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    // Especificar el tipo de comando como texto
                    cmd.CommandType = CommandType.Text;

                    // Ajustar estos valores con los que desees insertar o actualizar desde el objeto Ticket (datoT)
                    cmd.Parameters.AddWithValue("@FraseInicial", fraseInicial);
                    cmd.Parameters.AddWithValue("@NombreNegocio", datoT.NombreNegocio);
                    cmd.Parameters.AddWithValue("@DireccionNegocio", datoT.DireccionNegocio);
                    cmd.Parameters.AddWithValue("@FraseFinal", fraseFinal);

                    // Abrir la conexión a la base de datos
                    con.Open();

                    try
                    {
                        // Ejecutar la consulta SQL y obtener el número de filas afectadas
                        int i = cmd.ExecuteNonQuery();

                        // Verificar si se insertó o actualizó al menos una fila
                        if (i > 0)
                        {
                            System.Windows.MessageBox.Show("Registro ingresado o actualizado correctamente !");
                        }
                    }
                    catch (Exception ex)
                    {
                        // Mostrar un mensaje en caso de error
                        System.Windows.MessageBox.Show("Error: " + ex.ToString());
                    }
                }
            }
        }
        public bool TicketExists(int ticketID)
        {
            GestionInventarioContext conexion = new GestionInventarioContext();
            string textconexion = conexion.MiString;

            string query = "SELECT COUNT(*) FROM Tickets WHERE TicketID = @TicketID";

            using (SqlConnection con = new SqlConnection(textconexion))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@TicketID", ticketID);
                    int count = (int)cmd.ExecuteScalar();
                    return count > 0;
                }
            }
        }

        // WEB SERVICE  --------------------------------------------------------------------------------

        internal List<Cajero> GetList()
        {
            GestionInventarioContext conexion = new GestionInventarioContext();
            string textconexion = conexion.MiString;

            List<Cajero> lstResult = new List<Cajero>();
            string query = "SELECT * FROM Cajeros";
            using (SqlConnection cn = new SqlConnection(textconexion))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand(query, cn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lstResult.Add(new Cajero()
                    {
                        CajeroID = (int)reader["CajeroID"],
                        NombreCajero = (string)reader["NombreCajero"],
                        AppPaternoCajero = (string)reader["AppPaternoCajero"],
                        AppMaternoCajero = (string)reader["AppMaternoCajero"],
                        Usuario = (string)reader["Usuario"],
                        Contrasena = (string)reader["Contrasena"]

                    });
                }
                reader.Close();
                cn.Close();
            }
            return lstResult;

        }

        internal List<Proveedor> GetProveedoresList()
        {
            GestionInventarioContext conexion = new GestionInventarioContext();
            string textconexion = conexion.MiString;

            List<Proveedor> lstResultP = new List<Proveedor>();
            string query = "SELECT * FROM Proveedores";
            using (SqlConnection cn = new SqlConnection(textconexion))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand(query, cn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lstResultP.Add(new Proveedor()
                    {
                        ProveedorID = (int)reader["ProveedorID"],
                        NombreProv = (string)reader["NombreProv"],
                        AppPaternoProv = (string)reader["AppPaternoProv"],
                        AppMaternoProv = (string)reader["AppMaternoProv"],
                        Sexo = (string)reader["Sexo"],
                        Edad = (int)reader["Edad"],
                        Telefono = (Int64)reader["Telefono"],
                        CorreoProveedor = (string)reader["CorreoProveedor"],
                        Calle = (string)reader["Calle"],
                        NumeroInterior = (int)reader["NumeroInterior"],
                        NumeroExterior = (int)reader["NumeroExterior"],
                        Letra = (string)reader["Letra"],
                        CodigoPostal = (int)reader["CodigoPostal"],
                        Colonia = (string)reader["Colonia"],
                        Municipio = (string)reader["Municipio"],
                        Localidad = (string)reader["Localidad"],
                        Estado = (string)reader["Estado"],
                        Pais = (string)reader["Pais"],
                        Referencias = (string)reader["Referencias"],
                        // Datos fiscales del proveedor
                        NombreComercial = (string)reader["NombreComercial"],
                        Alias = (string)reader["Alias"],
                        RFC = (string)reader["RFC"],
                        RazonSocial = (string)reader["RazonSocial"],
                        UsoCFDI = (string)reader["UsoCFDI"],
                        RegimenFiscal = (string)reader["RegimenFiscal"],
                        NumCuenta = (string)reader["NumCuenta"],
                        CalleFiscal = (string)reader["CalleFiscal"],
                        NumInteriorFiscal = (int)reader["NumInteriorFiscal"],
                        NumExteriorFiscal = (int)reader["NumExteriorFiscal"],
                        LetraFiscal = (string)reader["LetraFiscal"],
                        CPFiscal = (int)reader["CPFiscal"],
                        ColoniaFiscal = (string)reader["ColoniaFiscal"],
                        MunicipioFiscal = (string)reader["MunicipioFiscal"],
                        LocalidaFiscal = (string)reader["LocalidaFiscal"],
                        EstadoFiscal = (string)reader["EstadoFiscal"],
                        PaisFiscal = (string)reader["PaisFiscal"],
                        ReferenciaFiscal = (string)reader["ReferenciaFiscal"],

                    });
                }
                reader.Close();
                cn.Close();
            }
            return lstResultP;

        }

        internal List<Producto> GetProductosList()
        {
            GestionInventarioContext conexion = new GestionInventarioContext();
            string textconexion = conexion.MiString;

            List<Producto> lstResult = new List<Producto>();
            string query = "SELECT P.*, PN.NombreProv, PN.AppPaternoProv, PN.AppMaternoProv FROM Productos P INNER JOIN Proveedores PN ON P.ProveedorID = PN.ProveedorID JOIN Productos PR ON P.ProductoID = PR.ProductoID";
            using (SqlConnection cn = new SqlConnection(textconexion))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand(query, cn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lstResult.Add(new Producto()
                    {
                        ProductoID = (int)reader["ProductoID"],
                        CodigoDeBarras = (string)reader["CodigoDeBarras"],
                        NombreProducto = (string)reader["NombreProducto"],
                        DescripcionProducto = (string)reader["DescripcionProducto"],
                        Costo = (float)reader["Costo"],
                        Precio = (float)reader["Precio"],
                        Impuesto = (float)reader["Impuesto"],
                        CantidadStock = (int)reader["CantidadStock"],
                        MinimoProducto = (int)reader["MinimoProducto"],
                        MaximoProducto = (int)reader["MaximoProducto"],
                        Marca = (string)reader["Marca"],
                        Categoria = (string)reader["Categoria"],
                        Ubicacion = (string)reader["Ubicacion"],
                        Factura = (string)reader["Factura"],
                        ActivoSiNo = (string)reader["ActivoSiNo"],
                        ProveedorID = (int)reader["ProveedorID"],
                        DescuentoProduc = (float)reader["DescuentoProduc"],
                        PiezaDescuento = (int)reader["PiezaDescuento"],
                        Proveedor = new Proveedor
                        {
                            NombreProv = (string)reader["NombreProv"],
                            AppPaternoProv = (string)reader["AppPaternoProv"],
                            AppMaternoProv = (string)reader["AppMaternoProv"]
                        }

                    });
                }
                reader.Close();
                cn.Close();
            }
            return lstResult;

        }

        internal List<Cliente> GetClientess()
        {
            GestionInventarioContext conexion = new GestionInventarioContext();
            string textconexion = conexion.MiString;

            List<Cliente> lstResult = new List<Cliente>();
            string query = "SELECT * FROM Clientes";
            using (SqlConnection cn = new SqlConnection(textconexion))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand(query, cn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lstResult.Add(new Cliente()
                    {
                        ClienteID = (int)reader["ClienteID"],
                        NombreCliente = (string)reader["NombreCliente"],
                        AppPaternoCliente = (string)reader["AppPaternoCliente"],
                        AppMaternoCliente = (string)reader["AppMaternoCliente"],
                        TelefonoCliente = (Int64)reader["TelefonoCliente"],
                        Telefono2Cliente = (Int64)reader["Telefono2Cliente"],
                        CorreoCliente = (string)reader["CorreoCliente"],
                        CalleCliente = (string)reader["CalleCliente"],
                        NumeroExCliente = (int)reader["NumeroExCliente"],
                        NumeroInCliente = (int)reader["NumeroInCliente"],
                        ColoniaCliente = (string)reader["ColoniaCliente"],
                        CPCliente = (int)reader["CPCliente"],
                        PaisCliente = (string)reader["PaisCliente"],
                        EstadoCliente = (string)reader["EstadoCliente"],
                        MunicipioCliente = (string)reader["MunicipioCliente"],
                        SexoCliente = (string)reader["SexoCliente"],
                        TipoCliente = (string)reader["TipoCliente"],
                        // Datos fiscales del cliente
                        RFCFCliente = (string)reader["RFCFCliente"],
                        AliasFCliente = (string)reader["AliasFCliente"],
                        NumExFCliente = (int)reader["NumExFCliente"],
                        CPFCliente = (int)reader["CPFCliente"],
                        MunicipioFCliente = (string)reader["MunicipioFCliente"],
                        LocalidadFCliiente = (string)reader["LocalidadFCliiente"],
                        NumCuentaFCliente = (string)reader["NumCuentaFCliente"],
                        RegimenFCliente = (string)reader["RegimenFCliente"],
                        RazonSFCliente = (string)reader["RazonSFCliente"],
                        CalleFCliente = (string)reader["CalleFCliente"],
                        NumInFCliente = (int)reader["NumInFCliente"],
                        EstadoFCliente = (string)reader["EstadoFCliente"],
                        ColoniaFCliente = (string)reader["ColoniaFCliente"],
                        ReferenciaFCliente = (string)reader["ReferenciaFCliente"],
                        PaisFCliente = (string)reader["PaisFCliente"],
                        CDFIFCliente = (string)reader["CDFIFCliente"]

                    });
                }
                reader.Close();
                cn.Close();
            }
            return lstResult;

        }









    }
}


