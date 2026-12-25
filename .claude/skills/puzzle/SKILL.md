---
name: puzzle
description: Mevcut sistemleri birleştirerek bir bulmaca, senaryo ya da karşılaşma kurar (projenin bulmaca aileleri, bölge ve tutorial adımları; PROJECT.md §9). Argüman olarak bulmaca kimliği ya da tasarım bölümü alır (örn. /puzzle P-03). Yeni kod yazmaz; eksik mekanik varsa boyuna göre hızlı yolu (M) ya da /mechanic'i (L) önerir. Tasarlanmış çözüm, sistemik alternatif, komik başarısızlık ve soft-lock kontrolü ister.
argument-hint: "<bulmaca id | tasarım bölümü>"
effort: medium
---

# /puzzle <id> — sistemik bulmaca

**Kural:** bulmaca yeni kod yazmaz, mevcut parçaları birleştirir (`feature_manifest.csv`'de `done`/`tested` sistemler ve CONTRACTS'taki davranışlar).
Gereken bir parça yoksa dur: eksik mekaniği boyuna göre öner, küçükse hızlı yol (M), büyükse `/mechanic` (L) (PILLARS: tek seferlik scriptli çözüm yok).
Projeye özgü kurallar (bulmaca aileleri, seviye güvenliği, komik başarısızlık hedefi, okunurluk): `docs/project/PROJECT.md` §9.

1. **Tasarım:** **level-designer** subagent'ı `docs/design/puzzle_<id>.md` yazar: aile, öğrettiği ya da sınadığı mekanik, tasarlanmış çözüm, en az bir sistemik alternatif, komik başarısızlık, okunurluk (uzaktan izlenebilirlik, kritik kare), güvenlik (giriş sayısı, kurtarma yolu, kovalama sınırı). Döndüğü `AÇIK SORULAR`'ı AskUserQuestion ile sor.
2. **Onay:** kullanıcı tasarımı onaylar; commit'e tasarımın haber adresine `Haber:` (PROJECT.md §10).
3. **Bağımlılık kontrolü:** kullanılan her sistemin feature_manifest satırı `done` ya da en az `tested` mi? Değilse dur.
4. **Kurulum:** önce **kendi sandbox sahnende** graybox + prefab'larla kur (ölçü metrikleri PROJECT.md §7; blockout `docs/pipeline/BLOCKOUT.md`). Eksik asset varsa manifest ID'siyle `PH_<ID>` kutu koy.
5. **Test:** qa-tester ile tasarlanmış çözüm + alternatifler + "tasarlanmamış ama mantıklı çözüm" denemeleri. Görev koşulu sonuca mı bakıyor?
6. **His:** `/polish-pass` (NPC tepkileri, kamera kuralları, komik başarısızlık animasyonları).
7. **İnsan oyun testi:** ilk denemede komik aksilik oranı hedefe yakın mı? Oyuncu kayboluyor mu? (PROJECT.md §9)
8. **Taşıma:** `/promote` ile hedef sahneye (sahneyi BOARD'da tutarak). Günlük + `/wrap-up`.
