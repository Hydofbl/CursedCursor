# Cursed Cursor | Oturum devri

## Şu an kim neyi tutuyor
> Herkes yalnız kendi bölümünü düzenler. `Üzerinde:` satırı kilittir; o iş, sistem ya da sahne başkasına verilmez.

### Ada
- Üzerinde: —
- Biten: ikinci tur (26 Aralık), Ada'nın oynamasını bekliyor: [istekler](jobs/2026-12-26-tur2.md), [süzme ve itch.io boyu](jobs/2026-12-26-suzme.md). Önceki sanat turu da bitti. Masaüstü temizlenme sahnesi (404 mavi ekran) yenilendi. [Oyun testi kartı](jobs/2026-12-25-oyun-testi.md) ve [abart kartı](jobs/2026-12-26-abart.md) Ada'nın oynamasını bekliyor.
- Not: teknik işler [Hidayet listesinden](jobs/2026-12-26-devir-hidayet.md), tasarım işleri [Oğuzhan listesinden](jobs/2026-12-26-devir-oguzhan.md) devralınabilir.
- Takılan: 64-bit Windows derlemesi. Unity 6000.3.27f2 kurulumu eksik ([sorun 10](../qa/KNOWN_ISSUES.md)).
- Ada'yı bekleyen kararlar: D011–D013, D015, D016, D019, D031–D035 onayı · D014 kalıcı coin ve yükseltme · D017 kayıt ve yarım koşu · D018 YZ notu · D023 gerçek markalar ve sesler ([DECISIONS](DECISIONS.md)). Kalan açıklar: D020–D030.
- Takılan: WebGL sürümü. Unity Hub'dan Web Build Support kurulmalı ([sorun 17](../qa/KNOWN_ISSUES.md)).
- Ada'yı bekleyen yeni karar: D050 (4. patronun Kopyala / Yapıştır'ı).
- İnsan adımı: `git config core.hooksPath .githooks` (GitHub Desktop → **Repository** → **Open in Command Prompt**).

### Oğuzhan Hüseyin Kayalı
- Üzerinde: —
- Bekleyen: [PILLARS](../design/PILLARS.md) taslağının onayı.

### Hidayet Furkan Birel
- Üzerinde: —

Kimlik kartı: [PROJECT](../project/PROJECT.md) · hazırlık: [READINESS](READINESS.md) · mekanikler: [feature_manifest](feature_manifest.csv)

---

## 24 Aralık 2026 · Devir

**Codex · Üzerinde iş yok.** [Son oturum](log/Codex.md) · [Kararlar](DECISIONS.md). CC-001–CC-004 tamamlandı. CC-005 ve CC-006'nın ilk uygulaması hazır. Her iki iş de oyuncu testinden devralınabilir.

**Sıradaki adım** [CC-006](jobs/J-261223-golge.md) oyuncu testi. Kopyala'yı aldıktan sonra ikinci bölümde bir kez doğrudan anahtara git, bir kez de dosyayı kurtar. Gölgenin izini, çift saldırı çizgisini ve rota tercihinin sonucunu karşılaştır. [CC-005](jobs/J-261222-av-ve-kacis.md) avcı baskısı ve denge değerlendirmesi de açık.

| İş | Durum | Sorumlu |
| --- | --- | --- |
| CC-001 · Bilgisayarlar arası devir kaydı | Belgeler hazır. Diğer bilgisayarda okuma henüz denenmedi. | Codex |
| CC-002 · Oyunun açılmasını engelleyen hatalar | Ana menü Play testinde hata veya uyarı yok. Temiz içe aktarma denenmedi. | Codex |
| CC-003 · Unity MCP | 10.3.0 kuruldu. Bu oturumda stdio üzerinden Console ve Play kontrolü doğrulandı. | Codex |
| CC-004 · Vuruş hissi | Oyuncu vuruş tepkisini tek başına yetersiz buldu. CC-005 bu tepkiyi koruyarak dövüşü değiştirdi. | Codex |
| CC-005 · Av ve kaçış | İlk oynanabilir tur Unity'de test edildi. Denge ve oyuncu değerlendirmesi açık. | Kullanıcı |
| CC-006 · Fotoğraftaki gölge | [İlk uygulama](jobs/J-261223-golge.md) Unity'de dört bölüm ve yeniden başlatma testinden geçti. D009 gereği haritada iç içe pencere yok. [Tasarım ve 13 uzman görüşü](../design/golge.md). | Oyuncu değerlendirmesi açık |

## Oyunun durumu

[README](../../README.md) dört bölümü, izin kartlarını, dosya açılımlarını ve Türkçe ile İngilizce desteğini anlatıyor. Unity 6000.3.27f2 ile [MainMenuScene](../../Assets/Scenes/MainMenuScene.unity) sahnesinden başla. Hızlı kontrol için Unity menüsünde `Cursed Cursor > Quick Test` var.

CC-001–CC-006 değişikliklerinin başlangıç noktası `main` dalında `e6acd33`; bu işler `b484af0` ile commit'lendi. Gece işi henüz commit'lenmedi. Diğer bilgisayarda Unity paketleri yüklendikten sonra temiz açılışı doğrula. Gerçek oynanış testi için Quick Test kapalı olmalı. Bekçi odalarında artık patron var (eski beş avcı düzeni değişti).

**Kalan kontroller** · Gerçek fareyle zorluk ve tempo, ses dengesi, farklı kare hızları, Windows ve WebGL paketleri. Dosya kolunu anahtara bağlayan alternatif rota ve diğer kartların taklitleri sonraki tasarım denemeleri. D009 uyarınca haritaya iç içe pencere ekleme.

## Claude ve Codex için

1. Commit veya push yapma. [Kararları](DECISIONS.md), [son oturum kaydını](log/Codex.md) ve `git log -5 --format=full` çıktısını oku. `git status -sb` ile yerel değişiklikleri kontrol et.
2. Üstlendiğin işi ve kaldığın adımı panoya yaz. Başkasının açık çalışmasını koru. Karar değişirse eski kayda atıf yaparak yeni satır ekle.
3. Kapanışta panoyu güncelle. Kendi günlüğüne tarihi, değişikliği, test sonucunu, açık riski ve sıradaki adımı yaz. Panodaki son oturum bağlantısını güncelle.
4. Yalnızca kullanıcı `/wrap-up` dediğinde son commit'ten beri biriken değişiklikler için GitHub Desktop Summary ve Description hazırla. Başlığı 72 karakterle sınırla. Açıklamaya iş kimliğini, değişiklikleri, etkilenen sahneyi, doğrulamayı, açık işi, sonraki adımı ve bu panonun yolunu ekle.
