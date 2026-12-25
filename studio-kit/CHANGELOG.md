# CHANGELOG — Panpoko Studio Kit

Her satır: tarih · sürüm · kim · ne. Çekirdek dosyayı (CLAUDE.md, `.claude/`, `.githooks/`, `studio-kit/`) değiştiren buraya satır ekler ve commit'e `Haber: herkes` yazar.
Sürüm kuralları: `GUNCELLEME.md` §1.

## 1.21.0 — 2026-12-15 · Ada'nın oturumu · Kit kendi reposunda
- Kit `Panpoko-Game-Template` reposuna taşındı (`GUNCELLEME.md` §5). İçinde yalnız çekirdek, modül dosyaları ve `studio-kit/` var; proje dosyası yok.
- Uyarlanan (`çekirdek-uyarla`) ve modül belgeleri şablonda Opossum'a özgü içerikten temizlendi: oyuna özgü bölümler `<!-- OYUNA GÖRE: … -->` yer tutucusu, karar numaraları ve tasarım atıfları silindi; kurallar aynen.
- Blender modülü şablonda `Pipeline/blender/game_pipeline.py`; kurulumda `<oyun>_pipeline.py` adını alır. `KNOWN_ISSUES.md` boş tablo. Hook'lardan eski `OPOSSUM_CLAUDE` değişkeni çıktı.
- README, GUNCELLEME §2/§3/§5, KURULUM §0: kit kaynağı artık bu repo.

## 1.20.0 — 2026-11-20 · Ada'nın oturumu · /asset Kip B: kullanıcı modeller
- `.claude/skills/asset/SKILL.md`: yeni "Kip B — kullanıcı modeller" bölümü. Kullanıcı modeli kendisi yapar; form onundur. mesh-director'ın her DÜZELT maddesi kullanıcıya sorulur, yalnız izin verilen düzeltilir (sadeleştirme dahil); model hedef ölçüye yalnız düzgün ölçekle çekilir; geçici renkler palet atlasına çevrilir, gerekirse renk seçenekleri; art-director formu yargılamaz. Bitmiş asset'in yeniden yapımı: eski prefab yenisi `checked` olana kadar kalır, yol/ad/soket/bileşen korunur. Oyuna özgü modelleme sahnesi PROJECT.md §7. `docs/KOMUTLAR.md` /asset satırı.

## 1.19.0 — 2026-12-01 · Hidodo'nun oturumu · Sandbox tabandan kurulur
- `.claude/skills/sandbox-scene`: PROJECT.md §4 bir sandbox tabanı veriyorsa (zemin + çekirdek prefab'lar) sandbox ondan kurulur, ana sahne kopyalanmaz; taban yoksa eskisi gibi. Ana sahnenin eski kopyası olan sandbox'ta sahibine yenilemeyi sorar. Aynı doğrultuda `docs/KOMUTLAR.md`, `templates/PROJECT.md` §4, `KURULUM.md`. Gerekçe: kopya sahne ana sahne değişince eskiyor (Opossum D691). Pull'dan sonra Claude oturumunu kapatıp yeniden açın.

## 1.18.0 — 2026-11-14 · Ada'nın oturumu · level-designer bilgi tabanı okur
- `.claude/agents/level-designer.md`: her çağrıda önce PROJECT.md §8'deki "Level KB" belgesini baştan sona okur; KB anlık görüntüdür, çelişkide kaynak geçer ve AÇIK SORULAR'a yazılır. Oyuna özgü yol PROJECT.md §8'de (bu oyunda `docs/design/LEVEL_DESIGN_KB.md`).

## 1.17.0 — 2026-11-12 · Hidodo'nun oturumu · Küçük tipler sahibinin dosyasında
- `.claude/rules/csharp.md`: "Dosya adı = sınıf adı" netleşti: dosya adı ana tipin adıdır; yalnız o tiple kullanılan küçük enum, struct, arayüz ve sabit tablolar ayrı dosya açmaz, sahibinin dosyasında durur. Opossum'da yapısal denetimle 26 tek-tipli dosya sahiplerine taşındı (`docs/qa/reports/structure_audit_2026-11-12.md`).

## 1.16.0 — 2026-10-31 · Ada'nın oturumu · Model notları
- Brief'lerde `## Model notları` kontrol listesi: referansın yanılttığı yerler asset başına yazılır. `/asset` adım 2 okur, 3d-modeler `[x]` yapar, art-director adım 10 olarak denetler; işaretsiz maddeyle GEÇTİ yok. ART_RULES §12.

## 1.15.0 — 2026-10-30 · Ada'nın oturumu · ARC-03 dersleri: sadeleştirme zorunlu
- MESH_STANDARDS Q9 gereksiz kenar: denetim ve gösterim kaynak mesh'te (ARC-03'te Ada yakaladı); ASSET_LESSONS kural 14; mesh-director hizalandı. Hat varyantlı asset alır (Incoming klasöründe birden çok FBX); Render Review Sheet DirtDry zemin, `game_wide` opossumla.
- Ölçü kapısı: `/asset` adım 2'de oyun kamerası + karakter + insan kapsülü, sahibi art-director. Adım 6: ✋ 5 sonrası kod, rig, prefab, deneme sorulmadan yapılır.
- `/asset` adım 6: taşınmaz asset de gerçek karakterle denenir, statik işaret ve asset kartı bakılır. Hat: `(static)` etiketi çalışıyor, kart ve katalog varyantı tanıyor.
- Sadeleştirme `/asset` adım 3'ün zorunlu parçası oldu (Ada istemeden): `/blender-lane`, 3d-modeler, MODELING_GUIDE; Blender modülüne `edge_report`. Model kullanıcıya Blender penceresinde gösterilir.

