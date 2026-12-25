# UNITY_RULES — Unity tarafı kuralları

## Proje gerçeği
- Unity 6000.3.27f2, URP 17.3.0 (2D Renderer), eski Input Manager (Input System yok, D021), uGUI + TextMeshPro, namespace yok. Herkes aynı editör sürümünü kullanır.
- Sahneler elle kurulur (`MainMenuScene`, `Level1`–`Level4`), builder yok. Odalar çalışma anında koddan üretilir: oda içeriği sahnede değil `VirusTuning`, `RoomLayout` ve `FourWayRoomLv1–4` prefab'larında değişir. `VirusArt.asset`'i `Cursed Cursor/Rebuild Virus Assets` doldurur; elle yapılan değişiklik orada kaybolur.
- Sistemler: `CursorManager` · `GameFeel` (kamera) · `DungeonController`, `Room`, `Door` · `BaseEnemyManager` · `Bullets` · `VirusDirector` · `RunProgress`, `RunPowers` · `Spring` (`Juice.cs`) · `VirusTuning` · UI (`UiKit`).
- **Klasör farkı:** aşağıdaki `Assets/_Project/`, `Scripts/Runtime/`, `Panpoko/` menüsü ve `Art/Incoming/` yolları bu oyunda yok; geçerli yollar PROJECT.md §3–§4 (D022).

## Sahne düzeni
| Sahne | Kim düzenler | Nasıl |
|---|---|---|
| Builder'ın ürettiği ana sahne (adı PROJECT.md §4'te) | builder kodu: herkes, sırayla (`Üzerinde: builder`) | Yalnız builder koduyla; elle değil · değişince kod haber adresine `Haber:` (PROJECT.md §10) |
| `Scenes/Sandbox/Sandbox_<Ad>.unity` | yalnız o kişi | Serbest deneme; başkası açıp kaydetmez |
| Bölge sahneleri (PROJECT.md §4) | BOARD'da `Üzerinde` yazan kişi | Aynı anda tek kişi; prefab-önce |

- **Prefab-önce:** paylaşılan sahneye tek tek obje dizilmez; prefab konur. Prefab düzenlemesi ayrı ve küçük dosyada kalır, çakışma azalır.
- Sahne ya da prefab YAML'ı metin olarak elle düzenlenmez; değişiklik Unity (MCP / CLI / builder) üzerinden yapılır.
- Sandbox'tan ana sahneye geçiş: `/promote` (iş, boyuna göre DoD'de "bitti"; hedef sahneyi BOARD'da tutan yerleştirir).
- Graybox: ProBuilder, sandbox'ta ya da bölge sahnesinde; builder'ın ürettiği ana sahneye konmaz. MCP `manage_probuilder` şekle collider eklemez: yürünen ya da çarpılan her parçaya collider ekle. Rehber: `BLOCKOUT.md`.

## Tek Unity, tek yazar
- Aynı anda Unity'yi bir Claude oturumu kullanır. Script değiştiyse derlemeyi bekle, console'u oku. Oyun modundayken derleme yapma (CLAUDE.md §3).

## `.meta` ve GUID
- Her asset `.meta`'sıyla birlikte taşınır ve commit'lenir. `.meta` elle silinmez ya da yeniden üretilmez.
- Unity dışında dosya taşınırsa `.meta` da taşınır. Mümkünse taşımayı Unity'de yap (`AssetDatabase.MoveAsset`).
- Prefab'ı silip yeniden yaratmak GUID'i değiştirir ve referansları koparır → yasak; mevcut prefab düzenlenir.
- Boş klasör açma: git boş klasörü taşımaz, Unity yalnız `.meta`'sını görür ve ekip arkadaşlarında gereksiz değişiklik çıkar. Klasörü ilk dosyasıyla birlikte aç.

