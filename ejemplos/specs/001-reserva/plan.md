# Plan técnico de ejemplo

- ASP.NET Core 8. `POST /reservas` devuelve 200 al confirmar, 409 sin stock y 400 por ID inválido. `GET /estado` devuelve stock disponible y cantidad de reservas activas.
- Una sola instancia local con estado en memoria. La lectura y modificación de la reserva se ejecutan bajo el mismo bloqueo. El stock disponible se deriva de la cantidad de reservas activas.
- Usar `TimeProvider` para que las pruebas adelanten el reloj sin esperar 15 minutos. Limpiar las reservas vencidas antes de consultar o reservar.
- Verificar concurrencia con dos peticiones HTTP liberadas por una barrera y validar el estado final. Probar vencimiento con un reloj controlado.
- En producción, sustituir este bloqueo local por persistencia y una garantía de atomicidad compartida entre instancias.
