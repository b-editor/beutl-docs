---
title: Anahtar kareler
description: Beutl'da anahtar kare animasyonu nasıl kullanılır
sidebar_position: 6
---

Beutl'da nesnelerin özelliklerini anahtar kareler ve ifadelerle canlandırabilirsiniz.

Bu kılavuz, anahtar karelerin temel kavramına zaten aşina olduğunuzu varsayar.

## Hazırlık {/* #preparation */}

Bir özellikte animasyonu etkinleştirmek için:

1. Canlandırmak istediğiniz özelliğin yanındaki ︙ (dikey üç nokta) simgesine tıklayın.
2. **Animasyonu satır içi görünümde düzenle** veya **Animasyonu düzenle**'yi seçin.
3. Animasyon etkinleşir ve ︙ simgesi ◇ (elmas) olarak değişir. Animasyon menüsünü açmak için istediğiniz zaman ◇ simgesine sağ tıklayın.

<video controls muted playsInline title="" src="_images/6.keyframe/enable-animation.mp4" />

## Anahtar kare ekleme/kaldırma {/* #addingremoving-keyframes */}

Geçerli karede bir anahtar kare eklemek için ◇ simgesine tıklayın. Simge, bir anahtar kare bulunduğunu göstermek üzere ◆ olarak değişir. Yumuşatma listesinden bir yumuşatmayı sürükleyip bırakarak da anahtar kare ekleyebilirsiniz.

Anahtar kareyi kaldırmak için ◆ simgesine yeniden tıklayın.

<video controls muted playsInline title="" src="_images/6.keyframe/edit-keyframe.mp4" />

## Anahtar karelere gitme {/* #navigating-to-keyframes */}

Bir özellikte animasyon etkinleştirildiğinde anahtar kare simgesinin yanında gezinme düğmeleri görünür:

![Özellik düzenleyicisinde animasyon etkin](_images/6.keyframe/property.png)

Önceki veya sonraki anahtar kareye atlamak için `<` veya `>` düğmesine tıklayın.

## Yumuşatma {/* #easing */}

![Kitaplıktaki yumuşatma ön ayarları](../reference/tool-tabs/_images/easings.png)

![Spline eğrisi ve anahtar kareler (Grafik düzenleyici)](../reference/tool-tabs/_images/graph-editor.png)

Yumuşatma eğrilerini ayarlamak için **Animasyonu düzenle** menüsünden animasyon düzenleyicisini açın. Mevcut bir anahtar karenin yumuşatmasını değiştirmek için yumuşatma listesinden bir yumuşatmayı o anahtar kareye sürükleyip bırakın.

Varsayılan yumuşatma, yeşil yuvarlak kontrol noktalarıyla hızlanmayı ve yavaşlamayı ince ayarlamanıza olanak tanıyan spline yumuşatmasıdır.

Yumuşatma listesinde ayrıca, değeri bir sonraki anahtar kareye kadar sabit tutan (basamaklı ara değerleme) **Sabit tut** yumuşatması da bulunur. Aradaki hareket olmadan durumlar arasında anlık geçiş istediğinizde kullanın.

<video controls muted playsInline title="" src="_images/6.keyframe/easing.mp4" />

:::tip
Bir kontrol noktası anahtar kare işaretçisinin üzerine biniyor ve tutması zorsa kontrol noktasını taşırken `Alt` tuşunu basılı tutun.
:::

## Bileşenleri ayrı ayrı canlandırma {/* #separate-components */}

Bir konumun X ve Y değerleri veya bir rengin kanalları gibi birden fazla değeri olan özellikler varsayılan olarak tek bir anahtar kare zamanı ve yumuşatma kümesini paylaşır. Her değere kendi animasyonunu vermek için:

1. Özelliğin ︙ simgesine tıklayın. Özellik zaten canlandırılmışsa bunun yerine ◇ simgesine sağ tıklayın.
2. __Bileşenleri ayır__'a tıklayın.

Bunun ardından her bileşenin kendi satırı ve anahtar kareler, yumuşatma ve ifadeler için kendi menüsü olur. Mevcut anahtar kareler ve yumuşatma korunur. Göreli değerli noktalar ve dikdörtgenler ortak bir birim seçiciyi, **Göreli (1 = %100)** veya **Mutlak (px)**, korur.

__Bileşenlerin ayrımını kaldır__, geçerli zamandaki değeri korur ve bileşen anahtar karelerini ile ifadelerini kaldırır. Geri al bunları geri getirir.

