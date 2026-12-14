---
title: Modifier des éléments
description: 'Comment ajouter des effets et des transformations à des éléments, ajuster leur minutage, les diviser et récupérer des éléments endommagés'
sidebar_position: 5
---

Cette page explique comment modifier des éléments sur la timeline : ajouter des effets et des transformations, ajuster le minutage, diviser, renommer, et récupérer des données manquantes ou endommagées.

## Connaissances préalables {/* #prerequisite-knowledge */}

Cette page emploie le terme **objet de dessin**. Voir [Processus de rendu](../advanced/rendering-process.md) pour plus de détails.

![Éditeur de scène avec un rectangle sélectionné](./_images/editor-overview.png)

## Ajouter des effets {/* #adding-effects */}

Sélectionnez d'abord l'élément voulu sur la timeline pour afficher ses propriétés dans l'éditeur de propriétés, à droite.

Pour ajouter un effet directement à un objet de dessin, cliquez sur le bouton `+` de **Effet de filtre** et choisissez l'effet à ajouter.

<video controls muted playsInline title="" src="_images/5.edit-element/add-effect-in-property-editor.mp4" />

Vous pouvez aussi faire glisser un effet depuis la bibliothèque et le déposer sur **Effet de filtre**.

<video controls muted playsInline title="" src="_images/5.edit-element/add-effect-via-library.mp4" />

## Transformation {/* #transform */}

Les transformations permettent de déplacer, de faire pivoter, de redimensionner ou de déformer un objet.

Pour ajouter une transformation directement à un objet de dessin, cliquez sur le bouton `+` de **Transformation** et choisissez le type de transformation.

Chaque nouvel objet inclut déjà les transformations **Translation**, **Rotation** et **Échelle**, ce qui vous permet d'ajuster immédiatement sa position, sa rotation et son échelle. Cliquer sur `+` ajoute toujours une transformation supplémentaire au lieu de remplacer celles qui existent. Voir [Transformations et effets](../reference/tool-tabs/element-property.md#transforms-and-effects).

### Modifier les transformations dans l'aperçu {/* #editing-transforms-on-the-preview */}

Lorsque l'outil **Déplacer** de l'aperçu est actif et que la lecture est à l'arrêt, Beutl affiche des poignées de transformation autour de l'objet sélectionné afin que vous puissiez l'ajuster directement à l'écran :

- Faites glisser le **centre** pour le déplacer (ajoute ou met à jour une transformation `Translate`).
- Faites glisser une poignée de **coin ou de bord** pour le redimensionner (ajoute ou met à jour une transformation `Scale`).
- Faites glisser la poignée de **rotation**, juste à l'extérieur d'un coin, pour le faire pivoter (ajoute ou met à jour une transformation `Rotation`).

