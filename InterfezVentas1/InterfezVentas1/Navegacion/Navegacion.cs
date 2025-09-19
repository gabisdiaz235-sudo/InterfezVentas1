using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Frame = Microsoft.UI.Xaml.Controls.Frame;
using GestionInventario.Modelo;





namespace InterfezVentas1.Navegacion
{
    public static class NavegacionVistas 
    {
        private static Frame _contentFrame;

        public static void Inicializar(Frame frame)
        {
            _contentFrame = frame;
        }

        public static void MostrarPagina(Type pagina)
        {
            if (_contentFrame != null)
            {
                _contentFrame.Navigate(pagina);
            }
        }
        public static void MostrarPaginaConParametro(Type pagina, Cliente parametro)
        {
            if (_contentFrame != null)
            {

                _contentFrame.Navigate(pagina);
            }
        }

        public static void Regresar()
        {
            if (_contentFrame != null && _contentFrame.CanGoBack)
            {
                _contentFrame.GoBack();
            }
        }





    }
}
