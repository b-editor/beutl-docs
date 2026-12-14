---
title: Images clés
description: Comment utiliser l'animation par images clés dans Beutl
sidebar_position: 6
---

Dans Beutl, vous pouvez animer les propriétés des objets à l'aide d'images clés et d'expressions.

Ce guide suppose que vous connaissez déjà le principe de base des images clés.

## Préparation {/* #preparation */}

Pour activer l'animation sur une propriété :

1. Cliquez sur ︙ (points de suspension verticaux) à côté de la propriété que vous voulez animer.
2. Sélectionnez **Modifier l'animation dans la vue en ligne** ou **Modifier l'animation**.
3. L'animation est activée et l'icône ︙ devient ◇ (losange). Faites un clic droit sur l'icône ◇ à tout moment pour ouvrir le menu d'animation.

<video controls muted playsInline title="" src="_images/6.keyframe/enable-animation.mp4" />

## Ajouter et supprimer des images clés {/* #addingremoving-keyframes */}

Pour ajouter une image clé à l'image actuelle, cliquez sur l'icône ◇. Elle devient ◆ pour indiquer qu'une image clé est présente. Vous pouvez aussi ajouter une image clé en faisant glisser une accélération depuis la liste des accélérations.

Cliquez de nouveau sur l'icône ◆ pour supprimer l'image clé.

<video controls muted playsInline title="" src="_images/6.keyframe/edit-keyframe.mp4" />

## Naviguer entre les images clés {/* #navigating-to-keyframes */}

Lorsque l'animation est activée sur une propriété, des boutons de navigation apparaissent à côté de l'icône d'image clé :

