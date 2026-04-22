using System.Text.Json.Serialization;

namespace miApi.Models
{
    public class Lanzamiento
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;

        [JsonPropertyName("name")]
        public string Nombre { get; set; } = string.Empty;

        [JsonPropertyName("date_utc")]
        public DateTime? FechaUtc { get; set; }

        [JsonPropertyName("upcoming")]
        public bool Proximo { get; set; }

        [JsonPropertyName("success")]
        public bool? Exitoso { get; set; }

        [JsonPropertyName("details")]
        public string? Detalles { get; set; }

        [JsonPropertyName("flight_number")]
        public int NumeroVuelo { get; set; }

        // campos propios, no vienen de spacex
        public bool Activo { get; set; } = true;
        public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;
    }

    // para actualizar, todo opcional porque solo cambio lo que manden
    public class LanzamientoActualizarDto
    {
        public string? Nombre { get; set; }
        public DateTime? FechaUtc { get; set; }
        public bool? Proximo { get; set; }
        public bool? Exitoso { get; set; }
        public string? Detalles { get; set; }
        public int? NumeroVuelo { get; set; }
    }
}
