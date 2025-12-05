using Acme.PedidosApi.Models;
using Acme.PedidosApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace Acme.PedidosApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PedidosController : ControllerBase
    {
        private readonly EnvioPedidosService _envioPedidosService;

        public PedidosController(EnvioPedidosService envioPedidosService)
        {
            _envioPedidosService = envioPedidosService;
        }

        [HttpPost("enviar")]
        public async Task<ActionResult<EnviarPedidoResponseWrapper>> Enviar([FromBody] EnviarPedidoRequestWrapper wrapper)
        {
            if (wrapper?.EnviarPedido == null)
                return BadRequest("El objeto enviarPedido es obligatorio.");

            var respuesta = await _envioPedidosService.EnviarPedidoAsync(wrapper.EnviarPedido);

            var result = new EnviarPedidoResponseWrapper
            {
                EnviarPedidoRespuesta = respuesta
            };

            return Ok(result);
        }
    }
}
