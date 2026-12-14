---
title: Instalação
description: Como instalar e atualizar o Beutl
sidebar_position: 1
---

Esta página explica como instalar e atualizar o Beutl.

Nos comandos abaixo, substitua `{version}` pela versão do Beutl que você está instalando.

## Requisitos do sistema {/* #system-requirements */}

O Beutl é compatível com computadores x64 e ARM64. Em x64, o processador precisa oferecer suporte ao x86-64-v2 (as instruções CX16, POPCNT, SSE3, SSSE3, SSE4.1 e SSE4.2). Todos os processadores Intel e AMD ainda suportados pelos fabricantes incluem essas instruções; os últimos processadores sem elas deixaram de ter suporte por volta de 2013. Como o runtime .NET 11 incluído [as exige](https://learn.microsoft.com/dotnet/core/compatibility/jit/11/minimum-hardware-requirements), o Beutl 2.0.0-preview.12 e posteriores não iniciam em processadores x64 sem o x86-64-v2. Os requisitos do ARM64 não mudaram.

## Para Windows {/* #for-windows */}

Há versões para Windows em x64 e ARM64. Em um dispositivo ARM64, use um instalador com `arm64` no nome do arquivo.

### Usando o instalador independente (recomendado) {/* #using-the-standalone-installer-recommended */}

1. Baixe e execute `beutl-standalone-setup.exe` (ou `beutl-standalone-arm64-setup.exe` em ARM64).
2. Siga as instruções na tela para concluir a instalação.
3. Inicie o `Beutl.exe`.

O instalador pergunta quem deve ter acesso ao Beutl:

- **Instalar somente para mim** (recomendado): não exige privilégios de administrador e instala em `%LOCALAPPDATA%\Programs\Beutl`.
- **Instalar para todos os usuários**: exige privilégios de administrador e instala em `Program Files`.

Se o Beutl já estiver instalado, o instalador mantém o escopo de instalação existente sem perguntar de novo.

Todos os pacotes de versão incluem o runtime do .NET. Os instaladores leves e os arquivos dependentes de framework não são mais distribuídos; se você está atualizando de uma instalação leve ou portátil mais antiga no Windows, baixe o instalador independente.

## Para Debian e Ubuntu {/* #for-debian-and-ubuntu */}

O pacote Debian é compatível com Ubuntu 22.04, 24.04 e 26.04, além de Debian 12 e 13.

### Instalando pelo pacote Debian {/* #installing-from-debian-package */}

1. Baixe `beutl_{version}_amd64.deb` para x64 ou `beutl_{version}_arm64.deb` para ARM64. Ajuste o nome do arquivo no comando abaixo para corresponder ao que você baixou.
2. Execute os comandos a seguir:
```sh
sudo apt update
sudo apt install ./beutl_{version}_amd64.deb
```
3. A instalação está concluída.

### Instalação manual {/* #manual-installation */}

1. Baixe e extraia `Beutl-linux-x64-standalone-{version}.zip` ou `Beutl-linux-arm64-standalone-{version}.zip`, conforme a sua arquitetura.
2. Use `chmod` para conceder permissão de execução a `Beutl`, `Beutl.ExceptionHandler`, `Beutl.PackageTools.UI`, `Beutl.FFmpegWorker` e `Beutl.AgentToolkit.Mcp`.
3. Inicie o `Beutl`.

## Para Linux (Flatpak) {/* #for-linux-flatpak */}

O Flatpak permite instalar o Beutl em qualquer distribuição Linux, sem depender de um pacote específico da distribuição.

:::note
Requer o `flatpak` com o repositório remoto Flathub configurado. Na primeira instalação, o bundle baixa o runtime `org.gnome.Platform` 51 do Flathub.
:::

1. Baixe `Beutl-{version}.flatpak` para x64 ou `Beutl-arm64-{version}.flatpak` para ARM64 na página de versões. Ajuste o nome do arquivo no comando abaixo para corresponder ao que você baixou.
2. Instale o bundle para o usuário atual:
```sh
flatpak install --user Beutl-{version}.flatpak
```
3. Inicie o Beutl:
```sh
flatpak run net.beditor.Beutl
```

Após a instalação, o Beutl também aparece no menu de aplicativos do seu ambiente de desktop.

### Atualizando uma instalação Flatpak {/* #updating-a-flatpak-installation */}

O atualizador integrado do Beutl baixa o novo bundle Flatpak e o instala sobre a sua instalação de usuário ou de sistema existente para a arquitetura atual. Como nas outras atualizações (consulte [Atualizando o Beutl](#updating-beutl)), o bundle é baixado em segundo plano e a instalação aguarda a sua confirmação: clique em **Instalar** na notificação de atualização pronta ou na caixa de diálogo de atualização. Escolher **Mais tarde** mantém o bundle baixado até você sair do Beutl, e você pode instalá-lo depois pela caixa de diálogo de atualização (acessível pelo pop-up de [Status](../reference/index.md#application-status)). Quando a atualização terminar, reinicie o Beutl para usar a nova versão. A atualização para a preview.20 também baixa uma vez o runtime GNOME 51 (cerca de 166 MB), a menos que ele já esteja instalado.

As instalações em todo o sistema (o padrão do `flatpak install` e do GNOME Software) exigem privilégios de administrador. Depois de clicar em **Instalar**, o seu ambiente de desktop pede a senha uma vez. Se você cancelar ou a autenticação falhar, clique em **Tentar novamente** ou abra as **Notas de versão** para baixar e instalar a atualização manualmente.

## Para macOS {/* #for-macos */}

1. Baixe `Beutl.osx_arm64.app.zip` (Apple Silicon) ou `Beutl.osx_x64.app.zip` (Intel).
2. Clique duas vezes no arquivo baixado para extraí-lo.
3. Clique duas vezes em `Beutl.app` para iniciar o Beutl.

## Atualizando o Beutl {/* #updating-beutl */}

Quando o Beutl detecta uma nova versão na inicialização, ele baixa a atualização em segundo plano para que você possa continuar editando. Uma breve notificação **Baixando a atualização** (com um link para as **Notas de versão**) aparece, e o botão [Status](../reference/index.md#application-status) na barra de título exibe o progresso do download. As atualizações obrigatórias são baixadas da mesma forma, com **É necessário atualizar para continuar usando** acrescentado à notificação.

Se você prefere aprovar os downloads manualmente, desative **Baixar atualizações automaticamente** na página **Informações** das Configurações. O Beutl passa a exibir uma notificação com os botões **Baixar** e **Notas de versão**. Quando várias instâncias do Beutl estão em execução, apenas uma baixa automaticamente, enquanto as demais mostram um botão **Baixar**. Você pode abrir a caixa de diálogo de atualização a qualquer momento pelo pop-up de Status; clique em **Executar em segundo plano** para ocultá-la ou pressione `Esc` para cancelar a atualização.

Quando a atualização está pronta, uma notificação exibe a versão com as seguintes opções:

- **Reiniciar e atualizar**: fecha o Beutl, instala a atualização e inicia o Beutl novamente. No Windows, o instalador é executado silenciosamente, sem assistente, e mostra apenas o progresso e os erros. Nos pacotes Debian, esta opção aparece como **Iniciar instalador**: o Beutl é fechado e instala a atualização com o `apt` em um terminal (pedindo a sua senha), e depois você pode iniciar o Beutl novamente.
- **Atualizar ao sair**: instala a atualização depois que você salva o trabalho e sai do Beutl, deixando o Beutl fechado.
- **Notas de versão**: abre a página da versão e mantém a notificação visível.

As instalações Flatpak mostram **Instalar** e **Notas de versão**. Consulte [Atualizando uma instalação Flatpak](#updating-a-flatpak-installation).

Se as extensões instaladas estão sendo atualizadas junto com o Beutl, a notificação inclui a contagem, como **Atualizações de extensões incluídas (2)**. Consulte [Momento da atualização](../settings/extension.md#update-timing).

Se você adiar uma atualização, o Beutl reutiliza o arquivo em cache após uma reinicialização, em vez de baixá-lo novamente (os bundles Flatpak são baixados de novo). Se o download ou a preparação da atualização falhar, tanto a notificação quanto a caixa de diálogo exibem **Tentar novamente** junto com a etapa que falhou.

Na primeira vez que você inicia uma versão recém-publicada, uma notificação oferece um botão **Notas de versão** para abrir a página dessa versão.

## Antes de atualizar {/* #before-updating */}

**Os projetos salvos na 2.0.0-preview.16 exigem a 2.0.0-preview.15 ou posterior.** Se talvez você precise voltar para a preview.14 ou anterior, faça backup de toda a pasta do projeto antes de salvar na preview.16. Consulte [Estrutura do projeto](./project-structure.md#version-compatibility).

**Desde a preview.12, as compilações x64 exigem um processador com suporte ao x86-64-v2.** Consulte [Requisitos do sistema](#system-requirements).

Depois de atualizar para a preview.16, verifique as partes do projeto que usam estes recursos:

- **Vídeo**: vídeos com velocidade em quadros-chave podem exibir quadros de origem ligeiramente diferentes, porque as curvas de velocidade agora são integradas de forma exata. Consulte [Vídeo](../reference/library/drawables/sources/video.md).
- **Coordenadas polares**: redimensiona a saída por padrão, começa a envolver pelo topo e mapeia a borda superior da origem para a borda externa. Consulte [Coordenadas polares](../reference/library/filter-effects/polar-coordinates.md).
- **Atraso de animação**: o tempo de `From center` e a ordem de `Random` podem ser diferentes. Consulte [Atraso de animação](../reference/library/filter-effects/delay-animation.md).
- **Proxies**: gere novamente os proxies existentes após atualizar a partir da preview.15. Consulte [Proxies](../reference/tool-tabs/proxies.md).

Os projetos existentes também podem ter aparência diferente após a atualização para a preview.15:

- **Transições entre elementos de [Backdrop](../reference/library/drawables/sources/backdrop.md) (como duas camadas de ajuste)** agora combinam as camadas que estão abaixo delas. Cada lado renderiza as camadas subjacentes no seu próprio instante, evitando cortes bruscos no limite da transição. Um Fade entre duas camadas de ajuste agora passa pela transparência no ponto médio, e transições com movimento, como Push, movem as camadas subjacentes junto com cada lado quando **Limpar buffer** está desativado. Consulte [Transições](../reference/library/transitions/index.md#usage).
- **Transições entre grupos que usam um [Portal](../reference/library/portal/portal-object.md)** combinam da mesma forma as camadas subjacentes capturadas.
- **SVGs em pincéis de imagem e texturas 3D** agora são renderizados na densidade da tela e podem parecer mais nítidos. Consulte [Arquivos SVG](../reference/library/drawables/sources/image.md#svg-files).

Os quadros-chave e as expressões agora funcionam juntos: adicionar quadros-chave a uma propriedade com expressão preserva a expressão, e adicionar uma expressão preserva os quadros-chave existentes. Consulte [Expressões](./keyframe.md#expressions).

No Windows, **Reiniciar e atualizar** agora instala sem exibir o assistente de instalação e reinicia o Beutl automaticamente (a atualização *para* a preview.15 ainda mostra o assistente, porque a versão mais antiga é quem inicia o instalador). As novas instalações usam o usuário atual por padrão, enquanto as instalações para todos os usuários já existentes continuam em todo o sistema. Consulte [Para Windows](#for-windows).

No Windows 11, os gestos de pinça do touchpad de precisão agora aplicam zoom na linha do tempo, no Editor de gráfico, no grafo de nós, na pré-visualização, no editor de caminhos e na forma de onda de **Dividir automaticamente por silêncio**, como no trackpad do macOS. No restante da janela, a pinça não aciona mais `Ctrl` + roda do mouse (evitando alterações involuntárias de números ou a rolagem de listas). No Windows 10, a pinça ainda funciona como `Ctrl` + roda do mouse.

Se você usa um agente de programação com IA, [reinstale a integração dele com o Beutl](../advanced/ai-agents.md) após a atualização.

## Fonte {/* #source */}

- [`FlatpakUpdater.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/Services/FlatpakUpdater.cs)
- [`AppUpdateController.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/Services/AppUpdateController.cs) / [`StartupNotificationService.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/Services/StartupNotificationService.cs)
- [`UpdateDialogViewModel.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/ViewModels/Dialogs/UpdateDialogViewModel.cs)
- [`release.yml`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/.github/workflows/release.yml)
- [`build-debian-package.yml`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/.github/workflows/build-debian-package.yml)
- [`build-flatpak-package.yml`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/.github/workflows/build-flatpak-package.yml)
- [`Build.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/nukebuild/Build.cs)
- [`global.json`](https://github.com/b-editor/beutl/blob/70d09a97d4491bf6616e248fec809faa58e47db7/global.json)
- [`FileFormat.cs`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl.Core/Serialization/FileFormat.cs)
- [`AppUpdateController.cs`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl/Services/AppUpdateController.cs) / [`UpdateConfig.cs`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl.Configuration/UpdateConfig.cs) / [`InformationPage.axaml`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl/Pages/SettingsPages/InformationPage.axaml)
- [`BitmapColorSpaceMapping.cs`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl.Engine/Media/BitmapColorSpaceMapping.cs)
- [`CheckForUpdatesTask.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl/Services/StartupTasks/CheckForUpdatesTask.cs) / [`AppUpdateController.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl/Services/AppUpdateController.cs) / [`UpdateDialogViewModel.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl/ViewModels/Dialogs/UpdateDialogViewModel.cs) / [`UpdateDownloadCache.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl/Services/UpdateDownloadCache.cs)
- [`FileFormat.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Core/Serialization/FileFormat.cs) / [`ProxyStoreIndex.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Engine/Media/Proxy/ProxyStoreIndex.cs) / [`UpdateConfig.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Configuration/UpdateConfig.cs)
- [`LayerEffect.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Engine/Graphics/FilterEffects/LayerEffect.cs) / [`Clipping.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Engine/Graphics/FilterEffects/Clipping.cs)
- [`beutl-setup.iss`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/nukebuild/beutl-setup.iss) / [`UpdateDialogViewModel.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl/ViewModels/Dialogs/UpdateDialogViewModel.cs) / [`DebianPackageInstaller.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl/Services/DebianPackageInstaller.cs)
- [`FileFormat.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Core/Serialization/FileFormat.cs) / [`ElementTransitions.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.ProjectSystem/ProjectSystem/ElementTransitions.cs) / [`NativeScrollInput.Windows.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Editor.Components/Helpers/NativeScrollInput.Windows.cs)
- [`FileFormat.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Core/Serialization/FileFormat.cs)
- [`net.beditor.Beutl.yml`](https://github.com/b-editor/beutl/blob/97ec3fb0e4a778a68c5de64aec537ec862dfdc5e/packages/flatpak/net.beditor.Beutl.yml)
