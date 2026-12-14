using PuestoDemo;

var reloj = new RelojDemo(new DateTimeOffset(2026, 12, 12, 12, 0, 0, TimeSpan.Zero));
var puesto = new Puesto(reloj);
Comprobar(puesto.Estado() == new EstadoPuesto(1, 0), "Stock inicial");
var primera = puesto.IntentarReservar("PEDIDO-A");
Comprobar(primera is not null, "Primera reserva");
Comprobar(puesto.IntentarReservar("PEDIDO-A") == primera, "Repetir el ID activo no duplica");
Comprobar(puesto.IntentarReservar("PEDIDO-B") is null, "Sin stock durante la vigencia");
reloj.Avanzar(TimeSpan.FromMinutes(14) + TimeSpan.FromSeconds(59));
Comprobar(puesto.Estado() == new EstadoPuesto(0, 1), "Sigue activa un segundo antes de vencer");
reloj.Avanzar(TimeSpan.FromSeconds(1));
Comprobar(puesto.Estado() == new EstadoPuesto(1, 0), "Vence exactamente a los 15 minutos");
Comprobar(puesto.IntentarReservar("PEDIDO-B") is not null, "Otro pedido puede reservar");
Console.WriteLine("OK: inicial, reintento, sin stock, vencimiento y liberación.");

static void Comprobar(bool condicion, string regla)
{
    if (!condicion) throw new InvalidOperationException(regla);
}

sealed class RelojDemo(DateTimeOffset ahora) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => ahora;
    public void Avanzar(TimeSpan lapso) => ahora = ahora.Add(lapso);
}
