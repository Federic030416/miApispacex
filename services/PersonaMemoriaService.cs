using miApi.Models;

namespace miApi.Services
{
    // guarda personas en memoria, se pierden al reiniciar
    public class PersonaMemoriaService
    {
        private static List<Persona> lista = new()
        {
            new Persona
            {
                Id = 1, Nombre = "Juan", Apellido = "Perez", Dni = "12345678",
                Email = "juan.perez@email.com", Edad = 30, Ciudad = "Bogota",
                Pais = "Colombia", Direccion = "Calle 10 # 20-30",
                Productos = new List<string> { "Laptop", "Mouse" }
            }
        };

        private static int siguienteId = 2;

        public List<Persona> ObtenerTodas() => lista;

        public Persona? ObtenerPorId(int id) => lista.Find(p => p.Id == id);

        public Persona Crear(Persona persona)
        {
            persona.Id = siguienteId++;
            lista.Add(persona);
            return persona;
        }

        public Persona? Actualizar(int id, Persona datos)
        {
            var persona = ObtenerPorId(id);
            if (persona == null) return null;

            persona.Nombre = datos.Nombre;
            persona.Apellido = datos.Apellido;
            persona.Dni = datos.Dni;
            persona.Email = datos.Email;
            persona.Edad = datos.Edad;
            persona.Ciudad = datos.Ciudad;
            persona.Pais = datos.Pais;
            persona.Direccion = datos.Direccion;
            persona.Productos = datos.Productos;

            return persona;
        }

        public bool Eliminar(int id)
        {
            var persona = ObtenerPorId(id);
            if (persona == null) return false;

            lista.Remove(persona);
            return true;
        }
    }
}
