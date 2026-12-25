---
paths:
  - "Assets/_Project/Scripts/Runtime/UI/**"
  - "Assets/_Project/Prefabs/UI/**"
---

# UI kodu ve prefab'ları

Kurallar: `docs/pipeline/UI_RULES.md`. UI kiti ve prefab yolu: `docs/project/PROJECT.md` §7. Burada en sık unutulanlar:
- Yeni öğe projenin UI kiti bileşeniyle kurulur; tek seferlik kopya bileşen yok.
- **Responsive:** sabit piksel konumu yok, anchor + layout grubu; Canvas Scaler ve test çözünürlükleri UI_RULES §2; güvenli alan.
- El cihazında (ör. Steam Deck 1280×800) en küçük yazı UI_RULES'taki sınırın altında olmaz.
- Bütün menüler yalnız gamepad ile gezilebilir; ikonlar son kullanılan cihaza göre değişir; tuş adı bağlamadan okunur.
- **Yerelleştirmeye hazır** (UI_RULES §3):
  - Görünen her metin anahtardan gelir; koda, prefab'a sabit yazılmış ya da görsele gömülü metin yok.
  - Metin kutusu uzamaya dayanır: kısa etiket 2–3 kat, uzun metin ~1,3 kat. Buton ve panel içeriğe göre büyür (layout + content size fitter) ya da sarar; auto-size yalnız alt-üst sınırla; "…" son çare.
  - Cümle parçaları birleştirilmez; değişkenli metin tek anahtar + yer tutucu; sayı varsa çoğul biçimi.
  - Font yedek zinciri Türkçe karakterleri (ğ ş ı İ) ve eklenecek dillerin yazı sistemini kapsar; yalnız ASCII içeren statik font atlası oyuncu metninde kullanılmaz.
  - Dil oyun içinde değişebilir: metin her açılışta değil, dil değişince de yenilenir.
- Duraklatmada animasyon `unscaledDeltaTime`; hareket lineer değil (FEEL_RULES).
- Önce sor: bu bilgi dünyada (HUD'suz) anlatılabilir mi?
