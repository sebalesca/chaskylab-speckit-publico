# 09 · El último par, a prueba

**Chasky Lab · Spec Kit** | Rama `episodio-09`

## Qué hace este paso

Este episodio no usa un comando de Spec Kit. `dotnet run` arranca la API y `python pruebas/prueba_http.py` comprueba la regla con dos pedidos simultáneos.

[Documentación oficial de GitHub Spec Kit](https://github.github.io/spec-kit/quickstart.html).

## Consigna

Arrancá la API local con stock inicial, seguí los comandos de abajo y ejecutá `python pruebas/prueba_http.py`. La barrera libera dos solicitudes de IDs distintos. Podés agregar una comprobación de tu elección sin cambiar el resultado de la demo.

## Cómo verificar tu entrega

Debe haber una respuesta 200, una 409, stock final 0 y una reserva guardada. Quién gana puede variar. Reiniciá el servidor entre repeticiones. Entregá las cuatro líneas del resultado sin datos de cuentas reales.

### Comandos

Terminal 1:

```sh
dotnet run --project src/Puesto --no-launch-profile --urls http://127.0.0.1:5080
```

Terminal 2:

```sh
python pruebas/prueba_http.py
```

[Preparación común](docs/00-uso.md) · [Cómo compartir tu solución](CONTRIBUTING.md)
