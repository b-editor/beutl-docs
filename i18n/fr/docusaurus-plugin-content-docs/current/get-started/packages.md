---
title: Matériaux et modèles
description: Installez et gérez des matériaux, des modèles d'objets et des extensions depuis la boutique de paquets.
sidebar_position: 10
---

La boutique de paquets distribue des **Extensions**, des **Matériaux** et des **Modèles**. Un même paquet peut contenir à la fois des matériaux et des modèles.

## Installer un paquet {/* #install-a-package */}

1. Ouvrez la fenêtre **Extensions** via **Affichage → Extensions** dans la barre de menus (elle remplace le menu **Outils**, qui a été supprimé).
2. Sur **Accueil**, sélectionnez l'onglet **Extensions**, **Matériaux** ou **Modèles** en haut.
3. Cliquez sur la carte d'un paquet pour ouvrir sa page de détails.
4. Choisissez une version dans le sélecteur de versions situé sous les boutons de l'en-tête, puis cliquez sur **Installer**.

La page de détails utilise une mise en page à une seule colonne : un en-tête avec les boutons d'installation, de mise à jour et de désinstallation et le sélecteur de versions, suivi des captures d'écran (le cas échéant), de la description, des notes de version de la version sélectionnée et d'une liste **Infos** indiquant le nom, les versions, le site web et les tags. Les paquets installés proposent aussi des boutons de mise à jour et de désinstallation.

La vue **Bibliothèque** organise vos éléments installés en onglets **Paquets** et **Paquets locaux**, avec **Rechercher des mises à jour** dans la barre d'onglets.

Pour rechercher par nom, utilisez la zone de recherche en haut à droite de la fenêtre. Appuyer sur **`Ctrl + F`** (**`Cmd + F`** sous macOS) place le focus dans la zone de recherche et sélectionne son texte, sans quitter la page actuelle tant que vous ne lancez pas la recherche.

## Utiliser les fichiers installés {/* #use-the-installed-files */}

Ouvrez l'onglet [Fichiers](../reference/tool-tabs/file-browser.md) et sélectionnez le dossier épinglé **Matériaux** ou **Modèles**. Les matériaux et les modèles d'objets installés sont regroupés par paquet : chaque paquet dispose de son propre dossier, que l'onglet Fichiers affiche sous le nom donné au paquet par la boutique, dans la langue de l'application. Sur le disque, le dossier garde l'identifiant du paquet, que l'onglet affiche aussi tant que Beutl n'a pas appris le nom du paquet auprès de la boutique. Les menus de modèles, comme [Ajouter depuis un modèle](../reference/tool-tabs/timeline.md#saving-clips-as-a-template) de la timeline, regroupent aussi les modèles selon ces dossiers.

Faites glisser n'importe quel fichier multimédia pris en charge ou modèle d'objet directement sur la timeline. Les modèles d'objets peuvent afficher des miniatures d'aperçu dans l'explorateur de fichiers.

## Modifications planifiées {/* #scheduled-changes */}

Certaines actions d'installation, de mise à jour ou de désinstallation ne peuvent pas se terminer tant que Beutl est en cours d'exécution et sont mises en file d'attente pour l'application à la fermeture. Tant que des modifications sont en attente, **Redémarrer** apparaît sur la ligne du paquet dans **Bibliothèque** et au-dessus de **Annuler** sur sa page de détails.

