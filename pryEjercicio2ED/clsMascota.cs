using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pryEjercicio2ED
{
    internal class clsMascota
    {
        private String nombre;
        private String tipo;
        private Int32 edad;

        public String Nombre {
            get { return nombre; }
            set { nombre = value; }
        }

        public String Tipo
        {
            get { return tipo; }
            set { tipo = value; }
        }

        public Int32 Edad
        {
            get { return edad; }
            set { edad = value; }
        }

        public void CumplirAños()
        {
            edad++;
        }
    }
}
