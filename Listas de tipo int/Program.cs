using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Listas_de_tipo_int
{
    internal class Program
    {
        
        static void Main(string[] args)
        {
            // Crear el alumno con los valores solicitados
            Alumno alumno = new Alumno("Ingeniería en sistemas", "Diego", 18);

            // Mostrar los datos del alumno
            Console.WriteLine("Nombre: " + alumno.Nombre);
            Console.WriteLine("Edad: " + alumno.Edad);
            Console.WriteLine("Carrera: " + alumno.Carrera);
            Console.WriteLine();

            Acciones acciones = new Acciones();

            List<string> nombres = new List<string>();

            while (true)
            {
                switch (Menu())
                {
                    case 1:
                        // Llama al método AgregarArreglo de la clase Acciones
                        acciones.AgregarArreglo();
                        Console.WriteLine("Nombres agregados correctamente.");
                        break;
                    case 2:
                        Console.Write("Ingrese el nombre a eliminar: ");
                        string nombreEliminar = Console.ReadLine();
                        if (acciones.Eliminar(nombreEliminar))
                            Console.WriteLine("Nombre eliminado.");
                        else
                            Console.WriteLine("Nombre no encontrado.");
                        break;
                    case 3:
                        Console.Write("Ingrese el índice a actualizar: ");
                        int indiceActualizar;
                        if (int.TryParse(Console.ReadLine(), out indiceActualizar))
                        {
                            Console.Write("Ingrese el nuevo nombre: ");
                            string nuevoNombre = Console.ReadLine();
                            if (acciones.Actualizar(indiceActualizar, nuevoNombre))
                                Console.WriteLine("Nombre actualizado.");
                            else
                                Console.WriteLine("Índice o nombre inválido.");
                        }
                        else
                        {
                            Console.WriteLine("Índice inválido.");
                        }
                        break;
                    case 4:
                        var lista = acciones.Consultar();
                        Console.WriteLine(" Elementos en la lista:");
                        foreach (var item in lista)
                        {
                            Console.WriteLine(item);
                        }
                        break;
                    case 5:
                        acciones.Ordenar();
                        Console.WriteLine("Lista ordenada.");
                        break;
                    case 6:
                        Console.WriteLine($"Cantidad de nombres: {acciones.Suma()}");
                        break;
                    case 7:
                        var primero = acciones.Primero();
                        if (!string.IsNullOrEmpty(primero))
                            Console.WriteLine($"Primer nombre: {primero}");
                        else
                            Console.WriteLine("La lista está vacía.");
                        break;
                    case 8:
                        Console.Write("Ingrese la ruta del archivo para exportar: ");
                        string ruta = Console.ReadLine();
                        try
                        {
                            acciones.Exportar(ruta);
                            Console.WriteLine("Lista exportada correctamente.");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error al exportar: {ex.Message}");
                        }
                        break;
                    case 9:
                        Console.WriteLine("Saliendo del programa...");
                        return;
                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
                }

                Console.WriteLine();
            }
        }

        static int Menu()
        {
            Console.WriteLine("----- MENÚ -----");
            Console.WriteLine("1. Agregar");
            Console.WriteLine("2. Eliminar");
            Console.WriteLine("3. Actualizar");
            Console.WriteLine("4. Consultar");
            Console.WriteLine("5. Ordenar");
            Console.WriteLine("6. Suma");
            Console.WriteLine("7. Primero");
            Console.WriteLine("8. Exportar");
            Console.WriteLine("9. Salir");
            Console.Write("Seleccione una opción: ");
            int opciones;
            if (!int.TryParse(Console.ReadLine(), out opciones))
            {
                opciones = 0;
            }
            return opciones;
        }
    }
}