- Cliquer sur **Redémarrer** enregistre votre travail et ferme Beutl comme **Quitter**. Les outils de paquets appliquent ensuite toutes les modifications en attente et nettoient automatiquement les paquets devenus inutiles (en ne s'interrompant que si un paquet exige l'acceptation d'une licence), puis affichent **Démarrer Beutl** à côté de **Fermer**.
- Si vous fermez Beutl normalement, les outils de paquets s'ouvrent et attendent que vous cliquiez sur **Démarrer**.

Les modifications en attente persistent d'une session à l'autre. Pour annuler une modification planifiée, sélectionnez **Annuler** dans le menu **…** de la ligne ou sur la page de détails du paquet.

## Mettre à jour les extensions {/* #updating-extensions */}

Les extensions installées depuis la boutique se mettent à jour automatiquement par défaut : Beutl télécharge les mises à jour en arrière-plan et les applique au lancement suivant, avant l'ouverture de tout projet. Pour passer à de simples notifications, ou pour ne mettre à jour les extensions qu'en même temps que Beutl, ajustez [Moment des mises à jour](../settings/extension.md#update-timing) dans **Paramètres → Extensions**.

Les notifications de mise à jour ciblent la dernière version compatible avec votre version de Beutl, et la page de détails sélectionne d'abord cette version — alors que le bouton **Mettre à jour** de la page de détails met à jour vers la version compatible que vous sélectionnez. Les paquets dont les versions plus récentes ne visent que d'autres versions de Beutl n'affichent aucune mise à jour.

## Compatibilité des extensions {/* #extension-compatibility */}

Les extensions qui dépendent d'API absentes de votre version de Beutl ne peuvent pas être chargées, installées ni mises à jour. Cliquez sur **Détails** dans la notification d'erreur pour afficher le paquet concerné et le rapport de compatibilité, puis choisissez une version compatible de l'extension ou mettez Beutl à jour. Une mise à jour refusée laisse intacte la version précédemment installée.

Si des paquets de la boutique incompatibles disposent d'une version plus récente compatible, Beutl les regroupe dans un seul avertissement **Des mises à jour de paquets sont nécessaires.** une fois la recherche de mises à jour terminée. Cliquer sur **Ouvrir** mène directement à **Bibliothèque** et recherche les mises à jour afin que les boutons de mise à jour soient prêts. Les paquets sans mise à jour disponible, ainsi que les paquets installés manuellement, continuent d'afficher l'erreur complète.

## Documents associés {/* #related-documents */}

- [Fichiers](../reference/tool-tabs/file-browser.md)
- [Publier des paquets](../extensions/publish.md)

## Sources {/* #source */}

- [`PackageKind.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl.Api/Services/PackageKind.cs)
- [`PackageInstaller.Data.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl.Api/Services/PackageInstaller.Data.cs)
- [`PackageDisplayNames.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.Api/Services/PackageDisplayNames.cs) (package names)
- [`PackageDetailsPageViewModel.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl/ViewModels/ExtensionsPages/DiscoverPages/PackageDetailsPageViewModel.cs)
- [`DiscoverPage.axaml`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl/Pages/ExtensionsPages/DiscoverPage.axaml)
- [`PackageDetailsPage.axaml`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl/Pages/ExtensionsPages/DiscoverPages/PackageDetailsPage.axaml)
- [`LibraryPage.axaml`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl/Pages/ExtensionsPages/LibraryPage.axaml)
- [`PackageChangesQueue.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Api/Services/PackageChangesQueue.cs)
- [`MainViewModel.Shutdown.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/ViewModels/MainViewModel.Shutdown.cs)
- [`PackageOperationHandler.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/ViewModels/ExtensionsPages/PackageOperationHandler.cs)
- [`PackageOperationHandler.cs`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl/ViewModels/ExtensionsPages/PackageOperationHandler.cs) / [`LibraryPage.axaml`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl/Pages/ExtensionsPages/LibraryPage.axaml) / [`PackageDetailsPage.axaml`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl/Pages/ExtensionsPages/DiscoverPages/PackageDetailsPage.axaml)
- [`ResultPage.axaml`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl.PackageTools.UI/Views/ResultPage.axaml)
- [`AfterLoadingExtensionsTask.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/Services/StartupTasks/AfterLoadingExtensionsTask.cs)
- [`CheckForPackageUpdatesTask.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/Services/StartupTasks/CheckForPackageUpdatesTask.cs)
- [`ExtensionsPage.axaml.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl/Pages/ExtensionsPage.axaml.cs) / [`Release.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Api/Objects/Release.cs) / [`PackageDetailsPageViewModel.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl/ViewModels/ExtensionsPages/DiscoverPages/PackageDetailsPageViewModel.cs)
- [`CheckForPackageUpdatesTask.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl/Services/StartupTasks/CheckForPackageUpdatesTask.cs) / [`PackageManager.ExtensionUpdates.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Api/Services/PackageManager.ExtensionUpdates.cs)
