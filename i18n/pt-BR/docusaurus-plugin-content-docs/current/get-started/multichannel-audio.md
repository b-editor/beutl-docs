---
title: Áudio multicanal
description: Misture em mono, estéreo, 5.1 ou 7.1, posicione os sons com a panorâmica, atribua canais de origem e exporte áudio surround.
sidebar_position: 11
---

Cada cena é mixada em uma única disposição de alto-falantes, e cenas diferentes do mesmo projeto podem usar disposições diferentes. O estéreo é o padrão; uma cena estéreo com as configurações de panorâmica padrão soa exatamente como antes de o suporte a áudio multicanal ser adicionado.

## Escolha a disposição dos alto-falantes {/* #choose-the-speaker-layout */}

| Disposição | Canais | Ordem dos canais |
|------------|--------|------------------|
| Mono | 1 | C |
| Estéreo | 2 | L, R |
| Surround 5.1 | 6 | L, R, C, LFE, Ls, Rs |
| Surround 7.1 | 8 | L, R, C, LFE, Lrs, Rrs, Ls, Rs |

Selecione a disposição em **Canais de áudio** ao [criar um projeto](./create-project.md) (para a cena inicial) ou ao criar uma nova cena. Para alterá-la depois, abra as [Configurações da cena](../reference/tool-tabs/scene-settings.md), escolha uma nova opção de **Canais de áudio** e clique em **Aplicar**. A alteração vale apenas para essa cena, pausa a reprodução e é registrada como uma única etapa de desfazer, junto com as outras alterações das configurações da cena.

## Posicione um som com a panorâmica {/* #place-a-sound-with-the-panner */}

Cada som tem uma seção **Panorâmica** abaixo dos efeitos de áudio na aba [Propriedade do elemento](../reference/tool-tabs/element-property.md). Expanda-a para ver um diagrama de alto-falantes da disposição da cena, junto com um botão arrastável.

- Arraste o botão para ajustar **Pan** e **Frente / trás** juntos em uma única etapa de desfazer. Clique duas vezes no diagrama para redefinir ambos para `0`.
- Use os campos numéricos abaixo do diagrama para valores exatos, quadros-chave e expressões. Definir uma expressão em **Pan** ou **Frente / trás** desativa o arraste do botão. Com quadros-chave, o arraste atualiza o quadro-chave no instante atual ou depois dele.

| Propriedade | Intervalo | Padrão | O que faz |
|-------------|-----------|--------|-----------|
| **Pan** | `-100` a `100` | `0` | Controla o equilíbrio entre esquerda e direita. Em `0`, os dois lados tocam com o nível total; em `100`, o lado esquerdo fica em silêncio. |
| **Frente / trás** | `0` a `100` | `0` | Move o som dos alto-falantes frontais para os surrounds com potência igual. No 7.1, `50` direciona para os alto-falantes laterais e `100` para os traseiros. |
| **Central** | `0` a `100` | `0` | Direciona parte da imagem frontal para o alto-falante central (reduzida à medida que **Pan** se afasta do centro). |
| **LFE** | `0` a `100` | `0` | Envia um sinal do som filtrado por um passa-baixa de 120 Hz para o canal LFE. |

Os controles de panorâmica disponíveis dependem tanto da disposição da cena quanto da quantidade de canais do som. Mesmo quando vários sons pertencem ao mesmo elemento, cada som tem a própria panorâmica:

| Cena | Som | Disponível |
|------|-----|------------|
| Mono | Qualquer | Nenhum (a panorâmica não tem efeito, então os controles ficam desativados). |
| Estéreo | Qualquer | **Pan** |
| 5.1 ou 7.1 | 1 ou 2 canais | As quatro propriedades |
| 5.1 ou 7.1 | 3 ou mais canais, grupo de sons ou referência de cena | Somente **Pan** (os canais existentes mantêm as posições originais dos alto-falantes). |

Os [efeitos de áudio](../reference/library/audio-effects/index.md) são aplicados depois da panorâmica, então em cenas surround eles processam todos os canais da cena. A saída principal limita as amostras à escala máxima, de modo que ganho alto ou 100% de feedback de atraso nunca ultrapasse 0 dBFS.

## Atribua canais de origem {/* #assign-source-channels */}

Os decodificadores integrados leem todos os canais de um arquivo de origem e os preservam até que a panorâmica os mapeie para a disposição da cena. Os objetos [Som](../reference/library/sounds/sound.md) também incluem uma seção recolhível **Atribuição de canais**, que permite direcionar canais específicos da origem, por exemplo extrair os canais 3 e 4 de uma gravação de câmera de quatro canais como estéreo.

1. Selecione um **Formato**: **Auto** (padrão, mantém os canais da origem), **Mono**, **Estéreo**, **5.1ch** ou **7.1ch**.
2. O Beutl preenche um mapeamento padrão para esse formato (Mono usa o canal 1; Estéreo usa os canais 1 e 2, ou o canal 1 nos dois lados para origens mono; 5.1 e 7.1 mapeiam cada alto-falante para o canal correspondente).
3. Altere qualquer linha para selecionar outro canal de origem ou **Nenhum** para silêncio. Os canais de origem são exibidos com rótulos de alto-falante quando disponíveis (como `3 (Ls)`) ou como números simples, caso contrário. Cada alteração é registrada como uma etapa de desfazer.

