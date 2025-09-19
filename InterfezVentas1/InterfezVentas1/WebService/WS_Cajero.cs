using GestionInventario.Modelo;
using InterfezVentas1.CarpetaSQL;
using InterfezVentas1.Enlaces;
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

namespace InterfezVentas1.WebService
{
    internal class WS_Cajero
    {
        private readonly BD bd;
        private Cajero _datoCJ;
        private DispatcherTimer _timer;
        public List<Cajero> _datosCJ;
        public WS_Cajero()
        {
            bd = new BD();
            _datoCJ = new Cajero();
            _datosCJ = new List<Cajero>();



            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromSeconds(5);
            _timer.Tick += async (sender, e) => await EnviarDatosCliente_WS();
            _timer.Start();
        }


        private async Task<string> EnviarDatosCliente_WS()
        {
            _datosCJ = new List<Cajero>(bd.Get().Where(c => c.CajeroID != -1 && c.CajeroID != -2));

            string url = EnlacesString.enviar_datos_cajero;

            try
            {

                using (HttpClient client = new HttpClient(new HttpsClientHandlerService().GetPlatformMessageHandler()))
                {


                    // Serializa la lista de clientes a formato JSON
                    var jsonClientes = JsonSerializer.Serialize(_datosCJ);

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
