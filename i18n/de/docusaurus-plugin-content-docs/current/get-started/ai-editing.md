---
title: Mit KI-Agenten bearbeiten
description: Richten Sie einen KI-Coding-Agenten ein und bearbeiten Sie Ihr Beutl-Projekt in natürlicher Sprache
sidebar_position: 8
---

**KI-Coding-Agenten** wie Claude Code und Codex können Beutl-Projekte direkt bearbeiten. Beschreiben Sie in einfachen Worten, was Sie möchten – zum Beispiel „Lass den Titel einblenden“ oder „Füge jeder Aufnahme eine Vignette hinzu“ –, und der Agent wendet diese Änderungen auf Ihr geöffnetes Projekt an. Die Änderungen erscheinen **live in der Vorschau und auf der Zeitleiste**, und jede Änderung wird im Rückgängig-Verlauf festgehalten, sodass Sie jederzeit alles zurücknehmen können.

## Voraussetzungen {/* #prerequisites */}

- Ein auf Ihrem Computer installierter KI-Coding-Agent (etwa [Claude Code](https://code.claude.com/docs/) oder Codex). Wenn Sie in Beutl im Agent-Tab statt in einem Terminal mit ihm sprechen möchten, fügen Sie ihn als [Anbieter](../advanced/ai-agents.md#providers) hinzu.
- Ein Beutl-Projekt. Falls Sie noch keines haben, siehe [Ein Projekt erstellen](./create-project.md).

## 1. Die Integration installieren {/* #1-install-the-integration */}

1. Öffnen Sie **Einstellungen → KI-Agenten**.
2. Wählen Sie Ihren **Agent** (unterstützt werden unter anderem Claude Code, Codex, Cursor und Gemini CLI).
3. Wählen Sie einen **Installationsbereich**:
   - **Projekt**: Installiert in einen einzelnen Projektordner – ideal zum Ausprobieren.
   - **Global (Benutzerprofil)**: Macht die Integration in allen Ordnern verfügbar.
4. Lassen Sie **Komponenten** (Skills, Subagents, MCP-Server) aktiviert und klicken Sie auf **Installieren**.

Bei der Installation werden Beutl-Bearbeitungsanweisungen hinzugefügt und die MCP-Verbindungseinstellungen des Agenten automatisch registriert (durch Schreiben von Konfigurationsdateien oder durch Ausführen des Registrierungsbefehls des Agenten). Ist die automatische Registrierung nicht verfügbar oder schlägt sie fehl, folgen Sie den manuellen Anweisungen auf der Seite.

Wenn Sie von preview.8 aktualisiert haben, installieren Sie die Integration neu. Die bisherige Verbindung `beutl-live` und das zugehörige Token wurden durch einen einzigen Server `beutl-agent` ersetzt. Beutl sichert geänderte Skill- oder Subagent-Dateien automatisch, bevor es sie überschreibt.

## 2. Mit dem Agenten bearbeiten {/* #2-edit-with-the-agent */}

1. Öffnen Sie Ihr Projekt in Beutl.
2. Starten Sie Ihren Agenten im Projektordner (der integrierte [Terminal-Tab](../reference/tool-tabs/terminal.md) öffnet sich automatisch im Projektordner – für Claude Code führen Sie `claude` aus).
3. Beschreiben Sie die gewünschten Änderungen, zum Beispiel:

```text
Füge einen dunkelblauen Hintergrund und einen Titel hinzu, der in der ersten Sekunde eingeblendet wird.
```

Der Agent ruft die Tools `list_instances` und `list_scenes` des Servers `beutl-agent` auf, um laufende Beutl-Instanzen und deren Szenen zu ermitteln, und übergibt bei jedem Bearbeitungsaufruf die ausgewählte `instanceId` und `sceneId`. Wenn Sie mehrere Projekte oder Szenen geöffnet haben, teilen Sie dem Agenten mit, welche er bearbeiten soll. Die Änderungen werden in Vorschau und Zeitleiste in Echtzeit aktualisiert.

:::tip
Aktivieren Sie unter **Einstellungen → KI-Agenten** die Option **Live-MCP-Änderungen verfolgen (experimentell)**, damit Beutl den Änderungen des Agenten automatisch über die aktive Szene, die Abspielposition und den Eigenschafteneditor folgt. Lässt der Agent `instanceId` weg, wird die Änderung headless auf die Projektdateien angewendet, statt den laufenden Editor zu ändern.
:::

## 3. Das Ergebnis prüfen {/* #3-review-the-result */}

- Jede Änderung des Agenten wird im **Rückgängig-Verlauf** festgehalten – drücken Sie `Ctrl + Z` (`Cmd + Z` unter macOS), um ungewollte Änderungen zurückzunehmen.
- Agenten können zwar Standbilder und Storyboards rendern, um ihre Arbeit zu prüfen, spielen Sie die Szene aber vor dem [Exportieren](./encode.md) immer selbst ab.

## Weitere Informationen {/* #learn-more */}

- [Mit KI-Agenten bearbeiten (Fortgeschrittene)](../advanced/ai-agents.md) – Verbindungsdetails, Headless-Automatisierung und die vollständige Tool-Referenz.

## Verwandte Dokumente {/* #related-documents */}

- [Integrierter KI-Arbeitsbereich](../reference/tool-tabs/ai-workspace.md)

## Quelle {/* #source */}

- [`AiAgentSettingsPageViewModel.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/ViewModels/SettingsPages/AiAgentSettingsPageViewModel.cs)
- [`LiveInstanceTools.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.AgentToolkit/Live/LiveInstanceTools.cs)
- [`AgentHostTools.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/AgentHost/AgentHostTools.cs)
- [`AgentEditFollower.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/AgentHost/AgentEditFollower.cs)