## Klasörler
- Oyun kodu `Scripts/Runtime/` · editör `Scripts/Editor/` · pipeline editör araçları `Scripts/Editor/Pipeline/` (menü `Panpoko/Pipeline/...`) · testler `Assets/_Project/Tests/` (asmdef'li).
- Gelen art: `Assets/_Project/Art/Incoming/<ID>/` (FBX + sidecar burada kalır) · prefab `Assets/_Project/Prefabs/<raf>/<ID_Ad>.prefab` (işleve göre raflar ve kural: PROJECT.md §7; `AssetShelf`). Raf klasörü ilk prefab'la birlikte açılır.
- Prefab etiketleri (Project penceresinde `l:fn-carry-mouth`, `l:area-…`, `l:p0` ile aranır) ve asset kartı (prefab seçilince Inspector'ın üstünde) asset listesinden üretilir; elle yazılmaz.
- Builder meshleri `Assets/_Project/Meshes/`'te kalır (ayrı). Kişisel denemeler `Assets/_Project/Sandbox/<Ad>/`.

## Sanat kitabı etiketi → Unity bileşeni
Sanat kitabı ve asset modülü yok. Eşleme çizim adıyla yapılır:
| Sanat kitabı etiketi | Unity bileşeni |
|---|---|
| `enemy_*`, `boss_*` (`Assets/Sprites/Virus/`) | `EnemyWear` / `EnemyVisual`, `VirusArt` üzerinden |
| `block_*`, `hazard_*`, `flame_*` | `RoomLayout` |
| `badge_*` | `Door` |
| `<ad>_r` | Aynı çizimin beyaz kenarlı sürümü; 2. bölümden itibaren `VirusArt.Actor` seçer |
Unity tag'i nesne başına tektir; bu yüzden sanat kitabı etiketleri tag değil **bileşen** olur.

## Import, prefab, soket
*Bu bölümün FBX, soket ve materyal maddeleri 3B içindir; bu oyun 2D sprite kullanır.*
- Import ölçeği **1** (gerçek ölçek Blender'da verilir). Materyal **import edilmez** (tek palet materyali atanır). Read/Write kapalı.
- Sidecar `<ID>.json`'daki GRIP / HINGE / TOP empty'leri prefab'da soket transform'u olur; `Carryable.gripPoint` gibi alanlar bunlara bağlanır.
- Collider yalnız **Box / Capsule**. Mesh collider yok.

## Kod ve his
- Ayar değerleri `*Tuning` SO'larında (CLAUDE.md §4). Görünür hareket `Spring` ya da `AnimationCurve` ile sürülür, çıplak `Lerp` ile değil.
- Juice ilgili sisteme yazılır: squash / anticipation / ikincil hareket → `EnemyVisual`, `Juice` · partikül → `Fx`, `SpriteEffect` · kamera → `GameFeel`. Eşleme PROJECT.md §6'daki his haritasından.
- Sözleşmeler: `docs/engineering/CONTRACTS.md` · mimari: `ARCHITECTURE.md` · bütçe: `PERF_RULES.md` · platform: `PLATFORM_RULES.md`.

## Karakter rig'i (ayrıntı ARCHITECTURE §2.11)
*Bu oyunda yok: iskeletli karakter kullanılmıyor, ARCHITECTURE'da §2.11 de yok.*
- Karakter modeli tek parça, iskeletli (skinned). Kemikler animatörün sürdüğü transform'lardır; adlar ve sıra builder'daki tek fonksiyondan gelir (bu oyunda yok).
- Blender'daki vertex group adları kemik adlarıyla birebir aynı; vertex başına en fazla 4 ağırlık.
- Model, `Pipeline/config/<karakter>_rig.json`'daki (kök uzayı) dinlenme pozunda, oradaki hayalet primitive'lerin üstüne yapılır. Bind pose bu JSON'dan import'ta yazılır (AssetPostprocessor); FBX'in kemik nesneleri prefab'a girmez.
- **Zarf kuralı:** kodun okuduğu kritik noktalarda (bu oyunda yok) model yüzeyi primitive vekilden ≤ 1 cm (EditMode testi). Kod bu noktaları vekil mesh'ten okur.
- Primitive parçalar vekil olarak kalır; yalnız `renderer.enabled` ile gizlenir (`SetActive(false)` yok). Görünüm, karakterin görünüm bileşenindeki mod (Primitives / Model) ile seçilir (bu oyunda yok).

## Git
Claude commit/push yapmaz. `.unity` / `.prefab` / `.asset` / `.mat` / `.meta` metindir (LF); binary'ler `binary` olarak işaretli (LFS kararı PROJECT.md §4 ve DECISIONS'ta).