Origens ausentes ou ilegíveis oferecem apenas **Auto**. Como cada atribuição armazena a disposição de canais da origem, substituir o arquivo por outro com configuração de canais diferente volta para **Auto** até que seja atribuída de novo, impedindo que um "canal 3" salvo leia silenciosamente a faixa errada.

## Reproduza {/* #play-it-back */}

As cenas mono e estéreo sempre saem como estéreo. No Windows e no Linux, elas tocam pelos alto-falantes frontais esquerdo e direito de uma saída surround.

A reprodução de cenas 5.1 e 7.1 depende do sistema operacional:

- **Windows** (XAudio2) e **Linux** (OpenAL Soft incluído): envia diretamente quando o dispositivo de áudio oferece suporte a todos os alto-falantes da cena; caso contrário, o Beutl faz o downmix para a disposição do dispositivo. Em dispositivos estéreo, a reprodução usa o mesmo downmix ITU-R BS.775 das exportações estéreo (central e surrounds a 0,7071, LFE descartado).
- **macOS**: usa o `AVSampleBufferAudioRenderer` para passar a disposição surround completa ao macOS, o que permite o Áudio Espacial nos AirPods. Se o renderizador não iniciar em dois segundos, a reprodução volta para o OpenAL Soft.

Em cenas surround, a visualização Medidor da aba [Visualizador de áudio](../reference/tool-tabs/audio-visualizer.md#meter) mostra uma barra por canal, junto com a sonoridade multicanal BS.1770. As formas de onda da linha do tempo, os [drawables de visualizador de áudio](../reference/library/drawables/audio-visualizers/index.md) e a [pré-visualização móvel](../reference/tool-tabs/mobile-preview.md) usam um downmix estéreo.

## Exporte {/* #export-it */}

Use **Canais** na aba [Exportar](../reference/tool-tabs/output.md#audio-channels) para escolher a disposição exportada (mono, estéreo, surround 5.1 ou surround 7.1). As novas exportações usam por padrão a disposição da cena; selecionar outra disposição aplica o mesmo downmix usado na reprodução (permitindo, por exemplo, exportar uma cena 5.1 como estéreo).

Alguns codificadores e contêineres restringem a quantidade de canais compatível:

| Codificador | Limite |
|-------------|--------|
| FFmpeg | AAC 7.1 não pode ser gravado em `.aac` (ADTS) nem em MPEG-TS. Use MP4, MOV ou MKV, ou mude para outro codec, como PCM. |
| AVFoundation | O AAC aceita 1, 2 ou 6 canais. O Apple Lossless não aceita 4 nem 8 canais (7.1) por causa de diferenças de ordem dos alto-falantes em relação ao Beutl. Use PCM linear ou o codificador FFmpeg para as quantidades de canais não compatíveis. |
| Media Foundation | O AAC aceita 1, 2 ou 6 canais (6 canais exigem o Windows 10 ou posterior). PCM e ponto flutuante aceitam qualquer quantidade de canais. |

Se uma exportação ultrapassar esses limites, o Beutl é interrompido com uma mensagem de erro, em vez de produzir um arquivo com canais fora de ordem.

## Documentos relacionados {/* #related-documents */}

- [Criar um projeto](./create-project.md)
- [Configurações da cena](../reference/tool-tabs/scene-settings.md)
- [Exportar](../reference/tool-tabs/output.md)
- [Visualizador de áudio](../reference/tool-tabs/audio-visualizer.md)
- [Propriedades comuns](../reference/library/common-properties.md#sound)

## Fonte {/* #source */}

- [`SpeakerLayout.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Core/SpeakerLayout.cs)
- [`AudioChannelLayout.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Audio/AudioChannelLayout.cs)
- [`AudioChannelMap.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Audio/AudioChannelMap.cs)
- [`PannerNode.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Audio/Graph/Nodes/PannerNode.cs)
- [`AudioPlaybackOutput.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Audio/AudioPlaybackOutput.cs)
- [`SoundPannerViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Editor.Components/SoundPannerProperties/ViewModels/SoundPannerViewModel.cs)
- [`ChannelMapEditorViewModel.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Editor.Components/ChannelMapProperties/ViewModels/ChannelMapEditorViewModel.cs)
- [`SceneSettingsService.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Editor/Services/SceneSettingsService.cs) / [`SceneRateExtensions.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.ProjectSystem/SceneRateExtensions.cs) / [`CreateNewSceneViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/Dialogs/CreateNewSceneViewModel.cs)
- [`AVFEncodingController.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Extensions.AVFoundation/Encoding/AVFEncodingController.cs)
- [`MFEncodingController.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Extensions.MediaFoundation/Encoding/MFEncodingController.cs)
- [`FFmpegEncodingController.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.FFmpegWorker/Encoding/FFmpegEncodingController.cs)
