using miApi.Models;
using miApi.Providers;
using System.Text.Json;

namespace miApi.Services
{
    // todo lo de lanzamientos spacex, guarda en txt y nunca borra, solo desactiva
    public class LanzamientoService
    {
        private readonly string archivo = "lanzamientos.txt";
        private readonly SpaceXProvider _provider;

        // Opciones de JSON estaticas para reutilizarlas y no malgastar memoria en cada lectura/escritura
        private static readonly JsonSerializerOptions opcionesJson = new()
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true
        };

        public LanzamientoService(SpaceXProvider provider)
        {
            _provider = provider;
        }

        // trae de spacex y guarda los nuevos
        public async Task<(int insertados, int omitidos)> SincronizarDesdeSpaceXAsync()
        {
            var todos = await _provider.ObtenerTodosAsync();

            var existentes = LeerTodos();
            var idsExistentes = existentes.Select(e => e.Id).ToHashSet();

            // Solo filtramos los que no esten en nuestro archivo
            var nuevos = todos.Where(l => !idsExistentes.Contains(l.Id)).ToList();

            if (nuevos.Count > 0)
            {
                foreach (var n in nuevos)
                {
                    n.Activo = true;
                    n.FechaRegistro = DateTime.UtcNow;
                }
                
                existentes.AddRange(nuevos);
                Guardar(existentes);
            }

            return (nuevos.Count, todos.Count - nuevos.Count);
        }

        // filtros opcionales, por defecto solo activos
        public List<Lanzamiento> ObtenerConFiltros(string? id, string? nombre, bool? proximo, DateTime? fecha, bool? activo, bool? exitoso, int? numeroVuelo)
        {
            var lista = LeerTodos();
            bool filtroActivo = activo ?? true;

            var resultado = lista.Where(l => l.Activo == filtroActivo);

            if (!string.IsNullOrWhiteSpace(id))
                resultado = resultado.Where(l => l.Id == id);
            if (!string.IsNullOrWhiteSpace(nombre))
                resultado = resultado.Where(l => l.Nombre.Contains(nombre, StringComparison.OrdinalIgnoreCase));
            if (proximo.HasValue)
                resultado = resultado.Where(l => l.Proximo == proximo.Value);
            if (fecha.HasValue)
                resultado = resultado.Where(l => l.FechaUtc.HasValue && l.FechaUtc.Value.Date == fecha.Value.Date);
            if (exitoso.HasValue)
                resultado = resultado.Where(l => l.Exitoso == exitoso.Value);
            if (numeroVuelo.HasValue)
                resultado = resultado.Where(l => l.NumeroVuelo == numeroVuelo.Value);

            return resultado.ToList();
        }

        public Lanzamiento? Actualizar(string id, LanzamientoActualizarDto datos)
        {
            var lista = LeerTodos();
            var lanzamiento = lista.Find(l => l.Id == id);
            if (lanzamiento == null) return null;

            if (!string.IsNullOrWhiteSpace(datos.Nombre)) lanzamiento.Nombre = datos.Nombre;
            if (datos.FechaUtc.HasValue) lanzamiento.FechaUtc = datos.FechaUtc;
            if (datos.Proximo.HasValue) lanzamiento.Proximo = datos.Proximo.Value;
            if (datos.Exitoso.HasValue) lanzamiento.Exitoso = datos.Exitoso;
            if (datos.Detalles != null) lanzamiento.Detalles = datos.Detalles;
            if (datos.NumeroVuelo.HasValue) lanzamiento.NumeroVuelo = datos.NumeroVuelo.Value;

            Guardar(lista);
            return lanzamiento;
        }

        // borrado logico
        public bool Desactivar(string id)
        {
            var lista = LeerTodos();
            var lanzamiento = lista.Find(l => l.Id == id);

            if (lanzamiento == null || !lanzamiento.Activo) return false;

            lanzamiento.Activo = false;
            Guardar(lista);
            return true;
        }

        private List<Lanzamiento> LeerTodos()
        {
            if (!File.Exists(archivo)) return new();
            var contenido = File.ReadAllText(archivo);
            if (string.IsNullOrWhiteSpace(contenido)) return new();
            return JsonSerializer.Deserialize<List<Lanzamiento>>(contenido, opcionesJson) ?? new();
        }

        private void Guardar(List<Lanzamiento> lista)
        {
            var json = JsonSerializer.Serialize(lista, opcionesJson);
            File.WriteAllText(archivo, json);
        }
    }
}