## 1.14.0 — 2026-10-30 · Ada'nın oturumu · Art-director kural denetimi ve referans sheet düzeni
- `ART_RULES.md`: doğruluk sırası DECISIONS'a çekildi; yama duvar gamı; Bible formüllerinden erişim sayıları; gölge dili; ıslak görünüm; inceleme zemini; §12 Referans sheet (stil, zorunlu görünüşler, kabul listesi); §13 Bible'ın eskiyen yerleri.
- `/asset` referans adımı §12'ye bağlandı. Prompt kitabı üretici `Art/assets/References/prompt_book/`.

## 1.13.0 — 2026-10-30 · Ada'nın oturumu · ITM-05 dersleri, modelleme ve eleştiri rehberleri
- Ek (aynı gün): Ada'nın getirdiği kaynaklarla `ART_CRITIQUE.md` yeniden yazıldı (Valve Dota 2, Shaver, Riot LoL, AoE Online, Bang, Block, Totten, Framed Ink; okunan kapsam belgede); `MODELING_GUIDE.md` Valve poligon kuralları; `ASSET_LESSONS.md` 11–13. Sonra Gurney *Color and Light* sayfaları (s. 46–224) ve Allods yazılarıyla `ART_CRITIQUE.md` renk, ölçek, geçilebilirlik, emek, yüzey ve atmosfer bölümleri genişledi; `ART_RULES.md` §1 asset gamı (baskın, iki ast, en çok bir aksan; brief'e yazılır).
- Yeni `docs/pipeline/MODELING_GUIDE.md` (temiz model yöntemi, özel bellekten repoya), `ART_CRITIQUE.md` (bağlam, bakma sırası, geri bildirim biçimi; okunan kaynaklardan), `ASSET_LESSONS.md` (`/asset` başta okur, sonda yazar). `art-director`: bağlam adımı, sıralı kontrol, ne/neden/nasıl, korunacaklar; DÜZELT kapısı katı kaldı (D250). `MESH_STANDARDS`: T10 temiz ayrı parça (D248), §5b yalnız gerekçeli bake (D249), E3 son export listesi. `/asset`: referans ölçümü, kare paketi, yardımcı yargısını sınama, tur sayacı, ders kaydı. `3d-modeler`, `texture-artist`, `mesh-director`, `/blender-lane`, `/unity-lane` hizalandı. Unity: menü `Render Review Sheet For Selected Prefab`, sidecar `collider_box`. Neden: radyo 15 sürümde bitti, aynı hatalar tekrarlanmasın.

