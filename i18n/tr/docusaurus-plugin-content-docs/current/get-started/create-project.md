---
title: Proje oluşturma
description: Beutl'da projelerin nasıl oluşturulacağı ve yönetileceği
sidebar_position: 2
---

Bir proje oluşturmak için menü çubuğundan **Dosya > Yeni oluştur > Proje…** seçeneğini kullanın veya başlangıç ekranında **Yeni proje oluştur**'a tıklayın.

![Menü: yeni proje oluşturma](_images/2.create-project/menu.png)

![Yeni proje oluşturma (başlangıç ekranı)](_images/2.create-project/start.png)

**Yeni proje oluştur** iletişim kutusunda solda [şablonlar](#templates), sağda ise projenin adı, konumu, biçimi ve [yerleşimi](#dock-layouts) görüntülenir.

![Proje adı ve konumu](_images/2.create-project/name-location.png)

1. Boyutu, kare hızını, örnekleme hızını ve ses kanallarını önceden doldurmak için bir şablon seçin.
2. Projenin **Ad** ve **Konum** bilgilerini girin. Altındaki önizleme satırı, oluşturulacak klasör yolunu gösterir.
3. Gerekirse **Boyut**, **Kare hızı**, **Örnekleme hızı** veya **Ses kanalları** değerlerini ayarlayın. Genişlik ile yüksekliği değiştirmek için boyut alanlarının yanındaki düğmeyi kullanın.
4. Bir **Yerleşim** seçin.
5. Projeyi oluşturmak için **[Yeni oluştur]**'a tıklayın.

![Seçenekler](_images/2.create-project/options.png)

Bu ayarlar projenin ilk sahnesine uygulanır. Her sahnenin kendi kare hızı, örnekleme hızı ve ses kanalları vardır; bunları daha sonra [Sahne ayarları](../reference/tool-tabs/scene-settings.md) bölümünden değiştirebilirsiniz. Örnekleme hızı hem önizleme sesini hem de yeni dışa aktarmaların varsayılan ayarını belirler. Kare hızı için hazır bir ayar seçebilir ya da pozitif bir tam sayı veya kesir (`30000/1001` gibi) girebilirsiniz.

**Ses kanalları**, sahnenin hoparlör düzenini belirler: **Mono**, **Stereo**, **5.1 surround** veya **7.1 surround**. Bkz. [Çok kanallı ses](./multichannel-audio.md).

Git kuruluysa, proje oluşturulurken sürüm kontrolünü başlatmak için iletişim kutusunun altındaki **Geçmişi Git ile izle** seçeneğini işaretleyin. Bkz. [Sürüm kontrolü](../reference/tool-tabs/version-control.md).

## Şablonlar {/* #templates */}

**Yerleşik**, Beutl ile birlikte gelen şablonları listeler. Tüm yerleşik şablonlar varsayılan olarak 44100 Hz ve **Stereo** kullanır.

| Şablon | Boyut | Kare hızı |
|--------|-------|-----------|
| Yatay Full HD | 1920 × 1080 | 30 |
| Dikey kısa video | 1080 × 1920 | 30 |
| Kare | 1080 × 1080 | 30 |
| 4K UHD | 3840 × 2160 | 30 |
| Oyun kaydı 60 fps | 1920 × 1080 | 60 |
| Sinema 21:9 | 2560 × 1080 | 24 |

İletişim kutusu varsayılan olarak en son kullandığınız şablonu seçer (ilk kullanımda **Yatay Full HD**). Girilen tüm anahtar sözcükleri içeren şablonları süzmek için **Ara** kutusunu kullanın; eşleştirmede büyük/küçük harf, tam genişlik/yarım genişlik biçimleri ve hiragana/katakana farkları yok sayılır.

**Şablonlarım**, özel şablonlarınızı listeler. Bir projeyi şablon olarak kaydetmek için projeyi açın ve **Dosya > Şablon olarak kaydet**'i seçin. Beutl, projenin adını taşıyan bir `.beutl` paketini Beutl'un ana klasöründeki (varsayılan olarak `~/.beutl`) `project-templates` dizinine kaydeder. Özel bir şablondan proje oluşturmak, o projeyi yeni adla çoğaltır; bu nedenle boyutu, kare hızı, örnekleme hızı ve ses kanalları salt okunur olarak görüntülenir.

Bir özel şablonu yeniden adlandırmak, dosya yöneticinizde göstermek veya silmek için şablonun **⋯** düğmesine tıklayın. Bir şablonu silmek, onu listeden hemen kaldırır ve iletişim kutusunu kapatana ya da başka bir şablonu yeniden adlandırıp silene kadar **Geri al** ile geri getirebilirsiniz (bu noktada dosya kalıcı olarak silinir).

## Yerleşimler {/* #dock-layouts */}

**Yerleşim**, yeni proje açıldığında düzenleyici sekmelerinin nasıl düzenleneceğini belirler:

- **Yatay** ve **Dikey**: [Proje listesi](#project-list) kapalı olan standart yerleşimlerdir. Siz açıkça birini seçene kadar Beutl, yükseklik genişliği aşıyorsa **Dikey**'i, aksi hâlde **Yatay**'ı seçer.
- **Ajan**: Ajan sekmesini sola yerleştirir, önizlemeyi zaman çizelgesinin üzerine istifler ve proje listesini düzenleyicinin yanında açar.
- **Kayıtlı yerleşimler**: [Yerleşim](../reference/tool-tabs/dock-layout.md) sekmesinde kaydedilen özel yerleşimler, kaydedildikleri adlarla görünür. preview.18 veya daha yeni bir sürümde kaydedilen yerleşim, proje listesini de kaydettiğiniz andaki gibi açar veya kapatır.
- **Şablon**: Seçilen şablon kendi kayıtlı yerleşimini içeriyorsa görünür ve otomatik olarak seçilir. Proje listesi en son kullandığınız durumda kalır.

## Başlangıç ekranı ve son projeler {/* #the-start-screen-and-recent-projects */}

Başlangıç ekranında **Yeni proje oluştur**, **Proje aç**, **Depoyu klonla** ve **Eğitimler** bulunur. Bunların yanında **Projeler**, son projelerinizi (en yenisi başta) küçük resim kılavuzu veya liste olarak gösterir. Düzenleri **Kılavuz görünümü** ve **Liste görünümü** ile değiştirin; Beutl tercihinizi hatırlar.

- Bir projeyi açmak için ona bir kez tıklayın (veya seçili bir projede `Enter` tuşuna basın). Sağ tıklamak, projeyi açmadan bağlam menüsünü açar.
- Küçük resimler, projenin en son kapatıldığı andaki kareyi yakalar (oynatma kafasında hiçbir şey görünmüyorsa sahne öğelerinin orta noktasını). Bu güncellemeden sonra henüz kapatılmamış projeler yer tutucu gösterir. Küçük resimler projenin `.beutl/thumbnails` klasöründe saklanır.
- Beutl'da oturum açıkken liste Beutl depolarınızı da gösterir. Bir Beutl Git uzak deposuna bağlı projeler **Yerel kopya** olarak etiketlenir. Henüz bilgisayarınızda olmayan depolar yerel projelerden sonra görünür; **Bulut** olarak etiketlenir ve son güncellenme zamanı ile en son gönderilen küçük resimle (yoksa bir bulut simgesiyle) gösterilir. Bir **Bulut** girdisine tıklamak, o depo önceden seçili olarak **Depoyu klonla** iletişim kutusunu açar ([Depo klonlama](../reference/tool-tabs/version-control.md#cloning-a-repository) bölümüne bakın).

Diğer dosya türlerini açmak için **Dosya > Aç > Dosya…** seçeneğini kullanın. Açık bir projeye sahne eklemek için **Dosya > Yeni oluştur > Sahne…** veya **Sahne > Yeni oluştur…** seçeneğini kullanın ve sahnenin boyutunu, kare hızını, örnekleme hızını ve ses kanallarını belirtin.

Bir projeye sağ tıkladığınızda **Aç**, **Yeniden adlandır…**, **Finder'da aç** (Windows'ta **Dosya Gezgini'nde aç**, Linux'ta **Dosya yöneticisinde aç**), **Kaldır** ve **Diskten sil…** seçenekleri sunulur.

- **Yeniden adlandır…**: Projeyi yeniden adlandırır. Bkz. [Projeleri ve sahneleri yeniden adlandırma](#renaming).
- **Kaldır**: Projeyi dosyalarını diskte tutarak son kullanılanlar listesinden kaldırır. Proje o anda yüklüyse Beutl önce değişikliklerini kaydeder ve projeyi kapatır.
- **Diskten sil…**: Projeyi kalıcı olarak siler. Onay iletişim kutusu, Beutl'un proje klasörünün tamamını mı yoksa yalnızca proje dosyasını mı (paylaşılan bir dizinde saklanıyorsa) sileceğini belirtir. Proje yüklüyse onaylamak onu kapatır ve kaydedilmemiş değişiklikleri atar.
- **Uzak depoyu sil…** (**Bulut** depolarında ve **Yerel kopya** projelerinde): Adını onayladıktan sonra depoyu Beutl'dan siler. Bilgisayarınızdaki yerel kopya olduğu gibi kalır.

**Bulut** depolarında bağlam menüsü yalnızca **Klonla…** ve **Uzak depoyu sil…** seçeneklerini içerir.

## Projeleri ve sahneleri yeniden adlandırma {/* #renaming */}

Açık projeyi yeniden adlandırmak için **Dosya > Projeyi yeniden adlandır…** seçeneğini kullanın veya başlık çubuğundaki proje adına sağ tıklayıp **Yeniden adlandır…**'ı seçin. Başlangıç ekranının ve [proje listesinin](#project-list) sağ tık menüsündeki **Yeniden adlandır…**, listede yer alan ve bilgisayarınızda bulunan herhangi bir projeyi yeniden adlandırır; **Bulut** depoları burada yeniden adlandırılamaz.

İletişim kutusu projenin alacağı yolu gösterir. Proje, `MyProject/MyProject.bep` gibi aynı adı taşıyan kendi klasöründeyse klasör ve proje dosyası birlikte yeniden adlandırılır; aksi hâlde yalnızca proje dosyası yeniden adlandırılır. [Palet dosyası](./project-structure.md#palettes-file), başlangıç ekranı küçük resmi ve görünüm durumu gibi yanındaki dosyalar da taşınır ve son kullanılan listeleri bunu izler. Yüklü bir proje kaydedilir, kapatılır, yeniden adlandırılır ve yeniden açılır. Bir dışa aktarma, kaydetme veya sürüm kontrolü işlemi projenin dosyalarını kullanırken yeniden adlandırma reddedilir.

Bir sahneyi yeniden adlandırmak için **Sahne > Sahneyi yeniden adlandır…** seçeneğini kullanın veya başlık çubuğundaki sahne adına tıklayıp sahnenin yanındaki **Yeniden adlandır** düğmesine basın. Aynı şekilde, kendi klasöründeki bir sahne klasörüyle birlikte yeniden adlandırılır; aksi hâlde yalnızca sahne dosyası yeniden adlandırılır. Proje dosyası, yeniden adlandırılan sahneyi gösterecek şekilde güncellenir.

## Projeler arasında geçiş {/* #project-list */}

Başka bir projeyi açmak veya oluşturmak mevcut projenizi kapatmaz. Proje; sekmeleri, kaydedilmemiş düzenlemeleri ve geri alma geçmişi korunarak arka planda yüklü kalır. Ajan sekmesinde çalışan bir tur da projesi arka plandayken sürer. Bu proje kapatıldığında, başka bir pencerede açıldığında veya yeniden adlandırıldığında durur ve konuşma nedenini not eder.

**Projeler** kenar çubuğu, başlangıç ekranındaki proje listesini yansıtır. Başlık çubuğundaki **Proje listesini genişlet** / **Proje listesini daralt** düğmesiyle açıp kapatın ve geçmek istediğiniz projeye tıklayın (yüklenmemiş projeler soluk görünür). Kenar çubuğu başlangıç ekranının yanında görünmez ve 1024 pikselden dar pencerelerde başlık çubuğundan bir yer paylaşımı olarak açılana kadar gizli kalır.

Kenar çubuğunun sağ kenarını sürükleyerek genişliğini 180 ile 512 piksel arasında ayarlayın. Düzenleyicinin yanında, düzenleyici 768 pikselden dar olacağı noktada durur. Kenarı 90 pikselin altına sürüklemek kenar çubuğunu kapatır ve başlık çubuğundaki düğme onu önceki genişliğiyle yeniden açar. Genişlik tüm projelere uygulanır ve bilgisayarlar arasında eşitlenmez. Bir [yerleşim](../reference/tool-tabs/dock-layout.md) de kenar çubuğunu açıp kapatabilir.

Kenar çubuğundaki bir projeye sağ tıkladığınızda **Aç**, **Projeyi kapat**, **Yeniden adlandır…**, **Finder'da aç** (Windows'ta **Dosya Gezgini'nde aç**, Linux'ta **Dosya yöneticisinde aç**), **Yolu kopyala**, **Listeden kaldır**, **Diskten sil…** ve (Beutl depoları için) **Uzak depoyu sil…** seçenekleri sunulur. **Projeyi kapat**, projeyi listede tutarak bellekten boşaltır. [Düzenleyici ayarlarında](../settings/editor.md) **Boştaki projeleri boşalt** etkinse Beutl, belirli bir hareketsizlik süresinin ardından arka plandaki projeleri otomatik olarak kaydeder ve boşaltır.

## Birden fazla pencerede çalışma {/* #windows */}

Bir Beutl, her biri kendi projesine sahip ve yan yana duran birden fazla pencereye sahip olabilir.

- **Yeni pencere**: **Dosya > Yeni pencere** (komut paletinde de bulunur), geçerli pencerenin yanında başlangıç ekranını gösteren bir pencere açar. Varsayılan bir tuşu yoktur; tuş eşlemi bölümünden bir tuş atayabilirsiniz.
- **Yeni pencerede aç**: Kenar çubuğundaki bir projeye sağ tıklayın ve **Yeni pencerede aç**'ı seçin. Başka bir pencerenin zaten gösterdiği proje, o pencereyi öne getirir. Bu pencerenin bir projesi önce burada kaydedilir ve kapatılır, ardından yanında yeni bir pencerede açılır. Henüz klonlanmamış bir depo için bu girdi gizlenir ve başlangıç ekranında kenar çubuğu yoktur.
- **Beutl'u yeniden başlatma**: Beutl çalışırken tekrar başlatmak, ikinci bir işlem yerine çalışan Beutl'da bir pencere açar ve başlatmaya verilen bir `.bep` dosyası bir pencerede açılır. Bu, aynı kullanıcı, Beutl ana klasörü ve kurulum klasörü için geçerlidir; bir geliştirme derlemesi veya başka bir `BEUTL_HOME` kendi işlemi olarak kalır. macOS'ta uygulamayı yeniden açmak çalışan uygulamayı etkinleştirir, ancak yürütülebilir dosyayı doğrudan bir terminalden başlatmak bunu atlar ve ayrı bir işlem başlatır.
- **Pencereyi kapat**: **Dosya > Pencereyi kapat**, kullanıldığı pencereyi kapatır ve son pencereyi kapatmak macOS'ta da Beutl'dan çıkar. Windows ve Linux'ta `Alt + F4` ile çalışır, macOS'ta varsayılan bir tuşu yoktur. **Çıkış** tüm pencerelerle birlikte kapatır ve macOS'ta `Cmd + Q` tuşunu korur. preview.19 öncesinde `Alt + F4`, Windows ve Linux'ta **Çıkış**'a aitti; **Çıkış**'a kendiniz atadığınız bir tuş korunur. Dışa aktarmalar çalışırken ve birden fazla pencereden biri kapatılırken soru **Dışa aktarma durdurulup pencere kapatılsın mı?** olarak sorulur ve **Durdur ve kapat** düğmesi sunulur.
- **Sahneler kendi penceresinde**: **Sahne > Kendi penceresinde aç** veya başlık çubuğundaki sahne listesinin bir satırındaki düğme, aynı projenin başka bir sahnesini ana pencerenin yanında kendi penceresinde gösterir; böylece ikisini aynı anda düzenleyebilirsiniz. Ana pencere daha önce gösterdiği sahneye döner ve ana pencerenin sahip olduğu son sahne için komut kullanılamaz. Sahneyi sahne listesinden seçmek, `Ctrl + Tab` veya sahneye giden bir bağlantı o sahnenin penceresini öne getirir. Bu pencereyi kapatmak sahneyi aynı düzenleyici ve geri alma geçmişiyle ana pencerede yeniden gösterir. Ana pencereyi başka bir projeye geçirmek sahne pencerelerini gizler, geri geçmek onları yeniden gösterir; sahneyi kaldırmak veya projeyi kapatmak pencereyi kapatır. Bu komutun da varsayılan bir tuşu yoktur.
- **Pencereler geri gelir**: Beutl, hangi sahnelerin pencereleri olduğunu ve nerede durduklarını projenin görünüm durumunda (`.beutl` klasörü) hatırlar ve projeyi açtığınızda bunları yeniden açar. Bir çökmeden sonra kurtarma istemi, her pencerenin projesi için tek bir onay kutusu sunar ve her biri kendi penceresinde geri gelir; çökme bunları kaydetmediğinden sahne pencereleri, proje en son kapatıldığı hâliyle döner.

## Kaynak {/* #source */}

- [`EditorHostFallback.axaml`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/Views/EditorHostFallback.axaml) / [`.axaml.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/Views/EditorHostFallback.axaml.cs)
- [`ProjectThumbnailService.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/Services/ProjectThumbnailService.cs)
- [`MainViewExtension.cs`](https://github.com/b-editor/beutl/blob/043b8ec4842660e3dc0cc40e64d20c1cb0083023/src/Beutl/Services/PrimitiveImpls/MainViewExtension.cs) / [`WindowCommands.Menu.cs`](https://github.com/b-editor/beutl/blob/043b8ec4842660e3dc0cc40e64d20c1cb0083023/src/Beutl/ViewModels/WindowCommands.Menu.cs) / [`Strings.resx`](https://github.com/b-editor/beutl/blob/043b8ec4842660e3dc0cc40e64d20c1cb0083023/src/Beutl.Language/Strings.resx) (pencereler)
- [`ProjectDiskDeletion.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl/Services/ProjectDiskDeletion.cs) / [`ProjectListViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/ProjectListViewModel.cs) (yüklü bir projeyi kaldırma ve silme)
- [`ProjectListView.axaml`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/Views/ProjectListView.axaml) (kenar çubuğundaki **Projeler** listesi)
- [`MainViewModel.Menu.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/MainViewModel.Menu.cs) (**Dosya** menüsü)
- [`CreateNewProject.axaml`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/Views/Dialogs/CreateNewProject.axaml) / [`CreateNewProjectViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/Dialogs/CreateNewProjectViewModel.cs)
- [`ProjectTemplateItem.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/Dialogs/ProjectTemplateItem.cs) / [`ProjectTemplateLibrary.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/Services/ProjectTemplateLibrary.cs) (şablonlar)
- [`BuiltInDockLayout.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Editor.Components/DockLayoutTab/BuiltInDockLayout.cs) (yerleşimler)
- [`EditViewModel.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/ViewModels/EditViewModel.cs)
- [`OutputViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/Tools/OutputViewModel.cs)
- [`ProjectDiskRename.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl/Services/ProjectDiskRename.cs) / [`SceneDiskRename.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl/Services/SceneDiskRename.cs) / [`WindowCommands.Menu.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl/ViewModels/WindowCommands.Menu.cs) (yeniden adlandırma)
- [`ProjectListViewModel.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl/ViewModels/ProjectListViewModel.cs) (kenar çubuğunun genişliği) / [`BuiltInDockLayout.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.Editor.Components/DockLayoutTab/BuiltInDockLayout.cs) (yerleşimler ve proje listesi)
- [`EditorHostFallback.Repositories.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl/Views/EditorHostFallback.Repositories.cs) / [`RecentProjectItem.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/RecentProjectItem.cs) (başlangıç ekranındaki Beutl depoları)
