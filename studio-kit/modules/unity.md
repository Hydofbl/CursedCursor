# Modül: unity (motor)

**Ne zaman:** oyun Unity ile yapılıyor. Kit v1'de tek motor modülü budur; çekirdeğin bir kısmı buna dayanır.

**Getirdiği:** `/sandbox-scene`, `/promote`, `/perf-check` · gameplay-programmer, qa-tester, technical-artist (Unity araçlarıyla) · kurallar `csharp`, `gameplay-contracts`, `scenes-prefabs`, `ui-code` · `.mcp.json` (MCP for Unity) · `.gitattributes` ve `.gitignore`'daki Unity satırları · `docs/pipeline/UNITY_RULES.md`.

**PROJECT.md:** §2 sürüm ve paketler · §3 kod yolları, namespace, tuning sınıfları, menü kökü · §4 ana sahne, üretim yöntemi, sandbox, build, log yolu · §5 Unity'ye erişim (MCP for Unity / unity CLI) ve oyuna özgü test notları.

**Form:** A8 (sürüm, render pipeline) · A13 (kimde hangi erişim).

**Hazırlık (READINESS):** R1 Unity kimliği · R11 asmdef + 4 duman testi · R12 sürüm sabitleme.

**Başlangıç kararları:** Unity kimliği (Company, Product, Application Identifier) · sürüm politikası (LTS, yükseltme kuralı) · sahne stratejisi (sahne koddan mı üretiliyor, elle mi kuruluyor) · MCP for Unity'de `execute_code` gerekiyorsa Roslyn kurulumu.

**Kurallar:**
- Oyun dosyaları `Assets/_Project/` altında. Serileştirme Force Text; `.meta` dosyaları asset'le birlikte taşınır ve commit'lenir.
- Ekipte herkes aynı editör yamasında; `manifest.json` + `packages-lock.json` commit'li. Yalnız LTS.
- Aynı anda tek Claude oturumu Unity'yi kullanır. MCP for Unity penceresinde **Configure / Configure All**'a basılmaz.
- MCP for Unity sunucusunun sürümü sabitlenir (`uv tool install mcpforunityserver==<sürüm>`), Unity paketiyle uyumlu tutulur.

**Dikkat:**
- `execute_code` için Roslyn DLL'leri eklenirse **yalnız Editor** platformunda işaretlenir (player build'e girmez).
- Sahne koddan üretiliyorsa üretici (ör. `BuildScene()`) açık sahnedeki kaydedilmemiş değişiklikleri sormadan atabilir: sandbox'ı önce kaydet.

**Unity'ye erişim — genel bilgi** (oyunda kullanılanlar PROJECT.md §5'e yazılır)
- **MCP for Unity** (`unityMCP`): `refresh_unity` ve `read_console` (derleme ve hatalar) · `manage_editor` (play/stop) · `run_tests` · `manage_scene` · `manage_asset` · `execute_menu_item` · `manage_camera` (ekran görüntüsü) · `manage_probuilder` · `execute_code` (Roslyn gerekir). `execute_code` hata verirse yerine menü öğesi, `run_tests` ve ekran görüntüsü kullanılır.
- **unity CLI** (unity-cli eklentisi; `unity command <komut> --caller plugin --skill unity-cli --no-banner`): `recompile` sonra `recompile_status` "completed" olana kadar bekle · hatalar `console --tail 60 --format json` (`groundTruth.compilationFailed`) · `editor_play` / `editor_stop` · `eval` ve `eval_file`.
- Oyun moduna girince `UnityEngine.Application.runInBackground = true;` yap; yoksa editör arka plandayken oyun birkaç karede donar.
- Zamanlı oynanış testi: bir C# betiği `EditorApplication.update`'e adımlar kaydeder; girdi `InputSystem.QueueStateEvent(Keyboard.current, new KeyboardState(Key.W, ...))` ile verilir; sonuç `Debug.Log("[Seq] ...")` satırları ve kameranın RenderTexture'a çizdirilmesiyle (`Temp/Shots/` altına PNG) okunur. Araç çağrıları saniyeler sürdüğü için zamana bağlı adımlar editör içinde planlanır.
- `eval` ana iş parçacığında ~5 sn'de zaman aşımına uğrar; uzun işleri (build) tetikleyip `Editor.log`'u izle. Oyun modu açıkken derleme yapma.

**Opossum'da:** açık. 6000.3.18f1 · MCP for Unity 10.3.0 (Ada, OUZ) + unity CLI (Hidodo) · Roslyn yalnız Editor (D26) · ana sahne builder'la üretiliyor (D23 açık).