![Propriétés avec l'animation activée](_images/6.keyframe/property.png)

Cliquez sur `<` ou `>` pour aller à l'image clé précédente ou suivante.

## Accélération (easing) {/* #easing */}

![Accélérations prédéfinies de la bibliothèque](../reference/tool-tabs/_images/easings.png)

![Images clés et courbe spline dans l'éditeur de graphes](../reference/tool-tabs/_images/graph-editor.png)

Ouvrez l'éditeur d'animation depuis le menu **Modifier l'animation** pour ajuster les courbes d'accélération. Pour changer l'accélération d'une image clé existante, faites glisser une accélération depuis la liste des accélérations et déposez-la dessus.

L'accélération par défaut est l'accélération spline, qui permet d'affiner l'accélération et la décélération grâce aux points de contrôle circulaires verts.

La liste des accélérations comprend aussi l'accélération **Maintien**, qui garde une valeur constante jusqu'à l'image clé suivante (interpolation en escalier). Utilisez-la lorsque vous voulez des changements instantanés d'un état à l'autre, sans mouvement intermédiaire.

<video controls muted playsInline title="" src="_images/6.keyframe/easing.mp4" />

:::tip
Si un point de contrôle chevauche un marqueur d'image clé et qu'il est difficile à saisir, maintenez `Alt` pendant le glissement pour déplacer le point de contrôle.
:::

## Animer les composantes séparément {/* #separate-components */}

Les propriétés qui comportent plusieurs valeurs, comme le X et le Y d'une position ou les canaux d'une couleur, partagent par défaut un même ensemble d'instants d'images clés et d'accélérations. Pour donner à chaque valeur sa propre animation :

1. Cliquez sur ︙ sur la propriété. Si elle est déjà animée, faites plutôt un clic droit sur ◇.
2. Cliquez sur __Séparer les composantes__.

Chaque composante a alors sa propre ligne et son propre menu pour les images clés, l'accélération et les expressions. Les images clés et l'accélération existantes sont conservées. Les points et les rectangles à valeurs relatives conservent un sélecteur d'unité commun, **Relatif (1 = 100 %)** ou **Absolu (px)**.

__Regrouper les composantes__ conserve la valeur à l'instant actuel et supprime les images clés et les expressions des composantes. Annuler les restaure.

Dans l'[éditeur de graphes](../reference/tool-tabs/graph-editor.md#properties-with-multiple-components), la bascule située à gauche du bouton de minuterie d'une propriété fait la même chose.

## Valeurs affichées sur une seule ligne {/* #joined-rows */}

Certaines valeurs qui vont ensemble sont stockées comme des propriétés distinctes, comme le X et le Y d'une translation ou la largeur et la hauteur d'une forme. Le panneau des propriétés les affiche sur une seule ligne, avec une case pour chacune, et la vue en ligne et l'[éditeur de graphes](../reference/tool-tabs/graph-editor.md) les affichent comme une seule piste ou ligne avec un canal pour chaque valeur. Chaque propriété conserve néanmoins sa propre valeur, ses images clés et son expression.

- Une valeur saisie va dans sa propre propriété et respecte la plage de cette propriété.
- La réinitialisation et les commandes d'images clés de la ligne (le bouton ◇, les boutons `<` et `>`, ainsi que la modification ou la suppression de l'animation) agissent sur toutes les valeurs en une seule étape d'annulation.
- Une ligne accepte une seule expression qui renvoie les valeurs ensemble, comme `new Point(Sin(Time) * 100, 0)` pour une position ou `new Size(Sin(Time) * 100, 100)` pour une taille. Les trois valeurs d'une Rotation 3D acceptent un `System.Numerics.Vector3`, comme `new System.Numerics.Vector3((float)Sin(Time) * 100, 100, 100)`.
- Dans le menu de la ligne, **Copier le chemin de la propriété** et **Copier le code GetProperty** ouvrent un sous-menu qui liste chaque propriété.

Lorsque les valeurs diffèrent par leurs instants d'images clés, leurs accélérations ou leur horloge, ou qu'elles ne partagent pas une même expression, elles sont séparées : le panneau des propriétés les liste sous forme de lignes simples, comme **Largeur** et **Hauteur**, et la vue en ligne et l'éditeur de graphes affichent une piste ou une ligne pour chacune. Elles se regroupent de nouveau dès qu'elles concordent. Vous pouvez aussi choisir __Séparer les composantes__ dans le menu de la ligne pour les afficher séparément ; cela ne change que l'affichage et ne crée aucune étape d'annulation. Pour les regrouper de nouveau, choisissez __Regrouper les composantes__ dans le menu de l'une ou l'autre ligne. Cette commande est disponible tant que les valeurs ont les mêmes instants d'images clés et les mêmes accélérations et qu'elles partagent une même expression ou n'en ont aucune ; elle conserve toutes les valeurs et toutes les images clés. Dans un graphe de nœuds, chaque propriété conserve sa propre ligne et son propre port.

| Ligne | Propriétés | Objets |
|-------|------------|--------|
| Position | X, Y | Translation, translation de la Carte de déplacement |
| Échelle XY | Échelle X, Échelle Y | Échelle, échelle de la Carte de déplacement |
| Inclinaison | Inclinaison X, Inclinaison Y | Inclinaison |
| Rotation | Rotation X, Rotation Y, Rotation Z | Rotation 3D |
| Centre | Centre X, Centre Y (et Centre Z) | Rotation 3D, échelle et rotation de la Carte de déplacement |
| Taille | Largeur, Hauteur | Rectangle, Ellipse, Rectangle arrondi, leurs géométries, visualiseurs audio, Plan |
| Taille de l'émetteur | Largeur de l'émetteur, Hauteur de l'émetteur | Émetteur de particules |
| Taille de rendu | Largeur de rendu, Hauteur de rendu | Scène 3D |
| Taille de la texture | Largeur de la texture, Hauteur de la texture | Texture de drawable |
| Rayon | Rayon X, Rayon Y | Dilater, Éroder |
| Intensité | Intensité X, Intensité Y | Tremblement |
| Fréquence de base | Fréquence de base X, Fréquence de base Y | Pinceau de bruit de Perlin |

Une expression jointe est enregistrée comme un nouveau type d'expression, ce qui explique que les projets enregistrés par 2.0.0-preview.11 ne s'ouvrent pas dans les versions antérieures. Voir [Compatibilité entre versions](./project-structure.md#version-compatibility).

## Supprimer l'animation {/* #deleting-animation */}

Pour supprimer toutes les images clés et désactiver l'animation, faites un clic droit sur l'icône ◇ et cliquez sur __Supprimer une animation__ dans le menu.

Dans les scènes complexes, supprimer les animations inutilisées peut améliorer la vitesse de rendu.

## Expressions {/* #expressions */}

Une expression calcule la valeur d'une propriété avec une ligne de C#, comme `Sin(Time) * 100`. Pour en définir une :

1. Cliquez sur ︙ sur la propriété. Si elle est animée, faites plutôt un clic droit sur ◇.
2. Cliquez sur __Modifier l'expression…__, saisissez l'expression et validez-la avec ✓ ou `Ctrl + Entrée` (`Cmd + Entrée` sous macOS).

Sur une propriété sans images clés, ︙ se transforme alors en icône fx ; cliquez dessus pour modifier de nouveau l'expression. Valider une expression vide la supprime, tout comme __Supprimer l'expression__ dans le menu.

L'onglet **Aide** de l'éditeur liste ce qu'une expression peut utiliser. Parmi ces éléments :

| Nom | Signification |
|-----|---------------|
| `Value` | La valeur de la propriété sans l'expression : ses images clés à l'instant actuel, ou sa valeur définie lorsqu'elle n'en a pas |
| `ValueAtTime(time)` | La même valeur à un autre instant |
| `Time`, `Start`, `Duration` | Le temps écoulé depuis le début de l'élément, le début de l'élément et sa longueur, en secondes |
| `Progress` | La progression de l'instant actuel dans l'élément, de `0` à `1` |
| `GetProperty<T>(path)`, `GetProperty<T>(path, time)` | La valeur d'une autre propriété, maintenant ou à un autre instant. __Copier le code GetProperty__ dans le menu d'une propriété copie l'appel correspondant. |
| `Wiggle(frequency, amplitude, octaves = 1, seed = null)` | Un décalage aléatoire doux |
| `WiggleValue(frequency, amplitude, octaves = 1, seed = null)` | `Value` avec un décalage aléatoire doux sur chacune de ses composantes |
| `LoopOut(mode = LoopMode.Cycle, keyframes = 0)`, `LoopIn(mode = LoopMode.Cycle, keyframes = 0)` | Les images clés répétées après la dernière, ou avant la première. Voir [Répéter des images clés](#looping-keyframes). |

Les durées sont exprimées en secondes depuis le début de l'élément, comme `Time`. `Value + 10` augmente une animation de 10, et `ValueAtTime(Time - 0.5)` suit l'animation propre à la propriété avec une demi-seconde de retard.

Pour lier une propriété à une autre sans saisir l'appel, choisissez __Lier à une autre propriété__ dans son menu, puis cliquez sur la propriété à lier, y compris sur un autre élément. Seules les propriétés dont les valeurs sont du même type peuvent être choisies, et `Esc` annule. Beutl définit l'expression sur l'appel `GetProperty` correspondant ; __Supprimer l'expression__ supprime le lien. L'entrée apparaît lorsqu'un seul élément est en cours de modification.

`Wiggle` change environ `frequency` fois par seconde et reste dans la limite de `amplitude` de part et d'autre, de sorte que `Value + Wiggle(2, 10)` fait trembler une valeur de 10 au plus autour de son animation. Davantage d'`octaves`, jusqu'à 16, ajoutent des détails plus fins. Chaque propriété oscille à sa façon, et de la même façon dans l'aperçu et dans l'exportation. Pour faire osciller plusieurs propriétés ensemble, donnez-leur le même `seed`.

`Wiggle` donne un seul nombre, et des appels avec les mêmes arguments donnent le même nombre ; l'ajouter à X et à Y ne déplace donc une position que le long d'une diagonale. `WiggleValue(frequency, amplitude, octaves = 1, seed = null)` renvoie `Value` avec un décalage distinct sur chacune de ses composantes, de sorte que `WiggleValue(2, 40)` sur une position déplace X et Y indépendamment, de 40 au plus chacun. Elle fonctionne sur les nombres et sur les valeurs composées de nombres, comme les positions, les tailles, les rectangles et les couleurs, et interrompt l'expression avec une erreur sur les autres types de valeurs. Une couleur fait osciller son rouge, son vert et son bleu de `amplitude` au plus sur leur échelle de 0 à 255 et conserve son opacité. Sur un nombre unique, `WiggleValue(2, 10)` donne le même résultat que `Value + Wiggle(2, 10)`.

Dans une ligne qui regroupe plusieurs valeurs, `Value` les contient ensemble, comme un `Point` pour une position ; `Value + new Point(10, 0)` déplace donc de 10 pixels vers la droite une position animée.

### Images clés et expression ensemble {/* #keyframes-and-expressions */}

Une propriété peut avoir à la fois des images clés et une expression. Ajouter des images clés à une propriété qui a une expression conserve l'expression, et la première image clé prend la valeur sous-jacente, de sorte que rien ne change à l'écran. Définir une expression conserve les images clés. L'expression décide de la valeur ; écrivez-y `Value` pour vous appuyer sur les images clés.

Le bouton de la propriété affiche alors le ◇ avec un petit badge fx, et son infobulle indique que les deux sont définis. Un clic dessus ajoute ou supprime toujours l'image clé à la position de la tête de lecture, et un clic droit ouvre le menu. Dans l'[éditeur de graphes](../reference/tool-tabs/graph-editor.md), l'arborescence des propriétés marque aussi d'un fx une propriété qui a une expression.

### Répéter des images clés {/* #looping-keyframes */}

`LoopOut` répète les images clés d'une propriété après la dernière, et `LoopIn` avant la première, de sorte que quelques images clés peuvent entretenir un mouvement pendant tout l'élément. Définissez l'une d'elles comme expression d'une propriété qui a des images clés :

- `LoopOut(mode = LoopMode.Cycle, keyframes = 0)`
- `LoopIn(mode = LoopMode.Cycle, keyframes = 0)`

`LoopOut` renvoie `Value` jusqu'à la dernière image clé, et `LoopIn` à partir de la première, de sorte que les images clés se lisent telles quelles. `mode` choisit la façon dont l'animation se poursuit au-delà :

- `LoopMode.Cycle` : rejoue les images clés en boucle.
- `LoopMode.PingPong` : les joue alternativement en arrière et en avant.
- `LoopMode.Offset` : les rejoue, chaque fois à partir de l'endroit où la fois précédente s'est terminée, de sorte que le changement s'accumule.
- `LoopMode.Continue` : continue à se déplacer à la vitesse et dans la direction qu'a l'animation à la dernière image clé, ou à la première pour `LoopIn`. Si l'animation ralentit jusqu'à s'arrêter à cet endroit, la valeur reste fixe.

`keyframes` limite la boucle à ce nombre d'instants d'images clés en partant de la fin pour `LoopOut`, ou du début pour `LoopIn` ; `0` les utilise tous. Lorsque les composantes sont animées séparément, ou qu'une ligne regroupe plusieurs valeurs, les instants d'images clés de toutes comptent ensemble. Avec moins de deux instants d'images clés, les deux fonctions renvoient `Value`.

Par exemple :

- `LoopOut()` répète toute l'animation jusqu'à la fin de l'élément.
- `LoopOut(LoopMode.PingPong)` oscille entre la première et la dernière image clé.
- `LoopOut(LoopMode.Offset)` sur une rotation animée de `0` à `90` continue de tourner de 90 degrés supplémentaires à chaque fois.
- `LoopOut(LoopMode.Cycle, 2)` joue une fois les premières images clés, puis ne répète que les deux dernières.
- `LoopIn(LoopMode.Continue)` entretient un mouvement avant la première image clé à sa vitesse de départ.

`Offset` et `Continue` additionnent des valeurs ; elles fonctionnent donc sur les nombres et sur les valeurs composées de nombres, comme les positions, les tailles et les couleurs. Sur d'autres types de valeurs, comme les interrupteurs, elles interrompent l'expression avec une erreur, et la propriété affiche sa valeur sans l'expression. `Cycle` et `PingPong` fonctionnent sur tous les types de valeurs.

### Modifier sous une expression {/* #editing-under-an-expression */}

Tant qu'une propriété a une expression, son champ affiche le résultat de l'expression, et vous pouvez toujours modifier la valeur sous-jacente :

- Une valeur que vous saisissez ou choisissez remplace la valeur sous l'expression : l'image clé à la position de la tête de lecture, ou, entre deux images clés, la suivante, ou la valeur définie lorsqu'il n'y a pas d'images clés. Entre deux images clés, le champ affiche le résultat à l'image clé qu'il modifie.
- Saisir dans une case d'un point, d'une taille ou d'un rectangle, ou dans l'une des cases R, V et B d'une roue chromatique, ne change que cette composante de la valeur sous l'expression. Les autres composantes conservent leurs propres valeurs.
- Faire glisser une case déplace la valeur sous l'expression de la quantité que vous faites glisser. Avec `Value + 50` au-dessus de `100`, le champ affiche `150`, et le faire glisser jusqu'à `160` donne la valeur `110`.
- Lorsque vous cliquez dans une case pour saisir, elle affiche la valeur sous l'expression, et elle affiche de nouveau le résultat quand vous la quittez.

Cela fonctionne pour les nombres, les cases des points, des tailles et des rectangles, les couleurs et les roues chromatiques de l'onglet [Étalonnage](../reference/tool-tabs/color-grading.md), les interrupteurs, les choix, les durées, les polices et les accélérations. Les éditeurs qui modifient un objet, comme les pinceaux, les stylos, les transformations et les listes, ainsi que les champs de texte, restent désactivés tant qu'une expression est définie.

## Sources {/* #source */}

- [`ComponentAnimations.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Animation/ComponentAnimations.cs)
- [`PropertyEditorMenu.axaml`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Editor.Components/PropertyEditors/Views/PropertyEditorMenu.axaml)
- [`CombinedEditorAttribute.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl.Core/CombinedEditorAttribute.cs) / [`PropertyPair.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl.Editor.Components/PropertyEditors/ViewModels/PropertyPair.cs)
- [`ComponentExpression.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl.Engine/Engine/Expressions/ComponentExpression.cs)
- [`ExpressionGlobals.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Engine/Engine/Expressions/ExpressionGlobals.cs) / [`ExpressionGlobals{T}.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Engine/Engine/Expressions/ExpressionGlobals%7BT%7D.cs) / [`WiggleNoise.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Engine/Engine/Expressions/WiggleNoise.cs)
- [`ExpressionGlobals{T}.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Engine/Engine/Expressions/ExpressionGlobals%7BT%7D.cs) / [`LoopMode.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Engine/Engine/LoopMode.cs) / [`KeyFrameContinuation.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Engine/Animation/KeyFrameContinuation.cs) / [`ComponentAnimations.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Engine/Animation/ComponentAnimations.cs) (`LoopOut`, `LoopIn`, and `WiggleValue`)
- [`VectorValues.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Controls/PropertyEditors/VectorValues.cs) / [`GradingColorComponentsEditor.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Controls/PropertyEditors/GradingColorComponentsEditor.cs) (editing one component under an expression)
- [`PropertyEditorMenu.axaml.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Editor.Components/PropertyEditors/Views/PropertyEditorMenu.axaml.cs) / [`ExpressionEditorFlyout.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Editor.Components/PropertyEditors/Views/ExpressionEditorFlyout.cs) / [`PropertyEditorViewModel.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Editor/PropertyEditors/PropertyEditorViewModel.cs)
- [`Strings.resx`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Language/Strings.resx)
