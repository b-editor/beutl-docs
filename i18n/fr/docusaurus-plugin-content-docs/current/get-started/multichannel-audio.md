---
title: Audio multicanal
description: Mixez en mono, stéréo, 5.1 ou 7.1, positionnez les sons avec le panoramique, affectez les canaux source et exportez de l'audio surround.
sidebar_position: 11
---

Chaque scène est mixée dans une seule disposition de haut-parleurs, et des scènes différentes d'un même projet peuvent utiliser des dispositions différentes. La stéréo est la disposition par défaut ; une scène stéréo qui utilise les réglages de panoramique par défaut sonne exactement comme avant l'ajout de la prise en charge de l'audio multicanal.

## Choisir la disposition des haut-parleurs {/* #choose-the-speaker-layout */}

| Disposition | Canaux | Ordre des canaux |
|-------------|--------|------------------|
| Mono | 1 | C |
| Stéréo | 2 | L, R |
| Surround 5.1 | 6 | L, R, C, LFE, Ls, Rs |
| Surround 7.1 | 8 | L, R, C, LFE, Lrs, Rrs, Ls, Rs |

Sélectionnez la disposition sous **Canaux audio** lors de la [création d'un projet](./create-project.md) (pour la scène initiale) ou lors de la création d'une nouvelle scène. Pour la modifier plus tard, ouvrez les [Paramètres de la scène](../reference/tool-tabs/scene-settings.md), choisissez une autre option de **Canaux audio** et cliquez sur **Appliquer**. La modification ne s'applique qu'à cette scène, met la lecture en pause et est enregistrée comme une seule étape d'annulation avec les autres changements de paramètres de la scène.

## Placer un son avec le panoramique {/* #place-a-sound-with-the-panner */}

Chaque son possède une section **Panoramique** sous ses effets audio, dans l'onglet [Propriété de l'élément](../reference/tool-tabs/element-property.md). Développez-la pour afficher un schéma des haut-parleurs correspondant à la disposition de la scène, avec un curseur que vous pouvez faire glisser.

- Faites glisser le curseur pour ajuster **Panoramique** et **Avant / arrière** ensemble, en une seule étape d'annulation. Double-cliquez sur le schéma pour réinitialiser les deux à `0`.
- Utilisez les champs numériques situés sous le schéma pour des valeurs exactes, des images clés et des expressions. Définir une expression sur **Panoramique** ou **Avant / arrière** désactive le glissement du curseur. Lorsque la propriété a des images clés, le glissement met à jour l'image clé située à l'instant actuel ou après.

| Propriété | Plage | Par défaut | Rôle |
|-----------|-------|------------|------|
| **Panoramique** | `-100` à `100` | `0` | Contrôle l'équilibre gauche/droite. À `0`, les deux côtés jouent au niveau maximal ; à `100`, le côté gauche est silencieux. |
| **Avant / arrière** | `0` à `100` | `0` | Déplace le son des haut-parleurs avant vers les haut-parleurs surround à puissance égale. En 7.1, `50` vise les haut-parleurs latéraux et `100` les haut-parleurs arrière. |
| **Centre** | `0` à `100` | `0` | Envoie une partie de l'image avant vers le haut-parleur central (réduite à mesure que **Panoramique** s'éloigne du centre). |
| **LFE** | `0` à `100` | `0` | Envoie au canal LFE un signal du son filtré par un passe-bas à 120 Hz. |

Les commandes de panoramique disponibles dépendent à la fois de la disposition de la scène et du nombre de canaux du son. Même lorsque plusieurs sons appartiennent au même élément, chaque son a son propre panoramique :

