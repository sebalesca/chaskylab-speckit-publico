# 01 · La última caja

**Chasky Lab · Spec Kit** | Rama `episodio-01`

SDD significa desarrollo guiado por especificaciones: antes de pedirle a la IA que programe, definimos qué tiene que pasar y cómo vamos a comprobarlo. GitHub Spec Kit nos ayuda a llevar esa especificación a un plan y a tareas concretas. En nuestra feria, la primera regla es simple: si dos clientes piden el último par, solo uno puede reservarlo.

Para profundizar: [Introducción a SDD y GitHub Spec Kit (Microsoft Learn, en español)](https://learn.microsoft.com/es-es/training/modules/spec-driven-development-github-spec-kit-greenfield-intro/).

## Qué hace este paso

`uv tool install` instala la CLI; `specify version` comprueba que responde y `specify init` prepara la carpeta y la integración con el agente. Estos pasos van en la terminal.

[Documentación oficial de GitHub Spec Kit](https://github.com/github/spec-kit/blob/v1.4.6/docs/installation.md).

## Consigna

Inicializá un proyecto sintético de Spec Kit para Copilot. No toques el repo de tu trabajo. Instalá [uv](https://docs.astral.sh/uv/getting-started/installation/) si no está disponible.

En la terminal:

```sh
uv tool install specify-cli --from git+https://github.com/github/spec-kit.git@v1.4.6
specify version
specify init chaskylab-reservas --integration copilot --script ps
cd chaskylab-reservas
```

En Windows, `--script ps` requiere PowerShell 7+; en Bash usá `--script sh`. Abrí esa carpeta en tu editor. En Copilot Chat, confirmá que se puede elegir una habilidad `/speckit-...`, sin ejecutarla todavía.

## Cómo verificar tu entrega

La versión y la carpeta de inicialización aparecen; distinguís `specify init` (terminal) de `/speckit-...` (chat). Entregá únicamente un resumen de versión y de comprobaciones, sin capturas con datos de tu cuenta.



[Preparación común](docs/00-uso.md) · [Cómo compartir tu solución](CONTRIBUTING.md)
