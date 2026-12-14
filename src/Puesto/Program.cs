using PuestoDemo;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton(new Puesto(TimeProvider.System));
var app = builder.Build();

app.MapGet("/estado", (Puesto puesto) => Results.Ok(puesto.Estado()));

app.MapPost("/reservas", (Pedido pedido, Puesto puesto) =>
{
    if (string.IsNullOrWhiteSpace(pedido.Id) || pedido.Id.Length > 64)
        return Results.BadRequest(new { resultado = "id_invalido" });
    var reserva = puesto.IntentarReservar(pedido.Id.Trim());
    return reserva is null
        ? Results.Conflict(new { resultado = "sin_stock" })
        : Results.Ok(new { resultado = "confirmada", reserva.Id, reserva.VenceUtc });
});

app.Run();
