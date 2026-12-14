---
title: Exportar um vídeo
description: Como exportar um projeto do Beutl para um arquivo de vídeo
sidebar_position: 7
---

:::note
Em andamento
:::

Esta página explica como exportar um projeto criado no Beutl para um arquivo de vídeo.

1. Selecione **Exibir > Ferramentas > Exportar** para abrir a aba Exportar.
2. Escolha o caminho do arquivo de destino.
3. Selecione um codificador e ajuste as configurações detalhadas, se necessário.
4. Clique no botão **Exportar** para iniciar a exportação.

Durante a exportação, você pode continuar editando. A aba Exportar exibe o progresso, o tempo decorrido e restante, a contagem de quadros e o tamanho da saída, e o botão **Exportar** vira **Cancelar** até o fim da exportação. Consulte [Exportar](../reference/tool-tabs/output.md#progress).

Uma exportação em andamento também aparece em **Status** na barra de título, onde você pode interrompê-la, e continua se você fechar a aba ou a cena dela. O Beutl pergunta antes de sair enquanto uma exportação está em andamento. Consulte [Acompanhar exportações na barra de título](../reference/tool-tabs/output.md#title-bar).

Se uma cena contém conteúdo 3D que não pode ser renderizado, por exemplo porque o Vulkan não está disponível ou porque uma cena 3D exige um buffer maior do que a GPU suporta, a exportação é interrompida com um erro que explica a causa, em vez de gravar quadros sem o conteúdo 3D.

As novas configurações do codificador herdam a taxa de quadros, a taxa de amostragem de áudio e os canais de áudio da cena, então as cenas 5.1 e 7.1 [exportam seus canais surround](./multichannel-audio.md#export-it) por padrão. O FFmpeg oferece um seletor de codecs com busca e editores de opções específicos de cada codec, e o Windows também oferece suporte à codificação do Media Foundation. Consulte [Exportar](../reference/tool-tabs/output.md) para ver todas as opções e predefinições.

## Fonte {/* #source */}

- [`OutputViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/Tools/OutputViewModel.cs)
- [`Scene3DRenderNode.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Engine/Graphics3D/Scene3DRenderNode.cs) (conteúdo 3D que não pode ser renderizado)
- [`MFEncodingExtension.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Extensions.MediaFoundation/Encoding/MFEncodingExtension.cs)
- [`EncoderOptionsEditor.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Extensions.FFmpeg/PropertyEditors/EncoderOptionsEditor.cs)
- [`CodecPickerViewModel.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Extensions.FFmpeg/PropertyEditors/CodecPickerViewModel.cs)
- [`AudioEncoderSettings.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Media/Encoding/AudioEncoderSettings.cs)