## 1.12.0 — 2026-10-29 · Ada'nın oturumu · bake'li düşük modelde topoloji muafiyeti kalktı
- Ek (2026-10-30, D245): dörtgen kaynakta Q1 dörtgen ölçüsüyle (iç açı 30–150°, en/boy ≤ 4); gerçek üçgende 10° altı yok.
- Ek (aynı gün, D244): B2'ye "düz yüzde ince çerçeve halkası yok, sınırlar karşı kenara kadar sürer" ve "pah şeridi / silindir yanı §2b istisnasıyla sürer" eklendi.
- `docs/pipeline/MESH_STANDARDS.md` §5b: **B1** dörtgen kaynak, üçgenleme yalnız en sonda sabit köşegenle (kenar çevirmeyle sayı düzeltmek yok). **B2** D241'in düz bölge muafiyeti kalktı (D243): Q1–Q4 her yerde, ayrıntı inset ile yerinde, bisect ile gövde kesme ve poke kapak yok, mesh-director her turda tel kafes karesine de bakar. Neden: Ada ITM-05'in tel kafesinde şerit, yıldız ve üçgen yığını gördü; ölçümler muafiyet yüzünden geçiyordu.

## 1.11.0 — 2026-10-28 · Ada'nın oturumu · bake'li düşük model
- `docs/pipeline/MESH_STANDARDS.md` yeni **§5b** (B1–B4): bake'li düşük model (D240 pilotu) için üçgenleme, düz/eğri bölge ayrımı (D241), bake temizliği ve Unity import ayarları. Blender modülü değişmedi; bake betiği asset klasöründe (`bake_v6.py`). Shader `Panpoko/Goose Toon`'a isteğe bağlı normal map (`_NORMALMAP`, renk UV1, ayrıntı gölgesi, oyuk koyulaşması) ve Unity pipeline'a `BakedMaterial` eklendi (proje kodu, kit değil). Neden: Ada'nın high→low bake isteği.

## 1.10.0 — 2026-10-28 · Ada'nın oturumu · tek gövde kuralı
- `docs/pipeline/MESH_STANDARDS.md` (modül:asset-3d-blender): yeni **T10** (ZORUNLU) sabit ayrıntı gövdeye saplanmış ayrı parça olamaz, gövde yüzeyinden çıkarılır, ek yerleri bağlı; ayrı nesne yalnız hareketli parça; kısmi kapak yok, gizli yüz silmede "bütün köşeler içeride" ölçütü, boolean son çare. **T11** borularda burulma yok. **Q8** arka yüz ışın testi (ZORUNLU). **Q7** eki: her ek yeri listelenir, değişen parçaya değen ek yerleri yeniden taranır. **N1** eki: tek gövdede yüz gücü (Face Influence). T9 yalnız iskeletli karaktere kaldı. Neden: Ada ITM-05 tel kafesinde uyuşmayan düğümler gördü (D238).
- Blender modülü `soft_shade(face_influence=)`.

## 1.9.0 — 2026-10-28 · Ada'nın oturumu · sert prop istisnası
- `docs/pipeline/MESH_STANDARDS.md` §2b (modül:asset-3d-blender): iskeletsiz sert yüzeyli sabit proplarda düz pah/destek şeritleri, silindir yanları ve düz kapaklar Q1 ve Q3'ten muaf; yelpaze yasağı, Q5–Q7 aynen. Neden: Q1/Q3 organik yüzey (CHR_01) dersinden çıktı, radyoda kelimesi kelimesine uygulamak bütçeyi ~%50 aşıyordu (ITM-05 mesh-director tur 1, Ada kararı).

