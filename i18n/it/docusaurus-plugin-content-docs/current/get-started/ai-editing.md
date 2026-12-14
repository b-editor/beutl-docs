---
title: Modificare con gli agenti IA
description: Configura un agente IA di programmazione e modifica il tuo progetto Beutl usando il linguaggio naturale
sidebar_position: 8
---

Gli **agenti IA di programmazione** come Claude Code e Codex possono modificare direttamente i progetti Beutl. Descrivi ciò che vuoi in linguaggio semplice, ad esempio "fai comparire il titolo in dissolvenza" o "aggiungi una vignettatura a ogni inquadratura", e l'agente applica le modifiche al progetto aperto. Le modifiche compaiono **in tempo reale nell'anteprima e sulla timeline**, e ogni modifica viene registrata nella cronologia di annullamento, così puoi tornare indietro in qualsiasi momento.

## Prerequisiti {/* #prerequisites */}

- Un agente IA di programmazione installato sul tuo computer (ad esempio [Claude Code](https://code.claude.com/docs/) o Codex). Per dialogare con l'agente nella scheda Agente di Beutl invece che in un terminale, aggiungilo come [provider](../advanced/ai-agents.md#providers).
- Un progetto Beutl. Se non ne hai ancora uno, vedi [Creare un progetto](./create-project.md).

## 1. Installa l'integrazione {/* #1-install-the-integration */}

1. Apri **Impostazioni → Agenti IA**.
2. Seleziona il tuo **Agente** (sono supportati Claude Code, Codex, Cursor, Gemini CLI e molti altri).
3. Scegli un **Ambito di installazione**:
   - **Progetto**: installa in una singola cartella di progetto, ideale per provare.
   - **Globale (profilo utente)**: rende l'integrazione disponibile in tutte le cartelle.
4. Lascia selezionati i **Componenti** (Skill, Subagenti, Server MCP) e fai clic su **Installa**.

L'installazione aggiunge le istruzioni di editing di Beutl e registra automaticamente le impostazioni di connessione MCP dell'agente (scrivendo file di configurazione o eseguendo il comando di registrazione dell'agente). Se la registrazione automatica non è disponibile o non riesce, segui le istruzioni manuali mostrate nella pagina.

Se hai aggiornato da preview.8, reinstalla l'integrazione. La precedente connessione `beutl-live` e il relativo token sono stati sostituiti da un unico server `beutl-agent`. Beutl esegue automaticamente il backup di tutti i file di skill o subagenti modificati prima di sovrascriverli.

## 2. Modifica con l'agente {/* #2-edit-with-the-agent */}

1. Apri il tuo progetto in Beutl.
2. Avvia l'agente all'interno della cartella del progetto (il [Terminale](../reference/tool-tabs/terminal.md) integrato si apre automaticamente nella cartella del progetto; per Claude Code, esegui `claude`).
3. Descrivi le modifiche che vuoi, ad esempio:

```text
Aggiungi uno sfondo blu scuro e un titolo che compare in dissolvenza nel primo secondo.
```

L'agente chiama gli strumenti `list_instances` e `list_scenes` del server `beutl-agent` per individuare le istanze di Beutl in esecuzione e le relative scene, poi passa a ogni chiamata di modifica l'`instanceId` e lo `sceneId` selezionati. Se hai più progetti o scene aperti, indica all'agente quale modificare. Le modifiche si aggiornano in tempo reale nell'anteprima e sulla timeline.

:::tip
Attiva **Segui le modifiche MCP in tempo reale (sperimentale)** in **Impostazioni → Agenti IA** per seguire automaticamente le modifiche dell'agente sulla scena attiva, sulla indicatore di riproduzione e nell'editor delle proprietà. Se l'agente omette `instanceId`, la modifica viene eseguita in modalità headless sui file di progetto invece di modificare l'editor in esecuzione.
:::

## 3. Controlla il risultato {/* #3-review-the-result */}

- Ogni modifica dell'agente viene registrata nella **cronologia di annullamento**: premi `Ctrl + Z` (`Cmd + Z` su macOS) per annullare le modifiche indesiderate.
- Anche se gli agenti possono renderizzare fotogrammi singoli e storyboard per controllare il proprio lavoro, riproduci sempre tu la scena prima di [esportare](./encode.md).

## Approfondimenti {/* #learn-more */}

- [Modificare con gli agenti IA (avanzato)](../advanced/ai-agents.md): dettagli di connessione, automazione headless e riferimento completo degli strumenti.

## Documenti correlati {/* #related-documents */}

- [Area di lavoro IA integrata](../reference/tool-tabs/ai-workspace.md)

## Sorgenti {/* #source */}

- [`AiAgentSettingsPageViewModel.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/ViewModels/SettingsPages/AiAgentSettingsPageViewModel.cs)
- [`LiveInstanceTools.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.AgentToolkit/Live/LiveInstanceTools.cs)
- [`AgentHostTools.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/AgentHost/AgentHostTools.cs)
- [`AgentEditFollower.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/AgentHost/AgentEditFollower.cs)
