---
title: Kurulum
description: Beutl nasıl kurulur ve güncellenir
sidebar_position: 1
---

Bu sayfada Beutl'un nasıl kurulacağı ve güncelleneceği anlatılır.

Aşağıdaki komutlarda `{version}` yerine kurduğunuz Beutl sürümünü yazın.

## Sistem gereksinimleri {/* #system-requirements */}

Beutl, x64 ve ARM64 bilgisayarları destekler. x64'te işlemcinizin x86-64-v2'yi (CX16, POPCNT, SSE3, SSSE3, SSE4.1 ve SSE4.2 komutları) desteklemesi gerekir. Üreticileri tarafından hâlâ desteklenen tüm Intel ve AMD işlemcilerde bu komutlar bulunur; bunlardan yoksun son işlemcilerin desteği yaklaşık 2013'te sona ermiştir. Birlikte gelen .NET 11 çalışma zamanı bunları [gerektirdiğinden](https://learn.microsoft.com/dotnet/core/compatibility/jit/11/minimum-hardware-requirements), Beutl 2.0.0-preview.12 ve sonrası x86-64-v2 desteği olmayan x64 işlemcilerde başlamaz. ARM64 gereksinimleri değişmemiştir.

## Windows için {/* #for-windows */}

Windows sürümleri hem x64 hem de ARM64 için sunulur. ARM64 bir cihazda, dosya adında `arm64` geçen bir yükleyici kullanın.

### Bağımsız yükleyiciyi kullanma (önerilen) {/* #using-the-standalone-installer-recommended */}

