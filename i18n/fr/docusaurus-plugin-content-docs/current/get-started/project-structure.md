---
title: Structure d'un projet
description: Explication des fichiers générés dans un projet Beutl
sidebar_position: 3
---

Lorsque vous créez un projet nommé `MyProject`, Beutl crée cette arborescence :

```text
MyProject/
├── MyProject.bep
└── MyProject/
    └── MyProject.scene
```

Les données du projet, des scènes et des éléments sont au format JSON. Les médias et les métadonnées Git ont leurs propres formats.

## `MyProject.bep` {/* #myprojectbep */}

Le fichier de projet enregistre les scènes du projet.

## `MyProject.palettes.json` {/* #palettes-file */}

Les [palettes de couleurs](../reference/tool-tabs/element-property.md#picking-colors-and-palettes) du projet, celles enregistrées avec **Enregistrer dans ce projet**, sont conservées dans ce fichier situé à côté du fichier de projet plutôt que dans celui-ci, car le fichier de projet ne contient que ce que le projet affiche. Beutl crée le fichier lors de l'enregistrement de la première palette de ce type et le supprime avec la dernière.

## `MyProject.scene` {/* #myprojectscene */}

Le fichier de scène stocke la taille de la scène, la fréquence d'images, la fréquence d'échantillonnage, la [disposition des haut-parleurs](./multichannel-audio.md), le minutage, le volume principal et les éléments de sa timeline. Chaque scène d'un projet a sa propre fréquence d'images, sa propre fréquence d'échantillonnage et sa propre disposition des haut-parleurs.

## `*.belm` {/* #belm */}

Chaque fichier d'élément stocke sa position sur la timeline, sa durée, son calque, son nom et ses réglages de dessin, de son et d'effets.

## `.beutl` {/* #beutl */}

Beutl y stocke l'état local de l'interface, notamment la disposition des panneaux et l'état d'affichage de l'éditeur, ainsi que la miniature que l'écran de démarrage affiche pour le projet, dans `.beutl/thumbnails`.

Lorsqu'un projet se ferme, Beutl enregistre la scène qui était sélectionnée dans `.beutl/view-state/<nom du fichier de projet>.config`, et le projet s'ouvre sur cette scène la fois suivante. Sans enregistrement, ou lorsque le projet ne contient plus cette scène, le projet s'ouvre sur sa dernière scène. L'enregistrement n'est écrit qu'à la fermeture du projet ; après un plantage, le projet s'ouvre donc sur la scène de sa dernière fermeture normale.

## Fichiers Git {/* #git-files */}

Lorsque le [contrôle de version](../reference/tool-tabs/version-control.md) est activé, le projet utilise un dépôt Git standard. Un dépôt créé pour le projet possède un répertoire `.git` ; un projet situé dans un dépôt existant peut utiliser ce dépôt englobant.

L'état local de l'interface dans `.beutl` est exclu de l'historique du projet. Voir [Contrôle de version](../reference/tool-tabs/version-control.md) pour enregistrer et restaurer des versions.

## Fichiers modifiés en dehors de Beutl {/* #changed-on-disk */}

Un autre programme, comme Git, un outil de synchronisation ou les outils propres à un agent IA, peut réécrire un fichier de scène ou des fichiers d'éléments pendant que le projet est ouvert. Beutl le vérifie lorsque le projet est de nouveau affiché et avant chaque enregistrement, y compris l'enregistrement automatique.

- Lorsque le projet est de nouveau affiché et que la scène ne comporte aucune modification non enregistrée, Beutl relit les fichiers et vous en informe. Vous pouvez annuler cette opération en une seule étape.
- Lorsque la scène comporte des modifications non enregistrées, que les fichiers ne peuvent pas être lus ou que le changement touche un élément verrouillé, l'avertissement **Modifié sur le disque** propose **Relire** et **Écraser**. Le même avertissement apparaît à la place d'un enregistrement qui écraserait l'autre modification.

Le fichier de projet (`.bep`), y compris sa liste de scènes, n'est pas relu.

## Compatibilité entre versions {/* #version-compatibility */}

**Les projets enregistrés dans 2.0.0-preview.17 ou une version ultérieure nécessitent 2.0.0-preview.17 ou une version ultérieure.** Si vous devez ouvrir un projet dans preview.16 ou une version antérieure, sauvegardez l'intégralité du dossier du projet avant la mise à niveau.

- **preview.20 (minimum : 2.0.0-preview.17)** : la version minimale n'a pas changé ; les projets enregistrés dans preview.20 s'ouvrent donc toujours dans preview.17. Les versions antérieures à preview.20 ignorent **Source du contour** de l'[Extrusion](../reference/library/3d-objects/extrusion.md) et n'extrudent que les formes et le texte.
- **preview.18 (plancher : 2.0.0-preview.17)** : la version minimale n'a pas changé ; preview.17 ouvre donc les projets enregistrés dans preview.18. Elle ignore les nouveaux réglages de biseau et de dessin 2D d'une [Extrusion](../reference/library/3d-objects/extrusion.md), et ne peut pas dessiner une scène qui [s'affiche elle-même](../reference/library/references/scene-reference-video.md#referenced-scene-referencedscene).
- **preview.17 (minimum : 2.0.0-preview.17)** : la fréquence d'images, la fréquence d'échantillonnage et la disposition des haut-parleurs sont passées du niveau du projet à celui des scènes individuelles. La version minimale a été relevée parce que preview.16 et les versions antérieures lisaient ces valeurs dans le fichier de projet et lisaient sinon toutes les scènes à 30 i/s, 44,1 kHz et en stéréo. Lorsque preview.17 ouvre un ancien projet, les scènes sans réglages propres héritent des valeurs du projet, et le premier enregistrement met à jour les champs de version du fichier de projet.
- **preview.16 (minimum : 2.0.0-preview.15)** : les expressions sur des composantes séparées peuvent désormais référencer `Value` et `ValueAtTime`, que preview.14 et les versions antérieures suppriment à l'enregistrement. Voir [Composantes séparées](./keyframe.md#separate-components).
- **preview.11 – preview.15 (minimum : 2.0.0-preview.11)** : les lignes de propriétés jointes (comme Translation X et Y) enregistrent leur expression dans un nouveau format que les versions antérieures perdraient à l'enregistrement. Les fichiers de projet, de scène et d'élément consignent la version minimale requise afin que les anciennes versions refusent de les ouvrir, même si aucune expression jointe n'est utilisée. Voir [Valeurs affichées sur une seule ligne](./keyframe.md#joined-rows).
- **preview.10** : l'ordre de dessin de l'effet [Contour](../reference/library/filter-effects/stroke.md) est passé de `Style` à l'**Ordre du contour** du stylo. Les valeurs `Style` enregistrées sont converties au chargement, mais les versions antérieures ignorent le nouveau réglage et dessinent les contours par-dessus le contenu. Comme l'**Ordre du contour** ne peut pas être animé, les propriétés `Style` animées sont chargées avec leur valeur de base.
- **preview.9** : les durées de la timeline et des médias sont stockées en interne sous forme de nombres entiers de flicks (les anciennes chaînes de temps sont converties au chargement, tandis que l'éditeur continue d'afficher des durées lisibles). De preview.9 à preview.16, la fréquence d'images et la fréquence d'échantillonnage étaient stockées comme réglages du projet, ce qui préservait les fréquences d'images fractionnaires sous forme de nombres rationnels.

## Documents associés {/* #related-documents */}

- [Créer un projet](./create-project.md)
- [Contrôle de version](../reference/tool-tabs/version-control.md)
- [Récupérer des éléments endommagés](./edit-element.md#recovering-damaged-elements)

## Sources {/* #source */}

- [`ProjectService.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl/Services/ProjectService.cs)
- [`Project.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Core/Project.cs)
- [`Scene.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.ProjectSystem/ProjectSystem/Scene.cs)
- [`Element.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl.ProjectSystem/ProjectSystem/Element.cs)
- [`EditorConstants.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl.Editor/EditorConstants.cs)
- [`GitCliVersionControlService.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl.Editor/VersionControl/GitCliVersionControlService.cs)
- [`FileFormat.cs`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl.Core/Serialization/FileFormat.cs)
- [`ProjectViewState.cs`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl/Services/ProjectViewState.cs)
- [`ComponentExpression.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl.Engine/Engine/Expressions/ComponentExpression.cs)
- [`ProjectColorPaletteFile.cs`](https://github.com/b-editor/beutl/blob/48658e4918efab9d95204015c41a36864ca60dbc/src/Beutl.Core/ProjectColorPaletteFile.cs) / [`ProjectColorPaletteHost.cs`](https://github.com/b-editor/beutl/blob/48658e4918efab9d95204015c41a36864ca60dbc/src/Beutl/Services/ProjectColorPaletteHost.cs) / [`ProjectThumbnailService.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/Services/ProjectThumbnailService.cs)
- [`MediaTimeJsonConverter.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Core/JsonConverters/MediaTimeJsonConverter.cs)
- [`StrokeEffect.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Graphics/FilterEffects/StrokeEffect.cs)
- [`FileFormat.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Core/Serialization/FileFormat.cs)
- [`EditViewModel.DiskChanges.cs`](https://github.com/b-editor/beutl/blob/97ec3fb0e4a778a68c5de64aec537ec862dfdc5e/src/Beutl/ViewModels/EditViewModel.DiskChanges.cs)
