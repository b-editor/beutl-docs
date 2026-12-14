---
title: Monter avec des agents IA
description: Configurez un agent de programmation IA et modifiez votre projet Beutl en langage naturel
sidebar_position: 8
---

Des **agents de programmation IA** tels que Claude Code et Codex peuvent modifier directement des projets Beutl. Décrivez ce que vous voulez en langage courant — par exemple « fais apparaître le titre en fondu » ou « ajoute une vignette à chaque plan » — et l'agent applique ces modifications à votre projet ouvert. Les changements apparaissent **en direct dans l'aperçu et sur la timeline**, et chaque modification est enregistrée dans l'historique d'annulation : vous pouvez tout annuler à tout moment.

## Prérequis {/* #prerequisites */}

- Un agent de programmation IA installé sur votre ordinateur (comme [Claude Code](https://code.claude.com/docs/) ou Codex). Pour discuter avec lui dans l'onglet Agent de Beutl plutôt que dans un terminal, ajoutez-le comme [fournisseur](../advanced/ai-agents.md#providers).
- Un projet Beutl. Si vous n'en avez pas encore, consultez [Créer un projet](./create-project.md).

## 1. Installer l'intégration {/* #1-install-the-integration */}

1. Ouvrez **Paramètres → Agents d'IA**.
2. Sélectionnez votre **Agent** (Claude Code, Codex, Cursor, Gemini CLI et bien d'autres sont pris en charge).
3. Choisissez une **Portée de l'installation** :
   - **Projet** : installe dans un seul dossier de projet — idéal pour essayer.
   - **Global (profil utilisateur)** : rend l'intégration disponible dans tous les dossiers.
4. Laissez les **Composants** (Skills, Sous-agents, Serveur MCP) cochés et cliquez sur **Installer**.

L'installation ajoute les instructions de montage de Beutl et enregistre automatiquement les paramètres de connexion MCP de l'agent (en écrivant des fichiers de configuration ou en exécutant la commande d'enregistrement de l'agent). Si l'enregistrement automatique n'est pas disponible ou échoue, suivez les instructions manuelles affichées sur la page.

Si vous effectuez la mise à jour depuis preview.8, réinstallez l'intégration. L'ancienne connexion `beutl-live` et son jeton ont été remplacés par un unique serveur `beutl-agent`. Beutl sauvegarde automatiquement tout fichier de skill ou de sous-agent modifié avant de l'écraser.

## 2. Modifier avec l'agent {/* #2-edit-with-the-agent */}

1. Ouvrez votre projet dans Beutl.
2. Lancez votre agent dans le dossier du projet (l'[onglet Terminal](../reference/tool-tabs/terminal.md) intégré s'ouvre automatiquement dans le dossier du projet ; pour Claude Code, exécutez `claude`).
3. Décrivez les modifications souhaitées, par exemple :

```text
Ajoute un arrière-plan bleu foncé et un titre qui apparaît en fondu pendant la première seconde.
```

L'agent appelle les outils `list_instances` et `list_scenes` du serveur `beutl-agent` pour découvrir les instances de Beutl en cours d'exécution et leurs scènes, puis transmet les `instanceId` et `sceneId` sélectionnés avec chaque appel de modification. Si plusieurs projets ou scènes sont ouverts, indiquez à l'agent lequel modifier. Les changements se mettent à jour en temps réel dans l'aperçu et sur la timeline.

:::tip
Activez **Suivre les modifications MCP en direct (expérimental)** dans **Paramètres → Agents d'IA** pour suivre automatiquement les modifications de l'agent dans la scène active, la tête de lecture et l'éditeur de propriétés. Si l'agent omet `instanceId`, la modification s'exécute sans interface sur les fichiers du projet au lieu de modifier l'éditeur en cours d'exécution.
:::

## 3. Examiner le résultat {/* #3-review-the-result */}

- Chaque modification de l'agent est enregistrée dans l'**historique d'annulation** : appuyez sur `Ctrl + Z` (`Cmd + Z` sous macOS) pour annuler les changements indésirables.
- Même si les agents peuvent produire des images fixes et des storyboards pour vérifier leur travail, lisez toujours la scène vous-même avant de l'[exporter](./encode.md).

## En savoir plus {/* #learn-more */}

- [Monter avec des agents IA (avancé)](../advanced/ai-agents.md) — détails de la connexion, automatisation sans interface et référence complète des outils.

## Documents associés {/* #related-documents */}

- [Espace de travail IA intégré](../reference/tool-tabs/ai-workspace.md)

## Sources {/* #source */}

- [`AiAgentSettingsPageViewModel.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/ViewModels/SettingsPages/AiAgentSettingsPageViewModel.cs)
- [`LiveInstanceTools.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.AgentToolkit/Live/LiveInstanceTools.cs)
- [`AgentHostTools.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/AgentHost/AgentHostTools.cs)
- [`AgentEditFollower.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/AgentHost/AgentEditFollower.cs)
