using System.Text.Json.Serialization;

namespace Acme.PedidosApi.Models
{
    public class EnviarPedidoResponseWrapper
    {
        [JsonPropertyName("enviarPedidoRespuesta")]
        public EnviarPedidoResponse EnviarPedidoRespuesta { get; set; } = new();
    }

    public class EnviarPedidoResponse
    {
        [JsonPropertyName("codigoEnvio")]
        public string? CodigoEnvio { get; set; }

        [JsonPropertyName("estado")]
        public string? Estado { get; set; }
    }
}
