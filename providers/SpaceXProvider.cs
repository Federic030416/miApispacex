using miApi.Models;
using System.Text.Json;

namespace miApi.Providers
{
    // Carga de datos de la api de spacex
    public class SpaceXProvider
    {
        private readonly HttpClient _http;
        private readonly string urlLaunches = "https://api.spacexdata.com/v4/launches";
        private readonly string urlUpcoming = "https://api.spacexdata.com/v4/launches/upcoming";

        private static readonly JsonSerializerOptions opciones = new JsonSerializerOptions 
        { 
            PropertyNameCaseInsensitive = true 
        };

        public SpaceXProvider(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<Lanzamiento>> ObtenerTodosAsync()
        {
            // Peticiones de forma secuencial y muy paso a paso para claridad
            //Descargan el texto de internet y luego se deserializa 
            var launchesJson = await _http.GetStringAsync(urlLaunches);
            var upcomingJson = await _http.GetStringAsync(urlUpcoming);

            var launches = JsonSerializer.Deserialize<List<Lanzamiento>>(launchesJson, opciones) ?? new();
            var upcoming = JsonSerializer.Deserialize<List<Lanzamiento>>(upcomingJson, opciones) ?? new();

            // Combinar asegurando que no haya duplicados por Id en un diccionario temporal
            var todos = new Dictionary<string, Lanzamiento>();

            foreach (var item in launches)
            {
                todos[item.Id] = item;
            }

            foreach (var item in upcoming)
            {
                // Sobrescribe o agrega los próximos
                todos[item.Id] = item;
            }

            // Retornarlo como una lista normal
            return todos.Values.ToList();
        }
    }
}
