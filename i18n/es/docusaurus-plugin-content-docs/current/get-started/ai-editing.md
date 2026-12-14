---
title: Edición con agentes de IA
description: Configura un agente de codificación de IA y edita tu proyecto de Beutl con lenguaje natural
sidebar_position: 8
---

Los **agentes de codificación de IA**, como Claude Code y Codex, pueden editar proyectos de Beutl directamente. Describe lo que quieres con tus propias palabras (por ejemplo, «haz que el título aparezca con un fundido» o «agrega una viñeta a todos los planos») y el agente aplica esas ediciones a tu proyecto abierto. Los cambios se ven **en directo en la vista previa y en la línea de tiempo**, y cada edición queda registrada en el historial de deshacer, así que puedes revertir cualquier cosa en cualquier momento.

## Requisitos previos {/* #prerequisites */}

- Un agente de codificación de IA instalado en tu computadora (como [Claude Code](https://code.claude.com/docs/) o Codex). Para hablar con él en la pestaña Agente de Beutl en lugar de en una terminal, agrégalo como [proveedor](../advanced/ai-agents.md#providers).
- Un proyecto de Beutl. Si todavía no tienes uno, consulta [Crear un proyecto](./create-project.md).

## 1. Instalar la integración {/* #1-install-the-integration */}

1. Abre **Configuración → Agentes de IA**.
2. Selecciona tu **Agente** (se admiten Claude Code, Codex, Cursor, Gemini CLI y muchos otros).
3. Elige un **Ámbito de instalación**:
   - **Proyecto**: se instala en la carpeta de un solo proyecto; ideal para probarlo.
   - **Global (perfil de usuario)**: hace que la integración esté disponible en todas las carpetas.
4. Deja marcados los **Componentes** (Habilidades, Subagentes, Servidor MCP) y haz clic en **Instalar**.

La instalación agrega las instrucciones de edición de Beutl y registra automáticamente la configuración de conexión MCP del agente (escribiendo archivos de configuración o ejecutando el comando de registro del agente). Si el registro automático no está disponible o falla, sigue las instrucciones manuales que se muestran en la página.

Si actualizaste desde preview.8, vuelve a instalar la integración. La conexión `beutl-live` y el token anteriores se han sustituido por un único servidor `beutl-agent`. Beutl hace automáticamente una copia de seguridad de las habilidades o los subagentes que hayas modificado antes de sobrescribirlos.

## 2. Editar con el agente {/* #2-edit-with-the-agent */}

1. Abre tu proyecto en Beutl.
2. Inicia tu agente dentro de la carpeta del proyecto (la [pestaña Terminal](../reference/tool-tabs/terminal.md) integrada se abre automáticamente en la carpeta del proyecto; para Claude Code, ejecuta `claude`).
3. Describe las ediciones que quieres, por ejemplo:

```text
Add a dark blue background and a title that fades in over the first second.
```

El agente llama a las herramientas `list_instances` y `list_scenes` del servidor `beutl-agent` para descubrir las instancias de Beutl en ejecución y sus escenas, y después pasa el `instanceId` y el `sceneId` seleccionados en cada llamada de edición. Si tienes varios proyectos o escenas abiertos, indícale al agente cuál debe editar. Los cambios se actualizan en tiempo real en la vista previa y en la línea de tiempo.

:::tip
Activa **Seguir las ediciones de Live MCP (experimental)** en **Configuración → Agentes de IA** para seguir automáticamente las ediciones del agente en la escena activa, el cabezal de reproducción y el editor de propiedades. Si el agente omite `instanceId`, la edición se ejecuta sin interfaz sobre los archivos del proyecto en lugar de modificar el editor en ejecución.
:::

## 3. Revisar el resultado {/* #3-review-the-result */}

- Cada edición del agente queda registrada en el **historial de deshacer**: pulsa `Ctrl + Z` (`Cmd + Z` en macOS) para deshacer cualquier cambio no deseado.
- Aunque los agentes pueden renderizar fotogramas fijos y guiones gráficos para comprobar su trabajo, reproduce siempre la escena tú mismo antes de [exportar](./encode.md).

## Más información {/* #learn-more */}

- [Edición con agentes de IA (avanzado)](../advanced/ai-agents.md): detalles de la conexión, automatización sin interfaz y referencia completa de las herramientas.

## Documentos relacionados {/* #related-documents */}

- [Espacio de trabajo de IA integrado](../reference/tool-tabs/ai-workspace.md)

## Código fuente {/* #source */}

- [`AiAgentSettingsPageViewModel.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/ViewModels/SettingsPages/AiAgentSettingsPageViewModel.cs)
- [`LiveInstanceTools.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.AgentToolkit/Live/LiveInstanceTools.cs)
- [`AgentHostTools.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/AgentHost/AgentHostTools.cs)
- [`AgentEditFollower.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/AgentHost/AgentEditFollower.cs)
