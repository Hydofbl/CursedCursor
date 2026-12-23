# CC-005 · İlk oynanabilir tur

**Durum** · İlk uygulama tamamlandı. Oyuncu testi ve kart dengesi CC-006 ile birlikte devralınabilir.

Kullanıcı [tasarımın](../../design/av-ve-kacis.md) tamamını ilk tur için onayladı. D006–D008 geçerli.

| İş | Dosyalar | Kabul | Durum |
| --- | --- | --- | --- |
| A | CursorManager ve EnemyManager | Sabit fareyle vuruş olmaz, savunmasız hedefte tek geçiş bir vuruş | Kontrollü test geçti. İnsan testi açık. |
| B | Map Generation ve EnemySpawner | 100 harita, ulaşılabilir anahtar, isteğe bağlı dosya, kapı güvenliği | 300 yerleşim ve iki rota geçti. |
| C | RunProgress, PermissionPanel ve RecoveryDesktop | Kart seçimi oyunu durdurur, ardından kart etkisi ve izin birlikte görünür | Seçim, pas ve masaüstü kontrolü geçti. Denge açık. |
| D | GameDataManager ve GameManager | Kaybedilen tur temizlenir, dosya açılımları yeniden başlatmada kalır | Ölüm ve Play Mode yeniden başlatma geçti. |

23 Aralık 2026 · [Test kaydı](../log/Codex.md). Web ve Windows paketleri test edilmedi.

Kontrol sırası Unity derlemesi, otomatik sınır testleri, Game görüntüleri, uzman incelemesi ve oyuncu testi. Git işlemleri kullanıcıda.

**Devir notu · Codex · 24 Aralık 2026** · [CC-006](J-261223-golge.md) sonrasında dört bölüm ve yeniden başlatma tekrar sınandı. Sonraki testte ilk avcının baskısını, kartların okunurluğunu ve dosya için sapma kararını gerçek fareyle değerlendir.
