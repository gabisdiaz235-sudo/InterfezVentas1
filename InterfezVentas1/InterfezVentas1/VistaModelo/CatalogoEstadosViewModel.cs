using GestionInventario.Modelo;
using InterfezVentas1.CarpetaSQL;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterfezVentas1.VistaModelo
{
    internal class CatalogoEstadosViewModel : ViewModelBase
    {
        private readonly BD bd;
        private List<CatalogoEstados> _estados;

        public CatalogoEstadosViewModel()
        {
            bd = new BD();
            _estados = bd.GetEstados();

        }

        public List<CatalogoEstados> Estados
        {
            get => _estados;
            set
            {
                if (_estados != value)
                {
                    _estados = value;
                    OnPropertyChanged(nameof(Estados));
                }
            }
        }
    }
}
