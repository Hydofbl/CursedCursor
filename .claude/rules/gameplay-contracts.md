---
paths:
  - "Assets/_Project/Scripts/Runtime/**/*.cs"
---

# Oynanış kodu — sözleşmeler

Bu dosyalara dokunurken davranış kaynakları PROJECT.md §8'deki doğruluk sırasıyla okunur: önce `docs/production/DECISIONS.md`, sonra
`docs/design/GAMEPLAY_RULES.md`, sonra `docs/engineering/CONTRACTS.md`, sonra GDD.

- **Her zaman geçerli değişmezler** PROJECT.md §9'dadır (her oturumda yüklü). Dokunduğun sistemin CONTRACTS bölümünü oku; değişiklik bir değişmezi etkiliyorsa dur ve gameplay-architect'e danış.
- Oyuncu durumları CONTRACTS §1 matrisine uyar. **OPEN hücreyi tahminle doldurma:** karar kapısıyla sor (CLAUDE.md §1).
- **Soft-lock yok:** her yeni sistemin bir kurtarma yolu olur.
- Görev tamamlama **dünya durumuna** bakar, oyuncunun izlediği adımlara değil.
- Görünür hareket yay ya da `AnimationCurve` ile; oyun mantığı yalnız animasyon olayına bağlanmaz (zaman aşımı yedeği olur).
- Yeni mekanik ekleme isteği tasarım kaynaklarında yoksa → uygulama; karar kapısıyla sor, cevap yoksa DECISIONS'a OPEN yaz.
- Sözleşme değişirse CONTRACTS aynı işte güncellenir; commit'e kodun haber adresine `Haber:` (PROJECT.md §10).
