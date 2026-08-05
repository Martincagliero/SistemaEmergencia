using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaEmergencias
{
    public abstract class Unidades
    {
        public int matricula { get; set; }
        public int estado { get; set; }

        public RadioComunicacion radio { get; set; }

        public abstract string ProtocoloEmergencia();
     

        public int tipo { get; set; }


        

       
    }
    
}
