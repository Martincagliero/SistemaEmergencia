using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaEmergencias
{
    public class Camion : Unidades
    {
        public Camion(int matricula, int estado, int tipo, int capacidadAgua, RadioComunicacion radio)
        {
            this.matricula = matricula;
            this.estado = estado;
            this.tipo = tipo;
            this.capacidadAgua = capacidadAgua;


        }
        public int capacidadAgua { get; set; }
        public override string ProtocoloEmergencia()
        {
            if(capacidadAgua >= 1000)
            {
                capacidadAgua = capacidadAgua - 1000;
                
                return "Mangueras activadas y comienza a apagar el fuego";
            }
            else
            {
                return "orden rechazada, se necesita recarga";
            }

         


        }
    }
}
