using GestionInventario.Modelo;
using InterfezVentas1.CarpetaSQL;
using InterfezVentas1.Enlaces;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Threading;

namespace InterfezVentas1.WebService
{
    internal class WS_Proveedores
    {
        private readonly BD bd;
        private Proveedor _datoPV;
        private DispatcherTimer _timer;
        public List<Proveedor> _datosPV;

        public WS_Proveedores()
        {
            bd = new BD();
            _datoPV = new Proveedor();
            _datosPV = new List<Proveedor>();

            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromSeconds(5);
            _timer.Tick += async (sender, e) => await EnviarDatosCliente_WS();
            _timer.Start();
        }
        private async Task<string> EnviarDatosCliente_WS()
        {
            _datosPV = new List<Proveedor>(bd.GetProveedoresList().Where(c => c.ProveedorID != -1));

            string url = EnlacesString.enviar_datos_proveedor;

            try
            {
                using (HttpClient client = new HttpClient(new HttpsClientHandlerService().GetPlatformMessageHandler()))
                {
                    // Serializa la lista de clientes a formato JSON
                    var jsonClientes = JsonSerializer.Serialize(_datosPV);

                    // Crea el contenido de la solicitud HTTP con la lista serializada
                    var content = new StringContent(jsonClientes, Encoding.UTF8, "application/json");

                    // Realiza la solicitud HTTP POST
                    var response = await client.PostAsync(url, content);
                    response.EnsureSuccessStatusCode();

                    // Lee la respuesta del servidor
                    var jsonResponse = await response.Content.ReadAsStringAsync();

                    if (!string.IsNullOrEmpty(jsonResponse))
                    {
                        // Puedes procesar la respuesta del servidor según tus necesidades
                        Debug.WriteLine($"----------------------------------------------");
                        Debug.WriteLine($"Respuesta del servidor: {jsonResponse}");
                        Debug.WriteLine($"----------------------------------------------");

                        // Retorna la respuesta del servidor
                        return jsonResponse;
                    }
                }
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Error de solicitud HTTP: {ex.Message}");
                Console.WriteLine($"Detalles: {ex.ToString()}");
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
