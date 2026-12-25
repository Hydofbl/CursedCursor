# MODÜLLER — katalog ve seçim

Modül = isteğe bağlı bir yetenek. Bazıları dosya getirir (skill, agent, kural, belge), bazıları yalnız kural, form sorusu, hazırlık satırı ve başlangıç kararı ekler.
Her modülün ayrıntısı `modules/<ad>.md`'dedir: ne zaman seçilir · getirdiği dosyalar · PROJECT.md'ye eklenenler · form soruları · hazırlık satırları · başlangıç kararları · dikkat edilecekler.
**Çekirdekle zaten gelenler** (modül değildir): his ve juice, yerelleştirmeye hazır UI, erişilebilirlik tabanı, kültür kuralları, karar kapısı.

## Katalog
| Modül | Ne zaman | Getirdiği | Opossum |
|---|---|---|---|
| `unity` | Motor Unity ise (kit v1'de tek seçenek) | sandbox, promote, perf-check, C# ve sahne kuralları, `.mcp.json` | açık |
| `asset-3d-blender` | 3B asset'ler Blender'da üretiliyor | `/brief`, `/blender-lane`, `/unity-lane`, asset-checker, art-files kuralı, ART_RULES, PIPELINE, TOOLS_SPEC, Blender modülü | açık |
| `ui-figma` | UI Figma'da tasarlanıyor | `/ui-lane` | açık |
| `blockout-probuilder` | Seviyeler elle blockout'la kuruluyor | BLOCKOUT.md, ProBuilder kararı | açık |
| `anlati` | Hikâye, diyalog, NPC metni, dünya bilgisi var | `docs/narrative/`, metin uzunluk ve ton kuralları | açık |
| `yerellestirme` | Birden fazla dil (şimdi ya da ileride) | Dil ekleme yordamı, Localization kurulumu, mağaza dil beyanı | açık (hazırlık) |
| `erisilebilirlik` | Tabanın ötesinde tam set (renk körlüğü, tek el, yazı boyutu aralığı…) | Tam liste, Steam beyanı | taban + demo listesi |
| `kayit` | İlerleme kaydı var | Kayıt standardı, göç, bulut, demo → tam oyun | açık |
| `steam` | Steam'de yayın | Steam Deck şartları, Steam Input, bulut, sayfa, Next Fest, AI beyanı | açık |
| `mobil` | iOS / Android | Dokunmatik, güvenli alan, performans, mağaza kimlikleri | kapalı (sonra) |
| `konsol` | Konsol | Platform katmanı, sertifikasyon, TV güvenli alanı | kapalı (belki) |
| `roblox` | Roblox'ta bir sürüm ya da yan ürün | Asset ve veri dışa aktarımı; kod taşınmaz | kapalı (D21) |
| `multiplayer` | Yerel ya da çevrimiçi çok oyunculu | Ağ modeli kararı, otorite, oyuncu başı girdi ve kamera | kapalı (D33) |
| `ai-assets` | AI ile görsel, 3B, ses ya da metin üretiliyor | Araç ve lisans kaydı, Steam AI beyanı | açık (D4, D5) |
| `live-ops` | Güncellemeler, etkinlik, analitik, uzaktan ayar | Rıza, KVKK/GDPR, telemetri ilkeleri | kapalı |

## Seçim ağacı (Claude formdan çıkarır, insan onaylar)
1. Motor Unity mi? → `unity`. Değilse kit v1 yetmez: yeni motor modülü gerekir (README "Bilinen boşluklar").
2. 3B mi? Asset'ler Blender'da mı? → `asset-3d-blender`. 2B ise asset belgeleri yeniden yazılır (modül yok).
3. UI Figma'da mı? → `ui-figma`.
4. Elle kurulan seviyeler var mı? → `blockout-probuilder`.
5. Metin, hikâye, diyalog var mı? → `anlati`.
6. Şimdi ya da ileride birden fazla dil? → `yerellestirme` (neredeyse her zaman evet).
7. İlerleme kaydı var mı? → `kayit`.
8. Platformlar: Steam → `steam` · mobil → `mobil` · konsol → `konsol` · Roblox → `roblox`.
9. Birden fazla oyuncu? → `multiplayer`.
10. AI ile içerik üretiliyor mu? → `ai-assets`.
11. Yayından sonra canlı güncelleme, analitik, etkinlik? → `live-ops`.
12. Erişilebilirlikte tabanın ötesine geçilecek mi? → `erisilebilirlik`.

## Uyumluluk ve dikkat
| Birlikte | Dikkat |
|---|---|
| `multiplayer` + `kayit` | Kim kaydeder (host, sunucu, her oyuncu)? Otorite modeli kayıttan önce karara bağlanır. |
| `multiplayer` + his (çekirdek) | Gecikmede juice ve öngörü (client-side prediction); his kayıtları ağ koşullarında da alınır. |
| `multiplayer` + `steam` | Remote Play Together yerel co-op'u ağ kodu olmadan çevrimiçi oynatır: önce bunu değerlendirin. |
| `mobil` + `ui-figma` | Dokunma hedefi ≥ 44 pt / 48 dp, çentik ve güvenli alan, dikey/yatay. |
| `mobil` + `asset-3d-blender` | Bütçeler en zayıf cihaza göre; doku sıkıştırma ASTC. |
| `konsol` + `steam` | Platform kodu tek katmanda (`IPlatformServices` gibi); başarım ve kayıt soyut. |
| `roblox` + `unity` | Kod, sahne, prefab, shader taşınmaz; taşınan asset (FBX), palet, ses, veri (JSON) ve belgeler. Asset'te `roblox_ok`. |
| `ai-assets` + `steam` | İçerik Anketi'nde AI beyanı; lisans kaydında araç, plan, tarih. |
| `yerellestirme` + `anlati` | Her satır anahtar + bağlam notu + uzunluk sınırı; cümle parçalanmaz. |
| `yerellestirme` + `ui-figma` | Figma çerçeveleri en uzun dile göre; pseudo-locale testi. |
| `live-ops` + `kayit` | Sunucu tarafı veri, sürüm uyumu ve geri alma. |
| `blockout-probuilder` + `asset-3d-blender` | Aynı ölçü dosyası (`metrics.json`); blockout ölçüsü asset ölçüsünü belirler. |

## Modül eklemek ya da çıkarmak (oyun ortasında)
1. `modules/<ad>.md`'yi oku; getirdiği dosyaları DOSYALAR.md'den bul.
2. Kararı karar kapısıyla al, DECISIONS'a yaz; PROJECT.md §12'yi güncelle.
3. Dosyaları kopyala (çıkarırken: `_ToDelete/`'e taşı, silme yok); hazırlık satırlarını READINESS'a ekle.
4. Commit'e `Haber: herkes`.

## Yeni modül yazmak
`modules/<ad>.md`'yi diğerleriyle aynı başlıklarla yaz; getirdiği dosyaları DOSYALAR.md'ye `modül:<ad>` olarak ekle; bu tabloya satır ekle; CHANGELOG'a "MINOR" satırı.
