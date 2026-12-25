# GÜNCELLEME — kiti iyileştirmek ve başka oyuna taşımak

## 1. Sürüm numarası (`VERSION`)
`BÜYÜK.KÜÇÜK.YAMA` — ör. 1.2.0
- **YAMA** (1.0.0 → 1.0.1): yazım, açıklama, örnek düzeltmesi. Davranış değişmez.
- **KÜÇÜK** (1.0.x → 1.1.0): yeni skill, agent, kural, modül ya da kurala ek. Eski oyunlar güncellemeden de çalışır.
- **BÜYÜK** (1.x → 2.0.0): PROJECT.md bölüm numaraları ya da katman yapısı değişir, bir komut kaldırılır ya da adı değişir. Her oyunda PROJECT.md'nin de güncellenmesi gerekir; CHANGELOG'a "göç notu" yazılır.

## 2. İyileştirme nerede yapılır
- Kit **`Panpoko-Game-Template`** reposunda yaşar. Bir oyunda çalışırken kitte bir eksik ya da hata bulunursa düzeltme önce bu repoda yapılır (bu repoda açılmış oturumda ya da oyunun oturumuna `/add-dir <şablon yolu>` eklenerek), sonra oyunlara §3 ile dağıtılır. Oyunda acilen yapılan düzeltme aynı gün bu repoya da taşınır. Claude bunu `/kit-change` yordamıyla yapar (yer seçimi, tekrar ve çelişki araması, önce gösterme).
- Her çekirdek değişikliği: `CHANGELOG.md`'ye satır (tarih, sürüm, kim, ne) · gerekiyorsa `VERSION` artırılır · commit'e `Haber: herkes` · çekirdekte oyuna özgü bilgi kalmadığı kontrol edilir (çekirdek hijyeni).
- Oyuna özgü bir şey çekirdeğe yazılmak isteniyorsa yeri PROJECT.md'dir; çekirdek ona "PROJECT.md §N" diye atıf yapar. Yeni bir PROJECT.md bölümü gerekiyorsa sona yeni numarayla eklenir (KÜÇÜK); var olan numaralar değişmez.

## 3. Kit güncellemesini başka bir oyuna taşımak (Claude için yordam)
Hedef oyunun reposunda açılmış oturum uygular; kaynak, kitin güncel hâli (`Panpoko-Game-Template` reposu, **Pull origin** yapılmış).
1. **Oku:** iki taraftaki `studio-kit/VERSION` ve `CHANGELOG.md`; aradaki sürümlerin satırları ve göç notları.
2. **Karşılaştır:** `DOSYALAR.md`'deki çekirdek satırları ve hedefte açık olan modüllerin dosyaları için kaynak ↔ hedef farkı (`git diff --no-index` ya da dosya karşılaştırması).
3. **Kuru çalıştırma:** tablo: dosya · değişiklik türü (yeni / değişti / hedefte yerel değişiklik var) · ne yapılacak. Hedefte yerel değişiklik varsa iki tarafı göster ve karar kapısıyla sor: kitinki / hedefinki / elle birleştir.
4. **Yedek:** üzerine yazılacak her hedef dosyayı `_KitBackup/<YYYYMMDD-HHMM>/<aynı yol>` altına kopyala (bu klasör gitignore'a eklenir; silme yok).
5. **Uygula:** yalnız onaylanan çekirdek ve modül dosyaları. **Proje dosyalarına dokunma** (PROJECT.md, tasarım, kararlar, BOARD, günlükler). Göç notu PROJECT.md'de değişiklik istiyorsa onu ayrı bir adım olarak göster ve sor.
6. `VERSION`'ı güncelle, hedefin CHANGELOG'una "kit <eski> → <yeni> alındı" satırı yaz.
7. **Doğrula:** `/setup-check`, çekirdek hijyeni, kısa duman testi (sandbox'a küp).
8. Commit metni (`Haber: herkes`); commit ve push'u insan atar.

**Geri almak:** `_KitBackup/<tarih>/` altındaki dosyaları aynı yollara geri kopyala, `VERSION`'ı eski değere getir.
**Uzak oturum notu:** bilgisayara köprüyle bağlanan bulut oturumu `.claude/` klasörüne yazamaz; değişen `.claude` dosyalarını hazır bir klasöre koyar, insan Windows Gezgini'yle kopyalar (**Replace the files in the destination**).

## 4. Proje dosyalarını korumak
- Kit güncellemesi proje katmanını asla toplu değiştirmez. PROJECT.md'ye yeni bölüm gerekiyorsa yalnız o bölüm eklenir, kullanıcı onaylar.
- `çekirdek-uyarla` dosyalarda (FEEL_RULES, UI_RULES, PERF_RULES…) yalnız çekirdek bölümler güncellenir; projeye göre yazılmış bölümler (DOSYALAR.md "Uyarla" sütunu) korunur.

## 5. Kitin kendi reposu (yapıldı: 2026-12-15, kit 1.21.0)
1. Repo: `Panpoko-Game-Template` (özel). İçine: DOSYALAR.md'deki çekirdek ve modül dosyaları + `studio-kit/`. Proje dosyası yok.
2. Her oyun kitin bir **kopyasını** taşır; iyileştirme önce kit reposunda yapılır, oyunlara §3 yordamıyla dağıtılır.
3. Plugin seçeneği o zaman değerlendirilir: skill, agent ve hook'lar plugin'den gelebilir, ama `CLAUDE.md` ve `rules/` yine kopyayla gelir; komutlar `/kit:komut` diye adlanır; özel repo için herkesin git kimlik bilgisi gerekir.

## 6. Kit öncesi bir kurulumdan göç
Hedefte `CLAUDE.md` ya da `.claude/` var ama `studio-kit/VERSION` yok: sistem kitten önce kurulmuştur (Opossum'un 1.0.0'dan önceki hâli gibi).
1. Bütün mevcut `CLAUDE.md`, `.claude/`, `.githooks/` dosyalarını `_KitBackup/<tarih>/` altına kopyala.
2. Eski `CLAUDE.md` ve `.claude/` dosyalarındaki oyuna özgü her bilgiyi (sahne, sınıf, yol, kişi, test komutu, kaynak atıfları) `templates/PROJECT.md`'nin bölümlerine taşı → `docs/project/PROJECT.md`. Hiçbir bilgi kaybolmamalı: eski dosyalarla yeni PROJECT.md'yi satır satır karşılaştır.
3. Eski sistemde olup kitte olmayan kurallar varsa: oyuna özgüyse PROJECT.md'ye ya da proje belgelerine; her oyuna yararlıysa kite önerilir (CHANGELOG, KÜÇÜK sürüm).
4. Çekirdeği ve seçilen modülleri `KURULUM.md` §4–§5 gibi kopyala (kuru çalıştırma ve onayla); proje belgelerine dokunma, yalnız eksik olanları şablondan üret.
5. Doğrula (`KURULUM.md` §8) ve davranışın değişmediğini kontrol et: eski ve yeni sistemde aynı komut aynı adımları yapıyor mu?
