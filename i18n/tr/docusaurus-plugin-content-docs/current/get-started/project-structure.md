---
title: Proje yapısı
description: Bir Beutl projesinde oluşturulan dosyaların açıklaması
sidebar_position: 3
---

`MyProject` adında bir proje oluşturduğunuzda Beutl şu dizin yapısını oluşturur:

```text
MyProject/
├── MyProject.bep
└── MyProject/
    └── MyProject.scene
```

Proje, sahne ve öğe verileri JSON biçimindedir. Medya ve Git üst verilerinin kendi biçimleri vardır.

## `MyProject.bep` {/* #myprojectbep */}

Proje dosyası, projedeki sahneleri kaydeder.

## `MyProject.palettes.json` {/* #palettes-file */}

Projenin [renk paletleri](../reference/tool-tabs/element-property.md#picking-colors-and-palettes), yani **Bu projeye kaydet** ile kaydedilenler, proje dosyasında değil, proje dosyasının yanındaki bu dosyada tutulur; çünkü proje dosyası yalnızca projenin işlediği şeyleri barındırır. Beutl dosyayı bu türden ilk palet kaydedildiğinde oluşturur ve sonuncusuyla birlikte kaldırır.

## `MyProject.scene` {/* #myprojectscene */}

Sahne dosyası; sahnenin boyutunu, kare hızını, örnekleme hızını, [hoparlör düzenini](./multichannel-audio.md), zamanlamasını, ana ses seviyesini ve zaman çizelgesindeki öğeleri saklar. Bir projenin her sahnesinin kendi kare hızı, örnekleme hızı ve hoparlör düzeni vardır.

## `*.belm` {/* #belm */}

Her öğe dosyası; zaman çizelgesindeki konumunu, süresini, katmanını, adını ve çizim, ses ile efekt ayarlarını saklar.

## `.beutl` {/* #beutl */}

Beutl, yerleşim düzeni ve düzenleyici görünüm durumu dâhil yerel arayüz durumunu ve başlangıç ekranının proje için gösterdiği küçük resmi (`.beutl/thumbnails` içinde) burada saklar.

Bir proje kapandığında Beutl, seçili olan sahneyi `.beutl/view-state/<proje dosyası adı>.config` dosyasına kaydeder ve proje bir sonraki sefer o sahnede açılır. Kayıt yoksa veya proje artık o sahneyi içermiyorsa proje son sahnesinde açılır. Kayıt yalnızca proje kapandığında yazıldığından, bir çökmeden sonra proje, son düzgün kapanışındaki sahnede açılır.

## Git dosyaları {/* #git-files */}

[Sürüm kontrolü](../reference/tool-tabs/version-control.md) etkin olduğunda proje standart bir Git deposu kullanır. Proje için oluşturulan bir depoda `.git` dizini bulunur; mevcut bir depo içindeki proje, o çevreleyen depoyu kullanabilir.

`.beutl` içindeki yerel arayüz durumu proje geçmişinin dışında tutulur. Sürümleri kaydetme ve geri yükleme için bkz. [Sürüm kontrolü](../reference/tool-tabs/version-control.md).

## Beutl dışında değiştirilen dosyalar {/* #changed-on-disk */}

Git, bir eşitleme aracı veya bir yapay zekâ ajanının kendi araçları gibi başka bir program, proje açıkken bir sahne dosyasını veya öğe dosyalarını yeniden yazabilir. Beutl bunu, proje yeniden gösterildiğinde ve otomatik kaydetme dâhil her kaydetmeden önce denetler.

- Proje yeniden gösterildiğinde ve sahnede kaydedilmemiş düzenleme yoksa Beutl dosyaları yeniden okur ve bunu belirtir. Bunu tek adımda geri alabilirsiniz.
- Sahnede kaydedilmemiş düzenlemeler varsa, dosyalar okunamıyorsa veya değişiklik kilitli bir öğeye dokunuyorsa **Diskte değişti** uyarısı **Yeniden oku** ve **Üzerine yaz** seçeneklerini sunar. Aynı uyarı, diğer değişikliğin üzerine yazacak bir kaydetme yerine görünür.

Sahne listesi dâhil proje dosyası (`.bep`) yeniden okunmaz.

## Sürüm uyumluluğu {/* #version-compatibility */}

**2.0.0-preview.17 veya sonrasında kaydedilen projeler 2.0.0-preview.17 veya sonrasını gerektirir.** Bir projeyi preview.16 veya daha eski bir sürümde açmanız gerekebilirse yükseltmeden önce proje klasörünün tamamını yedekleyin.

- **preview.20 (asgari: 2.0.0-preview.17)**: Asgari sürüm değişmedi; bu nedenle preview.20'de kaydedilen projeler preview.17'de hâlâ açılır. preview.20 öncesi sürümler [Ekstrüzyon](../reference/library/3d-objects/extrusion.md)'un **Kontur kaynağı** ayarını yok sayar ve yalnızca şekilleri ve metni ekstrüde eder.
- **preview.18 (taban: 2.0.0-preview.17)**: Asgari sürüm değişmedi; bu nedenle preview.17, preview.18'de kaydedilen projeleri açar. Bir [Ekstrüzyon](../reference/library/3d-objects/extrusion.md)'un yeni pah ve 2B çizim ayarlarını yok sayar ve [kendini gösteren](../reference/library/references/scene-reference-video.md#referenced-scene-referencedscene) bir sahneyi çizemez.
- **preview.17 (asgari: 2.0.0-preview.17)**: Kare hızı, örnekleme hızı ve hoparlör düzeni proje düzeyinden tek tek sahnelere taşındı. Asgari sürüm yükseltildi; çünkü preview.16 ve öncesi bunları proje dosyasından okur ve aksi hâlde tüm sahneleri 30 fps, 44,1 kHz ve stereo olarak oynatırdı. preview.17 eski bir projeyi açtığında, kendi ayarı olmayan sahneler projenin değerlerini devralır ve ilk kaydetme proje dosyasının sürüm alanlarını günceller.
- **preview.16 (asgari: 2.0.0-preview.15)**: Ayrılmış bileşenlerdeki ifadeler artık `Value` ve `ValueAtTime`'a başvurabilir; preview.14 ve öncesi bunları kaydederken atardı. Bkz. [Bileşenleri ayırma](./keyframe.md#separate-components).
- **preview.11 – preview.15 (asgari: 2.0.0-preview.11)**: Birleşik özellik satırları (Translate X ve Y gibi) ifadelerini, eski sürümlerin kaydederken kaybedeceği yeni bir biçimde kaydeder. Proje, sahne ve öğe dosyaları gereken asgari sürümü kaydeder; böylece eski derlemeler, birleşik ifade kullanılmasa bile bunları açmayı reddeder. Bkz. [Tek satırda gösterilen değerler](./keyframe.md#joined-rows).
- **preview.10**: [Dış çizgi](../reference/library/filter-effects/stroke.md) efektinin çizim sırası `Style` ayarından kalemin **Kontur sırası** ayarına taşındı. Kaydedilmiş `Style` değerleri yüklenirken dönüştürülür; ancak eski sürümler yeni ayarı yok sayar ve konturları içeriğin üzerine çizer. **Kontur sırası** canlandırılamadığından, canlandırılmış `Style` özellikleri taban değerleriyle yüklenir.
- **preview.9**: Zaman çizelgesi ve medya zamanları dahili olarak tam sayı flick değerleri olarak saklanır (eski zaman dizeleri yüklenirken dönüştürülür; düzenleyici okunabilir zamanları göstermeye devam eder). preview.9'dan preview.16'ya kadar kare hızı ve örnekleme hızı, kesirli kare hızlarını rasyonel sayılar olarak koruyarak proje ayarları olarak saklanıyordu.

## İlgili belgeler {/* #related-documents */}

- [Proje oluşturma](./create-project.md)
- [Sürüm kontrolü](../reference/tool-tabs/version-control.md)
- [Hasarlı öğeleri kurtarma](./edit-element.md#recovering-damaged-elements)

## Kaynak {/* #source */}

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
