---
title: Installation
description: Comment installer et mettre à jour Beutl
sidebar_position: 1
---

Cette page explique comment installer et mettre à jour Beutl.

Dans les commandes ci-dessous, remplacez `{version}` par la version de Beutl que vous installez.

## Configuration requise {/* #system-requirements */}

Beutl prend en charge les ordinateurs x64 et ARM64. Sur x64, votre processeur doit prendre en charge x86-64-v2 (les instructions CX16, POPCNT, SSE3, SSSE3, SSE4.1 et SSE4.2). Tous les processeurs Intel et AMD encore pris en charge par leur fabricant incluent ces instructions ; les derniers processeurs qui en étaient dépourvus ont atteint la fin de leur support vers 2013. Comme le runtime .NET 11 inclus [les exige](https://learn.microsoft.com/dotnet/core/compatibility/jit/11/minimum-hardware-requirements), Beutl 2.0.0-preview.12 et les versions ultérieures ne démarrent pas sur les processeurs x64 dépourvus de x86-64-v2. La configuration requise pour ARM64 n'a pas changé.

## Pour Windows {/* #for-windows */}

Des versions de Windows sont disponibles pour x64 et pour ARM64. Sur un appareil ARM64, utilisez un installeur dont le nom de fichier contient `arm64`.

### Avec l'installeur autonome (recommandé) {/* #using-the-standalone-installer-recommended */}

1. Téléchargez et exécutez `beutl-standalone-setup.exe` (ou `beutl-standalone-arm64-setup.exe` sur ARM64).
2. Suivez les instructions à l'écran pour terminer l'installation.
3. Lancez `Beutl.exe`.

L'installeur vous demande qui doit avoir accès à Beutl :

- **Installer pour moi uniquement** (recommandé) : ne nécessite aucun droit d'administrateur et installe Beutl dans `%LOCALAPPDATA%\Programs\Beutl`.
- **Installer pour tous les utilisateurs** : nécessite des droits d'administrateur et installe Beutl dans `Program Files`.

Si Beutl est déjà installé, l'installeur conserve la portée d'installation existante sans la redemander.

Tous les paquets de version incluent le runtime .NET. Les installeurs légers et les archives dépendantes du framework ne sont plus distribués ; si vous effectuez une mise à jour depuis une ancienne installation Windows légère ou portable, téléchargez plutôt l'installeur autonome.

## Pour Debian et Ubuntu {/* #for-debian-and-ubuntu */}

Le paquet Debian prend en charge Ubuntu 22.04, 24.04 et 26.04, ainsi que Debian 12 et 13.

### Installation à partir du paquet Debian {/* #installing-from-debian-package */}

1. Téléchargez `beutl_{version}_amd64.deb` pour x64 ou `beutl_{version}_arm64.deb` pour ARM64. Adaptez le nom de fichier dans la commande ci-dessous à celui de votre téléchargement.
2. Exécutez les commandes suivantes :
```sh
sudo apt update
sudo apt install ./beutl_{version}_amd64.deb
```
3. L'installation est terminée.

### Installation manuelle {/* #manual-installation */}

1. Téléchargez et extrayez `Beutl-linux-x64-standalone-{version}.zip` ou `Beutl-linux-arm64-standalone-{version}.zip` selon votre architecture.
2. Utilisez `chmod` pour accorder le droit d'exécution à `Beutl`, `Beutl.ExceptionHandler`, `Beutl.PackageTools.UI`, `Beutl.FFmpegWorker` et `Beutl.AgentToolkit.Mcp`.
3. Lancez `Beutl`.

## Pour Linux (Flatpak) {/* #for-linux-flatpak */}

Flatpak permet d'installer Beutl sur n'importe quelle distribution Linux, sans dépendre d'un paquet propre à une distribution.

:::note
Nécessite `flatpak` avec le dépôt distant Flathub configuré. Lors de la première installation, le bundle télécharge le runtime `org.gnome.Platform` 51 depuis Flathub.
:::

1. Téléchargez `Beutl-{version}.flatpak` pour x64 ou `Beutl-arm64-{version}.flatpak` pour ARM64 depuis la page de la version. Adaptez le nom de fichier dans la commande ci-dessous à celui de votre téléchargement.
2. Installez le bundle pour l'utilisateur actuel :
```sh
flatpak install --user Beutl-{version}.flatpak
```
3. Lancez Beutl :
```sh
flatpak run net.beditor.Beutl
```

Après l'installation, Beutl apparaît également dans le menu des applications de votre environnement de bureau.

### Mettre à jour une installation Flatpak {/* #updating-a-flatpak-installation */}

Le programme de mise à jour intégré de Beutl télécharge le nouveau bundle Flatpak et l'installe dans votre installation utilisateur ou système existante pour l'architecture actuelle. Comme les autres mises à jour (voir [Mettre à jour Beutl](#updating-beutl)), le bundle se télécharge en arrière-plan et l'installation attend votre confirmation : cliquez sur **Installer** dans la notification de mise à jour prête ou dans la boîte de dialogue de mise à jour. Si vous choisissez **Plus tard**, le bundle téléchargé est conservé jusqu'à ce que vous quittiez Beutl, ce qui vous permet de l'installer plus tard depuis la boîte de dialogue de mise à jour (accessible via la fenêtre contextuelle [État](../reference/index.md#application-status)). Une fois la mise à jour terminée, redémarrez Beutl pour utiliser la nouvelle version. La mise à jour vers preview.20 télécharge également une fois le runtime GNOME 51 (environ 166 Mo), s'il n'est pas déjà installé.

Les installations à l'échelle du système (le comportement par défaut de `flatpak install` et de GNOME Logiciels) nécessitent des droits d'administrateur. Après avoir cliqué sur **Installer**, votre environnement de bureau vous demande une fois votre mot de passe. Si vous annulez ou si l'authentification échoue, cliquez sur **Réessayer**, ou ouvrez **Notes de version** pour télécharger et installer la mise à jour manuellement.

## Pour macOS {/* #for-macos */}

1. Téléchargez `Beutl.osx_arm64.app.zip` (Apple Silicon) ou `Beutl.osx_x64.app.zip` (Intel).
2. Double-cliquez sur l'archive téléchargée pour l'extraire.
3. Double-cliquez sur `Beutl.app` pour lancer Beutl.

## Mettre à jour Beutl {/* #updating-beutl */}

Lorsque Beutl détecte une nouvelle version au démarrage, il télécharge la mise à jour en arrière-plan afin que vous puissiez continuer à monter. Une brève notification **Téléchargement de la mise à jour** (avec un lien **Notes de version**) apparaît, et le bouton [État](../reference/index.md#application-status) de la barre de titre affiche la progression du téléchargement. Les mises à jour obligatoires se téléchargent de la même manière, avec la mention **Mise à niveau requise pour continuer à l'utiliser** ajoutée à la notification.

Si vous préférez approuver les téléchargements manuellement, désactivez **Télécharger les mises à jour automatiquement** dans la page **Infos** des paramètres. Beutl affichera alors une notification avec les boutons **Télécharger** et **Notes de version**. Lorsque plusieurs instances de Beutl sont en cours d'exécution, une seule télécharge automatiquement tandis que les autres affichent un bouton **Télécharger**. Vous pouvez ouvrir la boîte de dialogue de mise à jour à tout moment depuis la fenêtre contextuelle État ; cliquez sur **Exécuter en arrière-plan** pour la masquer, ou appuyez sur `Esc` pour annuler la mise à jour.

Une fois la mise à jour prête, une notification affiche la version avec les options suivantes :

- **Redémarrer et mettre à jour** : ferme Beutl, installe la mise à jour, puis relance Beutl. Sous Windows, l'installeur s'exécute en mode silencieux, sans assistant, et n'affiche que la progression et les erreurs. Pour les paquets Debian, cette option apparaît sous le nom **Lancer l'installeur** : Beutl se ferme et installe la mise à jour via `apt` dans un terminal (en demandant votre mot de passe), après quoi vous pouvez relancer Beutl.
- **Mettre à jour à la fermeture** : installe la mise à jour une fois que vous avez enregistré votre travail et quitté Beutl, et laisse Beutl fermé.
- **Notes de version** : ouvre la page de la version tout en laissant la notification affichée.

Les installations Flatpak affichent à la place **Installer** et **Notes de version**. Voir [Mettre à jour une installation Flatpak](#updating-a-flatpak-installation).

Si des extensions installées se mettent à jour en même temps que Beutl, la notification indique leur nombre, par exemple **Mises à jour d'extensions incluses (2)**. Voir [Moment des mises à jour](../settings/extension.md#update-timing).

Si vous reportez une mise à jour, Beutl réutilise le fichier en cache après un redémarrage au lieu de le télécharger à nouveau (les bundles Flatpak sont téléchargés à nouveau). Si le téléchargement ou la préparation de la mise à jour échoue, la notification et la boîte de dialogue affichent **Réessayer** ainsi que l'étape qui a échoué.

La première fois que vous lancez une version nouvellement publiée, une notification propose un bouton **Notes de version** pour ouvrir la page de cette version.

## Avant de mettre à jour {/* #before-updating */}

**Les projets enregistrés dans 2.0.0-preview.16 nécessitent 2.0.0-preview.15 ou une version ultérieure.** Si vous pensez devoir revenir à preview.14 ou à une version antérieure, sauvegardez l'intégralité du dossier du projet avant d'enregistrer dans preview.16. Voir [Structure d'un projet](./project-structure.md#version-compatibility).

**Depuis preview.12, les versions x64 nécessitent un processeur prenant en charge x86-64-v2.** Voir [Configuration requise](#system-requirements).

Après la mise à jour vers preview.16, vérifiez les parties de votre projet qui utilisent ces fonctionnalités :

- **Vidéo** : les vidéos dont la vitesse est animée par des images clés peuvent afficher des images sources légèrement différentes, car les courbes de vitesse sont désormais intégrées de façon exacte. Voir [Vidéo](../reference/library/drawables/sources/video.md).
- **Coordonnées polaires** : redimensionne la sortie par défaut, commence l'enroulement en haut et fait correspondre le bord supérieur de la source au bord extérieur. Voir [Coordonnées polaires](../reference/library/filter-effects/polar-coordinates.md).
- **Animation retardée** : le minutage de `From center` et l'ordre de `Random` peuvent différer. Voir [Animation retardée](../reference/library/filter-effects/delay-animation.md).
- **Proxys** : régénérez les proxys existants après une mise à jour depuis preview.15. Voir [Proxys](../reference/tool-tabs/proxies.md).

Les projets existants peuvent également avoir un aspect différent après la mise à jour vers preview.15 :

- **Les transitions entre éléments [Backdrop](../reference/library/drawables/sources/backdrop.md) (par exemple deux calques d'ajustement)** fusionnent désormais les calques situés en dessous. Chaque côté affiche les calques sous-jacents à son propre instant, ce qui évite les coupures brusques à la limite de la transition. Un fondu entre deux calques d'ajustement passe désormais par la transparence à son milieu, et les transitions avec déplacement, comme Push, déplacent les calques sous-jacents avec chaque côté lorsque **Effacer le tampon** est désactivé. Voir [Transitions](../reference/library/transitions/index.md#usage).
- **Les transitions entre groupes utilisant un [Portal](../reference/library/portal/portal-object.md)** fusionnent de la même façon les calques sous-jacents capturés.
- **Les SVG dans les pinceaux d'image et les textures 3D** sont désormais rendus à la densité d'affichage et peuvent paraître plus nets. Voir [Fichiers SVG](../reference/library/drawables/sources/image.md#svg-files).

Les images clés et les expressions fonctionnent désormais ensemble : l'ajout d'images clés à une propriété qui possède une expression conserve l'expression, et l'ajout d'une expression conserve les images clés existantes. Voir [Expressions](./keyframe.md#expressions).

Sous Windows, **Redémarrer et mettre à jour** s'installe désormais sans afficher l'assistant d'installation et relance Beutl automatiquement (la mise à jour *vers* preview.15 affiche encore l'assistant, car c'est l'ancienne version qui lance l'installeur). Les nouvelles installations se font par défaut pour l'utilisateur actuel, tandis que les installations existantes pour tous les utilisateurs restent à l'échelle du système. Voir [Pour Windows](#for-windows).

Sous Windows 11, les gestes de pincement du pavé tactile de précision zooment désormais sur la timeline, l'éditeur de graphes, le graphe de nœuds, l'aperçu, l'éditeur de tracé et la forme d'onde de **Division automatique par silence**, comme sur le trackpad macOS. Ailleurs dans la fenêtre, le pincement ne déclenche plus `Ctrl` + molette (ce qui évite les modifications de nombres ou les défilements de liste involontaires). Sous Windows 10, le pincement agit toujours comme `Ctrl` + molette.

Si vous utilisez un agent de programmation IA, [réinstallez son intégration Beutl](../advanced/ai-agents.md) après la mise à jour.

## Sources {/* #source */}

- [`FlatpakUpdater.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/Services/FlatpakUpdater.cs)
- [`AppUpdateController.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/Services/AppUpdateController.cs) / [`StartupNotificationService.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/Services/StartupNotificationService.cs)
- [`UpdateDialogViewModel.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/ViewModels/Dialogs/UpdateDialogViewModel.cs)
- [`release.yml`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/.github/workflows/release.yml)
- [`build-debian-package.yml`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/.github/workflows/build-debian-package.yml)
- [`build-flatpak-package.yml`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/.github/workflows/build-flatpak-package.yml)
- [`Build.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/nukebuild/Build.cs)
- [`global.json`](https://github.com/b-editor/beutl/blob/70d09a97d4491bf6616e248fec809faa58e47db7/global.json)
- [`FileFormat.cs`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl.Core/Serialization/FileFormat.cs)
- [`AppUpdateController.cs`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl/Services/AppUpdateController.cs) / [`UpdateConfig.cs`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl.Configuration/UpdateConfig.cs) / [`InformationPage.axaml`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl/Pages/SettingsPages/InformationPage.axaml)
- [`BitmapColorSpaceMapping.cs`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl.Engine/Media/BitmapColorSpaceMapping.cs)
- [`CheckForUpdatesTask.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl/Services/StartupTasks/CheckForUpdatesTask.cs) / [`AppUpdateController.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl/Services/AppUpdateController.cs) / [`UpdateDialogViewModel.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl/ViewModels/Dialogs/UpdateDialogViewModel.cs) / [`UpdateDownloadCache.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl/Services/UpdateDownloadCache.cs)
- [`FileFormat.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Core/Serialization/FileFormat.cs) / [`ProxyStoreIndex.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Engine/Media/Proxy/ProxyStoreIndex.cs) / [`UpdateConfig.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Configuration/UpdateConfig.cs)
- [`LayerEffect.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Engine/Graphics/FilterEffects/LayerEffect.cs) / [`Clipping.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Engine/Graphics/FilterEffects/Clipping.cs)
- [`beutl-setup.iss`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/nukebuild/beutl-setup.iss) / [`UpdateDialogViewModel.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl/ViewModels/Dialogs/UpdateDialogViewModel.cs) / [`DebianPackageInstaller.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl/Services/DebianPackageInstaller.cs)
- [`FileFormat.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Core/Serialization/FileFormat.cs) / [`ElementTransitions.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.ProjectSystem/ProjectSystem/ElementTransitions.cs) / [`NativeScrollInput.Windows.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Editor.Components/Helpers/NativeScrollInput.Windows.cs)
- [`FileFormat.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Core/Serialization/FileFormat.cs)
- [`net.beditor.Beutl.yml`](https://github.com/b-editor/beutl/blob/97ec3fb0e4a778a68c5de64aec537ec862dfdc5e/packages/flatpak/net.beditor.Beutl.yml)
