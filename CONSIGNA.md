<!-- Consigna de la rama episodio-05 -->

# 05 · Las dos fichas van juntas

**Consigna.** Usá en el chat:

```text
/speckit-plan Diseñá una API de demo local en .NET 8, en memoria y de un solo proceso, con una única operación protegida para decidir y registrar la reserva. Prepará una prueba HTTP concurrente y un reloj controlable.
```

Dibujá dónde se decide si hay stock y por qué dos operaciones no pueden confirmar a la vez.

**Comprobación.** Tu plan identifica estado, endpoints y el límite de un solo proceso. Si se replica el servicio, el bloqueo local ya no alcanza. Entregá el plan y una frase que explique ese límite.

[Preparación común](docs/00-uso.md) · [Contribuir](CONTRIBUTING.md)
