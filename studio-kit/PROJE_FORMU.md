# PROJE FORMU — yeni oyun için bizden istenenler

> **Kim doldurur:** ekip (tercihen tasarımcı + yapımcı birlikte). **Nereye:** bu dosyanın kopyası yeni oyunun reposunda `docs/project/FORM.md`.
> Bilmediğin yeri boş bırak ya da "bilmiyoruz" yaz: Claude kurulumda bunları seçenekli soru olarak sorar, cevap yoksa karar listesine **açık** diye yazar. Tahmin etmez.
> Her sorunun altındaki "Opossum" satırı örnektir; aynısını yazmak zorunda değilsin.
> Sıra önemli: **A bölümü kurulumdan önce** gerekir; B bölümü yalnız ilgili modül seçilirse; C bölümü belgelerin listesidir.

## A. Kritik sorular (kurulumdan önce)
1. **Oyunun çalışma adı, stüdyo, repo adı**
   Opossum: Opossum · Panpoko Games · Panpoko-Opossum-Game-V2
2. **Tek cümlede oyun:** tür + oyuncunun fantezisi. Referans oyunlar (1–3) ve onlardan neyi aldığımız.
   Opossum: 3B izometrik yaramaz hayvan sandbox'ı; Untitled Goose Game'in karakter hissi, bir opossumla.
3. **Oyuncu ne hissetmeli?** Üç kelime + "hissi şuna benzesin" referansı.
   Opossum: merak, heyecan, eğlence · "kaz gibi hissettirsin".
4. **İlk hedef ve kapsam:** prototip / vertical slice / demo / tam oyun · hedef oynama süresi · tarih hedefi (varsa).
   Opossum: demo = tutorial + bir bölge, ~30 dk.
5. **Platformlar ve sıra:** PC (Steam), Steam Deck, mobil, konsol, web, Roblox…
   Opossum: önce Steam Windows + Deck; sonra mobil; belki konsol.
6. **Girdi:** klavye-fare, gamepad, dokunmatik, başka.
   Opossum: klavye-fare + gamepad.
7. **Oyuncu sayısı ve ağ:** tek oyunculu / yerel co-op / çevrimiçi co-op / rekabetçi · çapraz platform?
   Opossum: tek oyunculu; çevrimiçi yok; yerel co-op açık soru.
8. **Motor, sürüm, render:** (kit v1 Unity içindir) Unity sürümü (LTS önerilir), URP/HDRP, hedef kalite.
   Opossum: Unity 6000.3 LTS, URP.
