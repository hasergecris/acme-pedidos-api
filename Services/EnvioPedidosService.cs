using System.Net.Http;
using System.Security;
using System.Text;
using System.Xml.Linq;
using Acme.PedidosApi.Models;

namespace Acme.PedidosApi.Services
{
    public class EnvioPedidosService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public EnvioPedidosService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        public async Task<EnviarPedidoResponse> EnviarPedidoAsync(EnviarPedidoRequest request)
        {
            var endpoint = _configuration["SoapSettings:Endpoint"]
                           ?? throw new InvalidOperationException("SoapSettings:Endpoint no configurado.");

            var soapAction = _configuration["SoapSettings:SoapAction"];

            // Construye ella peticion
            string soapEnvelope = BuildSoapRequest(request);

            var httpRequest = new HttpRequestMessage(HttpMethod.Post, endpoint)
            {
                Content = new StringContent(soapEnvelope, Encoding.UTF8, "text/xml")
            };

            if (!string.IsNullOrWhiteSpace(soapAction))
            {
                httpRequest.Headers.Add("SOAPAction", soapAction);
            }

            //  envia al servicio 
            var response = await _httpClient.SendAsync(httpRequest);
            response.EnsureSuccessStatusCode();

            string xmlResponse = await response.Content.ReadAsStringAsync();

            //  Parsea el xml 
            return ParseSoapResponse(xmlResponse);
        }

        private static string BuildSoapRequest(EnviarPedidoRequest r)
        {
            // Arma XML para consumo
            string Escape(string? v) => SecurityElement.Escape(v ?? string.Empty);

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                <soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:env=""http://WSDLs/EnvioPedidos/EnvioPedidosAcme"">
                   <soapenv:Header/>
                   <soapenv:Body>
                      <env:EnvioPedidoAcme>
                         <EnvioPedidoRequest>
                            <pedido>{Escape(r.NumPedido)}</pedido>
                            <Cantidad>{r.CantidadPedido}</Cantidad>
                            <EAN>{Escape(r.CodigoEAN)}</EAN>
                            <Producto>{Escape(r.NombreProducto)}</Producto>
                            <Cedula>{Escape(r.NumDocumento)}</Cedula>
                            <Direccion>{Escape(r.Direccion)}</Direccion>
                         </EnvioPedidoRequest>
                      </env:EnvioPedidoAcme>
                   </soapenv:Body>
                </soapenv:Envelope>";
        }

        private static EnviarPedidoResponse ParseSoapResponse(string xml)
        {
            var xdoc = XDocument.Parse(xml);

            var codigo = xdoc
                .Descendants()
                .FirstOrDefault(e => e.Name.LocalName == "Codigo")
                ?.Value;

            var mensaje = xdoc
                .Descendants()
                .FirstOrDefault(e => e.Name.LocalName == "Mensaje")
                ?.Value;

            return new EnviarPedidoResponse
            {
                CodigoEnvio = codigo,
                Estado = mensaje
            };
        }
    }
}
