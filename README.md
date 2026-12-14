# 05 · Las dos fichas van juntas

**Chasky Lab · Spec Kit** | Rama `episodio-05`

## Qué hace este paso

`/speckit-plan` traduce los requisitos a un diseño técnico y una estrategia de pruebas sin implementar todavía.

[Documentación oficial de GitHub Spec Kit](https://github.github.io/spec-kit/quickstart.html).

## Consigna

Usá en el chat:

```text
/speckit-plan Diseñá una API de demo local en .NET 8, en memoria y de un solo proceso, con una única operación protegida para decidir y registrar la reserva. Prepará una prueba HTTP concurrente y un reloj controlable.
```

Dibujá dónde se decide si hay stock y por qué dos operaciones no pueden confirmar a la vez.

## Cómo verificar tu entrega

Tu plan identifica estado, endpoints y el límite de un solo proceso. Si se replica el servicio, el bloqueo local ya no alcanza. Entregá el plan y una frase que explique ese límite.

Si no tenés Copilot, armá el plan a mano con los mismos criterios.

[Preparación común](docs/00-uso.md) · [Cómo compartir tu solución](CONTRIBUTING.md)
