using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaEmergencias
{
    public class RadioComunicacion
    {
        public string modelo { get; set;}
        public bool encendida { get; set;}

        public RadioComunicacion(string modelo)
        {
            this.modelo = modelo;
            encendida = false;
        }

       

        public string Bip()
        {
            return "Bip, bip: Cambio y fuera";
        }
    }
}
