# Evidencias de ejemplo

- R1/R2: `python pruebas/prueba_http.py` contra la API recién iniciada.
- R3/R4: `dotnet run --project pruebas/Reglas`.
- R5: enviar un POST con ID vacío y otro con 65 caracteres; esperar 400 e inventario sin cambios.
- En la reproducción del 12/12/2026 se ejecutaron la prueba HTTP concurrente y las pruebas deterministas de reglas en .NET SDK 8.0.422 (Linux).
- La instalación fijada en Spec Kit 1.4.6 y la inicialización de la integración GitHub Copilot también se probaron en Linux con Bash; no se ejecutó Copilot durante la validación de este repositorio.
