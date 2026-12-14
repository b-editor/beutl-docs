---
title: Materiais e modelos
description: Instale e gerencie materiais, modelos de objetos e extensões da loja de pacotes.
sidebar_position: 10
---

A loja de pacotes distribui **Extensões**, **Materiais** e **Modelos**. Um único pacote pode incluir materiais e modelos.

## Instalar um pacote {/* #install-a-package */}

1. Abra a janela **Extensões** em **Exibir → Extensões** na barra de menus (ela substitui o menu **Ferramentas**, que foi removido).
2. Em **Início**, selecione a aba **Extensões**, **Materiais** ou **Modelos** na parte superior.
3. Clique no cartão de um pacote para abrir a página de detalhes dele.
4. Escolha uma versão no seletor de versões abaixo dos botões do cabeçalho e clique em **Instalar**.

A página de detalhes usa um layout de coluna única: um cabeçalho com os botões de instalar, atualizar e desinstalar e o seletor de versões, seguido das capturas de tela (se houver), da descrição, das notas de versão da versão selecionada e de uma lista **Informações** com o nome, as versões, o site e as etiquetas. Os pacotes instalados também oferecem botões de atualizar e desinstalar.

A visualização **Biblioteca** organiza os itens instalados nas abas **Pacotes** e **Pacotes locais**, com **Verificar atualização** na barra de abas.

Para pesquisar pelo nome, use a caixa de pesquisa no canto superior direito da janela. Pressionar **`Ctrl + F`** (**`Cmd + F`** no macOS) coloca o foco na caixa de pesquisa e seleciona o texto dela, sem sair da página atual até você enviar uma pesquisa.

## Use os arquivos instalados {/* #use-the-installed-files */}

