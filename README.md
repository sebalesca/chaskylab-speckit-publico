# Chasky Lab · GitHub Spec Kit en 10 episodios

Dos clientes quieren el último par. El agente tiene que **planificar antes de programar** y demostrar que la aplicación confirma una sola reserva. Proyecto de práctica en español con datos inventados, ASP.NET Core 8 y una prueba concurrente reproducible.

## Cómo seguir la temporada

Consultá el capítulo, cambiá a su rama y abrí su `README.md`. Las ramas son puntos de partida de prácticas, **no** un historial lineal de lo que generó Copilot. La rama `main` contiene la implementación de referencia y los ejemplos de documentación para comparar después de intentar cada ejercicio.

| Capítulo | Rama | Entrega de práctica |
|---|---|---|
| [01 · La última caja](docs/01.md) | `episodio-01` | Inicializar el proyecto e identificar qué va en terminal y qué va en chat. |
| [02 · Una caja, una regla](docs/02.md) | `episodio-02` | Definir dos principios verificables. |
| [03 · Una sola promesa](docs/03.md) | `episodio-03` | Escribir la especificación en términos del usuario. |
| [04 · El papel que vencía](docs/04.md) | `episodio-04` | Aclarar vigencia y reintentos por ID. |
| [05 · Las dos fichas van juntas](docs/05.md) | `episodio-05` | Diseñar un plan que impida la doble reserva. |
| [06 · Antes del cartel, las fichas](docs/06.md) | `episodio-06` | Revisar requisitos y ordenar tareas. |
| [07 · La ficha que falta](docs/07.md) | `episodio-07` | Detectar y corregir una inconsistencia. |
| [08 · Primer día de prueba](docs/08.md) | `episodio-08` | Completar la implementación inicial. |
| [09 · El último par, a prueba](docs/09.md) | `episodio-09` | Ejecutar la prueba HTTP concurrente. |
| [10 · ¿Ya podemos abrir?](docs/10.md) | `episodio-10` | Comparar código con requisitos y verificar el cierre. |

En un clon de GitHub: `git switch episodio-01`. Para contribuir con soluciones, mirá [CONTRIBUTING.md](CONTRIBUTING.md); trabajá en tu fork y abrí un PR a la rama del episodio.

**Si recibiste un archivo `chaskylab-speckit-demo.bundle`**, ejecutá:

```sh
git clone chaskylab-speckit-demo.bundle chaskylab-speckit-demo
cd chaskylab-speckit-demo
git branch -a
git switch episodio-01
```

## Probar la referencia en `main`

Necesitás .NET SDK 8 y Python 3. No se usan tokens, dependencias de NuGet adicionales ni datos reales. Levantá una instancia nueva cuando repitas la prueba porque el stock inicial es en memoria.

Terminal 1:

```sh
dotnet run --project src/Puesto --no-launch-profile --urls http://127.0.0.1:5080
```

Terminal 2:

```sh
python pruebas/prueba_http.py
dotnet run --project pruebas/Reglas
```

Salida verificada de la prueba HTTP contra la API ASP.NET Core (el pedido que gana puede variar):

```text
Confirmadas: 1
Sin stock: 1
Stock final: 0
Reservas guardadas: 1
```

**Alcance.** Es una demo local de un solo proceso: no agrega autenticación, persistencia ni coordinación entre instancias. Los archivos de `ejemplos/` fueron escritos para enseñar y **no** son transcripciones de una ejecución de Copilot. Las pruebas de aplicación sí se ejecutaron. En los capítulos que usan Spec Kit, instalá la integración y ejecutá cada habilidad en tu propia sesión.

## Fuentes

- [GitHub Spec Kit: guía rápida](https://github.github.com/spec-kit/quickstart)
- [Instalación y versión fijada v1.4.6](https://github.com/github/spec-kit/blob/v1.4.6/docs/installation.md)
- [Microsoft Learn: desarrollo guiado por especificaciones, en español](https://learn.microsoft.com/es-es/training/modules/spec-driven-development-github-spec-kit-greenfield-intro/)

## Documentación oficial

- [Guía de GitHub Spec Kit](https://github.github.io/spec-kit/quickstart.html), con el recorrido de los comandos.
- [Referencia de la versión v1.4.6](https://github.com/github/spec-kit/blob/v1.4.6/README.md) y [licencia MIT](https://github.com/github/spec-kit/blob/v1.4.6/LICENSE).
