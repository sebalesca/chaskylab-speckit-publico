# Especificación de ejemplo · Reserva del último par

## Historia
Como cliente quiero saber si conseguí la última unidad, para no confiar en una reserva imposible.

| ID | Criterio verificable |
|---|---|
| R1 | Con una unidad y dos pedidos simultáneos con IDs diferentes, exactamente uno obtiene confirmación y el otro recibe un rechazo explícito. |
| R2 | Después de ese caso hay stock cero y exactamente una reserva activa. |
| R3 | Repetir el ID de una reserva activa devuelve la misma reserva, sin consumir otro par. |
| R4 | La reserva vence exactamente a los 15 minutos y devuelve esa unidad al stock al consultar o intentar reservar. |
| R5 | Un ID vacío o superior a 64 caracteres se rechaza. |

Fuera de alcance: persistencia al reiniciar, autenticación, varios talles, ejecución en múltiples instancias. Todo usa datos ficticios.
