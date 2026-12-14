<!-- Consigna de la rama episodio-01 -->

# 01 · La última caja

**Consigna.** Inicializá un proyecto sintético de Spec Kit para Copilot. No toques el repo de tu trabajo. Instalá [uv](https://docs.astral.sh/uv/getting-started/installation/) si no está disponible.

En la terminal:

```sh
uv tool install specify-cli --from git+https://github.com/github/spec-kit.git@v1.4.6
specify version
specify init chaskylab-reservas --integration copilot --script ps
cd chaskylab-reservas
```

En Windows, `--script ps` requiere PowerShell 7+; en Bash usá `--script sh`. Abrí esa carpeta en tu editor. En Copilot Chat, confirmá que se puede elegir una habilidad `/speckit-...`, sin ejecutarla todavía.

**Comprobación.** La versión y la carpeta de inicialización aparecen; distinguís `specify init` (terminal) de `/speckit-...` (chat). Entregá únicamente un resumen de versión y de comprobaciones, sin capturas con datos de tu cuenta.

[Preparación común](docs/00-uso.md) · [Contribuir](CONTRIBUTING.md)
