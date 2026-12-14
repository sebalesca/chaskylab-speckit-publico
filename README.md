# 10 · ¿Ya podemos abrir?

**Chasky Lab · Spec Kit** | Rama `episodio-10`

## Qué hace este paso

`/speckit-converge` compara lo implementado con lo pedido. Si encuentra brechas, puede agregar tareas de seguimiento; revisalas y verificá el resultado con pruebas.

[Documentación oficial de GitHub Spec Kit](https://github.github.io/spec-kit/quickstart.html).

## Consigna

En el chat, ejecutá `/speckit-converge` en tu proyecto Spec Kit. Revisá si quedaron requisitos o tareas sin cubrir; si aparecen tareas nuevas, revisalas antes de volver a implementar. Contrastá con la [matriz de ejemplo](ejemplos/specs/001-reserva/matriz.md).

## Cómo verificar tu entrega

Volvé a correr por tu cuenta las pruebas HTTP y de reglas; comprobá también que los IDs inválidos reciben 400 y que no cambian el estado. Entregá una tabla corta requisito / evidencia / pendiente. Una conclusión del agente no sustituye la prueba ejecutada.

Si no tenés Copilot, revisá la matriz a mano y usá [la guía de ejecución](docs/00-uso.md) y la ficha del capítulo 09 para repetir las pruebas. El comando de reglas es `dotnet run --project pruebas/Reglas`.

[Preparación común](docs/00-uso.md) · [Cómo compartir tu solución](CONTRIBUTING.md)