## 1.8.0 — 2026-10-28 · Ada'nın oturumu · onay noktalı asset döngüsü
- Yeni komut **`/asset [ID]`** (modül:asset-3d-blender): tek asset baştan sona; brief + taşıma kartı → ✋ kullanıcı onayı ve referansı (`Art/assets/<ID_Ad>/ref/`) → ilk tasarım → ✋ revizeler → temizlik/retopoloji/palet ↔ mesh-director döngüsü → art-director döngüsü → ✋ son hal → Unity'de hazır prefab ve gerçek karakterle deneme → ✋ bitti. Durumlar `todo → brief → brief_ok → design → design_ok → mesh_ok → art_ok → unity → checked → final`; her tur brief › `## Tur kaydı`'na. Neden: Ada'nın "adım adım geliştirmemiz gereken bir workflow" isteği (D233).
- `/brief`: taşıma kartı (slot, ağırlık, tutma noktası, taşınırken duruş, collider, düşme), Referans ve Tur kaydı bölümleri, yeni manifest sütunları, `same_as` satırına brief yazılmaz. `/blender-lane`: gölgeleme ART_RULES stiline bağlandı (yumuşak stilde bevel + `soft_shade`; decimate son çare), durumlar `mesh_ok`/`art_ok`. `/unity-lane`: prefab işlevine göre rafta (PROJECT.md §7), mesh Incoming'de kalır, elle ayar korunur, gerçek karakterle deneme, "sürükle-bırak hazır" ölçütü. asset-checker 9. kontrol (raf ve etiket). art-director: gölgeleme/kenar ve onaylı tasarıma sadakat maddeleri, ölçülebilir DÜZELT, GEÇTİ'ye kadar döngü. 3d-modeler: yumuşak stil, ilk tasarım modu. MESH_STANDARDS N1: yumuşak stil tarifi. CLAUDE.md §6, KOMUTLAR, REHBER, DOSYALAR, MODEL_PROFILI, modül dosyası güncellendi.

## 1.7.0 — 2026-10-28 · Ada'nın oturumu · Unity import araçları
- `.claude/skills/unity-lane/SKILL.md` (modül:asset-3d-blender): içe alma, prefab ve teknik kontrol adımları yeni araçlara bağlandı: `AssetImportPipeline` (kendiliğinden import), **Panpoko → Pipeline → Build Prefab From Selected Incoming Asset** (`PrefabBuilder`), **Validate Selected Asset Prefab** (`AssetValidator`, rapor `docs/qa/reports/<ID>.md`, sonra asset-checker). "Araçlar yoksa elle yap" satırı kalktı. Neden: J-261019 U3 bitti (Ada onayı).

## 1.6.0 — 2026-10-27 · Ada'nın oturumu · tel kafes kalitesi
- `docs/pipeline/MESH_STANDARDS.md` yeni §2b **Kenar kalitesi** (Q1–Q7): en küçük iç açı, köşe kümesi, kenar boyu tutarlılığı, yelpaze, kesim/renk sınırı hattının düzgünlüğü, birleşim bölgeleri ve **her turda zorunlu tel kafes incelemesi**. Neden: ilk opossum incelemesi sayısal eşiklerle GEÇTİ verdi ama tel kafeste kesim çizgileri boyunca kümeler ve yelpazeler görünüyordu (Ada).
- `mesh-director`: tel kafes kareleri olmadan GEÇTİ yok; `3d-modeler`: kesim/decimate sonrası gevşetme ve kendi tel kafes kontrolü.

