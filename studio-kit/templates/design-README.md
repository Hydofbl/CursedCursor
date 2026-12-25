# docs/design — tasarım kaynakları

| Dosya | Ne | Asıl yazarı (değişince haber) |
|---|---|---|
| `PILLARS.md` | Anayasa: sütunlar, oyuncu hissi, sistemik ilkeler (her oturumda yüklenir) | <tasarımcı> |
| `GAMEPLAY_RULES.md` | Tasarımcı cevaplarından davranış kuralları | <tasarımcı> |
| `<GDD>.txt` / `.pdf` | Oyun tasarım dökümanı (txt = grep için) | <tasarımcı> |
| `DESIGN_QUESTIONS.md` | Kurulumda üretilen tasarım soru formu ve cevapları | <tasarımcı> |
| `<sanat kitabı>` | Palet, ölçek, asset listesi | <sanatçı> |
| `<mekanik>.md` | game-designer'ın ticket'ları (`docs/engineering/TICKET_TEMPLATE.md`) | game-designer + işi yapanın onayı |

Herkes güncelleyebilir; değiştiren `/wrap-up` commit'ine `Haber: <asıl yazar>` ekler.
Arama yaparken önce **design-ref** subagent'ını kullan. GDD güncellenirse yeni `.txt`'yi üret, eskisini silme (sürüm numarasıyla bırak), DECISIONS'a "GDD vX: etkilenen kurallar" satırı ekle.