1. `beutl-standalone-setup.exe` dosyasını (ARM64'te `beutl-standalone-arm64-setup.exe`) indirip çalıştırın.
2. Kurulumu tamamlamak için ekrandaki yönergeleri izleyin.
3. `Beutl.exe` dosyasını başlatın.

Yükleyici, Beutl'a kimlerin erişebileceğini sorar:

- **Yalnızca benim için kur** (önerilir): Yönetici ayrıcalığı gerektirmez ve `%LOCALAPPDATA%\Programs\Beutl` konumuna kurulur.
- **Tüm kullanıcılar için kur**: Yönetici ayrıcalığı gerektirir ve `Program Files` konumuna kurulur.

Beutl zaten kuruluysa yükleyici mevcut kurulum kapsamını yeniden sormadan korur.

Tüm sürüm paketleri .NET çalışma zamanını içerir. Hafif yükleyiciler ve çerçeveye bağımlı arşivler artık dağıtılmamaktadır; eski bir hafif veya taşınabilir Windows kurulumundan güncelliyorsanız bunun yerine bağımsız yükleyiciyi indirin.

## Debian ve Ubuntu için {/* #for-debian-and-ubuntu */}

Debian paketi Ubuntu 22.04, 24.04 ve 26.04 ile Debian 12 ve 13'ü destekler.

### Debian paketinden kurulum {/* #installing-from-debian-package */}

1. x64 için `beutl_{version}_amd64.deb`, ARM64 için `beutl_{version}_arm64.deb` dosyasını indirin. Aşağıdaki komuttaki dosya adını indirdiğiniz dosyaya göre düzenleyin.
2. Aşağıdaki komutları çalıştırın:
```sh
sudo apt update
sudo apt install ./beutl_{version}_amd64.deb
```
3. Kurulum tamamlandı.

### Elle kurulum {/* #manual-installation */}

1. Mimarinize uygun olarak `Beutl-linux-x64-standalone-{version}.zip` veya `Beutl-linux-arm64-standalone-{version}.zip` dosyasını indirip çıkarın.
2. `Beutl`, `Beutl.ExceptionHandler`, `Beutl.PackageTools.UI`, `Beutl.FFmpegWorker` ve `Beutl.AgentToolkit.Mcp` dosyalarına `chmod` ile çalıştırma izni verin.
3. `Beutl` dosyasını başlatın.

## Linux için (Flatpak) {/* #for-linux-flatpak */}

Flatpak, dağıtıma özgü bir pakete bağlı kalmadan Beutl'u herhangi bir Linux dağıtımına kurmanızı sağlar.

:::note
Flathub uzak deposunun yapılandırıldığı `flatpak` gerekir. İlk kurulumda paket, `org.gnome.Platform` 51 çalışma zamanını Flathub'dan indirir.
:::

1. Sürüm sayfasından x64 için `Beutl-{version}.flatpak`, ARM64 için `Beutl-arm64-{version}.flatpak` dosyasını indirin. Aşağıdaki komuttaki dosya adını indirdiğiniz dosyaya göre düzenleyin.
2. Paketi geçerli kullanıcı için kurun:
```sh
flatpak install --user Beutl-{version}.flatpak
```
3. Beutl'u başlatın:
```sh
flatpak run net.beditor.Beutl
```

Kurulumdan sonra Beutl, masaüstü ortamınızın uygulama menüsünde de görünür.

### Flatpak kurulumunu güncelleme {/* #updating-a-flatpak-installation */}

Beutl'un yerleşik güncelleyicisi yeni Flatpak paketini indirir ve geçerli mimari için mevcut kullanıcı veya sistem kurulumunuza kurar. Diğer güncellemelerde olduğu gibi ([Beutl'u güncelleme](#updating-beutl) bölümüne bakın) paket arka planda indirilir ve kurulum onayınızı bekler: hazır bildiriminde veya güncelleme iletişim kutusunda **Kur**'a tıklayın. **Daha sonra**'yı seçerseniz indirilen paket siz Beutl'dan çıkana kadar saklanır ve daha sonra güncelleme iletişim kutusundan kurabilirsiniz ([Durum](../reference/index.md#application-status) açılır penceresinden erişilir). Güncelleme bittikten sonra yeni sürümü kullanmak için Beutl'u yeniden başlatın. preview.20 sürümüne güncelleme, zaten kurulu değilse GNOME 51 çalışma zamanını da bir kez indirir (yaklaşık 166 MB).

Sistem genelindeki kurulumlar (`flatpak install` ve GNOME Yazılım için varsayılan) yönetici ayrıcalığı gerektirir. **Kur**'a tıkladıktan sonra masaüstü ortamınız parolanızı bir kez ister. İptal ederseniz veya kimlik doğrulama başarısız olursa **Yeniden dene**'ye tıklayın ya da güncellemeyi elle indirip kurmak için **Sürüm notları**'nı açın.

## macOS için {/* #for-macos */}

1. `Beutl.osx_arm64.app.zip` (Apple Silicon) veya `Beutl.osx_x64.app.zip` (Intel) dosyasını indirin.
2. İndirilen arşivi çıkarmak için çift tıklayın.
3. Beutl'u başlatmak için `Beutl.app` dosyasına çift tıklayın.

## Beutl'u güncelleme {/* #updating-beutl */}

Beutl başlangıçta yeni bir sürüm algıladığında güncellemeyi arka planda indirir; böylece düzenlemeye devam edebilirsiniz. Kısa süreliğine **Güncelleme indiriliyor** bildirimi (bir **Sürüm notları** bağlantısıyla) görünür ve başlık çubuğundaki [Durum](../reference/index.md#application-status) düğmesi indirme ilerlemesini gösterir. Zorunlu güncellemeler de aynı şekilde indirilir; bildirime **Kullanmaya devam etmek için yükseltmeniz gerekiyor** ifadesi eklenir.

İndirmeleri elle onaylamayı tercih ederseniz Ayarlar'daki **Bilgi** sayfasında **Güncellemeleri otomatik indir** seçeneğini devre dışı bırakın. Bu durumda Beutl bunun yerine **İndir** ve **Sürüm notları** düğmeleri olan bir bildirim gösterir. Birden fazla Beutl örneği çalışırken yalnızca biri otomatik olarak indirir, diğerleri **İndir** düğmesi gösterir. Güncelleme iletişim kutusunu Durum açılır penceresinden istediğiniz zaman açabilirsiniz; gizlemek için **Arka planda çalıştır**'a tıklayın veya güncellemeyi iptal etmek için `Esc` tuşuna basın.

Güncelleme hazır olduğunda bir bildirim sürümü ve şu seçenekleri gösterir:

- **Yeniden başlat ve güncelle**: Beutl'u kapatır, güncellemeyi kurar ve Beutl'u yeniden başlatır. Windows'ta yükleyici sihirbaz olmadan sessizce çalışır ve yalnızca ilerlemeyi ile hataları gösterir. Debian paketlerinde bu seçenek **Yükleyiciyi başlat** olarak görünür: Beutl kapanır ve güncellemeyi bir terminalde `apt` ile kurar (parolanızı ister); ardından Beutl'u yeniden başlatabilirsiniz.
- **Çıkışta güncelle**: Çalışmanızı kaydedip Beutl'dan çıktıktan sonra güncellemeyi kurar ve Beutl kapalı kalır.
- **Sürüm notları**: Bildirim görünür kalırken sürüm sayfasını açar.

Flatpak kurulumlarında bunun yerine **Kur** ve **Sürüm notları** gösterilir. Bkz. [Flatpak kurulumunu güncelleme](#updating-a-flatpak-installation).

Kurulu eklentiler Beutl ile birlikte güncelleniyorsa bildirim, **Eklenti güncellemeleri dahil (2)** gibi sayıyı da içerir. Bkz. [Güncelleme zamanlaması](../settings/extension.md#update-timing).

Bir güncellemeyi ertelerseniz Beutl, yeniden başlatmanın ardından dosyayı yeniden indirmek yerine önbellekteki dosyayı kullanır (Flatpak paketleri yeniden indirilir). Güncellemeyi indirme veya hazırlama başarısız olursa hem bildirim hem de iletişim kutusu, başarısız olan adımla birlikte **Yeniden dene** düğmesini gösterir.

Yeni yayımlanmış bir sürümü ilk kez başlattığınızda bir bildirim, o sürümün sürüm sayfasını açan bir **Sürüm notları** düğmesi sunar.

## Güncellemeden önce {/* #before-updating */}

**2.0.0-preview.16'da kaydedilen projeler 2.0.0-preview.15 veya üstünü gerektirir.** preview.14 veya daha eski bir sürüme dönmeniz gerekebilirse preview.16'da kaydetmeden önce proje klasörünün tamamını yedekleyin. Bkz. [Proje yapısı](./project-structure.md#version-compatibility).

**preview.12 sürümünden itibaren x64 sürümleri, x86-64-v2 destekli bir işlemci gerektirir.** Bkz. [Sistem gereksinimleri](#system-requirements).

preview.16 sürümüne güncelledikten sonra projenizde şu özellikleri kullanan bölümleri kontrol edin:

- **Video**: Anahtar kareli hıza sahip videolar, hız eğrileri artık tam olarak integre edildiğinden kaynak karelerini biraz farklı gösterebilir. Bkz. [Video](../reference/library/drawables/sources/video.md).
- **Kutupsal koordinatlar**: Çıktıyı varsayılan olarak yeniden boyutlandırır, sarmaya üstten başlar ve kaynağın üst kenarını dış kenara eşler. Bkz. [Kutupsal koordinatlar](../reference/library/filter-effects/polar-coordinates.md).
- **Gecikmeli animasyon**: `Merkezden` için zamanlama ve `Rastgele` için sıralama farklı olabilir. Bkz. [Gecikmeli animasyon](../reference/library/filter-effects/delay-animation.md).
- **Proxy'ler**: preview.15 sürümünden güncelledikten sonra mevcut proxy'leri yeniden oluşturun. Bkz. [Proxy'ler](../reference/tool-tabs/proxies.md).

Mevcut projeler preview.15 sürümüne güncellendikten sonra da farklı görünebilir:

- **[Arka fon](../reference/library/drawables/sources/backdrop.md) öğeleri arasındaki geçişler (iki ayar katmanı gibi)** artık altlarındaki katmanları harmanlar. Her iki taraf, alttaki katmanları kendi zaman damgasında işler; böylece geçiş sınırında ani kesmeler olmaz. İki ayar katmanı arasındaki bir Karartma artık orta noktasında saydamlıktan geçer; İtme gibi hareketli geçişler ise **Arabelleği temizle** kapalıyken alttaki katmanları her iki tarafla birlikte hareket ettirir. Bkz. [Geçişler](../reference/library/transitions/index.md#usage).
- **[Portal](../reference/library/portal/portal-object.md) kullanan gruplar arasındaki geçişler**, yakalanan alt katmanları aynı şekilde harmanlar.
- **Görüntü fırçalarındaki ve 3B dokulardaki SVG'ler** artık ekran yoğunluğunda işlenir ve daha keskin görünebilir. Bkz. [SVG dosyaları](../reference/library/drawables/sources/image.md#svg-files).

Anahtar kareler ve ifadeler artık birlikte çalışır: ifadesi olan bir özelliğe anahtar kare eklemek ifadeyi korur, ifade eklemek ise mevcut anahtar kareleri korur. Bkz. [İfadeler](./keyframe.md#expressions).

Windows'ta **Yeniden başlat ve güncelle** artık kurulum sihirbazını göstermeden kurar ve Beutl'u otomatik olarak yeniden başlatır (preview.15 sürümüne güncelleme yine de sihirbazı gösterir, çünkü yükleyiciyi eski sürüm başlatır). Yeni kurulumlar varsayılan olarak geçerli kullanıcı içindir; mevcut tüm kullanıcılar kurulumları ise sistem genelinde kalır. Bkz. [Windows için](#for-windows).

Windows 11'de hassas dokunmatik yüzey ile iki parmakla yakınlaştırma hareketleri artık zaman çizelgesini, Grafik düzenleyiciyi, düğüm grafiğini, önizlemeyi, yol düzenleyiciyi ve **Sessizliğe göre otomatik böl** dalga biçimini yakınlaştırır; bu, macOS izleme dörtgeni davranışıyla aynıdır. Pencerenin diğer yerlerinde iki parmakla yakınlaştırma artık `Ctrl` + tekerlek davranışını tetiklemez (istenmeyen sayı değişikliklerini veya liste kaydırmalarını önler). Windows 10'da iki parmakla yakınlaştırma hâlâ `Ctrl` + tekerlek gibi davranır.

Bir yapay zekâ kodlama ajanı kullanıyorsanız güncellemeden sonra [Beutl entegrasyonunu yeniden kurun](../advanced/ai-agents.md).

## Kaynak {/* #source */}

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
