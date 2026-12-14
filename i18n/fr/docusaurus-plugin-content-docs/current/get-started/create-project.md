---
title: Créer un projet
description: Comment créer et gérer des projets dans Beutl
sidebar_position: 2
---

Pour créer un projet, sélectionnez **Fichier > Nouveau > Projet…** dans la barre de menus, ou cliquez sur **Créer un projet** sur l'écran de démarrage.

![Menu Nouveau projet](_images/2.create-project/menu.png)

![Écran de démarrage, Nouveau projet](_images/2.create-project/start.png)

La boîte de dialogue **Créer un projet** affiche à gauche les [modèles](#templates), et à droite le nom, l'emplacement, le format et la [disposition des panneaux](#dock-layouts) du projet.

![Nom et emplacement du projet](_images/2.create-project/name-location.png)

1. Sélectionnez un modèle pour préremplir la taille, la cadence d'images, la fréquence d'échantillonnage et les canaux audio.
2. Saisissez un **Nom** et une **Position** pour le projet. La ligne d'aperçu située en dessous indique le chemin du dossier qui sera créé.
3. Ajustez si nécessaire la **Taille**, la **Cadence d'images**, la **Fréquence d'échantillonnage** ou les **Canaux audio**. Utilisez le bouton situé à côté des champs de taille pour permuter la largeur et la hauteur.
4. Choisissez une **Disposition des panneaux**.
5. Cliquez sur **[Nouveau]** pour créer le projet.

![Paramètres](_images/2.create-project/options.png)

Ces paramètres s'appliquent à la scène initiale du projet. Chaque scène conserve sa propre cadence d'images, sa propre fréquence d'échantillonnage et ses propres canaux audio, que vous pouvez modifier plus tard dans les [Paramètres de la scène](../reference/tool-tabs/scene-settings.md). La fréquence d'échantillonnage détermine à la fois l'audio de l'aperçu et le réglage par défaut des nouvelles exportations. Pour la cadence d'images, vous pouvez choisir un préréglage ou saisir un entier positif ou une fraction (comme `30000/1001`).

Les **Canaux audio** définissent la disposition des haut-parleurs de la scène : **Mono**, **Stéréo**, **Surround 5.1** ou **Surround 7.1**. Voir [Audio multicanal](./multichannel-audio.md).

Si Git est installé, cochez **Suivre l'historique avec Git** en bas de la boîte de dialogue pour initialiser le contrôle de version dès la création du projet. Voir [Contrôle de version](../reference/tool-tabs/version-control.md).

## Modèles {/* #templates */}

**Intégré** liste les modèles fournis avec Beutl. Tous les modèles intégrés utilisent par défaut 44100 Hz et **Stéréo**.

| Modèle | Taille | Cadence d'images |
|--------|--------|------------------|
| Paysage Full HD | 1920 × 1080 | 30 |
| Vertical court | 1080 × 1920 | 30 |
| Carré | 1080 × 1080 | 30 |
| 4K UHD | 3840 × 2160 | 30 |
| Gameplay 60 fps | 1920 × 1080 | 60 |
| Cinéma 21:9 | 2560 × 1080 | 24 |

Par défaut, la boîte de dialogue sélectionne le dernier modèle que vous avez utilisé (ou **Paysage Full HD** à la première utilisation). Utilisez la zone **Rechercher** pour filtrer les modèles qui contiennent tous les mots-clés saisis ; la correspondance ignore la casse, les variantes pleine chasse et demi-chasse, ainsi que les différences entre hiragana et katakana.

**Mes modèles** liste vos modèles personnalisés. Pour enregistrer un projet comme modèle, ouvrez-le et sélectionnez **Fichier > Enregistrer comme modèle**. Beutl enregistre un paquet `.beutl` portant le nom du projet dans le répertoire `project-templates` du dossier personnel de Beutl (`~/.beutl` par défaut). Créer un projet à partir d'un modèle personnalisé duplique ce projet sous le nouveau nom ; sa taille, sa cadence d'images, sa fréquence d'échantillonnage et ses canaux audio sont donc affichés en lecture seule.

Cliquez sur le bouton **⋯** d'un modèle personnalisé pour le renommer, l'afficher dans votre gestionnaire de fichiers ou le supprimer. La suppression d'un modèle le retire immédiatement de la liste, et vous pouvez le restaurer avec **Annuler** jusqu'à ce que vous fermiez la boîte de dialogue ou que vous renommiez ou supprimiez un autre modèle (le fichier est alors définitivement supprimé).

## Dispositions des panneaux {/* #dock-layouts */}

La **Disposition des panneaux** détermine la façon dont les onglets de l'éditeur sont organisés à l'ouverture du nouveau projet :

- **Paysage** et **Portrait** : dispositions standard, avec la [liste des projets](#project-list) fermée. Tant que vous n'en choisissez pas une explicitement, Beutl sélectionne **Portrait** si la hauteur dépasse la largeur, et **Paysage** dans le cas contraire.
- **Agent** : place l'onglet Agent à gauche, empile l'aperçu au-dessus de la timeline et ouvre la liste des projets à côté de l'éditeur.
- **Dispositions enregistrées** : les dispositions personnalisées enregistrées dans l'onglet [Disposition des panneaux](../reference/tool-tabs/dock-layout.md) apparaissent sous le nom que vous leur avez donné. Une disposition enregistrée dans preview.18 ou une version ultérieure ouvre ou ferme aussi la liste des projets comme elle l'était lors de l'enregistrement.
- **Modèle** : apparaît et est automatiquement sélectionné lorsque le modèle choisi inclut sa propre disposition enregistrée. La liste des projets reste comme vous l'avez utilisée en dernier.

## L'écran de démarrage et les projets récents {/* #the-start-screen-and-recent-projects */}

L'écran de démarrage propose **Créer un projet**, **Ouvrir un projet**, **Cloner le dépôt** et **Tutoriels**. À côté, **Projets** liste vos projets récents (le plus récent en premier) sous forme de grille de miniatures ou de liste. Basculez entre les deux avec **Vue en grille** et **Vue en liste** ; Beutl mémorise votre préférence.

- Cliquez une fois sur un projet (ou appuyez sur `Entrée` sur un projet sélectionné) pour l'ouvrir. Un clic droit ouvre le menu contextuel sans ouvrir le projet.
- Les miniatures capturent l'image affichée à la dernière fermeture du projet (ou le milieu des éléments de la scène si rien n'apparaissait à la tête de lecture). Les projets qui n'ont pas encore été fermés depuis cette mise à jour affichent un espace réservé. Les miniatures sont stockées dans le dossier `.beutl/thumbnails` du projet.
- Lorsque vous êtes connecté à Beutl, la liste affiche aussi vos dépôts Beutl. Les projets liés à un dépôt Git distant Beutl sont étiquetés **Copie locale**. Les dépôts qui ne sont pas encore sur votre ordinateur apparaissent après les projets locaux, étiquetés **Cloud**, avec la date de leur dernière mise à jour et la miniature la plus récemment envoyée (ou une icône de nuage s'il n'y en a pas). Cliquer sur une entrée **Cloud** ouvre la boîte de dialogue **Cloner le dépôt** avec ce dépôt présélectionné (voir [Cloner un dépôt](../reference/tool-tabs/version-control.md#cloning-a-repository)).

Pour ouvrir d'autres types de fichiers, sélectionnez **Fichier > Ouvrir > Fichier…**. Pour ajouter une scène à un projet ouvert, sélectionnez **Fichier > Nouveau > Scène…** ou **Scène > Nouveau…** et indiquez sa taille, sa cadence d'images, sa fréquence d'échantillonnage et ses canaux audio.

Un clic droit sur un projet propose **Ouvrir**, **Renommer…**, **Afficher dans le Finder** (**Afficher dans l'Explorateur de fichiers** sous Windows, **Afficher dans le gestionnaire de fichiers** sous Linux), **Retirer** et **Supprimer du disque…**.

- **Renommer…** : renomme le projet. Voir [Renommer des projets et des scènes](#renaming).
- **Retirer** : retire le projet de la liste récente tout en conservant ses fichiers sur le disque. Si le projet est actuellement chargé, Beutl enregistre ses modifications et le ferme d'abord.
- **Supprimer du disque…** : supprime définitivement le projet. La boîte de dialogue de confirmation indique si Beutl supprimera l'intégralité du dossier du projet ou seulement le fichier de projet (lorsqu'il est stocké dans un répertoire partagé). Si le projet est chargé, la confirmation le ferme et abandonne les modifications non enregistrées.
- **Supprimer le dépôt distant…** (sur les dépôts **Cloud** et les projets **Copie locale**) : supprime le dépôt de Beutl après que vous avez confirmé son nom. Toute copie locale reste intacte sur votre ordinateur.

Pour les dépôts **Cloud**, le menu contextuel ne contient que **Cloner…** et **Supprimer le dépôt distant…**.

## Renommer des projets et des scènes {/* #renaming */}

Pour renommer le projet ouvert, choisissez **Fichier > Renommer le projet…**, ou faites un clic droit sur le nom du projet dans la barre de titre et choisissez **Renommer…**. **Renommer…** dans le menu contextuel de l'écran de démarrage et de la [liste des projets](#project-list) renomme n'importe quel projet de la liste qui se trouve sur votre ordinateur ; les dépôts **Cloud** ne peuvent pas y être renommés.

La boîte de dialogue affiche le chemin que le projet aura. Lorsque le projet se trouve dans un dossier du même nom, comme `MyProject/MyProject.bep`, le dossier et le fichier de projet sont renommés ensemble ; sinon, seul le fichier de projet l'est. Les fichiers qui l'accompagnent, comme le [fichier de palettes](./project-structure.md#palettes-file), la miniature de l'écran de démarrage et l'état d'affichage, suivent le mouvement, et les listes récentes sont mises à jour. Un projet chargé est enregistré, fermé, renommé, puis rouvert. Le renommage est refusé tant qu'une exportation, un enregistrement ou une opération de contrôle de version utilise les fichiers du projet.

Pour renommer une scène, choisissez **Scène > Renommer la scène…**, ou cliquez sur le nom de la scène dans la barre de titre et appuyez sur le bouton **Renommer** situé à côté de la scène. De la même façon, une scène située dans son propre dossier est renommée avec son dossier, et sinon seul son fichier de scène l'est. Le fichier de projet est mis à jour pour pointer vers la scène renommée.

## Passer d'un projet à l'autre {/* #project-list */}

Ouvrir ou créer un autre projet ne ferme pas le projet actuel. Il reste chargé en arrière-plan, avec ses onglets, ses modifications non enregistrées et son historique d'annulation préservés. Un tour en cours dans l'onglet Agent se poursuit aussi pendant que son projet est en arrière-plan. Il s'arrête lorsque vous fermez ce projet, l'ouvrez dans une autre fenêtre ou le renommez, et le fil de discussion en indique la raison.

La barre latérale **Projets** reprend la liste des projets de l'écran de démarrage. Affichez-la ou masquez-la avec le bouton **Développer la liste des projets** / **Réduire la liste des projets** de la barre de titre, puis cliquez sur un projet pour y basculer (les projets déchargés apparaissent estompés). La barre latérale n'apparaît pas à côté de l'écran de démarrage, et dans les fenêtres de moins de 1024 pixels de large, elle reste masquée jusqu'à ce qu'elle soit ouverte en surimpression depuis la barre de titre.

Faites glisser le bord droit de la barre latérale pour la redimensionner entre 180 et 512 pixels. À côté de l'éditeur, elle s'arrête là où l'éditeur deviendrait plus étroit que 768 pixels. Faire glisser le bord en dessous de 90 pixels ferme la barre latérale, et le bouton de la barre de titre la rouvre à sa largeur précédente. La largeur s'applique à tous les projets et n'est pas synchronisée entre ordinateurs. Une [disposition des panneaux](../reference/tool-tabs/dock-layout.md) peut aussi ouvrir ou fermer la barre latérale.

Un clic droit sur un projet dans la barre latérale propose **Ouvrir**, **Fermer le projet**, **Renommer…**, **Afficher dans le Finder** (**Afficher dans l'Explorateur de fichiers** sous Windows, **Afficher dans le gestionnaire de fichiers** sous Linux), **Copier le chemin**, **Retirer de la liste**, **Supprimer du disque…** et (pour les dépôts Beutl) **Supprimer le dépôt distant…**. **Fermer le projet** décharge le projet de la mémoire tout en le conservant dans la liste. Lorsque **Décharger les projets inactifs** est activé dans les [paramètres de l'éditeur](../settings/editor.md), Beutl enregistre et décharge aussi automatiquement les projets en arrière-plan après une période d'inactivité.

## Travailler dans plusieurs fenêtres {/* #windows */}

Une même instance de Beutl peut avoir plusieurs fenêtres côte à côte, chacune avec son propre projet.

- **Nouvelle fenêtre** : **Fichier > Nouvelle fenêtre** (également dans la palette de commandes) ouvre une fenêtre avec l'écran de démarrage à côté de la fenêtre actuelle. Elle n'a pas de raccourci par défaut ; vous pouvez lui en attribuer un dans la configuration des touches.
- **Ouvrir dans une nouvelle fenêtre** : faites un clic droit sur un projet dans la barre latérale et choisissez **Ouvrir dans une nouvelle fenêtre**. Un projet qu'une autre fenêtre affiche déjà amène cette fenêtre au premier plan. Un projet de cette fenêtre est d'abord enregistré et fermé ici, puis ouvert dans une nouvelle fenêtre à côté. L'entrée est masquée pour un dépôt qui n'est pas encore cloné, et l'écran de démarrage n'a pas de barre latérale.
- **Relancer Beutl** : lancer Beutl alors qu'il est déjà en cours d'exécution ouvre une fenêtre dans l'instance en cours plutôt qu'un second processus, et un fichier `.bep` transmis au lancement s'ouvre dans une fenêtre. Cela vaut pour le même utilisateur, le même dossier personnel de Beutl et le même dossier d'installation ; une version de développement ou un autre `BEUTL_HOME` reste un processus à part. Sous macOS, rouvrir l'application active celle qui est en cours d'exécution, mais lancer directement l'exécutable depuis un terminal contourne ce comportement et démarre un processus distinct.
- **Fermer la fenêtre** : **Fichier > Fermer la fenêtre** ferme la fenêtre dans laquelle elle est utilisée, et fermer la dernière fenêtre quitte Beutl, y compris sous macOS. Elle utilise `Alt + F4` sous Windows et Linux et n'a pas de raccourci par défaut sous macOS. **Quitter** ferme toutes les fenêtres et conserve `Cmd + Q` sous macOS. Avant preview.19, `Alt + F4` appartenait à **Quitter** sous Windows et Linux ; un raccourci que vous avez vous-même attribué à **Quitter** est conservé. Lorsque des exportations sont en cours et que l'une de plusieurs fenêtres est fermée, la question affichée est **Arrêter l'exportation et fermer la fenêtre ?** avec **Arrêter et fermer**.
- **Scènes dans leur propre fenêtre** : **Scène > Ouvrir dans sa propre fenêtre**, ou le bouton sur une ligne de la liste des scènes dans la barre de titre, affiche une autre scène du même projet dans une fenêtre à part, à côté de la fenêtre principale, afin que vous puissiez modifier les deux en même temps. La fenêtre principale revient à la scène qu'elle affichait auparavant, et la commande est indisponible pour la dernière scène de la fenêtre principale. Choisir la scène dans la liste des scènes, `Ctrl + Tab` ou un lien vers la scène amène sa fenêtre au premier plan. Fermer cette fenêtre affiche de nouveau la scène dans la fenêtre principale, avec le même éditeur et le même historique d'annulation. Basculer la fenêtre principale vers un autre projet masque les fenêtres de scène, et revenir en arrière les affiche de nouveau ; supprimer la scène ou fermer le projet ferme la fenêtre. La commande n'a pas non plus de raccourci par défaut.
- **Les fenêtres reviennent** : Beutl mémorise quelles scènes avaient des fenêtres, et où, dans l'état d'affichage du projet (le dossier `.beutl`), et les rouvre lorsque vous ouvrez le projet. Après un plantage, l'invite de récupération propose une case à cocher par projet de chaque fenêtre, et chacun revient dans une fenêtre à part ; les fenêtres de scène reviennent telles que le projet les avait à sa dernière fermeture, car un plantage ne les enregistre pas.

## Sources {/* #source */}

- [`EditorHostFallback.axaml`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/Views/EditorHostFallback.axaml) / [`.axaml.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/Views/EditorHostFallback.axaml.cs)
- [`ProjectThumbnailService.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/Services/ProjectThumbnailService.cs)
- [`MainViewExtension.cs`](https://github.com/b-editor/beutl/blob/043b8ec4842660e3dc0cc40e64d20c1cb0083023/src/Beutl/Services/PrimitiveImpls/MainViewExtension.cs) / [`WindowCommands.Menu.cs`](https://github.com/b-editor/beutl/blob/043b8ec4842660e3dc0cc40e64d20c1cb0083023/src/Beutl/ViewModels/WindowCommands.Menu.cs) / [`Strings.resx`](https://github.com/b-editor/beutl/blob/043b8ec4842660e3dc0cc40e64d20c1cb0083023/src/Beutl.Language/Strings.resx) (windows)
- [`ProjectDiskDeletion.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl/Services/ProjectDiskDeletion.cs) / [`ProjectListViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/ProjectListViewModel.cs) (removing and deleting a loaded project)
- [`ProjectListView.axaml`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/Views/ProjectListView.axaml) (the **Projects** list in the sidebar)
- [`MainViewModel.Menu.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/MainViewModel.Menu.cs) (the **File** menu)
- [`CreateNewProject.axaml`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/Views/Dialogs/CreateNewProject.axaml) / [`CreateNewProjectViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/Dialogs/CreateNewProjectViewModel.cs)
- [`ProjectTemplateItem.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/Dialogs/ProjectTemplateItem.cs) / [`ProjectTemplateLibrary.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/Services/ProjectTemplateLibrary.cs) (templates)
- [`BuiltInDockLayout.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Editor.Components/DockLayoutTab/BuiltInDockLayout.cs) (dock layouts)
- [`EditViewModel.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/ViewModels/EditViewModel.cs)
- [`OutputViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/Tools/OutputViewModel.cs)
- [`ProjectDiskRename.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl/Services/ProjectDiskRename.cs) / [`SceneDiskRename.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl/Services/SceneDiskRename.cs) / [`WindowCommands.Menu.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl/ViewModels/WindowCommands.Menu.cs) (renaming)
- [`ProjectListViewModel.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl/ViewModels/ProjectListViewModel.cs) (the sidebar's width) / [`BuiltInDockLayout.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.Editor.Components/DockLayoutTab/BuiltInDockLayout.cs) (layouts and the project list)
- [`EditorHostFallback.Repositories.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl/Views/EditorHostFallback.Repositories.cs) / [`RecentProjectItem.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/RecentProjectItem.cs) (Beutl repositories on the start screen)
