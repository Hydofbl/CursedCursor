# Modül: asset-3d-blender

**Ne zaman:** 3B asset'ler Blender'da (elle ya da AI destekli) üretilip Unity'ye giriyor.

**Getirdiği:** `/asset` (onay noktalı tam döngü), `/brief`, `/blender-lane`, `/unity-lane` · asset-checker · 3d-modeler · texture-artist · mesh-director (`docs/pipeline/MESH_STANDARDS.md`; Blender modeli onun GEÇTİ'si olmadan art-director'a ve export'a geçmez) · kural `art-files` · `docs/pipeline/ART_RULES.md`, `MODELING_GUIDE.md`, `ART_CRITIQUE.md`, `ASSET_LESSONS.md`, `PIPELINE.md`, `TOOLS_SPEC.md` (+ UNITY_RULES'taki bileşen eşlemesi) · `Pipeline/blender/<oyun>_pipeline.py` + README · `Pipeline/config/palette.json`, `metrics.json` · `Art/README.md` · `asset_manifest.csv`.

**PROJECT.md:** §7 (BLENDER_ROOT, Blender modülünün adı, palet ve ölçü dosyaları, adlandırma biçimi, Incoming/prefab yolları, stil kaynakları, stil çapası) · §8 (sanat kitabı, referans panosu).

**Form:** B → asset-3d-blender (oyuncu ölçüleri, palet, üçgen sınıfları, adlandırma, Blender kaynaklarının yedeği).

**Hazırlık:** R2 (LFS kararı + `.blend` 3-2-1 yedek) · R5 (lisans kaydı) · R13 (bütçeler).

**Başlangıç kararları:** palet materyalinin shader'ı · LFS · AI araçları (`ai-assets` ile) · sanat kitabı etiketi → Unity bileşeni eşlemesi · stil çapasının (altın asset'ler) seçimi.

**Kurallar:**
- Kaynak `.blend` dosyaları repo dışında (`BLENDER_ROOT`) ve yedekli; repoda brief, inceleme görüntüleri ve export.
- Tek palet materyali + atlas; collider yalnız Box/Capsule; her FBX'in yanında sidecar.
- Adlandırma tek biçim; ölçü, renk ve bütçe tahmin edilmez, dosyadan okunur.
- Stil çapası (altın asset'ler + stil kartı) GEÇTİ almadan toplu asset üretimi yok.
- Blender MCP Python kodunu korumasız çalıştırır: önemli `.blend`'in kopyası dururken çalış.

**Dikkat:** Blender hattı Blender MCP'si kurulu bilgisayarda çalışır. `metrics.json` `measured:false` iken "önce ölç".

**Opossum'da:** açık. Blender MCP Ada'nın bilgisayarında; modül `opossum_pipeline.py`; ITM_05 uçtan uca örnek (BOARD X1).
