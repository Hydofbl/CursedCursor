# Docs/design — tasarım kaynakları

| Dosya | Ne | Asıl yazarı (değişince haber) |
|---|---|---|
| `PILLARS.md` | Anayasa: sütunlar, oyuncu hissi, sistemik ilkeler (her oturumda yüklenir). TASLAK | Oğuzhan Hüseyin Kayalı |
| `GAMEPLAY_RULES.md` | Davranış kuralları ve bugünkü geçici ayarlar | Oğuzhan Hüseyin Kayalı |
| `av-ve-kacis.md` | CC-005: dövüş, oda ve koşu döngüsü (D006–D008) | Oğuzhan Hüseyin Kayalı |
| `golge.md` · `golge.html` | CC-006: gölge, Kopyala, dosyayla taklidi durdurma (D009) · karşılaştırma panosu | Oğuzhan Hüseyin Kayalı · Yaren "Ada" Çetinkaya |
| `raporlar/` | Skill raporları (aşağıda). **Öneridir**; DECISIONS'a girmeden bağlamaz | Yaren "Ada" Çetinkaya |
| `<mekanik>.md` | Yeni ticket'lar (`Docs/engineering/TICKET_TEMPLATE.md`) | game-designer + işi yapanın onayı |

GDD, tasarım soru formu ve sanat kitabı yok.

## raporlar/
| Dosya | Konu | Not |
|---|---|---|
| `STYLE.md` | Çizim dili | Çizgili uzuvlu düşman tarifi oylamayla geçersiz (D011) |
| `vote_ad` · `vote_2d` · `vote_concept` · `vote_graphic` | Düşman stili oylaması | 4/4 → D011 |
| `palette.md` | Renk rolleri, bölüm oranları | → D013 |
| `virus_events.md` | Sahte işletim sistemi olayları | → D012, D015 |
| `feel_plan.md` | His planı ve ölçüler | Uygulaması sürüyor |
| `ui_overhaul.md` | Arayüz düzeltmeleri | Uygulaması sürüyor |
| `bs_ad` · `bs_2d` · `bs_concept` · `bs_graphic` · `bs_ui` | Alan başına ilk görüşler | `bs_ad` §7 köken notu → D018 |

Herkes güncelleyebilir; değiştiren `/wrap-up` commit'ine `Haber: <asıl yazar>` ekler.
Arama yaparken önce **design-ref** subagent'ını kullan. Belge yenilenirse eskisini silme, DECISIONS'a etkilenen kuralları yaz.
