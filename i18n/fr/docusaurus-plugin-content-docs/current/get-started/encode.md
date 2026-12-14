---
title: Exporter une vidéo
description: Comment exporter un projet Beutl vers un fichier vidéo
sidebar_position: 7
---

:::note
Travail en cours
:::

Cette page explique comment exporter un projet créé dans Beutl vers un fichier vidéo.

1. Sélectionnez **Affichage > Outils > Exportation** pour ouvrir l'onglet Exportation.
2. Choisissez le chemin du fichier de destination.
3. Sélectionnez un encodeur et ajustez les paramètres détaillés si nécessaire.
4. Cliquez sur le bouton **Exporter** pour lancer l'exportation.

Pendant l'exportation, vous pouvez continuer à monter. L'onglet Exportation affiche la progression, le temps écoulé et restant, le nombre d'images et la taille de la sortie, et le bouton **Exporter** devient **Annuler** jusqu'à la fin de l'exportation. Voir [Exportation](../reference/tool-tabs/output.md#progress).

Une exportation en cours apparaît également dans **État** dans la barre de titre, où vous pouvez l'arrêter, et elle se poursuit si vous fermez son onglet ou sa scène. Beutl demande confirmation avant de se fermer pendant qu'une exportation est en cours. Voir [Suivre les exportations dans la barre de titre](../reference/tool-tabs/output.md#title-bar).

Si une scène contient du contenu 3D qui ne peut pas être rendu — par exemple parce que Vulkan n'est pas disponible ou qu'une scène 3D nécessite un tampon plus grand que celui que prend en charge le GPU —, l'exportation s'arrête avec une erreur qui en explique la cause, au lieu d'écrire des images sans le contenu 3D.

Les nouveaux paramètres d'encodeur reprennent la fréquence d'images, la fréquence d'échantillonnage audio et les canaux audio de la scène ; les scènes 5.1 et 7.1 [exportent donc leurs canaux surround](./multichannel-audio.md#export-it) par défaut. FFmpeg propose un sélecteur de codec avec recherche et des éditeurs d'options propres à chaque codec, et Windows prend également en charge l'encodage avec Media Foundation. Voir [Exportation](../reference/tool-tabs/output.md) pour toutes les options et tous les préréglages.

## Sources {/* #source */}

- [`OutputViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/Tools/OutputViewModel.cs)
- [`Scene3DRenderNode.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Engine/Graphics3D/Scene3DRenderNode.cs) (3D content that cannot be rendered)
- [`MFEncodingExtension.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Extensions.MediaFoundation/Encoding/MFEncodingExtension.cs)
- [`EncoderOptionsEditor.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Extensions.FFmpeg/PropertyEditors/EncoderOptionsEditor.cs)
- [`CodecPickerViewModel.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Extensions.FFmpeg/PropertyEditors/CodecPickerViewModel.cs)
- [`AudioEncoderSettings.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Media/Encoding/AudioEncoderSettings.cs)
