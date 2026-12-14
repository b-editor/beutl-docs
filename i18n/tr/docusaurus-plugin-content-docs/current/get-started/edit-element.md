---
title: Öğeleri düzenleme
description: 'Öğelere efekt ve dönüşüm ekleme, zamanlamayı ayarlama, bölme ve hasarlı öğeleri kurtarma'
sidebar_position: 5
---

Bu sayfada, zaman çizelgesindeki öğelerin nasıl düzenleneceği anlatılır: efekt ve dönüşüm ekleme, zamanlamayı ayarlama, bölme, yeniden adlandırma ve eksik veya hasarlı verileri kurtarma.

## Ön bilgi {/* #prerequisite-knowledge */}

Bu sayfada **çizim nesnesi** terimi kullanılır. Ayrıntılar için bkz. [İşleme süreci](../advanced/rendering-process.md).

![Dikdörtgen seçili bir sahne düzenleyicisi](./_images/editor-overview.png)

## Efekt ekleme {/* #adding-effects */}

Önce zaman çizelgesinde hedef öğeyi seçin; özellikleri sağdaki özellik düzenleyicisinde görüntülenir.

Bir çizim nesnesine doğrudan efekt eklemek için **Filtre efektleri** bölümündeki `+` düğmesine tıklayın ve eklemek istediğiniz efekti seçin.

<video controls muted playsInline title="" src="_images/5.edit-element/add-effect-in-property-editor.mp4" />

Bir efekti Kitaplık'tan **Filtre efektleri** bölümüne sürükleyip bırakabilirsiniz.

<video controls muted playsInline title="" src="_images/5.edit-element/add-effect-via-library.mp4" />

## Dönüşüm {/* #transform */}

Dönüşümler bir nesneyi taşımanıza, döndürmenize, ölçeklemenize veya bozmanıza olanak tanır.

Bir çizim nesnesine doğrudan dönüşüm eklemek için **Dönüşüm** bölümündeki `+` düğmesine tıklayın ve dönüşüm türünü seçin.

