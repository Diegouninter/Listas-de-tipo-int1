using SixLabors.Fonts.Unicode;

namespace Listas_de_tipo_int
{
    public class Alumno
    {
        public string Carrera { get; set; }
        public string Nombre { get; set; }
        public int Edad { get; set; }

        public Alumno()
        {
            Carrera = "Ingeniería en sistemas";
            Nombre = "Diego";
            Edad = 18;
        }

        public Alumno(string carrera, string nombre, int edad)
        {
            Carrera = carrera;
            Nombre = nombre;
            Edad = edad;
        }
    }
}