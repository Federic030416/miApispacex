using miApi.Models;
using System.Text.Json;

namespace miApi.Services
{
    // igual que el de memoria pero guarda en personas.txt
    public class PersonaArchivoService
    {
        private readonly string archivo = "personas.txt";

        public List<Persona> ObtenerTodas()
        {
            if (!File.Exists(archivo)) return new();

            var contenido = File.ReadAllText(archivo);
            if (string.IsNullOrWhiteSpace(contenido)) return new();

            return JsonSerializer.Deserialize<List<Persona>>(contenido) ?? new();
        }

        public Persona? ObtenerPorId(int id) => ObtenerTodas().Find(p => p.Id == id);

        public Persona Crear(Persona persona)
        {
            var personas = ObtenerTodas();

            // el id nuevo es el max actual + 1
            persona.Id = personas.Count > 0 ? personas.Max(p => p.Id) + 1 : 1;
            personas.Add(persona);
            Guardar(personas);

            return persona;
        }

        public Persona? Actualizar(int id, Persona datos)
        {
            var personas = ObtenerTodas();
            var persona = personas.Find(p => p.Id == id);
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

            Guardar(personas);
            return persona;
        }

        public bool Eliminar(int id)
        {
            var personas = ObtenerTodas();
            var persona = personas.Find(p => p.Id == id);
            if (persona == null) return false;

            personas.Remove(persona);
            Guardar(personas);
            return true;
        }

        private void Guardar(List<Persona> personas)
        {
            var json = JsonSerializer.Serialize(personas, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(archivo, json);
        }
    }
}
