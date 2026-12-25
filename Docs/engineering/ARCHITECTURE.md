# ARCHITECTURE — kod mimarisi

> **Durum: TASLAK.** §1 bugünkü gerçek durumdur. §2 önerilerdir; ilk büyük inceleme doğrular ya da değiştirir, karar veren DECISIONS'a yazar ve herkese haber verir.
> **Karardan önce bu önerilere göre kod taşınmaz, bölünmez, yeniden yazılmaz.**

## 1. Bugünkü durum (2026-12-25, commit'lenmemiş gece işi dahil)
- **Sahneler ve üretim yöntemi:** `MainMenuScene` (masaüstü) + `Level1`–`Level4`, elle kurulu. Odalar, arayüzün çoğu ve virüs olayları çalışma anında koddan kurulur.
- **Kod yerleşimi ve asmdef:** `Assets/Scripts/`, yaklaşık 9,6 bin satır, tek derleme (`Assembly-CSharp`), namespace yok.

| Alan | Sınıflar |
|---|---|
| Akış | `GameManager`, `ScenesManager`, `GameDataManager`, `RunProgress` |
| Harita | `DungeonPlanner` → `DungeonController` → `Room`, `RoomLayout`, `Door`; görünüm `RoomDecay`, `RoomAtmosphere` |
| Oyuncu | `CursorManager`, `RunPowers` |
| Düşman | `EnemySpawner`, `BaseEnemyManager` ve alt sınıfları, `Bullets`; görünüm `EnemyVisual`, `EnemyWear` |
| Virüs | `VirusDirector`, `DesktopSwarm`, `Glitch` |
| His | `Juice` (saat, `Spring`), `GameFeel`, `Fx`, `SpriteEffect`, `LevelAudio` |
| Arayüz | `UiKit`, `RunHud`, `RunWindow`, `PermissionPanel`, `RoomMap`, `RecoveryDesktop`, `DesktopHand`, `Portal` |
| Veri | `VirusTuning`, `VirusArt`, `UpgradeData`, `TextTable`, `DungeonGenerationData` |

- **Büyük sınıflar ve sıcak noktalar:** `VirusDirector` (820 satır), `RecoveryDesktop` (665), `RunWindow` (310), `BaseEnemyManager` (308). İki kişinin aynı anda dokunacağı dosyalar: bu dördü, `VirusTuning.asset`, `TextTable.asset`.
- **İyi temeller (korunacak):** harita planı saf veri ve tohumlu (sahnesiz test edilebilir); sayıların çoğu tek ayar dosyasında; mermiler havuzlu ve tek döngüde; metinler anahtarlı ve iki dilli; `CombatActive` tek dövüş kapısı.
- **Yok olanlar:** asmdef, namespace, kayıt göçü, girdi katmanı, sandbox sahnesi, performans ölçümü.
- **Bilinen borç:** sistemler tekil örnekler üzerinden birbirine doğrudan bağlı; patron düzenleri ve bazı kart sayıları kod gövdesinde; `Update` yollarında bellek ayıran yerler var (`RunPowers` izi, coroutine'lerde yeni liste ve bekleme nesnesi). Etkileri ölçülmedi.

## 2. Önerilen hedef (TASLAK)
### 2.1 Sistem haritası ve bağımlılık yönü
Veri → Akış ve Harita → Oyuncu, Düşman → Virüs → Arayüz ve His. Alt katman üst katmanı tanımaz. Bugün ters yönde çağrılar var (ör. harita kapısı → arayüz); hangilerinin olaya çevrileceğine `/audit` karar verir.
### 2.2 Assembly definition planı (aşamalı, her adım derlenebilir)
1. Oyun koduna tek asmdef. 2. Editör araçları. 3. EditMode testleri. Daha ince bölme şimdilik önerilmez. Ön koşul: D022.
### 2.3 Durum modeli
`GameState` (Gameplay, Paused, GameOver, LevelEnd) ve `CombatActive` kalsın; kart seçimi ve oda geçişi bugün ayrı bayraktır. Tek duruma toplanması incelemeye bırakıldı.
### 2.4 Etkileşim sözlüğü
Kesilen (düşman, klasör, olay nesnesi) · kesmeyi körelten (pencere) · üstünden geçince alınan (parça, anahtar) · basılan (düğme, kart).
### 2.5 Olaylar ve dünya durumu
Aday iki olay: "oda temizlendi" ve "oda değişti". Bugün her sistem temizliği ayrı çağrıyla yapıyor.
### 2.6 Veri (tanım SO) ve çalışma anı durumu
Patron düzenleri ve kart sayıları `VirusTuning`'e taşınabilir. `RunProgress` statik kalırsa testte sıfırlama yöntemi zorunlu.
### 2.7 Sahneler
Dört bölüm sahnesinin tek sahneye inmesi mümkün görünüyor (fark veride); kazancı ve riski incelenmedi.
### 2.8 Kayıt (JSON + saveVersion + göç; CLAUDE.md §5)
D017'yi bekler. WebGL'de dosya yazımı ile PlayerPrefs farkı karar öncesi güncel Unity belgesinden kontrol edilir.
### 2.9 Testler (asmdef + 4 duman testi: READINESS R11)
Veri testleri yazılıyor (sürüyor). Eksik: her sahnenin hatasız yüklenmesi, kayıp referans taraması, kayıt yaz-oku.
