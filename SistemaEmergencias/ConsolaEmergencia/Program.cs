using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SistemaEmergencias;

namespace ConsolaEmergencia
{
    internal class Program
    {
        static void Main(string[] args)
        {

            List<Unidades> listaUnidades = new List<Unidades>();
            Console.WriteLine("¡Bienvenido!");
            int opcion = 0;

            while (true)
            {
                Console.WriteLine("\n--- SISTEMA EMERGENCIAS ---");
                Console.WriteLine("1. Crear Unidad");
                Console.WriteLine("2. Agregar Paciente a Ambulancia");
                Console.WriteLine("3. Ejecutar Protocolo de Emergencia");
                Console.WriteLine("4. Mostrar Información de una Unidad");
                Console.WriteLine("5. Mostrar Todas las Unidades");
                Console.WriteLine("6. Crear Radio y asignarla");
           
                Console.WriteLine("8. Salir");

                Console.Write("Seleccione una opción: ");

                opcion = int.Parse(Console.ReadLine());
                Console.Clear();

                // Si elige la opción de salida, salir.
                if (opcion == 7)
                {
                    break;
                }

                
                switch (opcion)
                {
                    case 1:

                        Console.WriteLine("Elige el tipo de unidad que desea crear: 1/CAMIÓN DE BOMBEROS  2/AMBULANCIA");
                        int tipo = int.Parse(Console.ReadLine());

                        Console.WriteLine("Ingrese la matricula");
                        int matricula = int.Parse(Console.ReadLine());

                        foreach (Unidades n in listaUnidades)
                        {
                            if (n.matricula == matricula)
                            {
                                Console.WriteLine("Ingrese otra matricula");
                                break;
                            }
                        }

                        Console.WriteLine("Ingrese el estado: 1/ Disponible  2/ En servicio");
                        int estado = int.Parse(Console.ReadLine());

                        if (tipo == 1)
                        {
                            Console.WriteLine("Ingrese la capacidad de agua: ");
                            int capacidadAgua = int.Parse(Console.ReadLine());

                            if (capacidadAgua < 0 || capacidadAgua > 5000)
                            {
                                Console.WriteLine("Debe ingresar entre 0 y 5000 litros.");
                                break;
                            }


                            Camion camion = new Camion(matricula, estado, tipo, capacidadAgua, null);
                            listaUnidades.Add(camion);
                            Console.WriteLine("Se creó el camión");
                        }
                        else if (tipo == 2)
                        {
                            Console.WriteLine("Ingrese la cantidad de Kits: ");
                            int cantidadKit = int.Parse(Console.ReadLine());

                            Console.WriteLine("Ingrese la capacidad de pacientes:");
                            int capacidadPacientes = int.Parse(Console.ReadLine());

               

                            if (capacidadPacientes > 3 || capacidadPacientes < 0)
                            {
                                Console.WriteLine("Ingrese un numero de pacientes entre 0 y 3");
                                break;
                            }

                            Ambulancia ambulancia = new Ambulancia(matricula, estado, tipo, capacidadPacientes, cantidadKit, null);
                            listaUnidades.Add(ambulancia);
                            Console.WriteLine("Se creó la ambulancia");

                        }



                        break;

                    case 2:
                   

                        Console.WriteLine("Ingrese la matrícula de la ambulancia:");
                        int matAmb = int.Parse(Console.ReadLine());

                        bool encontrada = false;

                        foreach (Unidades unidad in listaUnidades)
                        {
                            if (unidad.matricula == matAmb && unidad is Ambulancia ambulancia) //is / busque y sirve para asegurarme de q sea
                                                                                               // una ambulancia la matricula pq puede haber 2 vehiculos con misma mat
                                                                                                //el is valida y asigna variable (ambulancia) en este caso 
                                                                                                //sino deberia haber hecho 2 lista - una para amb y otra para camion 
                            {
                                encontrada = true;

                                Console.WriteLine("Ingrese el nombre del paciente:");
                                string nombre = Console.ReadLine();

                                Console.WriteLine("Ingrese el nivel de gravedad:");
                                int gravedad = int.Parse(Console.ReadLine());

                                if (gravedad < 1 || gravedad > 5)
                                {
                                    Console.WriteLine("La gravedad debe estar entre 1 y 5");
                                    break;
                                }

                                Pacientes paciente = new Pacientes(nombre, gravedad);

                                Console.WriteLine(ambulancia.AgregarPacientes(paciente));

                                break;
                            }
                        }

                        if (!encontrada)
                        {
                            Console.WriteLine("No se encontró la ambulancia.");
                        }

                        break;


                    case 3:
               

                        Console.WriteLine("Ingrese la matrícula:");
                        int matriculaBuscar = int.Parse(Console.ReadLine());

                        bool encontradaMat = false;

                        foreach (Unidades unidad in listaUnidades)
                        {
                            if (unidad.matricula == matriculaBuscar)
                            {
                                Console.WriteLine(unidad.ProtocoloEmergencia());

                                if (unidad.radio != null)
                                {
                                    Console.WriteLine(unidad.radio.Bip());
                                }
                                encontradaMat = true;
                                break;
                            }
                        }

                        if (encontradaMat == false)
                        {
                            Console.WriteLine("Unidad no encontrada.");
                        }

                        break;
                        
                    case 4:
               

                        Console.WriteLine("Ingrese la matrícula:");
                        int matriculaInfo = int.Parse(Console.ReadLine());

                        bool existe = false;

                        foreach (Unidades unidad in listaUnidades)
                        {
                            if (unidad.matricula == matriculaInfo)
                            {
                                Console.WriteLine("Matrícula: " + unidad.matricula);
                                Console.WriteLine("Estado: " + unidad.estado);
                                Console.WriteLine("Tipo: " + unidad.tipo);
                                Console.WriteLine("Radio: " + unidad.radio.modelo);

                                existe = true;
                                break;
                            }
                        }

                        if (existe == false)
                        {
                            Console.WriteLine("Unidad no encontrada");
                        }

                        break;
                    case 5:

                        foreach (Unidades unidad in listaUnidades)
                        {
                            Console.WriteLine("Matrícula: " + unidad.matricula + " Tipo: " + unidad.tipo + " Radio: " + unidad.radio.modelo);
                        }

                        break;
                    case 6:
                        Console.WriteLine("Ingrese la matricula del vehiculo para agregar radio");
                        int matri = int.Parse(Console.ReadLine());

                        foreach(Unidades u in listaUnidades)
                        {
                            if(u.matricula == matri)
                            {
                                Console.WriteLine("Ingrese el modelo de la radio:");
                                string modelo = Console.ReadLine();

                                u.radio = new RadioComunicacion(modelo);

                                Console.WriteLine("Radio asignada correctamente.");
                                break;
                            }
                        }
                        break;
                    
                }
            }

            Console.WriteLine("Cierre SISTEMA GESTIÓN DE EMERGENCIAS");
        }
    }
    }