Faire glisser une poignée ajoute automatiquement la transformation correspondante si l'objet n'en possède pas encore. Les transformations placées à l'intérieur d'un effet de filtre ne peuvent pas être modifiées depuis l'aperçu. Les poignées apparaissent aussi sur l'[aperçu HDR](../settings/preview.md#hdr-preview). Sur un trackpad macOS, l'aimantation de la rotation avec `Shift` produit un [retour haptique](../reference/tool-tabs/timeline.md#trackpad-haptic-feedback).

<video controls muted playsInline title="" src="_images/5.edit-element/add-transform.mp4" />

## Choisir les cibles de référence {/* #reference-targets */}

Les propriétés qui référencent une scène, un drawable, un effet, une transformation ou un pinceau existants affichent un sélecteur de cible. Cliquez sur le champ de la cible et choisissez dans la liste un objet compatible, ou cliquez de nouveau sur le champ pour fermer la liste sans rien modifier. Les références de scène listent toutes les scènes du projet, y compris celle que vous modifiez ; une scène qui s'affiche elle-même dessine [une copie d'elle-même](../reference/library/references/scene-reference-video.md#referenced-scene-referencedscene). Les références d'objet listent les cibles compatibles de la scène actuelle, et les cibles qui provoqueraient une référence circulaire sont automatiquement exclues.

Le champ affiche le nom de la cible référencée. Pour l'effacer, ouvrez le menu à trois points et choisissez **Effacer la référence**. Sélectionner une cible crée un lien vers l'objet existant au lieu de le copier.

## Unités des propriétés et champs de durée {/* #property-units-and-time-fields */}

Lorsqu'une propriété définit une unité, son libellé affiche **(%)** pour les pourcentages, **(°)** pour les degrés ou **(×)** pour les rapports. Ces unités apparaissent aussi dans les éditeurs de ports de nœuds (par exemple, l'échelle 2D utilise des pourcentages tandis que l'échelle 3D utilise des rapports).

Les propriétés de durée continuent d'afficher et d'accepter des chaînes de temps formatées comme `00:00:01.500`. Même si preview.9 stocke en interne les durées des médias sous forme de nombres entiers de flicks, vous n'avez pas besoin de saisir des nombres de flicks dans ces champs.

## Modifier la durée d'un élément {/* #editing-element-time */}

Faites glisser un élément ou ses bords sur la timeline pour changer son instant de début et sa durée.

Pendant le glissement, les éléments s'alignent automatiquement sur les bords des autres éléments, la tête de lecture, les marqueurs, le début et la fin de la scène et les lignes de la grille BPM lorsqu'aucune autre cible d'aimantation n'est plus proche. Activez ou désactivez le magnétisme avec le bouton **Magnétisme** situé au-dessus des en-têtes de calques ou avec **Magnétisme** dans le menu contextuel de la zone vide de la timeline. Maintenez `Alt` pendant le glissement pour désactiver temporairement le magnétisme ; maintenir `Alt` en faisant glisser le corps d'un élément le duplique aussi. Voir [Placer, déplacer et redimensionner](../reference/tool-tabs/timeline.md#placing-moving-and-resizing).

<video controls muted playsInline title="" src="_images/5.edit-element/move-element.mp4" />

## Diviser des éléments {/* #splitting-elements */}

Pour diviser un élément, faites un clic droit dessus sur la timeline et sélectionnez Diviser dans le menu contextuel, ou appuyez sur `Ctrl + K` (`Cmd + K` sous macOS) pour diviser l'élément sélectionné à l'image actuelle.

![Éléments après la division](_images/5.edit-element/split-element.webp)

Pour diviser automatiquement un élément audio aux intervalles de silence, faites un clic droit dessus et sélectionnez **Division automatique par silence…**. Voir [Division automatique par silence](../reference/tool-tabs/silence-split.md).

## Renommer des éléments {/* #renaming-elements */}

Vous pouvez changer le nom et la couleur d'un élément depuis son menu contextuel.

Pour renommer rapidement un élément, appuyez sur `F2` (`Entrée` sous macOS) ou double-cliquez sur son corps. Notez que double-cliquer sur une transition ou sur une limite partagée entre des éléments adjacents effectue plutôt une [opération de transition](../reference/tool-tabs/transition.md).

## Relier des médias manquants {/* #relinking-missing-media */}

Si un fichier source a été déplacé ou est introuvable, cliquez sur **Ouvrir l'outil de réparation** dans la notification de média manquant. L'onglet [Relier les médias manquants](../reference/tool-tabs/missing-media.md) vous permet de choisir des fichiers de remplacement, d'examiner les correspondances suggérées pour d'autres fichiers manquants et d'appliquer les corrections.

## Récupérer des éléments endommagés {/* #recovering-damaged-elements */}

Si les données d'un élément sont endommagées ou nécessitent une extension manquante, les parties illisibles apparaissent sous forme d'éléments ou d'objets de substitution. Lorsque Beutl peut conserver en toute sécurité les données non reconnues, l'élément reste modifiable et conserve ces données à l'enregistrement, y compris les propriétés communes prises en charge sur les éléments de substitution.

Si l'enregistrement risquait de faire perdre des données chargées, Beutl protège le fichier d'origine en rendant l'élément en lecture seule, ce qui n'autorise que la suppression ou le remplacement du contenu illisible. Rétablissez l'extension manquante ou le fichier endommagé et rouvrez le projet, ou réparez le contenu concerné ; le reste de la scène reste modifiable.

## Sources {/* #source */}

- [`SceneRecovery.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.ProjectSystem/ProjectSystem/SceneRecovery.cs)
- [`ReferencePropertyEditorViewModel.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/PropertyEditors/ViewModels/ReferencePropertyEditorViewModel.cs)
- [`ReferencePropertyEditor.axaml`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/PropertyEditors/Views/ReferencePropertyEditor.axaml)
- [`PropertyEditorViewModel.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor/PropertyEditors/PropertyEditorViewModel.cs)
- [`MediaTimeEditor.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Controls/PropertyEditors/MediaTimeEditor.cs)
- [`TimelineTabExtension.Commands.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/TimelineTab/TimelineTabExtension.Commands.cs)
- [`SceneRecovery.ElementRestore.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.ProjectSystem/ProjectSystem/SceneRecovery.ElementRestore.cs)
- [`Element.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.ProjectSystem/ProjectSystem/Element.cs)
- [`MediaTimeJsonConverter.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Core/JsonConverters/MediaTimeJsonConverter.cs)
- [`SnapHelper.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Editor.Components/Helpers/SnapHelper.cs) (snap targets)
