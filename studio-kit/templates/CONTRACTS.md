# CONTRACTS — sistemler arası sözleşmeler

> **Durum: TASLAK.** Tasarım kuralları kaynaklı satırlarda kesindir; teknik biçim (sınıf ve olay adları) ilk büyük incelemeden (`/audit` ya da gameplay-architect) sonra kesinleşir.
> Bir sözleşmeyi değiştirmek **gameplay-architect incelemesi** ister; değiştiren CONTRACTS'ı aynı işte günceller, commit'e kodun haber adresine `Haber:` yazar (PROJECT.md §10).
> "OPEN" hücreler tahminle doldurulmaz: karar kapısıyla sorulur, cevap yoksa DECISIONS'a.

## 0. Değişmezler
Her zaman geçerli değişmezlerin özeti `docs/project/PROJECT.md` §9'dadır (her oturumda yüklenir). Bu dosyada bir değişmezi etkileyen kural değişirse PROJECT.md §9 da aynı işte güncellenir.

## 1. Oyuncu durum uyumluluk matrisi
| Durum ↓ / Eylem → | <eylem> | <eylem> | … |
|---|---|---|---|
| **<durum>** | ✔ / ✘ / OPEN (kaynak) | | |

## 2. Etkileşim hedefleme
## 3. Nesne / eşya kuralları
## 4. Olaylar (gürültü, algı, tetikler)
## 5. NPC / aktörler
## 6. Başarısızlık ve kurtarma
## 7. Görevler ve hedefler
## 8. Kaynaklar arası çelişkiler (karar bekliyor)
| # | Çelişki | Geçici kural |
|---|---|---|

## 9. Kesişim test tohumları (qa-tester bunları senaryo olarak koşar)
<sistem × sistem listesi>
