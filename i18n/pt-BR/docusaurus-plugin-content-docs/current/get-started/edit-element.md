---
title: Editar elementos
description: 'Como adicionar efeitos e transformações a elementos, ajustar o tempo, dividir e recuperar elementos danificados'
sidebar_position: 5
---

Esta página explica como editar elementos na linha do tempo, incluindo adicionar efeitos e transformações, ajustar o tempo, dividir, renomear e recuperar dados ausentes ou danificados.

## Conhecimento prévio {/* #prerequisite-knowledge */}

Esta página usa o termo **objeto de desenho**. Consulte [Processo de renderização](../advanced/rendering-process.md) para mais detalhes.

![Editor de cena com um retângulo selecionado](./_images/editor-overview.png)

## Adicionar efeitos {/* #adding-effects */}

Primeiro, selecione o elemento de destino na linha do tempo para exibir as propriedades dele no editor de propriedades, à direita.

Para adicionar um efeito diretamente a um objeto de desenho, clique no botão `+` em **Efeitos de filtro** e escolha o efeito que deseja adicionar.

<video controls muted playsInline title="" src="_images/5.edit-element/add-effect-in-property-editor.mp4" />

Você também pode arrastar e soltar um efeito da Biblioteca em **Efeitos de filtro**.

<video controls muted playsInline title="" src="_images/5.edit-element/add-effect-via-library.mp4" />

## Transformação {/* #transform */}

As transformações permitem mover, girar, dimensionar ou distorcer um objeto.

Para adicionar uma transformação diretamente a um objeto de desenho, clique no botão `+` em **Transformação** e escolha o tipo de transformação.

