using System.Collections.Generic;

namespace Registro.estudiantes
{
    internal class RegistroEstudiantes
    {
        private LinkedList<string> estudiantes;

        public RegistroEstudiantes()
        {
            estudiantes = new LinkedList<string>();
        }

        public void AgregarEstudiante(string nombre)
        {
            estudiantes.AddLast(nombre);
        }

        public bool EliminarEstudiante(string nombre)
        {
            return estudiantes.Remove(nombre);
        }

        public IEnumerable<string> ObtenerEstudiantes()
        {
            return estudiantes;
        }

        public bool EstaVacia()
        {
            return estudiantes.Count == 0;
        }
    }
}