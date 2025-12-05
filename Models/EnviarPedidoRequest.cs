using System.Text.Json.Serialization;

namespace Acme.PedidosApi.Models
{
    public class EnviarPedidoRequestWrapper
    {
        [JsonPropertyName("enviarPedido")]
        public EnviarPedidoRequest EnviarPedido { get; set; } = new();
    }

    public class EnviarPedidoRequest
    {
        [JsonPropertyName("numPedido")]
        public string NumPedido { get; set; } = string.Empty;

        [JsonPropertyName("cantidadPedido")]
        public int CantidadPedido { get; set; }

        [JsonPropertyName("codigoEAN")]
        public string CodigoEAN { get; set; } = string.Empty;

        [JsonPropertyName("nombreProducto")]
        public string NombreProducto { get; set; } = string.Empty;

        [JsonPropertyName("numDocumento")]
        public string NumDocumento { get; set; } = string.Empty;

        [JsonPropertyName("direccion")]
        public string Direccion { get; set; } = string.Empty;
    }
}
