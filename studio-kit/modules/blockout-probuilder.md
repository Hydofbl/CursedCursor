# Modül: blockout-probuilder

**Ne zaman:** seviyeler elle, gri kutularla (graybox) taslaklanıyor.

**Getirdiği:** `docs/pipeline/BLOCKOUT.md` (ProBuilder ile elle blockout rehberi) · Unity paketi `com.unity.probuilder` (paket eklemek ekip kararı).

**PROJECT.md:** §4 (bölge sahnelerinin yolu) · §9 (seviye kuralları: giriş sayısı, mesafe, kaybolma, kurtarma).

**Form:** B → blockout-probuilder.

**Hazırlık:** R13 (bütçeler, dolaylı).

**Başlangıç kararları:** ProBuilder paketi · graybox'ta collider türü · sahne stratejisi (koddan üretilen sahne mi, elle kurulan bölge sahneleri mi).

**Kurallar:**
- Blockout sandbox'ta ya da elle kurulan bölge sahnesinde yapılır; koddan üretilen sahnede değil (yeniden üretimde kaybolur).
- Ölçüler ölçü dosyasından (`metrics.json`); level-designer blockout'u PROJECT.md §9 kurallarına göre kontrol eder.
- Graybox geçicidir; son görünüm asset hattından gelir.

**Dikkat:** ProBuilder script'leri build'de sökülür, mesh kalır (`stripProBuilderScriptsOnBuild`). Elle **New Shape** ile yapılan şekle MeshCollider gelir; MCP aracıyla üretilen şekle gelmeyebilir (Opossum'da gözlendi).

**Opossum'da:** açık (D27). Rehber BLOCKOUT.md; ilk blockout'u yapan collider kararını verir.
