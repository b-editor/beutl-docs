---
title: Video dışa aktarma
description: Bir Beutl projesinin video dosyasına nasıl dışa aktarılacağı
sidebar_position: 7
---

:::note
Üzerinde çalışılıyor
:::

Bu sayfada, Beutl'da oluşturduğunuz bir projenin video dosyasına nasıl dışa aktarılacağı anlatılır.

1. **Görünüm > Araçlar > Dışa aktar**'ı seçerek Dışa aktar sekmesini açın.
2. Hedef dosya yolunu seçin.
3. Bir kodlayıcı seçin ve gerekirse ayrıntılı ayarları düzenleyin.
4. Dışa aktarmayı başlatmak için **Dışa aktar** düğmesine tıklayın.

Dışa aktarma sürerken düzenlemeye devam edebilirsiniz. Dışa aktar sekmesi ilerlemeyi, geçen ve kalan süreyi, kare sayısını ve çıktı boyutunu gösterir; dışa aktarma bitene kadar **Dışa aktar** düğmesi **İptal** olarak değişir. Bkz. [Dışa aktar](../reference/tool-tabs/output.md#progress).

Çalışan bir dışa aktarma, başlık çubuğundaki **Durum** açılır penceresinde de görünür ve buradan durdurulabilir; sekmesini veya sahnesini kapatsanız bile sürer. Dışa aktarma çalışırken Beutl'dan çıkmak istediğinizde Beutl önce sizden onay ister. Bkz. [Dışa aktarmaları başlık çubuğundan izleme](../reference/tool-tabs/output.md#title-bar).

Bir sahne, işlenemeyen 3B içerik barındırıyorsa (örneğin Vulkan kullanılamıyorsa veya bir 3B sahne GPU'nun desteklediğinden daha büyük bir arabellek gerektiriyorsa) dışa aktarma, kareleri 3B içerik olmadan yazmak yerine nedenini açıklayan bir hatayla durur.

Yeni kodlayıcı ayarları sahnenin kare hızını, ses örnekleme hızını ve ses kanallarını devralır; bu nedenle 5.1 ve 7.1 sahneler [çevresel ses kanallarını](./multichannel-audio.md#export-it) varsayılan olarak dışa aktarır. FFmpeg, aranabilir bir kodek seçici ve kodeke özgü seçenek düzenleyicileri sunar; Windows'ta ayrıca Media Foundation ile kodlama da desteklenir. Tüm seçenekler ve hazır ayarlar için bkz. [Dışa aktar](../reference/tool-tabs/output.md).

## Kaynak {/* #source */}

- [`OutputViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/Tools/OutputViewModel.cs)
- [`Scene3DRenderNode.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Engine/Graphics3D/Scene3DRenderNode.cs) (işlenemeyen 3B içerik)
- [`MFEncodingExtension.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Extensions.MediaFoundation/Encoding/MFEncodingExtension.cs)
- [`EncoderOptionsEditor.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Extensions.FFmpeg/PropertyEditors/EncoderOptionsEditor.cs)
- [`CodecPickerViewModel.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Extensions.FFmpeg/PropertyEditors/CodecPickerViewModel.cs)
- [`AudioEncoderSettings.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Media/Encoding/AudioEncoderSettings.cs)