## 1.5.0 — 2026-10-27 · Ada'nın oturumu · model yardımcıları
- Yeni yardımcılar (modül: asset-3d-blender): **3d-modeler** (Blender'da model yapar/düzeltir), **texture-artist** (UV, palet, doku, vertex rengi), **mesh-director** (yalnız okur; mesh, topoloji, poligon dağılımı, normal, UV, skin denetimi). Ortak standart: `docs/pipeline/MESH_STANDARDS.md` (kimlikli maddeler, ZORUNLU/ÖNERİ, rapor biçimi).
- `/blender-lane` 4. adım: önce mesh-director, GEÇTİ olmadan art-director'a ve export'a geçilmez. CLAUDE.md §6 yardımcı listesi, REHBER §2, KOMUTLAR §4, DOSYALAR, MODEL_PROFILI, modül dosyası güncellendi.

## 1.4.0 — 2026-10-20 · Ada'nın oturumu · test kapsamı
- `docs/engineering/DEFINITION_OF_DONE.md`: yeni **Test kapsamı** bölümü (D165). Her değişiklikten sonra yalnız dokunulan sistemin test sınıfları + bütün EditMode + sahne duman testi koşar; bütün PlayMode koşusu yalnız L işte, paylaşılan altyapıya dokunulduğunda ve dış build'den önce. Hızlı yol 3. adım ve L akışı 6. adım buna atıf yapar. Sistem → test sınıfı listesi ve paylaşılan altyapı oyuna özgüdür: PROJECT.md §5.

## 1.3.1 — 2026-10-20 · Hidodo'nun oturumu · modül durum satırları
- `modules/kayit.md`, `ui-figma.md`, `yerellestirme.md`: "Opossum'da" satırları güncellendi (kayıt altyapısı J-261010 16; TMP + Localization J-261010 14). Yalnız durum metni, davranış değişmedi.

## 1.3.0 — 2026-10-19 · Ada'nın oturumu · asset inceleme görselleri de metin
- Asset hattı inceleme görselleri (`Art/assets/<ID>/review/`) git'e girmez (`.gitignore`); `/blender-lane` ve `/unity-lane` art-director sonucunu `brief.md` › `## İnceleme`'ye metin olarak yazar; art-director görüntü yoksa bu notu okur. `.claude/rules/art-files.md` güncellendi.

## 1.2.0 — 2026-10-14 · Hidodo'nun oturumu · görsel kanıt metin olur
- His ve UI test kareleri git'e girmez: `/polish-pass` ve `/ui-lane` kareleri `Temp/Shots/`'ta tutar, kanıtı metin olarak (iş kartı, ticket, günlük) yazar; feel-director'ın metin çıktısı paylaşılan kanıttır. `.gitignore`: `/Art/review/` ve `/_ToDelete/Art/review/`. Asset hattı inceleme görselleri (`Art/assets/<ID>/review/`) değişmedi (D82 açık).

## 1.1.1 — 2026-10-11 · OUZ'un oturumu · günlük şablonu
- `/wrap-up` §2: yeni günlük kaydı şablon yorumunu kapatan `-->` satırının altına yazılır. "Şablonun hemen altına" cümlesi yorumun içine yazmaya yol açıyordu, kayıtlar markdown'da gizleniyordu. `templates/log.md` başlık satırına aynı ipucu eklendi.

## 1.1.0 — 2026-10-09 · Ada'nın oturumu · yönetmen
- **Yönetmen** (CLAUDE.md §2): ana oturum her isteği boylar (XS soru · S küçük ayar · M küçük özellik · L büyük iş) ve en hafif yolu seçer; ilk cevabın ilk satırı `Yol: …`. İş yolda büyürse durur ve karar kapısıyla sorar. Ayrı bir "üst agent" yok: yardımcılar soru soramaz ve her çağrıda belgeleri baştan okur.
- **Hızlı yol (M)** DEFINITION_OF_DONE'a eklendi: mini ticket sohbette → sandbox → derleme → test → insan oyun testi; yardımcı yalnız dokunulan yerde. "Yeni mekanik" artık kendiliğinden L değil: var olan sistemlerle, sözleşme değişmeden, tek oturumda biten mekanik M. `/mechanic` M boyunda önce hızlı yolu önerir.
- **Yeni komutlar:** `/director` (çok parçalı işi iş kartına böler ve takip eder · `durum`: bilgisayarlar arası "kim neyi bitirdi") ve `/kit-change` (sisteme kural, komut, yardımcı ya da izin eklerken yer seçimi, tekrar ve çelişki araması, sürüm, haber).
- **İş kartları** `docs/production/jobs/J-<YYMMDD>-<ad>.md` (proje katmanı). producer'ın planları ve A1 temizlik planı bu biçimde. `/setup-check` açık kartları, `/wrap-up` kendi adımının satırını gösterir ve günceller.
- **Audit herkesin:** `/audit` BOARD'da `Üzerinde: A0 audit` kilidiyle başlar; her oturumdan sonra push; başka bilgisayar AUDIT.md'deki işaretlerden devam eder. `/wrap-up` yarım işi "devralınabilir" notuyla bırakabilir.
- `/setup-check`: kit dosyaları değiştiyse "oturumu kapatıp yeniden aç" uyarısı.
- **Blender modülü** (modül: asset-3d-blender), Blender 5.2 LTS'te denendi ve düzeltildi: ayrılan hareketli parçalar artık gövdeye bağlanıp FBX'e giriyor (önceden dışarıda kalıyordu); sidecar üçgen sayısı parçaları da sayıyor ve `parts` listesi var; palet materyali `palette.json` atlasını gösteriyor; siluet render'ı siyah nesne + beyaz zemin (önceden ayırt edilemiyordu) ve sahne ayarlarını geri yüklüyor; yeni `assign_palette_group` (ayırmadan renk bölgesi); `normalize_scale` en uzun kenarı da ölçebiliyor; adımlar tekrar çalıştırılabilir (parçalar sayılır, soket çoğalmaz); sidecar'da `class` ve `target_axis`.
- `/promote`, UNITY_RULES ve TEAM: M işler için hazır olma ölçütü DoD'ye bağlandı. game-designer, gameplay-architect ve qa-tester açıklamaları yalnız L işte (QA: M'de dokunulan kesişimde) çağrılacak şekilde daraltıldı. `/audit`: kilit devralma sorusu, pull beklemesi.

