namespace PuestoDemo;

public sealed record Pedido(string Id);
public sealed record Reserva(string Id, DateTimeOffset VenceUtc);
public sealed record EstadoPuesto(int Stock, int ReservasGuardadas);

public sealed class Puesto(TimeProvider reloj)
{
    private const int StockInicial = 1;
    private static readonly TimeSpan Vigencia = TimeSpan.FromMinutes(15);
    private readonly object bloqueo = new();
    private readonly Dictionary<string, Reserva> activas = new(StringComparer.Ordinal);

    public Reserva? IntentarReservar(string id)
    {
        lock (bloqueo)
        {
            var ahora = reloj.GetUtcNow();
            LiberarVencidas(ahora);
            if (activas.TryGetValue(id, out var existente)) return existente;
            if (activas.Count >= StockInicial) return null;

            var nueva = new Reserva(id, ahora.Add(Vigencia));
            activas.Add(id, nueva);
            return nueva;
        }
    }

    public EstadoPuesto Estado()
    {
        lock (bloqueo)
        {
            LiberarVencidas(reloj.GetUtcNow());
            return new EstadoPuesto(StockInicial - activas.Count, activas.Count);
        }
    }

    private void LiberarVencidas(DateTimeOffset ahora)
    {
        foreach (var id in activas.Values.Where(reserva => reserva.VenceUtc <= ahora)
                                        .Select(reserva => reserva.Id).ToArray())
            activas.Remove(id);
    }
}
