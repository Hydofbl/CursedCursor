# Günlük — Ada

Yalnızca Ada'nın oturumları buraya yazılır (`/wrap-up`). En yeni en üstte, şablon yorumunun (`-->`) altında.

<!-- ŞABLON:
## YYYY-AA-GG — <hat>
- Yapıldı:
- Durum değişimi: <ID: eski→yeni>
- Takıldı / karar bekleyen:
- Sıradaki:
-->

## 2026-12-26 — UI, Polish ve sanat turunun kapanışı (Claude ile)
- Yapıldı: Windows açılış ekranı ekip oylamasıyla yenilendi (Hansette maskenin ardından bakıyor, mor blok mavileri yiyor, harfler masaüstüne dökülüyor). Kart seçimi XP pencereleriyle baştan yazıldı. HUD, duraklat, seviye sonu ve yenilgi ekranları yenilendi. Masaüstünde pencereler tek tek kapanıyor ve birikiyor. Dövüş efektleri, kalıntılar ve patron ölümü eklendi.
- Düzeltilen hatalar: can çubuğunun boş kısmı beyazdı, kaybedilen can görünmüyordu · kırmızı hasar kenarı geniş ekranda kesiliyordu · ilk kart Geri Al olunca "Henüz kartın yok" yazısı kalıyordu · görüntü alma aracı projenin vSync ayarını kapalı bırakıyordu, ayar 1'e döndü.
- Onay: art director, konsept, UI/UX, grafik, his ve video GEÇTİ. Son HUD düzeltmesinin karesi çekilmedi, koddan bakıldı.
- Test: EditMode 9/9, console'da hata yok. Kayıt eski haline getirildi, oto oyuncu kapalı.
- `_ToDelete/`'e taşınanlar: CleanTruck.cs, _level_copy.unity, Yeni_eski_tur2–4, block_frame eskileri.
- Durum değişimi: J-261225-oyun-testi ve 2026-12-26-abart: sürüyor → bitti, Ada'nın oyun testini bekliyor.
- Takıldı / karar bekleyen: açık tasarım kararları Oğuzhan'da, teknik işler Hidayet'te.
- Sıradaki: [Hidayet'in listesi](../jobs/2026-12-26-devir-hidayet.md) · [Oğuzhan'ın listesi](../jobs/2026-12-26-devir-oguzhan.md).

## 2026-12-25 — Kapanış (commit metni)
- Yapıldı: oturum kapatıldı, GitHub Desktop için commit metni hazırlandı. Kod değişmedi.
- Durum değişimi: yok.
- Takıldı / karar bekleyen: D031–D035.
- Sıradaki: Ada commit atar, sonra oynar.

## 2026-12-25 — Oynanış, his ve görsel (Claude ile)
- Yapıldı: masaüstü pencere savaşı, virüs olayları, patron giriş ve ölümleri, kaybetme, zafer ve son masaüstü. Bütün filmler ve kararlar: [gör ve karar ver](../../design/raporlar/gor_ve_karar_ver.md).
- Test: EditMode 9/9. Bot 4. bölümü İngilizce baştan sona bitirdi. 32-bit Windows denemesi açıldı, günlüğünde hata yok; yalnız masaüstü görüldü.
- Takıldı / karar bekleyen: 64-bit derleme (eksik Unity kurulumu); D031–D035.
- Yapılmadı: WebGL, performans ölçümü, gerçek oyuncu testi, seslerin kulakla kontrolü.
- Sıradaki: Ada oynar ve karar verir; Unity Hub'dan 6000.3.27f2 onarılır.

## 2026-12-25 — Hazırlık (belgeler; gece işinin P17 paketi)
- Yapıldı: kit belgeleri ilk kez dolduruldu: PROJECT, PILLARS, GAMEPLAY_RULES, CONTRACTS, ARCHITECTURE, AUDIT_QUESTIONS, READINESS, TEAM, `feature_manifest.csv`; his, UI, Unity, performans ve platform kurallarının oyuna özgü yerleri. DECISIONS'a D010–D030 eklendi. Yalnız `Docs/` değişti; oyun çalıştırılmadı, sayılar koddan okundu.
- Durum değişimi: yok. J-261225-gece'nin oynanış, skill onayı ve WebGL paketleri **sürüyor**; sonuçlarını o oturum yazacak.
- Takıldı / karar bekleyen: D011–D013, D015, D016, D019 Ada'nın onayını; D014, D017, D018, D020–D030 kararı bekliyor. PILLARS'ı tasarımcı onaylayacak.
- Sıradaki: insan adımı `git config core.hooksPath .githooks`; sonra D014 ve D023.
