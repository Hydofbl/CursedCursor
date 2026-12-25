# PROJECT — Cursed Cursor

> **Proje kimlik kartı.** Oyuna özgü her bilgi burada durur; `CLAUDE.md` bu dosyayı her oturumda yükler.
> Çekirdek dosyalar (`CLAUDE.md`, `.claude/`) oyun, sahne, sınıf ya da kişi adı içermez; bunları buradan okur ("PROJECT.md §4" gibi).
> **Bölüm numaraları sabittir**, çekirdek onlara atıf yapar. Bu dosyayı değiştiren commit'e `Haber: herkes` yazar.
> Kit: Panpoko Studio Kit 1.21.0 (`studio-kit/`). Kit var olan bir oyuna sonradan kuruldu; **kitle uyuşmayan yerler §3'ün sonunda**.

## 1. Kimlik
- **Oyun:** Cursed Cursor. MağaraJam 2023'te 72 saatte yapıldı, şimdi genişletiliyor (README). Marka ve gerçek logolar OPEN (D023) · **Stüdyo adı:** OPEN (D020).
- **Unity kimliği:** Company Name `Panda Panda` · Product Name `Cursed Cursor` · Application Identifier `com.DefaultCompany.MagaraJam2023Project` (Unity şablonundan kalma). Son hâli OPEN (D020).
- **Tür:** fareyle oynanan, odadan odaya ilerleyen kısa koşulu aksiyon (roguelite). Oyuncu imlecin kendisidir: düşmanı süpürerek keser, virüsün ele geçirdiği masaüstünden dosyaları kurtarır.
- **Şimdiki kapsam:** dört bölüm, bölüm sonu patronları ve final. Süre hedefi OPEN (iş kartı "Yalnız insanın verebileceği kararlar").
- **Oyuncu ve ağ:** tek oyunculu; ağ kodu yok.
- **Platform:** itch.io WebGL + Windows. Kurallar: `Docs/engineering/PLATFORM_RULES.md`. Bu sürümün WebGL denemesi sürüyor (J-261225-gece).
- **Girdi:** fare; Esc duraklatır. Eski Input Manager (`activeInputHandler: 0`). Input System'e geçiş OPEN (D021).
- **Diller:** Türkçe ve İngilizce. Sistem dili Türkçeyse Türkçe, değilse İngilizce açılır; seçim saklanır. Üçüncü dil OPEN (D029).
- **İş modeli:** OPEN (D029).
- **Yazışma:** ekip ve Claude Türkçe yazışır.

## 2. Motor ve paketler
- Unity **6000.3.27f2** · URP 17.3.0 (2D Renderer) · Cinemachine 2.10.7 · 2D feature 2.0.2 · uGUI 2.0.0 + TextMeshPro · Timeline 1.8.13 · Test Framework 1.6.0 · MCP for Unity 10.3.0.
- Input System ve Unity Localization **yok**. Metin tablosu oyunun kendi `TextTable` asset'i.
- Fontlar: DejaVu Sans Condensed (ana), Liberation Serif Bold (D019).
- Herkes aynı editör sürümünü kullanır. Sürüm ya da paket değişikliği ekip kararıdır; politika OPEN (D030). Claude kendiliğinden yükseltmez.

