---
title: Yapay zekâ ajanlarıyla düzenleme
description: Bir yapay zekâ kodlama ajanı kurun ve Beutl projenizi doğal dille düzenleyin
sidebar_position: 8
---

Claude Code ve Codex gibi **yapay zekâ kodlama ajanları** Beutl projelerini doğrudan düzenleyebilir. İstediğinizi sade bir dille anlatmanız yeterlidir; örneğin "başlığı yavaşça belirt" veya "her plana vinyet ekle" diyebilirsiniz. Ajan bu düzenlemeleri açık projenize uygular. Değişiklikler **önizlemede ve zaman çizelgesinde canlı olarak** görünür, her düzenleme geri alma geçmişine kaydedilir; böylece istediğiniz an geri alabilirsiniz.

## Ön koşullar {/* #prerequisites */}

- Bilgisayarınıza kurulu bir yapay zekâ kodlama ajanı ([Claude Code](https://code.claude.com/docs/) veya Codex gibi). Ajanla terminal yerine Beutl'un Ajan sekmesinde konuşmak istiyorsanız onu bir [sağlayıcı](../advanced/ai-agents.md#providers) olarak ekleyin.
- Bir Beutl projesi. Henüz yoksa bkz. [Proje oluşturma](./create-project.md).

## 1. Entegrasyonu kurun {/* #1-install-the-integration */}

1. **Ayarlar → Yapay zekâ ajanları**'nı açın.
2. **Ajan**'ınızı seçin (Claude Code, Codex, Cursor, Gemini CLI ve daha birçoğu desteklenir).
3. Bir **Kurulum kapsamı** seçin:
   - **Proje**: Tek bir proje klasörüne kurulur; denemek için idealdir.
   - **Genel (kullanıcı profili)**: Entegrasyonu tüm klasörlerde kullanılabilir kılar.
4. **Bileşenler** (Beceriler, Alt ajanlar, MCP sunucusu) işaretli kalsın ve **Kur**'a tıklayın.

Kurulum, Beutl düzenleme talimatlarını ekler ve ajanın MCP bağlantı ayarlarını otomatik olarak kaydeder (yapılandırma dosyaları yazarak veya ajanın kayıt komutunu çalıştırarak). Otomatik kayıt kullanılamıyorsa ya da başarısız olursa sayfada gösterilen elle kurulum yönergelerini izleyin.

preview.8 sürümünden yükselttiyseniz entegrasyonu yeniden kurun. Önceki `beutl-live` bağlantısı ve belirteci, tek bir `beutl-agent` sunucusuyla değiştirildi. Beutl, üzerine yazmadan önce değiştirilmiş beceri veya alt ajan dosyalarını otomatik olarak yedekler.

## 2. Ajanla düzenleyin {/* #2-edit-with-the-agent */}

1. Projenizi Beutl'da açın.
2. Ajanınızı proje klasöründe başlatın (yerleşik [Terminal sekmesi](../reference/tool-tabs/terminal.md) proje klasöründe otomatik olarak açılır; Claude Code için `claude` komutunu çalıştırın).
3. İstediğiniz düzenlemeleri anlatın, örneğin:

```text
Koyu mavi bir arka plan ve ilk saniye içinde yavaşça beliren bir başlık ekle.
```

Ajan, çalışan Beutl örneklerini ve sahnelerini bulmak için `beutl-agent` sunucusunun `list_instances` ve `list_scenes` araçlarını çağırır; ardından her düzenleme çağrısında seçilen `instanceId` ve `sceneId` değerlerini iletir. Birden fazla proje veya sahne açıksa ajana hangisini düzenleyeceğini söyleyin. Değişiklikler önizlemede ve zaman çizelgesinde gerçek zamanlı olarak güncellenir.

:::tip
Ajanın düzenlemelerini etkin sahne, oynatma kafası ve özellik düzenleyicisi boyunca otomatik olarak izlemek için **Ayarlar → Yapay zekâ ajanları** altında **Canlı MCP düzenlemelerini izle (deneysel)** seçeneğini etkinleştirin. Ajan `instanceId` değerini göndermezse düzenleme, çalışan düzenleyiciyi değiştirmek yerine proje dosyaları üzerinde başsız (headless) olarak çalışır.
:::

## 3. Sonucu gözden geçirin {/* #3-review-the-result */}

- Ajanın her düzenlemesi **geri alma geçmişine** kaydedilir; istenmeyen değişiklikleri geri almak için `Ctrl + Z` (macOS'ta `Cmd + Z`) tuşlarına basın.
- Ajanlar çalışmalarını denetlemek için hareketsiz kareler ve storyboard'lar işleyebilse de [dışa aktarmadan](./encode.md) önce sahneyi her zaman kendiniz oynatın.

## Daha fazla bilgi {/* #learn-more */}

- [Yapay zekâ ajanlarıyla düzenleme (ileri düzey)](../advanced/ai-agents.md) — bağlantı ayrıntıları, başsız otomasyon ve araçların tam başvurusu.

## İlgili belgeler {/* #related-documents */}

- [Yerleşik yapay zekâ çalışma alanı](../reference/tool-tabs/ai-workspace.md)

## Kaynak {/* #source */}

- [`AiAgentSettingsPageViewModel.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/ViewModels/SettingsPages/AiAgentSettingsPageViewModel.cs)
- [`LiveInstanceTools.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.AgentToolkit/Live/LiveInstanceTools.cs)
- [`AgentHostTools.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/AgentHost/AgentHostTools.cs)
- [`AgentEditFollower.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/AgentHost/AgentEditFollower.cs)
