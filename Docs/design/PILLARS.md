# PILLARS — Cursed Cursor'ın anayasası

> **TASLAK — tasarımcı (Oğuzhan Hüseyin Kayalı) onaylayacak.** Her tasarım ve kod kararı buna uyar. Bir özellik bunlarla çelişiyorsa yeniden değerlendirilir.
> Kaynaklar: [DECISIONS](../production/DECISIONS.md) D005–D015 · [av-ve-kacis](av-ve-kacis.md) (AVK) · [golge](golge.md) (GLG) · [README](../../README.md). GDD yok; maddeler kapanmış kararlardan ve bu belgelerden derlendi.

## Sütunlar
- **İmleç sensin** — oyuncunun tek fiili fareyi hareket ettirmektir; vuruş, kaçış ve gezinme aynı harekettir. Fareyi oyuncunun elinden almayız (D006, D012).
- **Av ve kaçış** — her düşman önce uyarır, sonra saldırır; baskı yüksek ama okunur. Uyarısız hasar yok (D006, AVK §3).
- **Virüs bilgisayarda yaşar** — tehdit arenayla sınırlı değildir: pencereler, olaylar ve masaüstü oyuncuya sataşır, her koşu masaüstünde iz bırakır (D007, D012). Dozu D012'de geçici.
- **Her güç bir izindir** — aldığın kart oyuncuya güç, virüse erişim verir (AVK §5, §8).
- **Sanatçının eli görünür** — özgün çizimler ve fotoğraf oyunun yüzüdür; virüs çizmez, bitmiş resmi bozar (D010, D011; `raporlar/STYLE.md`).

## Oyuncu ne hissetmeli
- Ana duygular: bunalmış, şaşkın (Ada, D012), usta (vuruşun keskinliği, D005).
- Dünya hissi: 2000'lerin masaüstü; tanıdık olan yavaş yavaş yabancılaşır.
- Kontrol hissi: keskin ve akıcı; imleç gecikmez (D005, D012).

## Sistemik ilkeler
- Bölüm sonu anahtar ve bekçi odasına bakar; isteğe bağlı oda çıkışı kilitlemez (AVK §6).
- Kartların hem oyuncu hem virüs tarafında bir sonucu vardır (GAMEPLAY_RULES §6).
- Mevcut bir sistem sorunu çözebiliyorsa tek seferlik scriptli çözüm yazılmaz.
- Hiçbir durum oyuncuyu kilitlemez (soft-lock yok); kurtarma yolu: harita planı her odaya yol bırakır, ölüm masaüstüne döndürür.

## Korunacak prensipler
- Kamera, çarpışma alanı ve denge his uğruna bozulmaz (D005).
- Haritada içinde oynanan ikinci pencere yok (D009); tek arayüz nesnesine geçici izin (D015).
- İlk sürümde boşta ilerleme yok (D008).
- Şakanın sınırı oyun penceresidir: gerçek dosya, gerçek sistem ayarı ya da oyuncunun gerçek faresi kurcalanmaz (D012).

## Demo / ilk hedef öncelikleri
- Vazgeçilmez mekanikler: süpürerek vurma, uyaran düşman, izin kartları, değişen masaüstü (D006, D007). Kesme listesi OPEN (J-261225-gece, insan kararları).
- Şu sorunlardan biri varken gösterilmez: OPEN; tasarımcı yazacak.
