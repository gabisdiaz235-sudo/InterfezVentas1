using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterfezVentas1.VistaModelo
{
    internal class LimpiarCamposViewModel : INotifyPropertyChanged
    {

        // ADMINISTRADOR ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
        private string _nombreAdmin;
        public string NombreAdmin
        {
            get { return _nombreAdmin; }
            set
            {
                if (_nombreAdmin != value)
                {
                    _nombreAdmin = value;
                    OnPropertyChanged(nameof(NombreAdmin));
                }
            }
        }

        private string _appPaternoAdmin;
        public string AppPaternoAdmin
        {
            get { return _appPaternoAdmin; }
            set
            {
                if (_appPaternoAdmin != value)
                {
                    _appPaternoAdmin = value;
                    OnPropertyChanged(nameof(AppPaternoAdmin));
                }
            }
        }

        private string _appMaternoAdmin;
        public string AppMaternoAdmin
        {
            get { return _appMaternoAdmin; }
            set
            {
                if (_appMaternoAdmin != value)
                {
                    _appMaternoAdmin = value;
                    OnPropertyChanged(nameof(AppMaternoAdmin));
                }
            }
        }

        private string _sexo;
        public string Sexo
        {
            get { return _sexo; }
            set
            {
                if (_sexo != value)
                {
                    _sexo = value;
                    OnPropertyChanged(nameof(Sexo));
                }
            }
        }

        private string _edad;
        public string Edad
        {
            get { return _edad; }
            set
            {
                if (_edad != value)
                {
                    _edad = value;
                    OnPropertyChanged(nameof(Edad));
                }
            }
        }

        private string _telefono;
        public string Telefono
        {
            get { return _telefono; }
            set
            {
                if (_telefono != value)
                {
                    _telefono = value;
                    OnPropertyChanged(nameof(Telefono));
                }
            }
        }

        private string _correo;
        public string Correo
        {
            get { return _correo; }
            set
            {
                if (_correo != value)
                {
                    _correo = value;
                    OnPropertyChanged(nameof(Correo));
                }
            }
        }

        private string _contrasena;
        public string Contrasena
        {
            get { return _contrasena; }
            set
            {
                if (_contrasena != value)
                {
                    _contrasena = value;
                    OnPropertyChanged(nameof(Contrasena));
                }
            }
        }


        // Otros miembros y lógica del ViewModel

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyAdmin)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyAdmin));
        }

        public void LimpiarCamposAdmin()
        {
            NombreAdmin = string.Empty;
            AppPaternoAdmin = string.Empty;
            AppMaternoAdmin = string.Empty;
            Sexo = null;
            Edad = string.Empty;
            Telefono = string.Empty;
            Correo = string.Empty;
            Contrasena = string.Empty;
        }
    }
}