| Scène | Son | Disponible |
|-------|-----|------------|
| Mono | Tous | Aucune (le panoramique n'a aucun effet ; ses commandes sont donc désactivées). |
| Stéréo | Tous | **Panoramique** |
| 5.1 ou 7.1 | 1 ou 2 canaux | Les quatre propriétés |
| 5.1 ou 7.1 | 3 canaux ou plus, groupe de sons ou référence de scène | **Panoramique** uniquement (les canaux existants conservent leurs positions d'origine dans les haut-parleurs). |

Les [effets audio](../reference/library/audio-effects/index.md) sont appliqués après le panoramique ; dans les scènes surround, ils traitent donc tous les canaux de la scène. La sortie principale limite les échantillons à la pleine échelle, de sorte qu'un gain élevé ou une rétroaction de retard de 100 % ne dépasse jamais 0 dBFS.

## Affecter les canaux source {/* #assign-source-channels */}

Les décodeurs intégrés lisent tous les canaux d'un fichier source et les préservent jusqu'à ce que le panoramique les associe à la disposition de la scène. Les objets [Son](../reference/library/sounds/sound.md) comprennent aussi une section repliable **Affectation des canaux** qui permet d'acheminer des canaux source précis — par exemple, extraire les canaux 3 et 4 d'un enregistrement de caméra à quatre canaux sous forme de stéréo.

1. Sélectionnez un **Format** : **Auto** (par défaut, conserve les canaux de la source), **Mono**, **Stéréo**, **5.1ch** ou **7.1ch**.
2. Beutl renseigne une association par défaut pour ce format (Mono utilise le canal 1 ; Stéréo utilise les canaux 1 et 2, ou le canal 1 des deux côtés pour les sources mono ; 5.1 et 7.1 associent chaque haut-parleur au canal correspondant).
3. Modifiez n'importe quelle ligne pour sélectionner un autre canal source ou **Aucun** pour le silence. Les canaux source s'affichent avec les libellés des haut-parleurs lorsqu'ils sont disponibles (comme `3 (Ls)`), ou sous forme de simples numéros sinon. Chaque modification est enregistrée comme une étape d'annulation.

Les sources manquantes ou illisibles ne proposent que **Auto**. Comme chaque affectation stocke la disposition des canaux de la source, remplacer le fichier par un autre dont la configuration de canaux est différente revient à **Auto** jusqu'à une nouvelle affectation, ce qui évite qu'un « canal 3 » enregistré ne lise silencieusement la mauvaise piste.

## La lecture {/* #play-it-back */}

Les scènes mono et stéréo sont toujours émises en stéréo. Sous Windows et Linux, elles sont lues par les haut-parleurs avant gauche et droit d'une sortie surround.

La lecture des scènes 5.1 et 7.1 dépend du système d'exploitation :

- **Windows** (XAudio2) et **Linux** (OpenAL Soft intégré) : la sortie est directe lorsque le périphérique audio prend en charge tous les haut-parleurs de la scène ; sinon, Beutl effectue un mixage réducteur vers la disposition du périphérique. Sur les périphériques stéréo, la lecture utilise le même mixage réducteur ITU-R BS.775 que les exportations stéréo (centre et surrounds à 0,7071, LFE supprimé).
- **macOS** : utilise `AVSampleBufferAudioRenderer` pour transmettre la disposition surround complète à macOS, ce qui permet l'audio spatial sur les AirPods. Si le moteur de rendu ne démarre pas en deux secondes, la lecture bascule sur OpenAL Soft.

Dans les scènes surround, la vue Indicateur de l'onglet [Visualiseur audio](../reference/tool-tabs/audio-visualizer.md#meter) affiche une barre par canal ainsi que le volume sonore multicanal BS.1770. Les formes d'onde de la timeline, les [drawables de visualiseur audio](../reference/library/drawables/audio-visualizers/index.md) et l'[aperçu mobile](../reference/tool-tabs/mobile-preview.md) utilisent un mixage réducteur stéréo.

## L'exportation {/* #export-it */}

Utilisez **Canaux** dans l'onglet [Exportation](../reference/tool-tabs/output.md#audio-channels) pour choisir la disposition exportée (mono, stéréo, surround 5.1 ou surround 7.1). Les nouvelles exportations utilisent par défaut la disposition de la scène ; choisir une autre disposition applique le même mixage réducteur que pendant la lecture (ce qui permet, par exemple, d'exporter une scène 5.1 en stéréo).

Certains encodeurs et conteneurs limitent le nombre de canaux pris en charge :

| Encodeur | Limite |
|----------|--------|
| FFmpeg | L'AAC 7.1 ne peut pas être écrit dans un fichier `.aac` (ADTS) ni dans du MPEG-TS. Utilisez MP4, MOV ou MKV, ou passez à un autre codec comme le PCM. |
| AVFoundation | L'AAC prend en charge 1, 2 ou 6 canaux. Apple Lossless ne prend pas en charge 4 ou 8 canaux (7.1) en raison de différences d'ordre des haut-parleurs avec Beutl. Utilisez le PCM linéaire ou l'encodeur FFmpeg pour les nombres de canaux non pris en charge. |
| Media Foundation | L'AAC prend en charge 1, 2 ou 6 canaux (6 canaux nécessitent Windows 10 ou une version ultérieure). Le PCM et le format flottant acceptent n'importe quel nombre de canaux. |

Si une exportation dépasse ces limites, Beutl s'arrête avec un message d'erreur plutôt que de produire un fichier dont les canaux sont dans le mauvais ordre.

## Documents associés {/* #related-documents */}

- [Créer un projet](./create-project.md)
- [Paramètres de la scène](../reference/tool-tabs/scene-settings.md)
- [Exportation](../reference/tool-tabs/output.md)
- [Visualiseur audio](../reference/tool-tabs/audio-visualizer.md)
- [Propriétés communes](../reference/library/common-properties.md#sound)

## Sources {/* #source */}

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
