using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ClosedXML.Excel;

namespace Listas_de_tipo_int
{
    public class Acciones
    {
        // Lista para almacenar nombres
        private List<string> listaNombres = new List<string>();

        // Propiedades para los datos del usuario
        public string NombreUsuario { get; set; }
        public int EdadUsuario { get; set; }
        public string CarreraUsuario { get; set; }

        // Método para agregar varios nombres
        public void AgregarArreglo()
        {
            Console.WriteLine("Ingrese el número de nombres que desea agregar:");
            int n;
            if (!int.TryParse(Console.ReadLine(), out n) || n <= 0)
            {
                Console.WriteLine("Cantidad inválida.");
                return;
            }
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"Ingrese el nombre {i + 1}:");
                string nombre = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(nombre))
                {
                    listaNombres.Add(nombre);
                }
                else
                {
                    Console.WriteLine("Nombre inválido.");
                }
            }
        }

        // Eliminar un nombre
        public bool Eliminar(string nombre)
        {
            return listaNombres.Remove(nombre);
        }

        // Actualizar un nombre por índice
        public bool Actualizar(int indice, string nuevoNombre)
        {
            if (indice >= 0 && indice < listaNombres.Count && !string.IsNullOrWhiteSpace(nuevoNombre))
            {
                listaNombres[indice] = nuevoNombre;
                return true;
            }
            return false;
        }

        // Consultar todos los nombres
        public List<string> Consultar()
        {
            return new List<string>(listaNombres);
        }

        // Ordenar la lista de nombres
        public void Ordenar()
        {
            listaNombres.Sort();
        }

        // Obtener la cantidad de nombres
        public int Suma()
        {
            return listaNombres.Count;
        }

        // Obtener el primer nombre
        public string Primero()
        {
            return listaNombres.Count > 0 ? listaNombres[0] : null;
        }

        // Exportar la lista de nombres a un archivo Excel (.xlsx)
        public void Exportar(string rutaArchivo)
        {
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Nombres");
                worksheet.Cell(1, 1).Value = "Nombre";
                worksheet.Cell(1, 2).Value = NombreUsuario;
                worksheet.Cell(2, 1).Value = "Edad";
                worksheet.Cell(2, 2).Value = EdadUsuario;
                worksheet.Cell(3, 1).Value = "Carrera";
                worksheet.Cell(3, 2).Value = CarreraUsuario;

                worksheet.Cell(5, 1).Value = "Lista de nombres";
                for (int i = 0; i < listaNombres.Count; i++)
                {
                    worksheet.Cell(i + 6, 1).Value = listaNombres[i];
                }

                workbook.SaveAs(rutaArchivo);
            }
        }
    }
}