# Modül: yerellestirme (yerelleştirme)

**Ne zaman:** şimdi ya da ileride birden fazla dil. Neredeyse her oyunda açılır.

**Çekirdekle zaten gelenler:** anahtarlı metin, uzama payı, font yedek zinciri, kültürden bağımsız veri, pseudo-locale testi (CLAUDE.md §5, UI_RULES §3, `csharp` kuralı).

**Bu modül ekler:** Unity Localization paketinin kurulumu (String Table, Smart String, Pseudo-Locale) · dil ekleme yordamı · çeviri akışı · mağaza dil beyanı.

**PROJECT.md:** §1 diller (ilk sürüm, sonra) · §2 Localization paketi.

**Form:** B → yerellestirme (diller, çevirmen, CJK ya da sağdan sola dil, seslendirme dilleri).

**Hazırlık:** R6 · R7 · R11 (test 4: her anahtar her dilde dolu).

**Başlangıç kararları:** yerelleştirme altyapısı (TMP + Localization) · dil listesi ve kapsamı (arayüz / altyazı / ses) · çeviri kaynağı (ekip, ajans, topluluk).

**Yeni dil ekleme yordamı ("oyuna X dilini ekle")**
1. Karar: dil ve kapsam DECISIONS'a.
2. Localization Settings'e Locale ekle.
3. String Table'ları dışa aktar (CSV ya da XLIFF), bağlam notları ve uzunluk sınırlarıyla çevirmene ver; dönünce içe aktar.
4. Eksik anahtar testi (R11 test 4) yeşil.
5. Font: dilin yazı sistemi yedek zincirde mi (CJK için OFL lisanslı Noto Sans CJK gibi); lisans kaydı.
6. UI turu: pseudo-locale + yeni dil açıkken bütün ekranlar, UI_RULES §2 çözünürlüklerinde (`/ui-lane` 3. adım).
7. Tarih, sayı, saat biçimi yeni dilde doğru.
8. Steam'de dil beyanı (Arayüz / Altyazı / Tam ses) ve mağaza sayfası çevirisi.

**Dikkat:** sağdan sola diller (Arapça, İbranice) uGUI/TMP'de harf birleştirme gerektirir; ek araç (ör. RTLTMPro) ve aynalı düzen ister. Kapsam dışıdır; eklenecekse karar kapısından geçer.

**Opossum'da:** hazırlık. Demo EN + TR, altyapı kuruldu (Localization 1.5.13, String Table `UI`; D10, D137–D140); lansman önerisi 9 dil (GDD §26).
