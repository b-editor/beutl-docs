---
title: Criar um projeto
description: Como criar e gerenciar projetos no Beutl
sidebar_position: 2
---

Para criar um projeto, selecione **Arquivo > Criar novo > Projeto…** na barra de menus ou clique em **Criar novo projeto** na tela inicial.

![Menu Criar novo projeto](_images/2.create-project/menu.png)

![Tela inicial Criar novo projeto](_images/2.create-project/start.png)

A caixa de diálogo **Criar novo projeto** exibe os [modelos](#templates) à esquerda e, à direita, o nome, o local e o formato do projeto, além do [layout dos painéis](#dock-layouts).

![Nome e local do projeto](_images/2.create-project/name-location.png)

1. Selecione um modelo para preencher previamente o tamanho, a taxa de quadros, a taxa de amostragem e os canais de áudio.
2. Informe o **Nome** e o **Local** do projeto. A linha de pré-visualização abaixo mostra o caminho da pasta que será criada.
3. Ajuste o **Tamanho**, a **Taxa de quadros**, a **Taxa de amostragem** ou os **Canais de áudio**, se necessário. Use o botão ao lado dos campos de tamanho para trocar a largura e a altura.
4. Escolha um **Layout dos painéis**.
5. Clique em **[Criar novo]** para criar o projeto.

![Opções de configuração](_images/2.create-project/options.png)

Essas configurações se aplicam à cena inicial do projeto. Cada cena mantém a própria taxa de quadros, taxa de amostragem e canais de áudio, que você pode alterar depois em [Configurações da cena](../reference/tool-tabs/scene-settings.md). A taxa de amostragem controla tanto o áudio da pré-visualização quanto a configuração padrão das novas exportações. Para a taxa de quadros, você pode escolher uma predefinição ou informar um inteiro positivo ou uma fração (como `30000/1001`).

**Canais de áudio** define a disposição dos alto-falantes da cena: **Mono**, **Estéreo**, **Surround 5.1** ou **Surround 7.1**. Consulte [Áudio multicanal](./multichannel-audio.md).

Se o Git estiver instalado, marque **Acompanhar o histórico com o Git** na parte inferior da caixa de diálogo para inicializar o controle de versão na criação do projeto. Consulte [Controle de versão](../reference/tool-tabs/version-control.md).

## Modelos {/* #templates */}

**Integrados** lista os modelos incluídos no Beutl. Todos os modelos integrados usam 44100 Hz e **Estéreo** por padrão.

| Modelo | Tamanho | Taxa de quadros |
|--------|---------|-----------------|
| Paisagem Full HD | 1920 × 1080 | 30 |
| Vertical curto | 1080 × 1920 | 30 |
| Quadrado | 1080 × 1080 | 30 |
| 4K UHD | 3840 × 2160 | 30 |
| Gameplay 60 fps | 1920 × 1080 | 60 |
| Cinema 21:9 | 2560 × 1080 | 24 |

Por padrão, a caixa de diálogo seleciona o último modelo que você usou (ou **Paisagem Full HD** no primeiro uso). Use a caixa **Pesquisar** para filtrar os modelos que contêm todas as palavras-chave digitadas; a comparação ignora maiúsculas e minúsculas, variantes de largura total e meia largura, e diferenças entre hiragana e katakana.

**Meus modelos** lista os seus modelos personalizados. Para salvar um projeto como modelo, abra-o e selecione **Arquivo > Salvar como modelo**. O Beutl salva um pacote `.beutl` com o nome do projeto no diretório `project-templates` dentro da pasta pessoal do Beutl (`~/.beutl` por padrão). Criar um projeto a partir de um modelo personalizado duplica esse projeto com o novo nome, portanto o tamanho, a taxa de quadros, a taxa de amostragem e os canais de áudio dele são exibidos somente para leitura.

Clique no botão **⋯** de qualquer modelo personalizado para renomeá-lo, mostrá-lo no gerenciador de arquivos ou excluí-lo. Excluir um modelo o remove da lista imediatamente, e você pode restaurá-lo com **Desfazer** até fechar a caixa de diálogo ou renomear/excluir outro modelo (momento em que o arquivo é removido permanentemente).

## Layouts dos painéis {/* #dock-layouts */}

O **Layout dos painéis** determina como as abas do editor são organizadas quando o novo projeto é aberto:

- **Paisagem** e **Retrato**: layouts padrão, com a [lista de projetos](#project-list) fechada. Até que você escolha um explicitamente, o Beutl seleciona **Retrato** se a altura for maior que a largura e **Paisagem** nos demais casos.
- **Agente**: coloca a aba Agente à esquerda, empilha a pré-visualização acima da linha do tempo e abre a lista de projetos ao lado do editor.
- **Layouts salvos**: os layouts personalizados salvos na aba [Layout dos painéis](../reference/tool-tabs/dock-layout.md) aparecem com os nomes com que foram salvos. Um layout salvo na preview.18 ou posterior também abre ou fecha a lista de projetos como estava quando você o salvou.
- **Modelo**: aparece e é selecionado automaticamente quando o modelo escolhido inclui um layout salvo próprio. A lista de projetos fica como você a usou por último.

## A tela inicial e os projetos recentes {/* #the-start-screen-and-recent-projects */}

A tela inicial oferece **Criar novo projeto**, **Abrir projeto**, **Clonar repositório** e **Tutoriais**. Ao lado deles, **Projetos** lista os seus projetos recentes (do mais recente para o mais antigo) como uma grade de miniaturas ou como uma lista. Alterne o modo de exibição com **Exibição em grade** e **Exibição em lista**; o Beutl lembra a sua preferência.

- Clique em um projeto uma vez (ou pressione `Enter` em um projeto selecionado) para abri-lo. Clicar com o botão direito abre o menu de contexto sem abrir o projeto.
- As miniaturas capturam o quadro exibido quando o projeto foi fechado pela última vez (ou o ponto médio dos elementos da cena, se nada aparecia no indicador de reprodução). Os projetos que ainda não foram fechados desde esta atualização mostram um espaço reservado. As miniaturas ficam na pasta `.beutl/thumbnails` do projeto.
- Enquanto você está conectado ao Beutl, a lista também exibe os seus repositórios do Beutl. Os projetos vinculados a um remoto Git do Beutl são marcados como **Cópia local**. Os repositórios que ainda não estão no computador aparecem depois dos projetos locais, marcados como **Nuvem**, com o horário da última atualização e a miniatura enviada mais recentemente (ou um ícone de nuvem, se não houver nenhuma). Clicar em uma entrada **Nuvem** abre a caixa de diálogo **Clonar repositório** com esse repositório já selecionado (consulte [Clonar um repositório](../reference/tool-tabs/version-control.md#cloning-a-repository)).

Para abrir outros tipos de arquivo, selecione **Arquivo > Abrir > Arquivo…**. Para adicionar uma cena a um projeto aberto, selecione **Arquivo > Criar novo > Cena…** ou **Cena > Criar novo…** e especifique o tamanho, a taxa de quadros, a taxa de amostragem e os canais de áudio dela.

Clicar com o botão direito em um projeto oferece **Abrir**, **Renomear…**, **Mostrar no Finder** (**Mostrar no Explorador de Arquivos** no Windows, **Mostrar no gerenciador de arquivos** no Linux), **Remover** e **Excluir do disco…**.

- **Renomear…**: renomeia o projeto. Consulte [Renomear projetos e cenas](#renaming).
- **Remover**: remove o projeto da lista de recentes e mantém os arquivos no disco. Se o projeto estiver carregado no momento, o Beutl salva as alterações e o fecha antes.
- **Excluir do disco…**: exclui o projeto permanentemente. A caixa de diálogo de confirmação indica se o Beutl excluirá a pasta inteira do projeto ou apenas o arquivo do projeto (quando ele fica em um diretório compartilhado). Se o projeto estiver carregado, confirmar o fecha e descarta as alterações não salvas.
- **Excluir repositório remoto…** (nos repositórios **Nuvem** e nos projetos **Cópia local**): exclui o repositório do Beutl depois que você confirma o nome dele. Qualquer cópia local permanece intacta no seu computador.

Nos repositórios **Nuvem**, o menu de contexto contém apenas **Clonar…** e **Excluir repositório remoto…**.

## Renomear projetos e cenas {/* #renaming */}

Para renomear o projeto aberto, escolha **Arquivo > Renomear projeto…** ou clique com o botão direito no nome do projeto na barra de título e escolha **Renomear…**. **Renomear…** no menu de botão direito da tela inicial e da [lista de projetos](#project-list) renomeia qualquer projeto da lista que esteja no seu computador; os repositórios **Nuvem** não podem ser renomeados ali.

A caixa de diálogo mostra o caminho que o projeto terá. Quando o projeto está em uma pasta própria com o mesmo nome, como `MyProject/MyProject.bep`, a pasta e o arquivo do projeto são renomeados juntos; caso contrário, apenas o arquivo do projeto é renomeado. Os arquivos ao lado dele, como o [arquivo de paletas](./project-structure.md#palettes-file), a miniatura da tela inicial e o estado de exibição, acompanham a mudança, e as listas de recentes também. Um projeto carregado é salvo, fechado, renomeado e aberto de novo. A renomeação é recusada enquanto uma exportação, um salvamento ou uma operação de controle de versão usa os arquivos do projeto.

Para renomear uma cena, escolha **Cena > Renomear cena…** ou clique no nome da cena na barra de título e pressione o botão **Renomear** ao lado dela. Da mesma forma, uma cena em uma pasta própria é renomeada junto com a pasta e, caso contrário, apenas o arquivo da cena é renomeado. O arquivo do projeto é atualizado para apontar para a cena renomeada.

## Alternar entre projetos {/* #project-list */}

Abrir ou criar outro projeto não fecha o atual. Ele continua carregado em segundo plano, com as abas, as edições não salvas e o histórico de desfazer preservados. Uma interação em andamento na aba Agente também continua enquanto o projeto dela está em segundo plano. Ela é interrompida quando você fecha esse projeto, o abre em outra janela ou o renomeia, e a conversa informa o motivo.

A barra lateral **Projetos** espelha a lista de projetos da tela inicial. Alterne-a com o botão **Expandir lista de projetos** / **Recolher lista de projetos** na barra de título e clique em qualquer projeto para mudar para ele (os projetos descarregados aparecem esmaecidos). A barra lateral não aparece junto com a tela inicial e, em janelas com menos de 1024 pixels de largura, fica oculta até ser aberta como uma sobreposição pela barra de título.

Arraste a borda direita da barra lateral para redimensioná-la entre 180 e 512 pixels. Ao lado do editor, ela para no ponto em que o editor ficaria mais estreito que 768 pixels. Arrastar a borda abaixo de 90 pixels fecha a barra lateral, e o botão da barra de título a abre de novo com a largura anterior. A largura vale para todos os projetos e não é sincronizada entre computadores. Um [layout dos painéis](../reference/tool-tabs/dock-layout.md) também pode abrir ou fechar a barra lateral.

Clicar com o botão direito em um projeto na barra lateral oferece **Abrir**, **Fechar projeto**, **Renomear…**, **Mostrar no Finder** (**Mostrar no Explorador de Arquivos** no Windows, **Mostrar no gerenciador de arquivos** no Linux), **Copiar caminho**, **Remover da lista**, **Excluir do disco…** e (para repositórios do Beutl) **Excluir repositório remoto…**. **Fechar projeto** descarrega o projeto da memória e o mantém na lista. Quando **Descarregar projetos inativos** está ativado nas [configurações do editor](../settings/editor.md), o Beutl também salva e descarrega automaticamente os projetos em segundo plano após um período de inatividade.

## Trabalhar com várias janelas {/* #windows */}

Um único Beutl pode ter várias janelas, cada uma com o seu projeto, lado a lado.

- **Nova janela**: **Arquivo > Nova janela** (também na paleta de comandos) abre uma janela com a tela inicial ao lado da atual. Ela não tem tecla padrão; atribua uma no mapa de teclas.
- **Abrir em nova janela**: clique com o botão direito em um projeto na barra lateral e escolha **Abrir em nova janela**. Um projeto que outra janela já mostra traz essa janela para a frente. Um projeto desta janela é salvo e fechado aqui primeiro e depois aberto em uma nova janela ao lado. A entrada fica oculta para um repositório que ainda não foi clonado, e a tela inicial não tem barra lateral.
- **Iniciar o Beutl novamente**: iniciar o Beutl enquanto ele está em execução abre uma janela no Beutl em execução, em vez de um segundo processo, e um arquivo `.bep` passado na inicialização abre em uma janela. Isso vale para o mesmo usuário, a mesma pasta pessoal do Beutl e a mesma pasta de instalação; uma compilação de desenvolvimento ou outro `BEUTL_HOME` continua sendo um processo separado. No macOS, abrir o aplicativo de novo ativa o que já está em execução, mas iniciar o executável diretamente de um terminal ignora isso e inicia um processo separado.
- **Fechar janela**: **Arquivo > Fechar janela** fecha a janela em que é usado, e fechar a última janela encerra o Beutl, também no macOS. Usa `Alt + F4` no Windows e no Linux e não tem tecla padrão no macOS. **Sair** encerra com todas as janelas e mantém `Cmd + Q` no macOS. Antes da preview.19, `Alt + F4` pertencia a **Sair** no Windows e no Linux; uma tecla que você mesmo atribuiu a **Sair** é mantida. Quando há exportações em andamento e uma de várias janelas é fechada, a pergunta é **Parar a exportação e fechar a janela?**, com **Parar e fechar**.
- **Cenas em janela própria**: **Cena > Abrir em janela própria**, ou o botão em uma linha da lista de cenas na barra de título, mostra outra cena do mesmo projeto em uma janela própria ao lado da janela principal, para que você edite as duas ao mesmo tempo. A janela principal volta para a cena que mostrava antes, e o comando fica indisponível para a última cena que a janela principal tem. Escolher a cena na lista de cenas, `Ctrl + Tab` ou um link para a cena traz a janela dela para a frente. Fechar essa janela mostra a cena de novo na janela principal, com o mesmo editor e o mesmo histórico de desfazer. Mudar a janela principal para outro projeto oculta as janelas das cenas, e voltar as mostra de novo; remover a cena ou fechar o projeto fecha a janela. O comando também não tem tecla padrão.
- **As janelas voltam**: o Beutl lembra quais cenas tinham janelas, e onde, no estado de exibição do projeto (a pasta `.beutl`), e as abre de novo quando você abre o projeto. Após uma falha, o aviso de recuperação oferece uma caixa de seleção para o projeto de cada janela, e cada um volta em uma janela própria; as janelas das cenas voltam como o projeto as deixou na última vez que foi fechado, porque uma falha não as salva.

## Fonte {/* #source */}

- [`EditorHostFallback.axaml`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/Views/EditorHostFallback.axaml) / [`.axaml.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/Views/EditorHostFallback.axaml.cs)
- [`ProjectThumbnailService.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/Services/ProjectThumbnailService.cs)
- [`MainViewExtension.cs`](https://github.com/b-editor/beutl/blob/043b8ec4842660e3dc0cc40e64d20c1cb0083023/src/Beutl/Services/PrimitiveImpls/MainViewExtension.cs) / [`WindowCommands.Menu.cs`](https://github.com/b-editor/beutl/blob/043b8ec4842660e3dc0cc40e64d20c1cb0083023/src/Beutl/ViewModels/WindowCommands.Menu.cs) / [`Strings.resx`](https://github.com/b-editor/beutl/blob/043b8ec4842660e3dc0cc40e64d20c1cb0083023/src/Beutl.Language/Strings.resx) (janelas)
- [`ProjectDiskDeletion.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl/Services/ProjectDiskDeletion.cs) / [`ProjectListViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/ProjectListViewModel.cs) (remoção e exclusão de um projeto carregado)
- [`ProjectListView.axaml`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/Views/ProjectListView.axaml) (a lista **Projetos** na barra lateral)
- [`MainViewModel.Menu.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/MainViewModel.Menu.cs) (o menu **Arquivo**)
- [`CreateNewProject.axaml`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/Views/Dialogs/CreateNewProject.axaml) / [`CreateNewProjectViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/Dialogs/CreateNewProjectViewModel.cs)
- [`ProjectTemplateItem.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/Dialogs/ProjectTemplateItem.cs) / [`ProjectTemplateLibrary.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/Services/ProjectTemplateLibrary.cs) (modelos)
- [`BuiltInDockLayout.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Editor.Components/DockLayoutTab/BuiltInDockLayout.cs) (layouts dos painéis)
- [`EditViewModel.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/ViewModels/EditViewModel.cs)
- [`OutputViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/Tools/OutputViewModel.cs)
- [`ProjectDiskRename.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl/Services/ProjectDiskRename.cs) / [`SceneDiskRename.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl/Services/SceneDiskRename.cs) / [`WindowCommands.Menu.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl/ViewModels/WindowCommands.Menu.cs) (renomeação)
- [`ProjectListViewModel.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl/ViewModels/ProjectListViewModel.cs) (a largura da barra lateral) / [`BuiltInDockLayout.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.Editor.Components/DockLayoutTab/BuiltInDockLayout.cs) (layouts e a lista de projetos)
- [`EditorHostFallback.Repositories.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl/Views/EditorHostFallback.Repositories.cs) / [`RecentProjectItem.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/RecentProjectItem.cs) (repositórios do Beutl na tela inicial)