Abra a aba [Arquivos](../reference/tool-tabs/file-browser.md) e selecione a pasta fixada **Materiais** ou **Modelos**. Os materiais e os modelos de objetos instalados são agrupados por pacote: cada pacote tem uma pasta própria, que a aba Arquivos mostra com o nome que a loja dá ao pacote, no idioma do aplicativo. No disco, a pasta mantém o ID do pacote, que a aba também mostra até o Beutl saber o nome do pacote pela loja. Os menus de modelos, como [Adicionar de um modelo](../reference/tool-tabs/timeline.md#saving-clips-as-a-template) da linha do tempo, também agrupam os modelos por essas pastas.

Arraste qualquer arquivo de mídia compatível ou modelo de objeto diretamente para a linha do tempo. Os modelos de objetos podem exibir miniaturas de pré-visualização no navegador de arquivos.

## Alterações agendadas {/* #scheduled-changes */}

Algumas ações de instalação, atualização ou desinstalação não podem terminar enquanto o Beutl está em execução e ficam na fila para serem aplicadas ao sair. Enquanto há alterações na fila, **Reiniciar** aparece na linha do pacote em **Biblioteca** e acima de **Cancelar** na página de detalhes dele.

- Clicar em **Reiniciar** salva o seu trabalho e fecha o Beutl como **Sair**. As ferramentas de pacotes então aplicam todas as alterações da fila e limpam automaticamente os pacotes desnecessários (pausando apenas se um pacote exigir a aceitação de uma licença), terminando com **Iniciar o Beutl** ao lado de **Fechar**.
- Fechar o Beutl normalmente abre as ferramentas de pacotes e espera você clicar em **Iniciar**.

As alterações na fila persistem entre sessões. Para cancelar uma alteração agendada, selecione **Cancelar** no menu **…** da linha ou na página de detalhes do pacote.

## Atualizar extensões {/* #updating-extensions */}

As extensões instaladas pela loja são atualizadas automaticamente por padrão: o Beutl baixa as atualizações em segundo plano e as aplica na próxima inicialização, antes de abrir qualquer projeto. Para passar a receber apenas notificações, ou para atualizar as extensões somente junto com as atualizações do Beutl, ajuste o [Momento da atualização](../settings/extension.md#update-timing) em **Configurações → Extensões**.

As notificações de atualização têm como alvo a versão mais recente compatível com a sua versão do Beutl, e a página de detalhes seleciona inicialmente essa versão, enquanto o botão **Atualizar** da página de detalhes atualiza para a versão compatível que você selecionar. Os pacotes cujas versões mais novas só são destinadas a outras versões do Beutl não mostram atualização.

## Compatibilidade das extensões {/* #extension-compatibility */}

As extensões que dependem de APIs ausentes na sua versão instalada do Beutl não podem ser carregadas, instaladas nem atualizadas. Clique em **Detalhes** na notificação de erro para ver o pacote afetado e o relatório de compatibilidade e, em seguida, escolha uma versão compatível da extensão ou atualize o Beutl. Uma atualização rejeitada deixa a versão instalada anteriormente intacta.

Se pacotes incompatíveis da loja têm uma versão compatível mais nova disponível, o Beutl os consolida em um único aviso **É necessário atualizar os pacotes.** quando a verificação de atualizações termina. Clicar em **Abrir** leva direto para a **Biblioteca** e verifica as atualizações, de modo que os botões de atualização já estejam prontos. Os pacotes sem atualização disponível, assim como os pacotes instalados manualmente, continuam mostrando o erro completo.

## Documentos relacionados {/* #related-documents */}

- [Arquivos](../reference/tool-tabs/file-browser.md)
- [Publicar pacotes](../extensions/publish.md)

## Fonte {/* #source */}

- [`PackageKind.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl.Api/Services/PackageKind.cs)
- [`PackageInstaller.Data.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl.Api/Services/PackageInstaller.Data.cs)
- [`PackageDisplayNames.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.Api/Services/PackageDisplayNames.cs) (nomes dos pacotes)
- [`PackageDetailsPageViewModel.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl/ViewModels/ExtensionsPages/DiscoverPages/PackageDetailsPageViewModel.cs)
- [`DiscoverPage.axaml`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl/Pages/ExtensionsPages/DiscoverPage.axaml)
- [`PackageDetailsPage.axaml`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl/Pages/ExtensionsPages/DiscoverPages/PackageDetailsPage.axaml)
- [`LibraryPage.axaml`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl/Pages/ExtensionsPages/LibraryPage.axaml)
- [`PackageChangesQueue.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Api/Services/PackageChangesQueue.cs)
- [`MainViewModel.Shutdown.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/ViewModels/MainViewModel.Shutdown.cs)
- [`PackageOperationHandler.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/ViewModels/ExtensionsPages/PackageOperationHandler.cs)
- [`PackageOperationHandler.cs`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl/ViewModels/ExtensionsPages/PackageOperationHandler.cs) / [`LibraryPage.axaml`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl/Pages/ExtensionsPages/LibraryPage.axaml) / [`PackageDetailsPage.axaml`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl/Pages/ExtensionsPages/DiscoverPages/PackageDetailsPage.axaml)
- [`ResultPage.axaml`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl.PackageTools.UI/Views/ResultPage.axaml)
- [`AfterLoadingExtensionsTask.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/Services/StartupTasks/AfterLoadingExtensionsTask.cs)
- [`CheckForPackageUpdatesTask.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/Services/StartupTasks/CheckForPackageUpdatesTask.cs)
- [`ExtensionsPage.axaml.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl/Pages/ExtensionsPage.axaml.cs) / [`Release.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Api/Objects/Release.cs) / [`PackageDetailsPageViewModel.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl/ViewModels/ExtensionsPages/DiscoverPages/PackageDetailsPageViewModel.cs)
- [`CheckForPackageUpdatesTask.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl/Services/StartupTasks/CheckForPackageUpdatesTask.cs) / [`PackageManager.ExtensionUpdates.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Api/Services/PackageManager.ExtensionUpdates.cs)
