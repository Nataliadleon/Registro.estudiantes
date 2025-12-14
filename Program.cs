using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Registro.estudiantes
{
    internal class Program
    {
        static void Main(string[] args)
        {
            RegistroEstudiantes registro = new RegistroEstudiantes();
            int opcion;

            do
            {
                Console.WriteLine("\n=== MENÚ REGISTRO DE ESTUDIANTES ===");
                Console.WriteLine("1. Agregar estudiante");
                Console.WriteLine("2. Eliminar estudiante");
                Console.WriteLine("3. Ver lista de estudiantes");
                Console.WriteLine("4. Salir");
                Console.Write("Seleccione una opción: ");

                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        Console.Write("Ingrese el nombre del estudiante: ");
                        string nombreAgregar = Console.ReadLine();
                        registro.AgregarEstudiante(nombreAgregar);
                        Console.WriteLine("✔ Estudiante agregado correctamente.");
                        break;

                    case 2:
                        Console.Write("Ingrese el nombre del estudiante a eliminar: ");
                        string nombreEliminar = Console.ReadLine();
                        if (registro.EliminarEstudiante(nombreEliminar))
                            Console.WriteLine("✔ Estudiante eliminado correctamente.");
                        else
                            Console.WriteLine("✘ Estudiante no encontrado.");
                        break;

                    case 3:
                        Console.WriteLine("\nLista de estudiantes:");
                        if (registro.EstaVacia())
                        {
                            Console.WriteLine("No hay estudiantes registrados.");
                        }
                        else
                        {
                            foreach (string estudiante in registro.ObtenerEstudiantes())
                            {
                                Console.WriteLine("- " + estudiante);
                            }
                        }
                        break;

                    case 4:
                        Console.WriteLine("Saliendo del programa...");
                        break;

                    default:
                        Console.WriteLine("Opción inválida.");
                        break;
                }

            } while (opcion != 4);
        }
    }
}