Her yeni nesnede konumunu, dönüşünü ve ölçeğini hemen ayarlayabilmeniz için **Öteleme**, **Döndürme** ve **Ölçek** dönüşümleri zaten bulunur. `+` düğmesine tıklamak, mevcut dönüşümlerin yerine geçmek yerine her zaman bir dönüşüm daha ekler. Bkz. [Dönüşümler ve efektler](../reference/tool-tabs/element-property.md#transforms-and-effects).

### Dönüşümleri önizlemede düzenleme {/* #editing-transforms-on-the-preview */}

Önizlemenin **Taşı** aracı etkinken ve oynatma durmuşken Beutl, seçili nesnenin çevresinde dönüşüm tutamaçları gösterir; böylece nesneyi doğrudan ekranda ayarlayabilirsiniz:

- Taşımak için **merkezi** sürükleyin (bir `Translate` dönüşümü ekler veya günceller).
- Yeniden boyutlandırmak için bir **köşe veya kenar** tutamacını sürükleyin (bir `Scale` dönüşümü ekler veya günceller).
- Döndürmek için bir köşenin hemen dışındaki **döndürme** tutamacını sürükleyin (bir `Rotation` dönüşümü ekler veya günceller).

Bir tutamacı sürüklemek, nesnede karşılık gelen dönüşüm yoksa onu otomatik olarak ekler. Bir filtre efektinin içine yerleştirilen dönüşümler önizlemeden düzenlenemez. Tutamaçlar [HDR önizlemesinin](../settings/preview.md#hdr-preview) üzerinde de görünür. macOS izleme dörtgeninde `Shift` ile dönüşü yakalamak [dokunsal geri bildirim](../reference/tool-tabs/timeline.md#trackpad-haptic-feedback) sağlar.

<video controls muted playsInline title="" src="_images/5.edit-element/add-transform.mp4" />

## Başvuru hedeflerini seçme {/* #reference-targets */}

Mevcut bir sahneye, çizim nesnesine, efekte, dönüşüme veya fırçaya başvuran özellikler bir hedef seçici gösterir. Hedef alanına tıklayıp listeden uyumlu bir nesne seçin ya da değişiklik yapmadan listeyi kapatmak için alana yeniden tıklayın. Sahne başvuruları, düzenlemekte olduğunuz sahne dâhil projedeki tüm sahneleri listeler; kendini gösteren bir sahne [kendisinin bir kopyasını](../reference/library/references/scene-reference-video.md#referenced-scene-referencedscene) çizer. Nesne başvuruları geçerli sahnedeki uyumlu hedefleri listeler ve döngüsel başvuruya yol açacak hedefler otomatik olarak hariç tutulur.

Alan, başvurulan hedefin adını gösterir. Temizlemek için üç noktalı menüyü açıp **Başvuruyu temizle**'yi seçin. Bir hedef seçmek, nesneyi kopyalamak yerine mevcut nesneye bağlanır.

## Özellik birimleri ve zaman alanları {/* #property-units-and-time-fields */}

Bir özellik birim tanımlıyorsa etiketi yüzdeler için **(%)**, dereceler için **(°)** veya oranlar için **(×)** gösterir. Bu birimler düğüm bağlantı noktası düzenleyicilerinde de görünür (örneğin 2B ölçek yüzde, 3B ölçek ise oran kullanır).

Zaman özellikleri, `00:00:01.500` gibi biçimlendirilmiş zaman dizelerini göstermeye ve kabul etmeye devam eder. preview.9 sürümü medya zamanını dahili olarak tam sayı flick değerleri olarak saklasa da bu alanlara flick sayısı girmeniz gerekmez.

## Öğe zamanını düzenleme {/* #editing-element-time */}

Başlangıç zamanını ve süresini değiştirmek için bir öğeyi veya kenarlarını zaman çizelgesinde sürükleyin.

Sürüklerken, daha yakın bir yakalama hedefi yoksa öğeler diğer öğelerin kenarlarına, oynatma kafasına, işaretçilere, sahnenin başlangıcına ve sonuna ve BPM kılavuz çizgilerine otomatik olarak yakalanır. Yakalamayı katman başlıklarının üstündeki **Yakalama** düğmesiyle veya zaman çizelgesinin boş alanındaki sağ tık menüsünde **Yakalama** ile açıp kapatın. Yakalamayı geçici olarak devre dışı bırakmak için sürüklerken `Alt` tuşunu basılı tutun; bir öğenin gövdesini sürüklerken `Alt` tuşunu basılı tutmak öğeyi çoğaltır da. Bkz. [Yerleştirme, taşıma ve yeniden boyutlandırma](../reference/tool-tabs/timeline.md#placing-moving-and-resizing).

<video controls muted playsInline title="" src="_images/5.edit-element/move-element.mp4" />

## Öğeleri bölme {/* #splitting-elements */}

Bir öğeyi bölmek için zaman çizelgesinde sağ tıklayıp bağlam menüsünden Böl'ü seçin veya seçili öğeyi geçerli karede bölmek için `Ctrl + K` (macOS'ta `Cmd + K`) tuşlarına basın.

![Öğeleri bölme](_images/5.edit-element/split-element.webp)

Bir ses öğesini sessiz aralıklarından otomatik olarak bölmek için öğeye sağ tıklayın ve **Sessizliğe göre otomatik böl…** seçeneğini seçin. Bkz. [Sessizliğe göre otomatik böl](../reference/tool-tabs/silence-split.md).

## Öğeleri yeniden adlandırma {/* #renaming-elements */}

Bir öğenin adını ve rengini sağ tık menüsünden değiştirebilirsiniz.

Bir öğeyi hızlıca yeniden adlandırmak için `F2` tuşuna (macOS'ta `Enter`) basın veya gövdesine çift tıklayın. Bir geçişe ya da bitişik öğeler arasındaki ortak bir sınıra çift tıklamanın bunun yerine [geçiş işlemi](../reference/tool-tabs/transition.md) gerçekleştirdiğini unutmayın.

## Eksik medyayı yeniden bağlama {/* #relinking-missing-media */}

Bir kaynak dosya taşınmışsa veya bulunamıyorsa eksik medya bildirimindeki **Onarım aracını aç**'a tıklayın. [Eksik medyayı yeniden bağla](../reference/tool-tabs/missing-media.md) sekmesi, yedek dosyalar seçmenize, diğer eksik dosyalar için önerilen eşleşmeleri gözden geçirmenize ve düzeltmeleri uygulamanıza olanak tanır.

## Hasarlı öğeleri kurtarma {/* #recovering-damaged-elements */}

Bir öğenin verisi hasarlıysa veya eksik bir eklenti gerektiriyorsa okunamayan bölümler yer tutucu öğeler veya nesneler olarak görünür. Beutl tanınmayan veriyi güvenle koruyabildiğinde öğe düzenlenebilir kalır ve kaydederken bu veriyi, yer tutucularda desteklenen ortak özellikler dâhil, korur.

Kaydetmek yüklenen verinin kaybolması riskini doğuruyorsa Beutl, öğeyi salt okunur yaparak özgün dosyayı korur ve yalnızca okunamayan içeriğin kaldırılmasına veya değiştirilmesine izin verir. Eksik eklentiyi veya hasarlı dosyayı geri yükleyip projeyi yeniden açın ya da etkilenen içeriği onarın; sahnenin geri kalanı düzenlenebilir kalır.

## Kaynak {/* #source */}

- [`SceneRecovery.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.ProjectSystem/ProjectSystem/SceneRecovery.cs)
- [`ReferencePropertyEditorViewModel.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/PropertyEditors/ViewModels/ReferencePropertyEditorViewModel.cs)
- [`ReferencePropertyEditor.axaml`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/PropertyEditors/Views/ReferencePropertyEditor.axaml)
- [`PropertyEditorViewModel.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor/PropertyEditors/PropertyEditorViewModel.cs)
- [`MediaTimeEditor.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Controls/PropertyEditors/MediaTimeEditor.cs)
- [`TimelineTabExtension.Commands.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/TimelineTab/TimelineTabExtension.Commands.cs)
- [`SceneRecovery.ElementRestore.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.ProjectSystem/ProjectSystem/SceneRecovery.ElementRestore.cs)
- [`Element.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.ProjectSystem/ProjectSystem/Element.cs)
- [`MediaTimeJsonConverter.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Core/JsonConverters/MediaTimeJsonConverter.cs)
- [`SnapHelper.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Editor.Components/Helpers/SnapHelper.cs) (yakalama hedefleri)
