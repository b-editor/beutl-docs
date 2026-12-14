---
title: Çok kanallı ses
description: Mono, stereo, 5.1 veya 7.1 olarak miksaj yapın, sesleri panlayıcıyla konumlandırın, kaynak kanallarını atayın ve çevresel ses dışa aktarın.
sidebar_position: 11
---

Her sahne tek bir hoparlör düzeniyle miksaj yapar ve aynı projedeki farklı sahneler farklı düzenler kullanabilir. Varsayılan düzen stereodur; varsayılan panlayıcı ayarlarına sahip bir stereo sahne, çok kanallı ses desteği eklenmeden önceki hâliyle aynı sesi verir.

## Hoparlör düzenini seçme {/* #choose-the-speaker-layout */}

| Düzen | Kanallar | Kanal sırası |
|-------|----------|--------------|
| Mono | 1 | C |
| Stereo | 2 | L, R |
| 5.1 surround | 6 | L, R, C, LFE, Ls, Rs |
| 7.1 surround | 8 | L, R, C, LFE, Lrs, Rrs, Ls, Rs |

Düzeni, [proje oluştururken](./create-project.md) (ilk sahne için) veya yeni bir sahne oluştururken **Ses kanalları** altından seçin. Daha sonra değiştirmek için [Sahne ayarları](../reference/tool-tabs/scene-settings.md)'nı açın, yeni bir **Ses kanalları** seçeneği belirleyin ve **Uygula**'ya tıklayın. Değişiklik yalnızca o sahneye uygulanır, oynatmayı duraklatır ve diğer sahne ayarı değişiklikleriyle birlikte tek bir geri alma adımı olarak kaydedilir.

## Bir sesi panlayıcıyla konumlandırma {/* #place-a-sound-with-the-panner */}

Her sesin, [Öğe özelliği](../reference/tool-tabs/element-property.md) sekmesinde ses efektlerinin altında bir **Panlayıcı** bölümü vardır. Sahnenin düzenine ait bir hoparlör şemasını ve sürüklenebilir bir düğmeyi görmek için bölümü genişletin.

- **Pan** ve **Ön / arka** değerlerini tek bir geri alma adımında birlikte ayarlamak için düğmeyi sürükleyin. İkisini de `0` değerine sıfırlamak için şemaya çift tıklayın.
- Kesin değerler, anahtar kareler ve ifadeler için şemanın altındaki sayısal alanları kullanın. **Pan** veya **Ön / arka** üzerinde bir ifade ayarlamak, düğmeyi sürüklemeyi devre dışı bırakır. Anahtar karelendiğinde sürükleme, geçerli zamandaki veya sonrasındaki anahtar kareyi günceller.

| Özellik | Aralık | Varsayılan | Ne yapar |
|---------|--------|------------|----------|
| **Pan** | `-100` ile `100` arası | `0` | Sol/sağ dengeyi denetler. `0` değerinde iki taraf da tam seviyede çalar; `100` değerinde sol taraf sessizdir. |
| **Ön / arka** | `0` ile `100` arası | `0` | Sesi ön hoparlörlerden çevre hoparlörlerine eşit güçle kaydırır. 7.1'de `50` yan hoparlörleri, `100` arka hoparlörleri hedefler. |
| **Merkez** | `0` ile `100` arası | `0` | Ön görüntünün bir bölümünü merkez hoparlöre yönlendirir (**Pan** merkezden uzaklaştıkça azalır). |
| **LFE** | `0` ile `100` arası | `0` | Sesin 120 Hz alçak geçiren sinyalini LFE kanalına gönderir. |

Kullanılabilir panlayıcı denetimleri hem sahnenin düzenine hem de sesin kanal sayısına bağlıdır. Birden fazla ses aynı öğeye ait olsa bile her sesin kendi panlayıcısı vardır:

| Sahne | Ses | Kullanılabilir |
|-------|-----|----------------|
| Mono | Herhangi | Yok (panlayıcının etkisi olmadığından denetimleri devre dışıdır). |
| Stereo | Herhangi | **Pan** |
| 5.1 veya 7.1 | 1 veya 2 kanal | Dört özelliğin tamamı |
| 5.1 veya 7.1 | 3+ kanal, ses grubu veya sahne başvurusu | Yalnızca **Pan** (mevcut kanallar özgün hoparlör konumlarını korur). |

[Ses efektleri](../reference/library/audio-effects/index.md) panlayıcıdan sonra uygulanır; bu nedenle çevresel ses sahnelerinde sahnenin tüm kanallarını işler. Ana çıkış, örnekleri tam ölçek içinde sınırlar; böylece yüksek kazanç veya %100 gecikme geri beslemesi hiçbir zaman 0 dBFS'yi aşmaz.

## Kaynak kanallarını atama {/* #assign-source-channels */}

Yerleşik kod çözücüler bir kaynak dosyadaki tüm kanalları okur ve panlayıcı bunları sahnenin düzenine eşleyene kadar korur. [Ses](../reference/library/sounds/sound.md) nesneleri ayrıca, belirli kaynak kanallarını yönlendirmenize olanak tanıyan daraltılabilir bir **Kanal ataması** bölümü içerir; örneğin dört kanallı bir kamera kaydından 3. ve 4. kanalları stereo olarak çıkarmak gibi.

1. Bir **Biçim** seçin: **Otomatik** (varsayılan, kaynağın kanallarını korur), **Mono**, **Stereo**, **5.1ch** veya **7.1ch**.
2. Beutl, o biçim için varsayılan bir eşleme oluşturur (Mono 1. kanalı kullanır; Stereo 1. ve 2. kanalları ya da mono kaynaklarda her iki tarafta 1. kanalı kullanır; 5.1 ve 7.1 her hoparlörü kendi karşılık gelen kanalına eşler).
3. Herhangi bir satırı, farklı bir kaynak kanalı seçmek veya sessizlik için **Yok**'u seçmek üzere değiştirin. Kaynak kanalları, mümkünse hoparlör etiketleriyle (`3 (Ls)` gibi), aksi hâlde düz sayılarla gösterilir. Her değişiklik tek bir geri alma adımı olarak kaydedilir.

Eksik veya okunamayan kaynaklarda yalnızca **Otomatik** sunulur. Her atama kaynağın kanal düzenini depoladığından, dosyayı farklı bir kanal yapılandırmasına sahip bir dosyayla değiştirmek, yeniden atanana kadar **Otomatik**'e döner; böylece kayıtlı bir "3. kanal"ın sessizce yanlış parçayı okuması önlenir.

## Oynatma {/* #play-it-back */}

Mono ve stereo sahneler her zaman stereo olarak çıkar. Windows ve Linux'ta çevresel bir çıkışın ön sol ve ön sağ hoparlörlerinden çalınırlar.

5.1 ve 7.1 sahnelerinin oynatılması işletim sistemine bağlıdır:

- **Windows** (XAudio2) ve **Linux** (birlikte gelen OpenAL Soft): Ses aygıtı sahnenin tüm hoparlörlerini destekliyorsa doğrudan çıkış verir; aksi hâlde Beutl, aygıtın düzenine düşük kanala çevirir (downmix). Stereo aygıtlarda oynatma, stereo dışa aktarmalarla aynı ITU-R BS.775 downmix'ini kullanır (merkez ve çevre kanalları 0,7071 ile, LFE atılır).
- **macOS**: Tam çevresel düzeni macOS'a iletmek için `AVSampleBufferAudioRenderer` kullanır; bu, AirPods'ta Uzamsal Ses'i etkinleştirir. Oluşturucu iki saniye içinde başlamazsa oynatma OpenAL Soft'a geri döner.

