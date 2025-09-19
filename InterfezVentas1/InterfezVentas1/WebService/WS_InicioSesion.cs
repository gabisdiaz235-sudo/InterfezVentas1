using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Threading;
using GestionInventario.Modelo;
using InterfezVentas1.CarpetaSQL;
using InterfezVentas1.VistaModelo;
using InterfezVentas1.Enlaces;
using InterfezVentas1.Navegacion;

namespace InterfezVentas1.WebService
{
    internal class WS_InicioSesion : ViewModelBase
    {
        private readonly BD bdAdmi;
        private Administrador _admi;
        private DispatcherTimer _timer;
        private string _claveRecibida;
        
        public WS_InicioSesion()
        {

            bdAdmi = new BD();
            _admi = new Administrador();
            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromSeconds(5);
            _timer.Tick += async (sender, e) => await EnviarYRecibirDatosAutomatico();
            _timer.Start();
        }
        public string ClaveRecibida
        {
            get => _claveRecibida;
            set
            {
                if (_claveRecibida != value)
                {
                    _claveRecibida = value;
                    OnPropertyChanged(nameof(ClaveRecibida));
                }
            }
        }

        public Administrador Admin
        {
            get => _admi;
            set
            {
                if (_admi != value)
                {
                    _admi = value;
                    OnPropertyChanged(nameof(Admin));
                }
            }
        }

        private async Task EnviarYRecibirDatosAutomatico()
        {


            _ = ObtenerDatosDesdeWebService();

        }

        private async Task ObtenerDatosDesdeWebService()
        {
            string url = EnlacesString.Obtener_Datos_Inicio_Gestion_Inventario;

            try
            {
                using (HttpClient client = new HttpClient(new HttpsClientHandlerService().GetPlatformMessageHandler()))
                {
                    var response = await client.GetAsync(url);
                    response.EnsureSuccessStatusCode();

                    var jsonResponse = await response.Content.ReadAsStringAsync();

                    if (!string.IsNullOrEmpty(jsonResponse))
                    {
                        var recibidos = JsonSerializer.Deserialize<Administrador>(jsonResponse, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        var clave = JsonSerializer.Deserialize<ClaveWS>(jsonResponse, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        MovimientoDatos.ClaveUnica = clave.ClaveUnica;
                        //Obtener información adicional del empleado
                        Administrador informacionAdmin = bdAdmi.ObtenerInformacionAdministrador(recibidos.Correo, recibidos.Contrasena);

                        // Procesar la información del empleado en tu ViewModel
                        if (informacionAdmin != null)
                        {
                            Debug.WriteLine($"Administrador encontrado: ID={informacionAdmin.AdminID}, Nombre={informacionAdmin.NombreAdmin}");
                        
                    // Puedes asignar los datos a tus propiedades, etc.
                            _= EnviarConfirmacionAlServidor(informacionAdmin);
                        }
                        else
                        {
                            Debug.WriteLine("Credenciales no válidas");
                        }

                    }
                }
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Error de solicitud HTTP: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error general: {ex.Message}");
            }
        }

        private async Task<string> EnviarConfirmacionAlServidor(Administrador administrador)
        {
            string url = EnlacesString.Enviar_Datos_Admin;

            try
            {
                using (HttpClient client = new HttpClient(new HttpsClientHandlerService().GetPlatformMessageHandler()))
                {
                    var dataToSend = new
                    {
                        AdminID = administrador.AdminID,
                        NombreAdmin = administrador.NombreAdmin,
                        ClaveUnica = MovimientoDatos.ClaveUnica
                    };
                    var content = new StringContent(JsonSerializer.Serialize(dataToSend), Encoding.UTF8, "application/json");

                    var response = await client.PostAsync(url, content);
                    response.EnsureSuccessStatusCode();

                    var jsonResponse = await response.Content.ReadAsStringAsync();

                    if (!string.IsNullOrEmpty(jsonResponse))
                    {
                        // Puedes procesar la respuesta del servidor según tus necesidades
                        Debug.WriteLine($"Respuesta del servidor: {jsonResponse}");


                        // Retorna la respuesta del servidor
                        return jsonResponse;
                    }
                }
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Error de solicitud HTTP: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error general: {ex.Message}");
            }

            // Retorna una cadena vacía o un mensaje de error, según tu lógica
            return string.Empty;
        }






    }
}
