# DOSYALAR — hangi dosya hangi katmanda

Bu tablo kitin **manifestosudur**. Yeni oyunda kurulum (`KURULUM.md`) ve kit güncellemesi (`GUNCELLEME.md`) yalnız bu tabloya göre dosya taşır.
Yeni bir çekirdek ya da modül dosyası eklenirse buraya da satır eklenir (aynı commit, `Haber: herkes`).

**Katmanlar**
- `çekirdek` — aynen kopyalanır, oyuna göre değiştirilmez.
- `çekirdek-uyarla` — kopyalanır; "Uyarla" sütunundaki bölümler yeni oyuna göre yeniden yazılır, geri kalanı aynen kalır. **Ayrıca her `çekirdek-uyarla` ve `modül` belgesinde:** kaynak oyunun karar numaraları (D-no), tasarım atıfları (ör. GD Q#, GDD §x), oyun, bölge, karakter ve kişi adları yeni oyunun karşılığıyla değiştirilir ya da silinir: karar numaraları oyundan oyuna farklıdır.
- `modül:<ad>` — yalnız o modül seçildiyse kopyalanır (`MODULLER.md`).
- `proje` — kopyalanmaz; `templates/`'teki şablondan formla üretilir.
- `asla` — hiçbir koşulda yeni oyuna gitmez.
- "(unity)" işareti: dosya Unity'ye dayanır. v1'de tek motor modülü Unity olduğu için bunlar çekirdekle birlikte gelir.

## 1. Çekirdek
| Yol | Katman | Uyarla |
|---|---|---|
| `CLAUDE.md` | çekirdek | — |
| `CLAUDE.local.example.md` | çekirdek | — |
| `.claude/settings.json` | çekirdek | — |
| `.claude/skills/setup-check/` · `wrap-up/` · `git-fix/` · `audit/` · `mechanic/` · `puzzle/` · `polish-pass/` · `director/` · `kit-change/` | çekirdek | — |
| `.claude/skills/sandbox-scene/` · `promote/` · `perf-check/` | çekirdek (unity) | — |
| `.claude/agents/producer.md` · `game-designer.md` · `design-ref.md` · `gameplay-architect.md` · `level-designer.md` · `narrative-writer.md` · `feel-director.md` · `art-director.md` | çekirdek | — |
| `.claude/agents/gameplay-programmer.md` · `qa-tester.md` · `technical-artist.md` | çekirdek (unity) | — |
| `.claude/rules/csharp.md` · `gameplay-contracts.md` · `scenes-prefabs.md` · `ui-code.md` | çekirdek (unity) | — |
| `.githooks/` (pre-commit, pre-push, post-checkout, post-commit, post-merge) | çekirdek | — |
| `.gitattributes` · `.gitignore` | çekirdek (unity) | LFS kararı verildiyse `.gitattributes`'a LFS satırları |
| `.mcp.json` | çekirdek (unity) | — (MCP for Unity sunucusu) |
| `studio-kit/` (bütün klasör) | çekirdek | — |
| `docs/KOMUTLAR.md` | çekirdek-uyarla | §1–§3 örnek cümleler ve komut örnekleri, §5 haber özeti tablosu (PROJECT.md §10'a göre) |
| `docs/REHBER.md` | çekirdek-uyarla | §1 şemadaki kişi adları, §5–§7 örnekler, §11 tablo |
| `docs/engineering/DEFINITION_OF_DONE.md` · `TICKET_TEMPLATE.md` | çekirdek | — |
| `docs/engineering/PERF_RULES.md` | çekirdek-uyarla | §1 hedefler ve §2 bütçeler (formdaki platform ve donanımdan); §3–§5 aynen |
| `docs/engineering/PLATFORM_RULES.md` | çekirdek-uyarla | §1 tablo, §3 ve §4 seçilen platform modüllerine göre; §2 ve §5 aynen |
| `docs/pipeline/FEEL_RULES.md` | çekirdek-uyarla | §0 felsefe, §1 karakter hissi, §3 tablonun sağ sütunu, §4 kamera tepkileri, §5 komik başarısızlık: oyuna göre. §2, §6, §7, §8 aynen |
| `docs/pipeline/UI_RULES.md` | çekirdek-uyarla | §0 (HUD yaklaşımı) ve §7'deki demo erişilebilirlik listesi oyuna göre; tasarım belgesi atıfları silinir. §1–§6, §8, §9 aynen |
| `docs/pipeline/UNITY_RULES.md` | çekirdek-uyarla (unity) | "Proje gerçeği" bölümü PROJECT.md'ye göre; bileşen eşlemesi asset modülü varsa oyuna göre |
| `docs/qa/KNOWN_ISSUES.md` · `docs/qa/reports/.gitkeep` | çekirdek | KNOWN_ISSUES yalnız başlık ve boş tablo |
| `docs/production/LICENSES.csv` | çekirdek | **yalnız başlık satırı** kopyalanır |

## 2. Modül dosyaları
| Yol | Katman | Uyarla |
|---|---|---|
| `.claude/skills/asset/` · `brief/` · `blender-lane/` · `unity-lane/` | modül:asset-3d-blender | — |
| `.claude/agents/asset-checker.md` · `3d-modeler.md` · `texture-artist.md` · `mesh-director.md` | modül:asset-3d-blender | — |
| `docs/pipeline/MESH_STANDARDS.md` | modül:asset-3d-blender | — (bütçe ve palet oyunun kaynaklarından okunur) |
| `docs/pipeline/MODELING_GUIDE.md` · `ART_CRITIQUE.md` | modül:asset-3d-blender | — |
| `docs/pipeline/ASSET_LESSONS.md` | modül:asset-3d-blender | Kurallar bölümü aynen; asset kayıtları silinir |
| `.claude/rules/art-files.md` | modül:asset-3d-blender | — |
| `docs/pipeline/ART_RULES.md` · `PIPELINE.md` · `TOOLS_SPEC.md` | modül:asset-3d-blender | palet, ölçü, üçgen bütçesi, adlandırma ve Blender modülü adı oyuna göre; yapı aynen |
| `Pipeline/blender/game_pipeline.py` | modül:asset-3d-blender | `<oyun>_pipeline.py` adıyla kopyalanır; ad PROJECT.md §7'ye yazılır |
| `Pipeline/blender/README.md` · `Art/README.md` | modül:asset-3d-blender | dosya adı |
| `.claude/skills/ui-lane/` | modül:ui-figma | — |
| `docs/pipeline/BLOCKOUT.md` | modül:blockout-probuilder | §0 ölçü kaynağı ve §4 kurallar oyuna göre |
| `studio-kit/modules/<ad>.md` | — | Her modülün kendi kuralları; modül yalnız belgeden ibaretse (ör. yerelleştirme, kayıt) dosyaları çekirdek kurallarda zaten vardır |

## 3. Proje (şablondan üretilir)
| Hedef | Şablon | Not |
|---|---|---|
| `docs/project/PROJECT.md` | `templates/PROJECT.md` | §1–§12 formdan; bilinmeyen → "OPEN (D-no)" |
| `docs/design/PILLARS.md` | `templates/PILLARS.md` | GDD'den taslak, tasarımcı onaylar |
| `docs/design/GAMEPLAY_RULES.md` | `templates/GAMEPLAY_RULES.md` | Tasarım soru formunun cevaplarından |
| `docs/design/README.md` | `templates/design-README.md` | Kaynak belge tablosu |
| `docs/engineering/CONTRACTS.md` | `templates/CONTRACTS.md` | TASLAK; değişmezler §0 |
| `docs/engineering/ARCHITECTURE.md` | `templates/ARCHITECTURE.md` | TASLAK |
| `docs/engineering/AUDIT_QUESTIONS.md` | `templates/AUDIT_QUESTIONS.md` | Mevcut kod yoksa da kalır (ilk büyük incelemede kullanılır) |
| `docs/production/BOARD.md` | `templates/BOARD.md` | Fazlar seçilen modüllere göre |
| `docs/production/DECISIONS.md` | `templates/DECISIONS.md` | Başlangıç kararları + formda "Açık bırak" denenler |
| `docs/production/READINESS.md` | `templates/READINESS.md` | Durumlar ⬜; modül satırları eklenir |
| `docs/production/TEAM.md` | `templates/TEAM.md` | Formdaki ekip |
| `docs/production/log/<Ad>.md` | `templates/log.md` | Her kişiye bir dosya |
| `docs/production/feature_manifest.csv` | `templates/feature_manifest.csv` | Başlık satırı; satırları producer GDD'den çıkarır |
| `docs/production/asset_manifest.csv` | `templates/asset_manifest.csv` | Yalnız asset modülüyle; satırlar sanat kitabından |
| `docs/production/jobs/` | — (iskelet `.claude/skills/director/SKILL.md`'de) | İş kartları; kurulumda boş, `/director` ve producer açar |
| `Pipeline/config/palette.json` · `metrics.json` | `templates/palette.json` · `templates/metrics.json` | Asset modülüyle. Renkler ve ölçüler oyunun sanat kitabından; `measured: false` ile başlar |

## 4. Asla kopyalanmaz
`CLAUDE.local.md` · `.claude/settings.local.json` · `docs/production/log/*` içerikleri · `docs/production/jobs/*` (iş kartları) · `docs/engineering/AUDIT.md` · `docs/design/` altındaki oyun belgeleri (GDD, sanat kitabı, cevap formu, ticket'lar, bulmaca belgeleri) · `docs/qa/reports/*` · `Art/assets/*` · `Assets/**` · `Packages/**` · `ProjectSettings/**` · `_ToDelete/` · `_ConflictBackup/` · `_KitBackup/` · `Builds/` · `LICENSES.csv` satırları.
