---
title: Edição com agentes de IA
description: Configure um agente de programação com IA e edite seu projeto do Beutl usando linguagem natural
sidebar_position: 8
---

**Agentes de programação com IA**, como o Claude Code e o Codex, podem editar projetos do Beutl diretamente. Descreva o que você quer em linguagem simples, por exemplo "faça o título aparecer com fade" ou "adicione uma vinheta a todos os planos", e o agente aplica essas edições ao projeto aberto. As alterações aparecem **ao vivo na pré-visualização e na linha do tempo**, e cada edição fica registrada no histórico de desfazer, para que você possa reverter qualquer coisa a qualquer momento.

## Pré-requisitos {/* #prerequisites */}

- Um agente de programação com IA instalado no computador (como o [Claude Code](https://code.claude.com/docs/) ou o Codex). Para conversar com ele na aba Agente do Beutl em vez de em um terminal, adicione-o como [provedor](../advanced/ai-agents.md#providers).
- Um projeto do Beutl. Se você ainda não tem um, consulte [Criar um projeto](./create-project.md).

## 1. Instale a integração {/* #1-install-the-integration */}

1. Abra **Configurações → Agentes de IA**.
2. Selecione o seu **Agente** (há suporte para Claude Code, Codex, Cursor, Gemini CLI e muitos outros).
3. Escolha um **Escopo de instalação**:
   - **Projeto**: instala em uma única pasta de projeto, o ideal para experimentar.
   - **Global (perfil do usuário)**: disponibiliza a integração em todas as pastas.
4. Mantenha **Componentes** (Skills, Subagentes, servidor MCP) marcado e clique em **Instalar**.

A instalação adiciona as instruções de edição do Beutl e registra automaticamente as configurações de conexão MCP do agente (gravando arquivos de configuração ou executando o comando de registro do agente). Se o registro automático não estiver disponível ou falhar, siga as instruções manuais exibidas na página.

Se você atualizou a partir da preview.8, reinstale a integração. A antiga conexão `beutl-live` e seu token foram substituídos por um único servidor `beutl-agent`. O Beutl faz backup automático de qualquer arquivo de skill ou subagente modificado antes de sobrescrevê-lo.

## 2. Edite com o agente {/* #2-edit-with-the-agent */}

1. Abra o seu projeto no Beutl.
2. Inicie o agente dentro da pasta do projeto (a [aba Terminal](../reference/tool-tabs/terminal.md) integrada abre automaticamente na pasta do projeto; para o Claude Code, execute `claude`).
3. Descreva as edições que você quer, por exemplo:

```text
Add a dark blue background and a title that fades in over the first second.
```

O agente chama as ferramentas `list_instances` e `list_scenes` do servidor `beutl-agent` para descobrir as instâncias do Beutl em execução e suas cenas e, em seguida, passa o `instanceId` e o `sceneId` selecionados em cada chamada de edição. Se houver vários projetos ou cenas abertos, diga ao agente qual deles editar. As alterações são atualizadas em tempo real na pré-visualização e na linha do tempo.

:::tip
Ative **Acompanhar edições MCP ao vivo (experimental)** em **Configurações → Agentes de IA** para acompanhar automaticamente as edições do agente na cena ativa, no indicador de reprodução e no editor de propriedades. Se o agente omitir o `instanceId`, a edição é executada sem interface sobre os arquivos do projeto, em vez de modificar o editor em execução.
:::

## 3. Revise o resultado {/* #3-review-the-result */}

- Cada edição do agente fica registrada no **histórico de desfazer**: pressione `Ctrl + Z` (`Cmd + Z` no macOS) para desfazer qualquer alteração indesejada.
- Embora os agentes possam renderizar quadros estáticos e storyboards para inspecionar o próprio trabalho, sempre reproduza a cena você mesmo antes de [exportar](./encode.md).

## Saiba mais {/* #learn-more */}

- [Edição com agentes de IA (avançado)](../advanced/ai-agents.md): detalhes da conexão, automação sem interface e a referência completa das ferramentas.

## Documentos relacionados {/* #related-documents */}

- [Espaço de trabalho de IA integrado](../reference/tool-tabs/ai-workspace.md)

## Fonte {/* #source */}

- [`AiAgentSettingsPageViewModel.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/ViewModels/SettingsPages/AiAgentSettingsPageViewModel.cs)
- [`LiveInstanceTools.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.AgentToolkit/Live/LiveInstanceTools.cs)
- [`AgentHostTools.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/AgentHost/AgentHostTools.cs)
- [`AgentEditFollower.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/AgentHost/AgentEditFollower.cs)
