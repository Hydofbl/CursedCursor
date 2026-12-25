---
name: perf-check
description: Performans ölçümü ve bütçe kontrolü. Temsilî bir sahnede (en kalabalık kare) kare süresi, batch, üçgen, GC ayırma, fizik ve script maliyetini ölçer, PERF_RULES bütçeleriyle kıyaslar, kod ve görüntü tarafındaki nedenleri bulur, rapor yazar. Her büyük mekanikten ve bölgeden sonra ve her demo build'inden önce çalıştır.
model: sonnet
effort: medium
---

# /perf-check — performans

Bütçeler: `docs/engineering/PERF_RULES.md`. Hedef donanım ve ölçüm makinesi notu: `docs/project/PROJECT.md` §11. Kod değiştirmez; rapor ve öneri yazar.

1. **Ölçüm yeri:** en kalabalık kare (en çok NPC, partikül, asset). Sandbox'ta ya da hedef sahnede; oyun modunda.
2. **Ölç:** MCP for Unity (`manage_profiler`, ekran görüntüsü) ya da unity CLI (`eval` ile `Time.unscaledDeltaTime` ortalaması, `UnityStats`, GC sayaçları) ·
   en az 30 sn örnek · kare süresi (ort. / %95) · batch ve SetPass · görünen üçgen · GC ayırma / kare · aktif rigidbody · script en pahalı 5.
3. **Bağlam:** bu makine minimum donanım mı? Değilse (PROJECT.md §11) sonucu "üst sınır tahmini" diye işaretle; minimum donanımda ya da hedef el cihazında tekrar ölçülmeli.
4. **Neden bul:**
   - Görüntü tarafı → **technical-artist** (batch kırılması, overdraw, ışık ve gölge, partikül, materyal sayısı).
   - Kod tarafı → **gameplay-architect** (Update'te allocation, `Find*`, her kare tarama, havuzsuz instantiate).
5. **Rapor:** `docs/qa/reports/perf_<YYYY-AA-GG>.md` — ölçümler, bütçe karşılaştırma tablosu (✅/❌), nedenler, öncelikli öneriler.
6. **Bütçe aşımı:** BOARD'daki yayın fazına (R) ve ilgili satıra **engel** olarak yaz. PROJECT.md §9'da "performans sorunu varken demo gösterilmez" gibi bir kural varsa demo build'i bu çözülmeden yapılmaz.
