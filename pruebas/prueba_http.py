"""Ejecutar contra una instancia .NET recién iniciada, con stock 1."""
import argparse
import json
import threading
from concurrent.futures import ThreadPoolExecutor
from urllib.error import HTTPError
from urllib.request import Request, urlopen


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--base", default="http://127.0.0.1:5080", help="URL de la demo local")
    args = parser.parse_args()
    base = args.base.rstrip("/")

    def consultar():
        with urlopen(base + "/estado", timeout=5) as response:
            return json.load(response)

    inicial = consultar()
    if inicial != {"stock": 1, "reservasGuardadas": 0}:
        raise SystemExit(f"Reiniciá el servidor para recuperar el stock inicial: {inicial}")

    barrera = threading.Barrier(2, timeout=5)

    def reservar(pedido):
        req = Request(
            base + "/reservas",
            data=json.dumps({"id": pedido}).encode(),
            headers={"Content-Type": "application/json"},
            method="POST",
        )
        barrera.wait()
        try:
            with urlopen(req, timeout=5) as response:
                return response.status, json.load(response)["resultado"]
        except HTTPError as response:
            with response:
                return response.code, json.load(response)["resultado"]

    with ThreadPoolExecutor(max_workers=2) as executor:
        respuestas = list(executor.map(reservar, ("PEDIDO-A", "PEDIDO-B")))

    esperado = [(200, "confirmada"), (409, "sin_stock")]
    estado = consultar()
    if sorted(respuestas) != esperado or estado != {"stock": 0, "reservasGuardadas": 1}:
        raise SystemExit(f"No se cumplió el contrato: {respuestas!r}; estado={estado!r}")

    print("Confirmadas: 1")
    print("Sin stock: 1")
    print(f"Stock final: {estado['stock']}")
    print(f"Reservas guardadas: {estado['reservasGuardadas']}")


if __name__ == "__main__":
    main()