9. **Görsel yön:** 2B / 3B · kamera (izometrik, üçüncü şahıs, yandan…) · stil (low-poly, pastel…) · asset nasıl üretilecek (Blender'da elle, AI, satın alma, karışık).
   Opossum: 3B low-poly, düz pastel, çok soluk gölge; Blender (elle + AI destekli).
10. **UI:** tasarım aracı (Figma?) · HUD yaklaşımı (az HUD, diegetic…).
    Opossum: Figma; olabildiğince HUD'suz.
11. **Diller:** ilk sürümde hangileri, sonra hangileri · seslendirme var mı.
    Opossum: demo EN + TR; lansmanda 9 dil önerisi; seslendirme yok (anlamsız sesler).
12. **Kayıt:** ne kaydedilir (ilerleme, ayarlar, dünya durumu) · bulut kayıt.
    Opossum: dekorasyon listesi + görev ilerlemesi; kapsam açık karar.
13. **Ekip:** kişiler, roller (uzmanlık), kim neye haber adresi · kimde hangi araç (Unity erişimi: MCP for Unity / unity CLI; Blender MCP; Figma MCP).
    Opossum: Ada (art, UI, üretim; Blender + Figma) · OUZ (game design) · Hidodo (kod; unity CLI).
14. **Mevcut kod ya da prototip var mı?** Varsa nerede, kim yazdı. (Varsa kurulumdan sonra `/audit` yapılır.)
    Opossum: evet, builder ile üretilen tek sahnelik prototip.
15. **Kaynak belgeler hazır mı?** (C bölümündeki liste) Hangisi var, hangisi yok.
16. **Ticari ve yayın:** mağaza(lar), iş modeli (premium / F2P / DLC), hedef yaş, analitik niyeti, yayın hedefi (ör. Next Fest).
    Opossum: Steam, premium; yaş ve analitik açık; Next Fest hedefi açık.
17. **Hukuk ve kimlik:** oyunu yayımlayacak tüzel kişi · katkıcılardan IP devri yapıldı mı · oyun adı için marka taraması yapıldı mı · Unity Company/Product adı ne olacak.
    Opossum: hepsi açık karar (D29–D31).

## B. Modül soruları (yalnız ilgili modül seçilirse)
- **asset-3d-blender:** oyuncu karakterinin boyu ve temel ölçüler (zıplama, tırmanma yüksekliği…) · palet (renk listesi) · üçgen bütçesi sınıfları · asset adlandırma biçimi · Blender kaynak klasörü kimde, nasıl yedekleniyor.
- **ui-figma:** Figma dosyası ve sayfaları · ana çözünürlük ve en küçük hedef ekran · UI kiti var mı.
- **blockout-probuilder:** seviye ölçü kuralları (giriş sayısı, mesafe, kaybolma kuralı) · graybox kim yapacak.
- **anlati:** hikâye var mı, diyalog var mı, ton · karakter listesi · metin uzunluk sınırları.
- **yerellestirme:** ilk ve sonraki diller · çeviri kim yapacak · CJK ya da sağdan sola dil var mı · seslendirme dilleri.
- **kayit:** otomatik kayıt anları · kaç kayıt yuvası · demo kaydı tam oyuna geçecek mi · bulut.
- **steam:** Steam Deck hedefi (Verified?) · Steam Input · başarımlar · bulut · demo ayrı uygulama mı.
- **mobil / konsol:** hangi mağazalar · kontrol şeması (dokunmatik) · performans hedefi · sertifikasyon.
- **roblox:** Roblox'ta ne olacak (aynı oyun mu, yan ürün mü) · Luau'yu kim yazacak (ayrı motor!).
- **multiplayer:** oyuncu sayısı · ağ modeli (host, sunucu, peer) · eşleştirme · sohbet ve moderasyon · çapraz platform.
- **ai-assets:** hangi araçlar, hangi plan · ticari kullanım ve atıf koşulları · Steam AI beyanı.
- **live-ops:** etkinlik, sezon, uzaktan ayar · analitik aracı · gizlilik ve rıza.

## C. Hazırlanacak belgeler (kurulumdan önce ya da hemen sonra)
| Belge | Neden | Yoksa |
|---|---|---|
| **GDD** (PDF ya da doc + grep için `.txt`) | Mekanik, döngü, bölge, sistem kuralları | Claude kısa bir GDD iskeleti çıkarır; tasarımcı doldurur |
| **Sütunlar** (pillars: 3–5 madde) | Her kararın ölçütü | Claude GDD'den taslak çıkarır, tasarımcı onaylar |
| **Tasarım soru formu** | GDD'deki boşlukları kapatır (Opossum'da 110 soru) | Kurulumda game-designer soruları üretir, tasarımcı cevaplar |
| **Sanat kitabı / stil rehberi** | Palet, ölçek, şekil dili, asset listesi | Stil çapası (5 altın asset) üretilene kadar toplu asset yok |
| **Referans panosu** | Karakter ve dünya hissi | Ekipçe toplanır; Claude notlarını çıkarır |
| **Palet ve ölçüler** (`palette.json`, `metrics.json`) | Asset ve blockout ölçüsü | Sanat kitabından üretilir; ölçü "önce ölç" ile başlar |
| **UI taslakları** (Figma) | Ekranlar, akış | `/ui-lane` sade düzen önerir |
| **Anlatı belgesi** (dünya, karakter, ton) | Metin tutarlılığı | narrative-writer taslak çıkarır |
| **Ses yönü** | His ve juice | Karar satırı açılır |
| **Ekip listesi + araçlar** | Haber adresleri, kurulum | Form A13 |

## D. Kurulumun sonunda Claude'un ürettikleri
`docs/project/PROJECT.md` (kimlik kartı) · `PILLARS.md` · `GAMEPLAY_RULES.md` iskeleti · `CONTRACTS.md` ve `ARCHITECTURE.md` (TASLAK) · `BOARD.md` · `DECISIONS.md` (başlangıç kararları + açık kalanlar) · `READINESS.md` · `TEAM.md` · kişi günlükleri · manifest başlıkları · kurulum raporu ve commit metni.