Çevresel ses sahnelerinde [Ses görselleştirici](../reference/tool-tabs/audio-visualizer.md#meter) sekmesinin Ölçer görünümü, BS.1770 çok kanallı ses yüksekliğiyle birlikte kanal başına bir çubuk gösterir. Zaman çizelgesi dalga biçimleri, [ses görselleştirici çizim nesneleri](../reference/library/drawables/audio-visualizers/index.md) ve [mobil ön izleme](../reference/tool-tabs/mobile-preview.md) stereo downmix kullanır.

## Dışa aktarma {/* #export-it */}

Dışa aktarılacak düzeni (mono, stereo, 5.1 surround veya 7.1 surround) seçmek için [Dışa aktar](../reference/tool-tabs/output.md#audio-channels) sekmesindeki **Kanallar**'ı kullanın. Yeni dışa aktarmalar varsayılan olarak sahnenin düzenini kullanır; farklı bir düzen seçmek oynatmada kullanılan downmix'in aynısını uygular (örneğin bir 5.1 sahnenin stereo olarak dışa aktarılmasına olanak tanır).

Bazı kodlayıcılar ve kapsayıcılar desteklenen kanal sayılarını kısıtlar:

| Kodlayıcı | Sınır |
|-----------|-------|
| FFmpeg | 7.1 AAC, `.aac` (ADTS) veya MPEG-TS biçiminde yazılamaz. MP4, MOV veya MKV kullanın ya da PCM gibi başka bir kodeğe geçin. |
| AVFoundation | AAC 1, 2 veya 6 kanalı destekler. Apple Lossless, Beutl ile hoparlör sırası farklarından dolayı 4 veya 8 kanalı (7.1) desteklemez. Desteklenmeyen kanal sayıları için Doğrusal PCM'i veya FFmpeg kodlayıcısını kullanın. |
| Media Foundation | AAC 1, 2 veya 6 kanalı destekler (6 kanal Windows 10 veya üstünü gerektirir). PCM ve kayan noktalı biçim herhangi bir kanal sayısını destekler. |

Bir dışa aktarma bu sınırları aşarsa Beutl, kanalları yanlış sıralanmış bir dosya üretmek yerine bir hata iletisiyle durur.

## İlgili belgeler {/* #related-documents */}

- [Proje oluşturma](./create-project.md)
- [Sahne ayarları](../reference/tool-tabs/scene-settings.md)
- [Dışa aktar](../reference/tool-tabs/output.md)
- [Ses görselleştirici](../reference/tool-tabs/audio-visualizer.md)
- [Ortak özellikler](../reference/library/common-properties.md#sound)

## Kaynak {/* #source */}

- [`SpeakerLayout.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Core/SpeakerLayout.cs)
- [`AudioChannelLayout.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Audio/AudioChannelLayout.cs)
- [`AudioChannelMap.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Audio/AudioChannelMap.cs)
- [`PannerNode.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Audio/Graph/Nodes/PannerNode.cs)
- [`AudioPlaybackOutput.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Audio/AudioPlaybackOutput.cs)
- [`SoundPannerViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Editor.Components/SoundPannerProperties/ViewModels/SoundPannerViewModel.cs)
- [`ChannelMapEditorViewModel.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Editor.Components/ChannelMapProperties/ViewModels/ChannelMapEditorViewModel.cs)
- [`SceneSettingsService.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Editor/Services/SceneSettingsService.cs) / [`SceneRateExtensions.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.ProjectSystem/SceneRateExtensions.cs) / [`CreateNewSceneViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/Dialogs/CreateNewSceneViewModel.cs)
- [`AVFEncodingController.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Extensions.AVFoundation/Encoding/AVFEncodingController.cs)
- [`MFEncodingController.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Extensions.MediaFoundation/Encoding/MFEncodingController.cs)
- [`FFmpegEncodingController.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.FFmpegWorker/Encoding/FFmpegEncodingController.cs)
