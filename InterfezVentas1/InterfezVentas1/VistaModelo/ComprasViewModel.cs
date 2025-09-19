using InterfezVentas1.Commands;
using InterfezVentas1.Navegacion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace InterfezVentas1.VistaModelo
{
    internal class ComprasViewModel : ViewModelBase
    {
        public ComprasViewModel() 
        {

        }


        // Parte de UserViewModel boton regresar a la vista anterior
        public ICommand RegresarCommand
        {
            get
            {
                return new RelayCommandNoParam(Regresar);
            }
        }
        private void Regresar()
        {
            NavegacionVistas.Regresar();
        }



    }
}
