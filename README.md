# 04 · El papel que vencía

**Chasky Lab · Spec Kit** | Rama `episodio-04`

## Qué hace este paso

`/speckit-clarify` hace explícitas las decisiones ambiguas en la especificación, como cuándo vence una reserva.

[Documentación oficial de GitHub Spec Kit](https://github.github.io/spec-kit/quickstart.html).

## Consigna

Usá en el chat:

```text
/speckit-clarify Concentrate en el vencimiento de una reserva y en qué pasa si el cliente reintenta con el mismo ID.
```

Adoptá 15 minutos para la práctica, definí qué ocurre exactamente al alcanzar el límite y decidí qué se devuelve si se repite un ID activo.

## Cómo verificar tu entrega

La especificación ya no deja dudas sobre qué pasa a los 14:59 y a los 15:00 desde la confirmación. Reenviar un ID activo no crea otra reserva. Entregá el diff de esas reglas.

Si no tenés Copilot, escribí la regla de vencimiento y los dos casos de borde en tu especificación.

[Preparación común](docs/00-uso.md) · [Cómo compartir tu solución](CONTRIBUTING.md)