[Grafik düzenleyicide](../reference/tool-tabs/graph-editor.md#properties-with-multiple-components), bir özelliğin zamanlayıcı düğmesinin solundaki anahtar aynı işi yapar.

## Tek satırda gösterilen değerler {/* #joined-rows */}

Bir Translate'in X ve Y değerleri veya bir şeklin Genişlik ve Yükseklik değerleri gibi birbirine ait bazı değerler ayrı özellikler olarak saklanır. Özellik paneli bunları her biri için bir kutu bulunan tek bir satırda gösterir; satır içi görünüm ile [Grafik düzenleyici](../reference/tool-tabs/graph-editor.md) ise bunları her değer için bir kanal bulunan tek bir şerit veya satır olarak gösterir. Her özellik yine kendi değerini, anahtar karelerini ve ifadesini korur.

- Yazılan bir değer kendi özelliğine gider ve o özelliğin aralığını izler.
- Sıfırlama ve satırın anahtar kare komutları (◇ düğmesi, `<` ve `>` düğmeleri ile animasyonu düzenleme veya silme) tüm değerler üzerinde tek bir geri alma adımı olarak çalışır.
- Bir satır, değerleri birlikte döndüren tek bir ifade alır; örneğin bir konum için `new Point(Sin(Time) * 100, 0)` veya bir boyut için `new Size(Sin(Time) * 100, 100)`. 3B döndürmenin üç değeri, `new System.Numerics.Vector3((float)Sin(Time) * 100, 100, 100)` gibi bir `System.Numerics.Vector3` alır.
- Satırın menüsünde **Özellik yolunu kopyala** ve **GetProperty kodunu kopyala**, her özelliği listeleyen bir alt menü açar.

Değerler anahtar kare zamanlarında, yumuşatmalarda veya saatte farklılaştığında ya da tek bir ifadeyi paylaşmadığında ayrı durur: özellik paneli bunları **Genişlik** ve **Yükseklik** gibi düz satırlar olarak listeler; satır içi görünüm ve Grafik düzenleyici ise her biri için bir şerit veya satır gösterir. Yeniden eşleştiklerinde tekrar birleşirler. Ayrı göstermek için satırın menüsünden __Bileşenleri ayır__'ı da seçebilirsiniz; bu yalnızca görünümü değiştirir ve geri alma adımı oluşturmaz. Bunları yeniden birleştirmek için iki satırdan herhangi birinin menüsünden __Bileşenlerin ayrımını kaldır__'ı seçin. Değerler aynı anahtar kare zamanlarına ve yumuşatmalara sahipken ve tek bir ifadeyi paylaşırken ya da hiç ifadeleri yokken kullanılabilir; her değeri ve anahtar kareyi korur. Düğüm grafiğinde her özellik kendi satırını ve bağlantı noktasını korur.

| Satır | Özellikler | Nesneler |
|-------|------------|----------|
| Konum | X, Y | Translate, Yer değiştirme haritasının translate'i |
| Ölçek XY | Ölçek X, Ölçek Y | Ölçek, Yer değiştirme haritasının ölçeği |
| Eğim | Eğim X, Eğim Y | Eğim |
| Döndürme | Döndürme X, Döndürme Y, Döndürme Z | 3B döndürme |
| Merkez | Merkez X, Merkez Y (ve Merkez Z) | 3B döndürme, Yer değiştirme haritasının ölçeği ve döndürmesi |
| Boyut | Genişlik, Yükseklik | Dikdörtgen, Elips, Yuvarlatılmış dikdörtgen, bunların geometrileri, ses görselleştiriciler, Düzlem |
| Yayıcı boyutu | Yayıcı genişliği, Yayıcı yüksekliği | Parçacık yayıcı |
| İşleme boyutu | İşleme genişliği, İşleme yüksekliği | 3B sahne |
| Doku boyutu | Doku genişliği, Doku yüksekliği | Çizilebilir doku |
| Yarıçap | Yarıçap X, Yarıçap Y | Genişlet, Aşındır |
| Güç | Güç X, Güç Y | Sarsıntı |
| Temel frekans | Temel frekans X, Temel frekans Y | Perlin gürültüsü fırçası |

Birleşik bir ifade yeni bir ifade türü olarak kaydedilir; bu nedenle 2.0.0-preview.11 ile kaydedilen projeler önceki sürümlerde açılmaz. Bkz. [Sürüm uyumluluğu](./project-structure.md#version-compatibility).

## Animasyonu silme {/* #deleting-animation */}

Tüm anahtar kareleri silmek ve animasyonu devre dışı bırakmak için ◇ simgesine sağ tıklayın ve menüden __Animasyonu sil__'e tıklayın.

Karmaşık sahnelerde kullanılmayan animasyonları silmek işleme hızını artırabilir.

## İfadeler {/* #expressions */}

Bir ifade, bir özelliğin değerini `Sin(Time) * 100` gibi bir C# satırıyla hesaplar. Bir ifade ayarlamak için:

1. Özelliğin ︙ simgesine tıklayın. Özellik canlandırılmışsa bunun yerine ◇ simgesine sağ tıklayın.
2. __İfadeyi düzenle…__'ye tıklayın, ifadeyi yazın ve ✓ ile veya `Ctrl + Enter` (macOS'ta `Cmd + Enter`) ile onaylayın.

Anahtar karesi olmayan bir özellikte ︙ simgesi bunun ardından fx simgesine dönüşür; ifadeyi yeniden düzenlemek için ona tıklayın. Boş bir ifadeyi onaylamak, menüdeki __İfadeyi sil__ gibi ifadeyi kaldırır.

Düzenleyicinin **Yardım** sekmesi, bir ifadenin kullanabileceklerini listeler. Bunlardan bazıları:

| Ad | Anlamı |
|----|--------|
| `Value` | Özelliğin ifade olmadan değeri: geçerli zamandaki anahtar kareleri veya anahtar karesi yoksa ayarlanmış değeri |
| `ValueAtTime(time)` | Aynısı başka bir zamanda |
| `Time`, `Start`, `Duration` | Öğenin başlangıcından itibaren geçen zaman, öğenin başlangıcı ve uzunluğu (saniye cinsinden) |
| `Progress` | Geçerli zamanın öğenin içinde ne kadar ilerlediği, `0` ile `1` arasında |
| `GetProperty<T>(path)`, `GetProperty<T>(path, time)` | Başka bir özelliğin değeri, şimdi veya başka bir zamanda. Bir özelliğin menüsündeki __GetProperty kodunu kopyala__ onun için çağrıyı kopyalar. |
| `Wiggle(frequency, amplitude, octaves = 1, seed = null)` | Düzgün rastgele bir sapma |
| `WiggleValue(frequency, amplitude, octaves = 1, seed = null)` | Bileşenlerinin her birine düzgün rastgele bir sapma eklenmiş `Value` |
| `LoopOut(mode = LoopMode.Cycle, keyframes = 0)`, `LoopIn(mode = LoopMode.Cycle, keyframes = 0)` | Son anahtar kareden sonra veya ilkinden önce tekrarlanan anahtar kareler. Bkz. [Anahtar kareleri döngüye alma](#looping-keyframes). |

Zamanlar `Time` gibi öğenin başlangıcından itibaren saniye cinsindendir. `Value + 10` bir animasyonu 10 yükseltir ve `ValueAtTime(Time - 0.5)` özelliğin kendi animasyonunu yarım saniye geriden izler.

Çağrıyı yazmadan bir özelliği başkasına bağlamak için özelliğin menüsünden __Başka bir özelliğe bağla__'yı seçin, ardından bağlanacak özelliğe (başka bir öğedekine de) tıklayın. Yalnızca aynı değer türüne sahip özellikler seçilebilir ve `Esc` iptal eder. Beutl ifadeyi eşleşen `GetProperty` çağrısına ayarlar; __İfadeyi sil__ bağlantıyı kaldırır. Bu öğe, tek bir öğe düzenlenirken görünür.

`Wiggle`, saniyede yaklaşık `frequency` kez değişir ve her iki yönde de `amplitude` sınırı içinde kalır; bu nedenle `Value + Wiggle(2, 10)`, bir değeri animasyonunun çevresinde en fazla 10 kadar sarsar. 16'ya kadar daha fazla `octaves` daha ince ayrıntı ekler. Her özellik kendine özgü şekilde titrer ve önizlemede ile dışa aktarmada aynı şekilde titrer. Birkaç özelliği birlikte titretmek için onlara aynı `seed` değerini verin.

`Wiggle` tek bir sayı verir ve aynı bağımsız değişkenlerle yapılan çağrılar aynı sayıyı verir; dolayısıyla onu hem X'e hem Y'ye eklemek bir konumu yalnızca çapraz bir doğru boyunca hareket ettirir. `WiggleValue(frequency, amplitude, octaves = 1, seed = null)`, bileşenlerinin her birine ayrı bir sapma eklenmiş `Value` döndürür; bu nedenle bir konumda `WiggleValue(2, 40)`, X ve Y'yi birbirinden bağımsız olarak, her biri en fazla 40 kadar hareket ettirir. Sayılarda ve konumlar, boyutlar, dikdörtgenler ve renkler gibi sayılardan oluşan değerlerde çalışır; diğer değer türlerinde ifadeyi bir hatayla durdurur. Bir renk, kırmızı, yeşil ve mavi değerlerini 0 ile 255 ölçeğinde en fazla `amplitude` kadar titretir ve opaklığını korur. Tek bir sayıda `WiggleValue(2, 10)`, `Value + Wiggle(2, 10)` ile aynı sonucu verir.

Birden fazla değeri birleştiren bir satırda `Value`, onları bir arada tutar; örneğin bir konum için bir `Point` olarak. Bu nedenle `Value + new Point(10, 0)`, canlandırılmış bir konumu 10 piksel sağa taşır.

### Anahtar kareler ve bir ifade birlikte {/* #keyframes-and-expressions */}

Bir özelliğin aynı anda hem anahtar kareleri hem de bir ifadesi olabilir. İfadesi olan bir özelliğe anahtar kare eklemek ifadeyi korur ve ilk anahtar kare, altındaki değeri alır; böylece ekranda hiçbir şey değişmez. Bir ifade ayarlamak anahtar kareleri korur. Değeri ifade belirler; anahtar kareler üzerine inşa etmek için ifadeye `Value` yazın.

Bu durumda özelliğin düğmesi, küçük bir fx rozetiyle ◇ gösterir ve araç ipucu her ikisinin de ayarlandığını belirtir. Düğmeye tıklamak yine oynatma kafasındaki anahtar kareyi ekler veya kaldırır; sağ tıklamak menüyü açar. [Grafik düzenleyicide](../reference/tool-tabs/graph-editor.md) özellik ağacı, ifadesi olan bir özelliği de fx ile işaretler.

### Anahtar kareleri döngüye alma {/* #looping-keyframes */}

`LoopOut` bir özelliğin anahtar karelerini son anahtar kareden sonra, `LoopIn` ise ilkinden önce tekrarlar; böylece birkaç anahtar kare bir hareketi öğenin tamamı boyunca sürdürebilir. Bunlardan birini anahtar kareleri olan bir özelliğin ifadesi olarak ayarlayın:

- `LoopOut(mode = LoopMode.Cycle, keyframes = 0)`
- `LoopIn(mode = LoopMode.Cycle, keyframes = 0)`

`LoopOut` son anahtar kareye kadar `Value` döndürür, `LoopIn` ise ilk anahtar kareden itibaren; böylece anahtar kareler olduğu gibi oynatılır. `mode`, animasyonun bunların ötesinde nasıl süreceğini seçer:

- `LoopMode.Cycle`: Anahtar kareleri tekrar tekrar oynatır.
- `LoopMode.PingPong`: Bunları sırayla geriye ve ileriye oynatır.
- `LoopMode.Offset`: Bunları yeniden oynatır; her seferinde bir önceki turun bittiği yerden başlar, böylece değişim birikir.
- `LoopMode.Continue`: Animasyonun son anahtar karedeki (`LoopIn` için ilk anahtar karedeki) hızıyla ve yönüyle hareket etmeyi sürdürür. Animasyon orada yavaşlayarak duruyorsa değer yerinde kalır.

`keyframes`, döngüyü `LoopOut` için sondan, `LoopIn` için baştan o kadar anahtar kare zamanıyla sınırlar; `0` hepsini kullanır. Bileşenler ayrı canlandırıldığında veya bir satır birden fazla değeri birleştirdiğinde hepsinin anahtar kare zamanları birlikte sayılır. İki anahtar kare zamanından azı varsa her iki işlev de `Value` döndürür.

Örneğin:

- `LoopOut()` tüm animasyonu öğe bitene kadar tekrarlar.
- `LoopOut(LoopMode.PingPong)` ilk ve son anahtar kare arasında ileri geri salınır.
- `0` ile `90` arasında anahtar kareli bir döndürmede `LoopOut(LoopMode.Offset)` her seferinde 90 derece daha dönmeyi sürdürür.
- `LoopOut(LoopMode.Cycle, 2)` önceki anahtar kareleri bir kez oynatır ve ardından yalnızca son ikisini tekrarlar.
- `LoopIn(LoopMode.Continue)` bir hareketi ilk anahtar kareden önce başlangıç hızıyla sürdürür.

`Offset` ve `Continue` değerleri toplar; bu nedenle sayılarda ve konumlar, boyutlar ve renkler gibi sayılardan oluşan değerlerde çalışır. Anahtarlar gibi diğer değer türlerinde ifadeyi bir hatayla durdurur ve özellik değerini ifade olmadan gösterir. `Cycle` ve `PingPong` her tür değerde çalışır.

### Bir ifadenin altındaki değeri düzenleme {/* #editing-under-an-expression */}

Bir özelliğin ifadesi varken alanı ifadenin sonucunu gösterir ve altındaki değeri yine de düzenleyebilirsiniz:

- Yazdığınız veya seçtiğiniz bir değer, ifadenin altındaki değerin yerini alır: oynatma kafasındaki anahtar kare, anahtar kareler arasındaysanız sonraki anahtar kare veya anahtar kare yoksa ayarlanmış değer. Anahtar kareler arasında alan, düzenlediği anahtar karedeki sonucu gösterir.
- Bir nokta, boyut veya dikdörtgenin tek bir kutusuna ya da bir renk çarkının R, G ve B kutularından birine yazmak, ifadenin altındaki değerin yalnızca o bileşenini değiştirir. Diğer bileşenler kendi değerlerini korur.
- Bir kutuyu sürüklemek, ifadenin altındaki değeri sürüklediğiniz miktar kadar kaydırır. `100` üzerinde `Value + 50` varken alan `150` gösterir ve onu `160`'a sürüklemek değeri `110` yapar.
- Yazmak için bir kutuya tıkladığınızda kutu ifadenin altındaki değeri gösterir ve kutudan ayrıldığınızda yine sonucu gösterir.

Bu; sayılar, noktaların, boyutların ve dikdörtgenlerin kutuları, renkler ve [Renk derecelendirme](../reference/tool-tabs/color-grading.md) sekmesinin renk çarkları, anahtarlar, seçenekler, zamanlar, yazı tipleri ve yumuşatmalar için çalışır. Fırçalar, kalemler, dönüşümler ve listeler gibi bir nesneyi değiştiren düzenleyiciler ile metin alanları, ifade ayarlıyken devre dışı kalır.

## Kaynak {/* #source */}

- [`ComponentAnimations.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Animation/ComponentAnimations.cs)
- [`PropertyEditorMenu.axaml`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Editor.Components/PropertyEditors/Views/PropertyEditorMenu.axaml)
- [`CombinedEditorAttribute.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl.Core/CombinedEditorAttribute.cs) / [`PropertyPair.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl.Editor.Components/PropertyEditors/ViewModels/PropertyPair.cs)
- [`ComponentExpression.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl.Engine/Engine/Expressions/ComponentExpression.cs)
- [`ExpressionGlobals.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Engine/Engine/Expressions/ExpressionGlobals.cs) / [`ExpressionGlobals{T}.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Engine/Engine/Expressions/ExpressionGlobals%7BT%7D.cs) / [`WiggleNoise.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Engine/Engine/Expressions/WiggleNoise.cs)
- [`ExpressionGlobals{T}.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Engine/Engine/Expressions/ExpressionGlobals%7BT%7D.cs) / [`LoopMode.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Engine/Engine/LoopMode.cs) / [`KeyFrameContinuation.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Engine/Animation/KeyFrameContinuation.cs) / [`ComponentAnimations.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Engine/Animation/ComponentAnimations.cs) (`LoopOut`, `LoopIn` ve `WiggleValue`)
- [`VectorValues.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Controls/PropertyEditors/VectorValues.cs) / [`GradingColorComponentsEditor.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Controls/PropertyEditors/GradingColorComponentsEditor.cs) (bir ifadenin altında tek bir bileşeni düzenleme)
- [`PropertyEditorMenu.axaml.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Editor.Components/PropertyEditors/Views/PropertyEditorMenu.axaml.cs) / [`ExpressionEditorFlyout.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Editor.Components/PropertyEditors/Views/ExpressionEditorFlyout.cs) / [`PropertyEditorViewModel.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Editor/PropertyEditors/PropertyEditorViewModel.cs)
- [`Strings.resx`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Language/Strings.resx)