## 3. Kod
- Oyun kodu `Assets/Scripts/` (namespace yok, asmdef yok → `Assembly-CSharp`): `Automation`, `Cursor`, `Effects`, `Enemy`, `Localization`, `Managers`, `Map Generation`, `Mechanics`, `UI`, `Upgrades`, `Virus`. İki dosya kökte: `Assets/AppQuit.cs`, `Assets/ScreensManager.cs`.
- Editör araçları `Assets/Editor/`. Menü kökü: `Cursed Cursor/`.
- Testler: EditMode testleri bu gece yazılıyor (`Assets/Editor/GameChecks.cs`; J-261225-gece P15), durumu sürüyor. Ayrı test asmdef'i yok.
- Büyük sınıflar (yalnız gereken bölgeyi düzenle): `VirusDirector`, `RecoveryDesktop`, `RunWindow`, `BaseEnemyManager`, `DungeonController`, `RunPowers`, `RoomLayout`.
- **Tuning (ayar) dosyaları:** `Assets/Scripts/Virus/Resources/VirusTuning.asset` (bölüm, dalga, olay, mermi, kart, his sayıları) · `Assets/Resources/UpgradeData.asset` (mağaza) · `Assets/ScriptableObjects/Dungeon/DungeonLv1–4` · `Assets/ScriptableObjects/Enemy/*DataLv1–4` · `Assets/Prefabs/Cursor/DefaultCursorData`. Vuruş dondurma ve sarsıntı değerleri `Assets/Prefabs/Effects/GameFeel.prefab` üzerinde. Bazı sayılar (patron düzenleri, karantina süresi) hâlâ kod gövdesinde.
- Çizim tabloları: `VirusArt.asset` (menü `Cursed Cursor/Rebuild Virus Assets` doldurur), `RecoveryArt.asset`.
- Oyuncu ayarları ve kayıt: PlayerPrefs (§5'te anahtarlar).
- Sistemler arası sözleşmeler: `Docs/engineering/CONTRACTS.md` (değişmezler §0).

**Kitle uyuşmayan yerler** (kit kuralı okunduğunda bunlar geçerlidir; Claude kendiliğinden "düzeltmez"):

| Kit der ki | Bu oyunda | Karar |
|---|---|---|
| Kök `Assets/_Project/`, namespace, asmdef | `Assets/Scripts`, `Assets/Prefabs`…; namespace ve asmdef yok | D022 |
| Belgeler `docs/` | Klasör adı `Docs` | D022 |
| Yalnız Input System eylemleri | `UnityEngine.Input` doğrudan okunuyor (`CursorManager`, `GameManager`, `DesktopHand`, `Portal`) | D021 |
| Kayıt ayrı JSON dosyası + göç; PlayerPrefs yalnız ayar | PlayerPrefs içinde JSON, göç yok | D017 |
| Unity Localization, `Texts.Get` | `Localization.Get` / `Localization.Format` + `Resources/TextTable` | — |
| `UiKit` prefab bileşenleri, Canvas `Match` 0.5 | `Virus/UiKit.cs` (kodla kurulan arayüz), 1920×1080 **Expand** | — |
| `Panpoko.Spring` | `Effects/Juice.cs` içindeki `Spring` | — |
| Sarsıntı ve flaş 0–100 % | İki aç/kapa ayarı | D026 |
| Sandbox sahneleri | Yok | — |
| Asset hattı modülü | 2D asset için kit modülü yok; 3D Blender modülü bu oyuna uymaz (§7) | — |

## 4. Sahneler ve build
- **Ana sahne:** `Assets/Scenes/MainMenuScene.unity` (Build index 0; masaüstü). Oyun sahneleri `Level1`–`Level4` (index = bölüm numarası). Elle kurulur; **odalar çalışma anında koddan üretilir** (`DungeonPlanner` → `DungeonController` → `Assets/Prefabs/Rooms/FourWayRoomLv1–4`). Harita tohumu Console'a "Map seed" diye yazılır.
- **Sandbox:** henüz yok. Kurulursa `Assets/Scenes/Sandbox/Sandbox_<Ad>.unity` (Build Settings'e girmez). **Sandbox tabanı:** yok: bölüm sahnesinin kopyası.
- **Bölge sahneleri:** yok.
- **Build:** `Cursed Cursor/Build for Web` ve `Cursed Cursor/Build for Windows` → `Builds/CursedCursor-<sürüm>-<platform>.zip`. WebGL şablonu `Assets/WebGLTemplates/CursedCursor`. Log: `%USERPROFILE%/AppData/LocalLow/Panda Panda/Cursed Cursor/Player.log`. Sürüm: `bundleVersion` 1.0.0.
- **Repo:** `github.com/Hydofbl/CursedCursor`, ana dal `main` (uzakta ayrıca `itch-release`). LFS OPEN (D030).

## 5. Unity'ye erişim ve test
MCP for Unity (`unityMCP`, stdio). Genel teknikler: `studio-kit/modules/unity.md`. Aynı anda tek Claude oturumu kullanır.

Bu oyuna özgü test notları:
- Play'e `MainMenuScene`'den gir; başlatıcı masaüstündedir. Tek bölüm denemek için bölüm sahnesinden de girilebilir.
- `Cursed Cursor/Quick Test`: odada tek düşman, coin ×6. **Gerçek denge testi için kapalı olmalı** (EditorPrefs `CursedCursor.QuickTest`; build'de `-quicktest`).
- `Cursed Cursor/Auto Play`: bot oynar, kareleri `Temp/shots`'a yazar. Bot kendini iyileştirir: **zorluk hakkında bilgi vermez**, yalnız kırık arar.
- Pencere odağı gidince oyun duraklar.
- Test sonrası temizlenecek PlayerPrefs: `CursedCursor.Bank.v1`, `CursedCursor.Recovered.v1`; ayarlar: `ScreenShake`, `FlashesAndGlitches`, `Volume`, `Mute`, `Language`. **Oyuncunun kendi kaydı da bu anahtarlardadır;** silmeden önce değeri not et ve geri yaz.
- Kontroller: fareyi hareket ettir (gez ve kes), tıkla (düğme, kart), masaüstünde çift tıkla, Esc (duraklat).

## 6. His haritası
- **Hedef his:** keskin ve akıcı vuruş (D005); bilgisayarın içinde yaşayan, sataşan bir virüs: bunaltıcı ve şaşırtıcı (D012). Hareket müzik saatine (126 BPM) oturur. Ayrıntı: `Docs/pipeline/FEEL_RULES.md`, plan `Docs/design/raporlar/feel_plan.md`.
- **Araçlar:** görünür poz kanalları `Spring` (`Effects/Juice.cs`) ya da `AnimationCurve` ile; juice `GameFeel`, `Juice`, `Fx`, `Glitch` üzerinden.

| His reçetesi | Nereye |
|---|---|
| Gecikme, aşım, oturma, squash, ikincil hareket | `EnemyVisual`, `Juice`; sayılar `VirusTuning` |
| Hareket hissi (imleç izi) | `CursorManager`; `VirusTuning` `Trail*` |
| Toz, kıymık, kâğıt, uyarı çizgisi | `Fx`, `SpriteEffect` |
| Kamera tepkisi, vuruş dondurma | `GameFeel` (kurallar FEEL_RULES §4) |
| UI hareketi | `Springy`, `CardHover`; duraklatmada ölçeksiz zaman |
| Ses | `LevelAudio`; yeni ses kaynağı OPEN (D028) |

## 7. Asset ve UI hattı
- **Kesin kural (D010, Ada):** oyun piksel değil. Görseller sanat skill'leriyle üretilir; o skill'ler onaylamadan "tamam" denmez.
- **2D asset hattı:** kitte modülü yok. Bugünkü yol: çizim `Assets/Sprites/Virus/` → `Cursed Cursor/Rebuild Virus Assets` → `VirusArt`. `_r` ekli çizim beyaz kenarlı sürümdür (2. bölümden itibaren).
- **Stil kaynakları:** `Docs/design/raporlar/STYLE.md`, oylama kararı D011, palet D013. STYLE.md'nin çizgili uzuvlu düşman tarifini oylama geçersiz kıldı.
- **Dokunulmaz:** sanatçının özgün çizimleri ve `IMG_0022` fotoğrafı değiştirilmez; bozulmuş sürümler ayrı dosyadır. İzin OPEN (D024).
- **UI:** uGUI + TextMeshPro, `Assets/Scripts/Virus/UiKit.cs` (Box, Round, Window, Label, Picture, XpButton, PlateButton) ile kodda kurulur. Ekranlar: `RunHud`, `RunWindow`, `PermissionPanel`, `RoomMap`, `RecoveryDesktop`. Figma hattı kurulu değil. Test çözünürlükleri UI_RULES §2.

## 8. Kaynak belgeler ve doğruluk sırası
**Sıra:** `Docs/production/DECISIONS.md` > `Docs/design/av-ve-kacis.md` ve `Docs/design/golge.md` > `Docs/engineering/CONTRACTS.md` > `Docs/design/raporlar/` (öneri) > README. Kod bunlarla çelişirse önce raporla, sonra düzelt.

| Kısaltma | Dosya | Ne |
|---|---|---|
| AVK §x | `Docs/design/av-ve-kacis.md` | Dövüş, odalar, koşu döngüsü (D006–D008) |
| GLG | `Docs/design/golge.md` | Gölge, Kopyala, dosyayla taklidi durdurma (D009) |
| RAP | `Docs/design/raporlar/*.md` | Skill raporları ve oylama. **Öneridir**, DECISIONS'a girmeden bağlamaz |
| Anayasa | `Docs/design/PILLARS.md` | Sütunlar (taslak) |
| Kurallar | `Docs/design/GAMEPLAY_RULES.md` | Oynanış kuralları ve bugünkü sayılar |

GDD ve level bilgi tabanı yok.

## 9. Oyuna özgü kurallar
- **Oynanış değişmezleri** (ayrıntı CONTRACTS):
  1. Duran fare vurmaz; vuruş için düşmana dışarıdan girilir.
  2. Hasar veren her şey önce uyarır. Uyarı beyaz başlar, hasardan hemen önce kırmızıya döner (D013).
  3. Dövüş yalnız `CursorManager.CombatActive` iken işler; duraklatma, kart seçimi ve oda geçişinde hasar yok.
  4. Anahtar hiçbir zaman bekçinin arkasında olmaz; isteğe bağlı oda ana yolu kesmez.
  5. Fare geciktirilmez, ters çevrilmez, sahte can gösterilmez (D012).
  6. Haritada içinde oynanan ikinci bir pencere yok (D009); tek arayüz nesnesine geçici izin var (D015).
  7. Ölünce koşu kartları ve virüs sıfırlanır (D007); coin ve yükseltmeler OPEN (D014).
- **Seviye:** ağaç biçimli oda planı; oda başına en çok dört kapı.
- **Karşılaşma:** dalgalar `VirusTuning`'de harf dizisiyle yazılır (GAMEPLAY_RULES §3).
- **Başarısızlık:** ölüm masaüstüne döndürür ve masaüstünde iz bırakır.
- **Metin:** kısa, XP dönemi sistem iletisi tonunda, iki dilde. Görsele yazı gömülmez.
- **Kapsam:** ilk sürümde boşta ilerleme yok (D008). Kesme listesi OPEN (iş kartı).
- **Erişilebilirlik hedefi:** OPEN (D026). Bugün: sarsıntı ve parlama aç/kapa, ses düzeyi, iki dil.

## 10. Ekip ve haber adresleri
Herkes her alanda çalışır, sırayla; roller uzmanlık ve **haber adresidir**, sınır değil.

| Kişi | Rol | Haber gider, değişen şey… |
|---|---|---|
| Oğuzhan Hüseyin Kayalı | Tasarım | Oynanış kuralı, denge, bölüm ve dalga, kartlar, ilerleme, `Docs/design/` |
| Yaren "Ada" Çetinkaya | Sanat | Çizim, stil, palet, UI görünüşü, animasyon |
| Hidayet Furkan Birel | Kod | Public API, CONTRACTS, ARCHITECTURE, kayıt biçimi, build |
| **herkes** | — | `.claude/`, `CLAUDE.md`, bu dosya, `studio-kit/`, paketler, motor sürümü |

| Alan | Kim çalışır |
|---|---|
| Kod, sahne, prefab, belge | herkes, sırayla (BOARD'daki `Üzerinde` kilittir) |
| Görsel | herkes; onay sanat skill'lerinden ve Ada'dan (D010) |
| `Sandbox_<Ad>.unity` (kurulursa) | **yalnız o kişi** |

## 11. Donanım ve ölçüm
- Minimum hedef: OPEN (D025). Bütçeler: `Docs/engineering/PERF_RULES.md`. Performans henüz ölçülmedi.
- Ekipteki ölçüm makineleri: OPEN (D025).

## 12. Aktif modüller (studio-kit)
- **Motor modülü:** unity (kit v1'de zorunlu).
- **Çekirdekle gelen (modül değil):** his ve juice · yerelleştirmeye hazır UI · erişilebilirlik tabanı · kültür kuralları · karar kapısı.
- **Açık modüller:** ayrı modül kurulmadı. Fiilen gereken: ai-assets kuralları (köken ve ifşa, D018).
- **Kapalı:** asset-3d-blender, ui-figma, blockout-probuilder ve diğerleri.
- **Açık hatlar:** Gameplay, UI, Polish, Hazırlık. Blender ve Unity-asset kapalı.
- Modül ekleme ya da çıkarma: `studio-kit/MODULLER.md`; kararı DECISIONS'a yaz, bu listeyi güncelle (`Haber: herkes`).
