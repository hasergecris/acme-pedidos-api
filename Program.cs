using Acme.PedidosApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenAnyIP(8080);
});

builder.Services.AddControllers();
builder.Services.AddHttpClient<EnvioPedidosService>();

var app = builder.Build();

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
