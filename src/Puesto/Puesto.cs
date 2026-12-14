namespace PuestoDemo;

public sealed record Pedido(string Id);
public sealed record Reserva(string Id, DateTimeOffset VenceUtc);
public sealed record EstadoPuesto(int Stock, int ReservasGuardadas);

public sealed class Puesto(TimeProvider reloj)
{
    // Implementá confirmación, reintento y vencimiento según la consigna.
    public Reserva? IntentarReservar(string id) => null;
    public EstadoPuesto Estado() => new(1, 0);
}
