---
title: Malzemeler ve şablonlar
description: Paket mağazasından malzemeleri, nesne şablonlarını ve eklentileri kurun ve yönetin.
sidebar_position: 10
---

Paket mağazası **Eklentiler**, **Malzemeler** ve **Şablonlar** dağıtır. Tek bir paket hem malzemeleri hem de şablonları içerebilir.

## Paket kurma {/* #install-a-package */}

1. Menü çubuğunda **Görünüm → Eklentiler** ile **Eklentiler** penceresini açın (bu, kaldırılan **Araçlar** menüsünün yerini alır).
2. **Ana klasör** sayfasında üstteki **Eklentiler**, **Malzemeler** veya **Şablonlar** sekmesini seçin.
3. Ayrıntılar sayfasını açmak için bir paket kartına tıklayın.
4. Başlık düğmelerinin altındaki sürüm seçiciden bir sürüm seçin ve **Kur**'a tıklayın.

Ayrıntılar sayfası tek sütunlu bir düzen kullanır: kur/güncelle/kaldır düğmelerini ve sürüm seçiciyi içeren bir başlık; ardından (varsa) ekran görüntüleri, açıklama, seçili sürümün sürüm notları ve ad, sürümler, web sitesi ile etiketleri gösteren bir **Bilgi** listesi. Kurulu paketlerde güncelleme ve kaldırma düğmeleri de bulunur.

**Kitaplık** görünümü, kurulu öğelerinizi **Paketler** ve **Yerel paketler** sekmelerinde düzenler; sekme çubuğunda **Güncellemeyi denetle** bulunur.

Ada göre aramak için pencerenin sağ üst köşesindeki arama kutusunu kullanın. **`Ctrl + F`** (macOS'ta **`Cmd + F`**) tuşlarına basmak, arama yapana kadar bulunduğunuz sayfadan ayrılmadan arama kutusuna odaklanır ve metnini seçer.

## Kurulu dosyaları kullanma {/* #use-the-installed-files */}

[Dosyalar](../reference/tool-tabs/file-browser.md) sekmesini açın ve sabitlenmiş **Malzemeler** veya **Şablonlar** klasörünü seçin. Kurulu malzemeler ve nesne şablonları paketlere göre gruplanır: her paketin kendi klasörü vardır ve Dosyalar sekmesi bu klasörü, mağazanın pakete verdiği adla, uygulamanın dilinde gösterir. Diskte klasör paket kimliğini korur; Beutl paketin adını mağazadan öğrenene kadar sekme de bu kimliği gösterir. Zaman çizelgesinin [Şablondan ekle](../reference/tool-tabs/timeline.md#saving-clips-as-a-template) menüsü gibi şablon menüleri de şablonları bu klasörlere göre gruplar.

Desteklenen herhangi bir medya dosyasını veya nesne şablonunu doğrudan zaman çizelgesine sürükleyin. Nesne şablonları, dosya tarayıcısında önizleme küçük resimleri gösterebilir.

## Zamanlanmış değişiklikler {/* #scheduled-changes */}

Bazı kurma, güncelleme veya kaldırma işlemleri Beutl çalışırken tamamlanamaz ve uygulama çıkışında uygulanmak üzere sıraya alınır. Değişiklikler sıradayken **Kitaplık**'ta paketin satırında ve ayrıntılar sayfasında **İptal**'in üstünde **Yeniden başlat** görünür.

- **Yeniden başlat**'a tıklamak çalışmanızı kaydeder ve Beutl'u tıpkı **Çıkış** gibi kapatır. Ardından paket araçları sıradaki tüm değişiklikleri uygular ve gereksiz paketleri otomatik olarak temizler (yalnızca bir paket lisans kabulü gerektiriyorsa duraklar); işlem **Kapat**'ın yanında **Beutl'u başlat** ile biter.
- Beutl'u normal şekilde kapatmak paket araçlarını açar ve **Başlat**'a tıklamanızı bekler.

Sıradaki değişiklikler oturumlar arasında korunur. Zamanlanmış bir değişikliği iptal etmek için satırın **…** menüsünden veya paket ayrıntıları sayfasından **İptal**'i seçin.

## Eklentileri güncelleme {/* #updating-extensions */}

Mağazadan kurulan eklentiler varsayılan olarak otomatik güncellenir: Beutl güncellemeleri arka planda indirir ve bir sonraki başlatmada, herhangi bir proje açılmadan önce uygular. Yalnızca bildirim almaya veya eklentileri yalnızca Beutl güncellemeleriyle birlikte güncellemeye geçmek için **Ayarlar → Eklentiler** altındaki [Güncelleme zamanlaması](../settings/extension.md#update-timing) ayarını değiştirin.

Güncelleme bildirimleri Beutl sürümünüzle uyumlu en son sürümü hedefler ve ayrıntılar sayfası başlangıçta bu sürümü seçer; ayrıntılar sayfasındaki **Güncelle** düğmesi ise seçtiğiniz uyumlu sürüme günceller. Daha yeni sürümleri yalnızca diğer Beutl sürümlerini hedefleyen paketlerde güncelleme gösterilmez.

## Eklenti uyumluluğu {/* #extension-compatibility */}

Kurulu Beutl sürümünüzde bulunmayan API'lere bağlı eklentiler yüklenemez, kurulamaz veya güncellenemez. Etkilenen paketi ve uyumluluk raporunu görmek için hata bildirimindeki **Ayrıntılar**'a tıklayın; ardından uyumlu bir eklenti sürümü seçin veya Beutl'u güncelleyin. Reddedilen bir güncelleme, önceden kurulu sürümü olduğu gibi bırakır.

Uyumsuz mağaza paketlerinin daha yeni, uyumlu bir sürümü varsa Beutl, güncelleme denetimi tamamlandığında bunları tek bir **Paket güncellemeleri gerekli.** uyarısında toplar. **Aç**'a tıklamak doğrudan **Kitaplık**'a gider ve güncellemeleri denetler; böylece güncelleme düğmeleri hazır olur. Kullanılabilir güncellemesi olmayan paketler ile yandan yüklenmiş (side-loaded) paketler için hatanın tamamı gösterilmeye devam eder.

## İlgili belgeler {/* #related-documents */}

- [Dosyalar](../reference/tool-tabs/file-browser.md)
- [Paket yayımlama](../extensions/publish.md)

## Kaynak {/* #source */}

- [`PackageKind.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl.Api/Services/PackageKind.cs)
- [`PackageInstaller.Data.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl.Api/Services/PackageInstaller.Data.cs)
- [`PackageDisplayNames.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.Api/Services/PackageDisplayNames.cs) (paket adları)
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
