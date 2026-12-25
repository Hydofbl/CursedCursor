# TICKET ŞABLONU — mekanik / özellik

> game-designer bu şablonla `docs/design/<mekanik-adi>.md` yazar. "Tırmanma yap" gibi tek cümlelik istek yerine
> bu şablon doldurulur; böylece Claude "çalışıyor gibi görünen script" değil, gerçek bir üretim özelliği yazar.
> Her satırın kaynağı olsun (`docs/project/PROJECT.md` §8'deki kısaltmalarla, ör. GDD §x). Kaynak yoksa satıra **OPEN** yaz; karar kapısıyla sorulacaklar "Açık sorular" bölümüne (CLAUDE.md §1).

```
# FEATURE: <ad>                         feature_manifest id: F-xxx
Durum: spec | approved (<onaylayan>, tarih) | …

## Oyuncu fantezisi
<1-2 cümle: oyuncu ne yapıyor, ne hissediyor>  (PILLARS'tan hangi sütuna hizmet ediyor?)

## Kaynaklar
<tasarım kaynakları, PROJECT.md §8 kısaltmalarıyla> · DECISIONS D…

## Girdi
<tuşlar ve gamepad karşılığı; bağlam (etkileşim önceliği?)>

## Giriş koşulları
- <örn. oyuncu menzilde · hedef yüzey uygun · başka bir eylemin ortasında değil>

## Çıkış koşulları
- <örn. hedefe ulaştı · oyuncu bıraktı · yasak eylem → kısa "olmuyor" geri bildirimi>

## Durum etkileşimleri (CONTRACTS §1 matrisi)
- Hangi hücreler okunuyor / değişiyor? Yeni hücre gerekiyorsa → architect incelemesi + DECISIONS + tasarımın haber adresine `Haber:` (PROJECT.md §10).

## Dünyaya etkisi
- Gürültü ya da sinyal · yayılan olaylar (ör. NoiseEmitted, ItemDropped) · NPC / sistem tepkisi

## Başarısızlık ve kenar durumları
- Komik başarısızlık: <hangi animasyon>
- Soft-lock riski ve kurtarma yolu
- Spam / çok hızlı girdi · geçiş sırasında girdi

## His (FEEL_RULES)
- Anticipation / follow-through / squash · kamera tepkisi (şiddet ayarına bağlı) · juice (efekt sistemi, PROJECT.md §6) · ses

## Metin (yerelleştirmeye hazır — UI_RULES §3)
| Anahtar | İlk dildeki metin | Bağlam notu (kim, nerede) | En fazla karakter |

## Ayar değerleri (başlangıç — playtest'le değişir)
| Alan | Tuning dosyası | Değer | Gerekçe |

## Kabul kriterleri (QA bunları test eder)
- [ ] …
- [ ] Kesişimler: <CONTRACTS §9'dan ilgili satırlar>

## Açık sorular (karar kapısı)
- <soru> — seçenekler: A (Önerilen) / B / Açık bırak — cevap ve tarih: …

## Uygulama notları (architect)
- Dosyalar / sistem sınırı / yeni bileşen / test planı
```