Todo objeto novo já inclui as transformações **Mover**, **Rotação** e **Escala**, para que você ajuste a posição, a rotação e a escala dele imediatamente. Clicar em `+` sempre acrescenta outra transformação, em vez de substituir as existentes. Consulte [Transformações e efeitos](../reference/tool-tabs/element-property.md#transforms-and-effects).

### Editar transformações na pré-visualização {/* #editing-transforms-on-the-preview */}

Quando a ferramenta **Mover** da pré-visualização está ativa e a reprodução está parada, o Beutl exibe alças de transformação ao redor do objeto selecionado para que você o ajuste diretamente na tela:

- Arraste o **centro** para movê-lo (adiciona ou atualiza uma transformação `Translate`).
- Arraste a alça de um **canto ou de uma borda** para redimensioná-lo (adiciona ou atualiza uma transformação `Scale`).
- Arraste a alça de **rotação**, logo fora de um canto, para girá-lo (adiciona ou atualiza uma transformação `Rotation`).

Arrastar uma alça adiciona automaticamente a transformação correspondente se o objeto ainda não tiver uma. As transformações colocadas dentro de um efeito de filtro não podem ser editadas pela pré-visualização. As alças também aparecem sobre a [pré-visualização HDR](../settings/preview.md#hdr-preview). Em um trackpad do macOS, prender a rotação em incrementos com `Shift` oferece [resposta háptica](../reference/tool-tabs/timeline.md#trackpad-haptic-feedback).

<video controls muted playsInline title="" src="_images/5.edit-element/add-transform.mp4" />

## Escolher destinos de referência {/* #reference-targets */}

As propriedades que referenciam uma cena, um drawable, um efeito, uma transformação ou um pincel existente exibem um seletor de destino. Clique no campo de destino e escolha um objeto compatível na lista, ou clique no campo de novo para fechar a lista sem fazer alterações. As referências de cena listam todas as cenas do projeto, inclusive a que você está editando; uma cena que mostra a si mesma desenha [uma cópia de si mesma](../reference/library/references/scene-reference-video.md#referenced-scene-referencedscene). As referências de objeto listam os destinos compatíveis dentro da cena atual, e os destinos que causariam uma referência circular são excluídos automaticamente.

O campo exibe o nome do destino referenciado. Para limpá-lo, abra o menu de três pontos e escolha **Limpar referência**. Selecionar um destino cria um vínculo com o objeto existente, em vez de copiá-lo.

## Unidades de propriedade e campos de tempo {/* #property-units-and-time-fields */}

Quando uma propriedade define uma unidade, o rótulo dela mostra **(%)** para porcentagens, **(°)** para graus ou **(×)** para razões. Essas unidades também aparecem nos editores de portas de nós (por exemplo, a escala 2D usa porcentagens, enquanto a escala 3D usa razões).

As propriedades de tempo continuam exibindo e aceitando cadeias de tempo formatadas, como `00:00:01.500`. Embora a preview.9 armazene internamente o tempo de mídia como contagens inteiras de flicks, você não precisa digitar contagens de flicks nesses campos.

## Editar o tempo de um elemento {/* #editing-element-time */}

Arraste um elemento ou as bordas dele na linha do tempo para alterar o início e a duração.

Durante o arraste, os elementos se encaixam automaticamente nas bordas de outros elementos, no indicador de reprodução, nos marcadores, no início e no fim da cena e nas linhas da grade de BPM quando não há um alvo de encaixe mais próximo. Alterne o encaixe com o botão **Ímã** acima dos cabeçalhos das camadas ou com **Ímã** no menu de botão direito da área vazia da linha do tempo. Mantenha `Alt` pressionada durante o arraste para desativar o encaixe temporariamente; manter `Alt` pressionada ao arrastar o corpo de um elemento também o duplica. Consulte [Posicionar, mover e redimensionar](../reference/tool-tabs/timeline.md#placing-moving-and-resizing).

<video controls muted playsInline title="" src="_images/5.edit-element/move-element.mp4" />

## Dividir elementos {/* #splitting-elements */}

Para dividir um elemento, clique nele com o botão direito na linha do tempo e selecione Dividir no menu de contexto, ou pressione `Ctrl + K` (`Cmd + K` no macOS) para dividir o elemento selecionado no quadro atual.

![Elementos divididos](_images/5.edit-element/split-element.webp)

Para dividir automaticamente um elemento de áudio nos intervalos de silêncio, clique nele com o botão direito e selecione **Dividir automaticamente por silêncio…**. Consulte [Dividir automaticamente por silêncio](../reference/tool-tabs/silence-split.md).

## Renomear elementos {/* #renaming-elements */}

Você pode alterar o nome e a cor de um elemento pelo menu de botão direito dele.

Para renomear um elemento rapidamente, pressione `F2` (`Enter` no macOS) ou clique duas vezes no corpo dele. Observe que clicar duas vezes em uma transição ou em um limite compartilhado entre elementos adjacentes executa uma [operação de transição](../reference/tool-tabs/transition.md).

## Reconectar mídia ausente {/* #relinking-missing-media */}

Se um arquivo de origem foi movido ou não pode ser encontrado, clique em **Abrir ferramenta de reparo** na notificação de mídia ausente. A aba [Reconectar mídia ausente](../reference/tool-tabs/missing-media.md) permite escolher arquivos substitutos, revisar as correspondências sugeridas para outros arquivos ausentes e aplicar as correções.

## Recuperar elementos danificados {/* #recovering-damaged-elements */}

Se os dados de um elemento estão danificados ou exigem uma extensão ausente, as partes ilegíveis aparecem como elementos ou objetos de espaço reservado. Quando o Beutl consegue preservar com segurança os dados não reconhecidos, o elemento continua editável e mantém esses dados ao salvar, incluindo as propriedades comuns compatíveis nos espaços reservados.

Se salvar colocasse em risco a perda de dados carregados, o Beutl protege o arquivo original tornando o elemento somente leitura, permitindo apenas remover ou substituir o conteúdo ilegível. Restaure a extensão ausente ou o arquivo danificado e abra o projeto novamente, ou repare o conteúdo afetado; o restante da cena continua editável.

## Fonte {/* #source */}

- [`SceneRecovery.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.ProjectSystem/ProjectSystem/SceneRecovery.cs)
- [`ReferencePropertyEditorViewModel.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/PropertyEditors/ViewModels/ReferencePropertyEditorViewModel.cs)
- [`ReferencePropertyEditor.axaml`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/PropertyEditors/Views/ReferencePropertyEditor.axaml)
- [`PropertyEditorViewModel.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor/PropertyEditors/PropertyEditorViewModel.cs)
- [`MediaTimeEditor.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Controls/PropertyEditors/MediaTimeEditor.cs)
- [`TimelineTabExtension.Commands.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/TimelineTab/TimelineTabExtension.Commands.cs)
- [`SceneRecovery.ElementRestore.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.ProjectSystem/ProjectSystem/SceneRecovery.ElementRestore.cs)
- [`Element.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.ProjectSystem/ProjectSystem/Element.cs)
- [`MediaTimeJsonConverter.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Core/JsonConverters/MediaTimeJsonConverter.cs)
- [`SnapHelper.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Editor.Components/Helpers/SnapHelper.cs) (alvos de encaixe)
