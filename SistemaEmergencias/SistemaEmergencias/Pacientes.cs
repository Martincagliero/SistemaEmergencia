using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaEmergencias
{

public class Pacientes
    {
        public string nombre { get; set; }
        public int nivelGravedad { get; set; }

        public Pacientes(string nombre, int nivelGravedad)
        {
            this.nombre = nombre;
            this.nivelGravedad = nivelGravedad; //recordar verificar en consola

     
        }
    }
}