## 1.0.0 — 2026-10-09 · Ada'nın oturumu · Opossum sisteminden çıkarıldı
- Opossum'un Claude sistemi **çekirdek + modül + proje** katmanlarına ayrıldı. Oyuna özgü her bilgi `docs/project/PROJECT.md`'ye taşındı (12 bölüm); çekirdek dosyalar oraya atıf yapar.
- **Karar kapısı** (CLAUDE.md §1): tanımsız ve önemli noktada AskUserQuestion ile 2–4 seçenekli soru, öneri ilk sırada, "Açık bırak" her zaman var. Subagent'lar `AÇIK SORULAR` döner. İlerleme izni / tasarım kararı / sözleşme değişikliği / haber ayrımı.
- **Temeller** (CLAUDE.md §5): yerelleştirmeye hazır UI, kültürden bağımsız veri (Türkçe "I"), girdi eylemleri, sürümlü ve atomik kayıt, erişilebilirlik tabanı. Ayrıntılar `csharp` ve `ui-code` kurallarında, UI_RULES §3 ve §7'de, FEEL_RULES §4'te.
- **Hazırlık listesi** `docs/production/READINESS.md` (R1–R19) + `LICENSES.csv` + DECISIONS D29–D39 + BOARD K1 fazı + AUDIT_QUESTIONS P bölümü.
- **Dengeli model profili:** her skill ve agent'ta `model` / `effort` (`MODEL_PROFILI.md`).
- **Güvenlik:** deny listesine `git -C`, `git -c`, `--git-dir`, `--work-tree` ve komut metninde `git … push/commit` kalıpları eklendi; çekirdek dosyalara yazmadan önce onay (`ask`); hook'lar `STUDIO_CLAUDE` ve `CLAUDECODE` değişkenlerini de tanır (`OPOSSUM_CLAUDE` eski kurulumlar için duruyor).
- **Kit belgeleri:** README, DOSYALAR, PROJE_FORMU, KURULUM, MODULLER (+ 15 modül), GUNCELLEME, MODEL_PROFILI, templates/.
- `gameplay-contracts` kuralındaki Opossum değişmezleri PROJECT.md §9'a taşındı (her oturumda yüklü); CONTRACTS §0 oraya işaret eder.
- Modeli değişen yardımcılar (dengeli profil): feel-director sonnet → opus · gameplay-architect inherit → opus · technical-artist sonnet → oturumdaki model.

## Planlanan
- PreToolUse hook: komut metninde git yazma kalıbı arayan ek koruma (Windows'ta Git Bash ve PowerShell farkı test edildikten sonra).
- Kit kendi reposuna taşınınca `/setup-check`'in iki tarafın `VERSION`'ını karşılaştırması.
