using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaEmergencias
{
    public class Ambulancia : Unidades
    {
        public Ambulancia(int matricula, int estado, int tipo, int capacidad, int cantidadKit, RadioComunicacion radio)
        {
            this.matricula = matricula;
            this.estado = estado;
            this.tipo = tipo;
            this.capacidad = capacidad;
            this.cantidadKit = cantidadKit;


        }

        public int capacidad { get; set; }
        public int cantidadKit { get; set; }


 

        List<Pacientes> listaPacientes = new List<Pacientes>();

        public string AgregarPacientes(Pacientes paciente)
        {
            if (listaPacientes.Count >= capacidad)
            {
                return "Error, la ambulancia esta llena";
            }
            else
            {
                listaPacientes.Add(paciente);
                return "Paciente agregado correctamente";
            }
        }

        public Pacientes ObtenerPacienteMasGrave()
        {
            for (int i = 0; i < listaPacientes.Count - 1; i++)
            {
                for (int j = 0; j < listaPacientes.Count - 1 - i; j++)
                {
                    if (listaPacientes[j].nivelGravedad < listaPacientes[j + 1].nivelGravedad)
                    {
                        Pacientes aux = listaPacientes[j];
                        listaPacientes[j] = listaPacientes[j + 1];
                        listaPacientes[j + 1] = aux;
                    }
                }
            }

            return listaPacientes[0];
        }
        public override string ProtocoloEmergencia()
        {
            
            if (listaPacientes.Count == 0)
            {
                
                return "No hay pacientes a bordo.";
                
            }

            if (cantidadKit <= 0)
            {
                
                return "No quedan Kits.";
            }
                        
            Pacientes pacienteGrave = ObtenerPacienteMasGrave();
                
            cantidadKit-= 1;

            listaPacientes.Remove(pacienteGrave); // lo hago para q despues de atenderlo, no se tenga en cuenta


            

            return $"Se están enviando paramédicos y preparando la camilla Se está atendiendo al paciente:{pacienteGrave.nombre}";



            
        }
    }
}
