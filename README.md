API desarrollada como parte del ejercicio técnico.
Permite recibir pedidos y simular la respuesta de un servicio externo.

Tecnologías utilizadas

.NET 9

ASP.NET Core Web API

C#

Docker / Docker Desktop

HttpClient

Minimal Hosting Model

 Estructura del proyecto
Acme.PedidosApi/
│
├── Controllers/
│   └── PedidosController.cs
│
├── Models/
│   ├── EnviarPedidoRequest.cs
│   └── EnviarPedidoResponse.cs
│
├── Services/
│   └── EnvioPedidosService.cs
│
├── Dockerfile
├── Program.cs
├── appsettings.json
└── Acme.PedidosApi.http

▶️ Ejecutar sin Docker (modo desarrollo)

En la raíz del proyecto:

dotnet run


La API quedará disponible en:

http://localhost:8080

 Docker (modo producción)

1️⃣ Construir la imagen
docker build -t acme-pedidos-api .

Ejecutar el contenedor
docker run -d -p 8080:8080 --name acme-pedidos acme-pedidos-api


 Ver logs del contenedor
docker logs acme-pedidos


POST /api/pedidos/enviar
Body:
{
  "enviarPedido": {
    "numPedido": "75630275",
    "cantidadPedido": 1,
    "codigoEAN": "00110000765191002104587",
    "nombreProducto": "Armario INVAL",
    "numDocumento": "11139987400",
    "direccion": "CR 72B 45 12 APT 301"
  }
}

Respuesta:
{
  "enviarPedidoRespuesta": {
    "codigoEnvio": "SCG9A",
    "estado": "Pedido Recibido"
  }
}


Dentro del proyecto hay un archivo:

Acme.PedidosApi.http


Contiene una prueba lista para ejecutar desde Visual Studio:

POST http://localhost:8080/api/pedidos/enviar
Content-Type: application/json

{
  "enviarPedido": {
    "numPedido": "75630275",
    "cantidadPedido": 1,
    "codigoEAN": "00110000765191002104587",
    "nombreProducto": "Armario INVAL",
    "numDocumento": "11139987400",
    "direccion": "CR 72B 45 12 APT 301"
  }
}



El proyecto está preparado para ejecutarse en modo producción dentro de Docker.

Se usa HttpClient inyectado mediante AddHttpClient.

Se exponen explícitamente los puertos 8080 y 8081 (solo 8080 se usa).