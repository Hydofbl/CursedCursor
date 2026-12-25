# CONTRACTS — sistemler arası sözleşmeler

> **Durum: TASLAK.** Tasarım kuralları kaynaklı satırlarda kesindir; teknik biçim (sınıf ve olay adları) ilk büyük incelemeden (`/audit` ya da gameplay-architect) sonra kesinleşir. Teknik satırlar bugünkü kodu anlatır (2026-12-25, commit'lenmemiş gece işi dahil).
> Bir sözleşmeyi değiştirmek **gameplay-architect incelemesi** ister; değiştiren CONTRACTS'ı aynı işte günceller, commit'e kodun haber adresine `Haber:` yazar (PROJECT.md §10).
> "OPEN" hücreler tahminle doldurulmaz: karar kapısıyla sorulur, cevap yoksa DECISIONS'a.

## 0. Değişmezler
Özet `Docs/project/PROJECT.md` §9'dadır. Bu dosyada bir değişmezi etkileyen kural değişirse PROJECT.md §9 da aynı işte güncellenir. Teknik değişmezler:
- Dövüşün tek kapısı `CursorManager.CombatActive`: Gameplay durumu, dondurulmamış, kart seçimi yok, zindan var, oda geçişi yok. Hasar veren ya da alan her yeni sistem bunu okur.
- Koşu durumunun tek sahibi `RunProgress`; coin ve yükseltmenin tek sahibi `GameDataManager`.
- Bütün mermiler `Bullets` üzerinden geçer; tavanı `VirusTuning.BulletCap`.
- Ayar dosyasına çalışma anında yazılmaz.

## 1. Oyuncu durum uyumluluk matrisi
| Durum ↓ / Eylem → | Vurma | Hasar alma | Kapıdan geçme | Kart seçme | Duraklatma |
|---|---|---|---|---|---|
| **Dövüş** (oda dolu) | ✔ | ✔ | ✘ kapı kapalı | ✘ | ✔ |
| **Temiz oda** | ✔ hedef yok | ✘ tehlike kapanır | ✔ (imleç kapıdan bir kez çıkmış olmalı) | ✘ | ✔ |
| **Kart seçimi** | ✘ (AVK §5) | ✘ (AVK §5) | ✘ (AVK kabul C) | ✔ | ✘ (kod) |
| **Oda geçişi** | ✘ (AVK §4) | ✘ (AVK §2) | ✘ | ✘ | ✔ (kod) |
| **Duraklatıldı** | ✘ | ✘ | ✘ | ✘ | ✔ devam |
| **Körelmiş** (pencereden geçti) | ✘ kısa süre | ✔ | OPEN | ✘ | ✔ |
| **Dokunulmaz** (darbe sonrası) | ✔ | ✘ | OPEN | ✘ | ✔ |
| **Bölüm sonu / öldü** | ✘ | ✘ | ✘ | ✘ | ✘ |

OPEN satırlar tasarım kararı değil, incelenmemiş davranıştır; qa-tester doğrular.

## 2. Etkileşim hedefleme
- Vuruş: önceki ve şimdiki fare konumu arasındaki parça hedefi keser. Hızlı hareket hedefi atlayamaz; mermiler de aynı parçaya karşı sınanır.
- Aynı hedefe yeniden vurmak için çıkıp girmek ve `HitCooldown` süresi gerekir.
- Kapı: `IsOpen && HasNextRoom && Armed`. Bekçi kapısı ayrıca `HasKey` ister.
- Seçim tıklaması dövüşe taşınmaz; her seçimden sonra hareketin ilk örneği sıfırlanır (AVK §5).

## 3. Nesne / eşya kuralları
- **Pencere bloğu:** vuruşu köreltir, yürüyen düşmanı kaydırır. **Klasör:** hızlı vuruşla kırılır. **Çürük / nabız zemin:** açıkken hasar verir, oda temizlenince söner.
- **Anahtar:** odası temizlenince alınır, bölüm boyunca kalır. **Dosya:** kurtarılınca kalıcıdır (`CursedCursor.Recovered.v1`).
- **Kart sözleşmesi:** `RunProgress.Permission` değeri + metin anahtarları (TR ve EN) + `card_<Ad>` çizimi + `RunPowers` etkisi. Biri eksikse kart teklif edilmez sayılmalı; bugün bunu yalnız test yakalar.

## 4. Olaylar
- C# olayı yalnız iki tane: `Localization.LanguageChanged`, `GameEventsManager.onReadMeOpened`. Diğer iletişim doğrudan tekil (singleton) çağrısıdır.
- **Oda akışı:** `Room.SpawnedEnemyCount` 0 olur → `DungeonController.CompleteEncounter` → sonraki dalga / anahtar / dosya / kart teklifi / kapıların açılması / bölüm sonu (bekçi odası ve anahtar).
- **Bölüm kurulumu** (`GameManager.Start` sırası): kayıt okunur → `RunProgress.BeginLevel` → `PermissionPanel` → `RunHud` → `RunWindow` → `VirusDirector`.
- **Çalışma sırası:** `Juice` −20, `CursorManager` −10, `GameFeel` 1000.
- **Temizlik:** oda değişince ya da temizlenince bütün mermiler ve virüs olayları kapanır. Yeni olay kendi temizliğini yazmak zorundadır.
- **Dil:** açık ekran `LanguageChanged` gelince kendini yeniden yazar.

## 5. NPC / aktörler
- Ortak taban `BaseEnemyManager`; avcı `MeleeEnemyManager`, diğerleri `RangedEnemyManager`.
- Saldırı üç adımdır: uyarı → saldırı → toparlanma. Uyarıda yön kilitlenir. Yeni düşman bu üç adımı uygular.
- Doğum: işaret, sonra çıkış; imlece `SpawnClearance`'tan yakın doğmaz.
- **Virüs olayları:** bekçi, başlangıç ve kart odasında çalışmaz; süre, sayı ve sınırlar `VirusTuning.Events`.

## 6. Başarısızlık ve kurtarma
- Can bitince: koşu kartları ve virüs sıfırlanır, 1. bölüme dönülür; dosyalar kalır (D007), coin ve yükseltme kalır (D014 açık).
- "Geri yükleme" yükseltmesi varsa koşuda bir kez canla geri getirir ve mermileri siler.
- Harita üretimi başarısızsa düz yerleşime düşülür; oyuncu çözülemez harita görmez.
- Uygulama kapanırsa yarım koşu kaybolur (D017 açık).

## 7. Görevler ve hedefler
- Bölüm biter: anahtar alındı **ve** bekçi odası temizlendi. İsteğe bağlı odalar koşula girmez (AVK §6).
- Final: 4. bölümden sonra masaüstündeki son ekran; yeni oyun 1. bölümden başlar, coin, yükseltme ve dosyalar kalır.

## 8. Kaynaklar arası çelişkiler (karar bekliyor)
| # | Çelişki | Geçici kural |
|---|---|---|
| 1 | D007 ve AVK §7 (sayısal mağaza yok, güç sıfırlanır) ↔ kod: coin ve yükseltme kalıcı | Kod olduğu gibi kalır; D014 |
| 2 | D009 (haritada iç içe pencere yok) ↔ kurulum çubuğu, Solitaire, kırpma, donmuş pencere bloğu | Tek nesneye izin; D015 |
| 3 | `STYLE.md` ve `bs_concept` (çizgili uzuvlu nesne düşman) ↔ oylama 4/4 | Oylama; D011 |
| 4 | `STYLE.md` ve `bs_ad` (sarı uyarı) ↔ `palette.md` (beyaz → kırmızı) | Palet; D013. Kod da böyle |
| 5 | BOARD ve GLG "bekçi odasında beş avcı" ↔ kod: bekçi odasında patron | Kod; eski belge satırı bilgi olarak kalır |
| 6 | AUDIT oda sayıları 7/8/9/9 ↔ kod 7/9/11/12 | Kod (geçici ayar) |
| 7 | README kalıcı mağazayı anlatmıyor ↔ kod | README D014 sonrası güncellenir |
| 8 | İş kartı "raporlar `Docs/design/reports/`", "Portal yok" ↔ klasör `raporlar/`, `UI/Portal.cs` var | Repo geçerli |
| 9 | Kit kuralları ↔ proje düzeni | PROJECT.md §3 tablosu |

## 9. Kesişim test tohumları (qa-tester bunları senaryo olarak koşar)
- Kart seçimi × Esc × pencere odağının gitmesi
- Oda geçişi × uçan mermi × virüs olayı (hepsi temizlenmeli)
- Fork ikiye bölme × son düşman × dalga sayacı
- Shield × dokunulmazlık × tehlikeli zemin
- Copy gölgesi × bölüm dosyası alınmış / alınmamış
- Kırpma olayı × kapı ve anahtarın kırpılan alanda kalması
- Mavi ekran × duraklatma × dil değiştirme
- Kurulum olayı × odanın olay bitmeden temizlenmesi
- İmleç açılan kapının üstünde × son düşmanın ölümü
- Bölüm sonu × ölümün aynı karede gelmesi
- Sarsıntı kapalı × parlama açık (ve tersi)
- Türkçe Windows (tr-TR) × kayıt ve metin anahtarı okuma
