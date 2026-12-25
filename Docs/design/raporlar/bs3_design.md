# Beyin fırtınası 3: masaüstü, olay araları, bozulma kademesi, koşu süresi

Sayılar başlangıç değeridir, oyun testiyle ayarlanır. "Ölçüm" yazanlar aşağıdaki iki küçük Python benzetiminden gelir; Unity'de hiçbir şey çalıştırılmadı.
`Resources/VirusTuning.asset` kod varsayılanlarını ezer: var olan alanın değeri asset'te de değişmeli, yeni alan varsayılanıyla gelir.

## 0. Önce bu dördü

| # | Bugünkü durum | Yapılacak |
|---|---|---|
| 1 | Kayıptan sonra bölüm 1'e döner, masaüstü de hep 1. bölüm sahnesini kurar. 4. bölümde ölen de aynı hedge'siz masaüstünü görür | Kayıptan sonra sahne `LastLevel` ile kurulur (§1) |
| 2 | Temizlenen oda yalnız −0,12 iyileşir. 9 kartla (bölüm başına 3) temizlenmiş 3. bölüm odasının ancak %1'i yeşil (ölçüm, kademe sınırı hariç) | Bölüm başına temizlik ve son vuruş dalgası (§3) |
| 3 | `Fidget()` düşman sayacını 99 yapar, ama `IngameUIManager.Awake` o sayacı gizler; oyuncu hiçbir şey görmez | Yerine virüs etiketi (§2, A) |
| 4 | `BeginLevel` 2. bölümde `Deaths`'i sıfırlar; "kaçıncı kayıp" bilgisi gider | Bellekte ayrı sayaç: `SessionLosses` |

`FloorStage {1,1,2,3}` ve `EdgeStage {1,2,3,3}` ben çalışırken koda girmişti; §3 onların üstüne kurulu.

## 1. Masaüstü her koşudan sonra ne anlatıyor

Tek cümle: **"Aldığını bende tutuyorum, gel geri al."** Her değişimin tek bir nedeni var. Kayıt biçimi değişmez; bilgi bellekte ya da zaten kayıtlı. Oyun kapanınca masaüstü sade haline döner.

| Veri | Görünür değişim | Yer (px, 1920×1080) | Oyuncu nedenini nereden anlar |
|---|---|---|---|
| `LastLevel` | `_swarm.Set(kayıp ? LastLevel : _level, …)`: hedge ve iz sayısı ölünen bölüme göre | Mevcut swarm alanı | Toast bölümü söyler |
| Sonraki koşuda bölüm geçilince | Sahne `_level`'a iner: hedge_3 yerine hedge_2. Virüs geri çekilmiş olur | Aynı | Toast: `hans.pushed` |
| `KillerHead` | Öldüren kafa launcher'ın üst kenarından bakar, 110 px, 6 sn'de bir tek yay hareketi. Zıplayan kafalar kalır | x 1040, y 20–76, launcher'ın arkasında | Az önce gördüğü kafa |
| `LostCards` | Kaybedilen kartların resmi yan yana, en çok 3, 72 px, mor çerçeve. 4 ve üstünde "+n" | 1290–1890 × 786–858 (mağaza ile toast arası) | Başlık: `desk.mine` |
| `SessionLosses` | 1–3: o kadar zıplayan kafa. 2'den sonra tek ikonun adı değişir: `LogBook (n).txt`, n en çok 9 | İkon etiketi | Sayı kayıp sayısıdır |
| `LastEarned` + coin | En ucuz alınmamış yükseltmenin satırı sarı çerçeve alır. Eksik ≤ `LastEarned` ise altında `desk.oneMore` | Mağaza satırı | Eksik miktar düğmede zaten yazıyor |
| Yükseltme alındı | En öndeki izden `RetreatCopies` pencere sondan başa kapanır | Swarm | Satın alma anında olur |
| `Files` | Kurtarılan her dosya için o ikon titremez ve adı bozulmaz | Sol ikonlar | Kurtarılan = temiz |

**Kurallar**
- İkonların, launcher'ın, mağazanın ve toast'un üstüne hiçbir şey binmez. Öncelik: launcher > toast > kartlar > kafa > izler.
- Oynat düğmesi ilk kareden tıklanır. Sıra: izler 0 sn, kafa 0,6 sn, kartlar 1,0 sn (0,12 sn arayla), toast 1,2 sn. Hepsi 2,5 sn içinde biter, flaş yok.
- Satın alma bugün `Refresh()` çağırıyor, o da swarm'ı baştan başlatıyor. Satın almada yalnız mağaza yenilensin, swarm'a `Retreat(n)` gitsin.
- `KillerHead` kafa bulunamazsa 0'a düşüyor. Bulunamadığını ayrı tut (−1), o zaman kafa gösterme; yanlış kafa göstermek yalan olur. Patronun kafa verip vermediğine kodda bakılmalı.
- Sarsıntı kapalıysa her şey son haliyle, hareketsiz gelir.

| Anahtar | TR | EN |
|---|---|---|
| `hans.lostAt` | {0}. bölüme kadar geldin. Orası artık benim. | You got to level {0}. It's mine now. |
| `hans.pushed` | Tamam, burayı geri al. Ötesi hâlâ benim. | Fine, have this part back. The rest is still mine. |
| `desk.mine` | Bende kalanlar | What I kept |
| `desk.oneMore` | Geçen koşu kadar kazan, alırsın | Earn the same again and it's yours |

## 2. Olayların arası

| §4 maddesi | Kodda | Yapılacak |
|---|---|---|
| Hedge dışındaki el | Var (`MoveHand`) | Temizlenmiş odada kapı gösterme (C) |
| Duran imlecin altı çürür | Var, 2 sn, her bölümde aynı | Süre bölüme göre (D) |
| HUD kıpırtısı | Çalışıyor ama görünmüyor | A |
| Ürperti | Yarım: yalnız düşmanlar | Hedge de katılır (B) |
| Hansette lafları | Var (8 sn ara, an başına 40 sn) | Dokunma |
| Masaüstü: ikon adı | Yok | §1 |
| Masaüstü: geri giden saat | Yok | E |
| Masaüstü: titreyen pencere | Var (`DesktopSwarm`) | Dokunma |

| Kod | Ne olur | Tetik | Süre | Sıklık B1/B2/B3/B4 (sn) | Üst sınır |
|---|---|---|---|---|---|
| A. Etiket | Virüs etiketindeki ad `Hansette`'ye döner, çeyrek vuruşta 2 px oynar. **Yüzde değişmez** | Dövüş, `_calm` = 0, olay yok | 0,8 sn | yok / 18 / 14 / 10 (±%20) | Oda başına 0/1/2/3 |
| B. Hedge ürpertisi | Düşman ürpertisiyle aynı anda hedge'den soldan sağa dalga | `Shiver` ile aynı saat | 0,7 sn | 9 / 7,5 / 6 / 5 | Aynı anda 1 |
| C. Kapıdaki el | El, girilmemiş komşu odanın kapısından çıkar ve iki kez vurur. Her zaman gerçek bir kapı | Oda temiz, 3 sn sessizlik bitti, oyuncu 4 sn yön seçmedi | 1,6 sn | odada bir kez | Oda başına 1 |
| D. Duran imleç | Bugünkü çürüme | İmleç 0,25 birim içinde durur | anlık | bekleme 3 / 2,5 / 2 / 1,5; tekrar 1 | Can yakmaz |
| E. Saat | Görev çubuğu saati geri sayar. Uydurma saat, cihaz saati değil. Kodda canlı saat yazısı yok, eklenmesi gerekir | Masaüstü, kayıptan sonra | 3 sn | 12'de bir | Masaüstünde aynı anda 1 hareket |

**Ortak kurallar**
- Tek sınırlayıcı: A, B ve C'den yalnız biri çalışır, aralarında en az `PresenceGap`. Uzun olay sürerken ya da mermi 70'i aşınca hiçbiri başlamaz.
- Oda temizlenince 3 sn tam sessizlik. Sayaç yalnız oda temizken işlesin; bugün `_calm` sonraki dövüşün başında da 3 sn yiyor.
- Can, coin ve patron çubuğuna hiçbiri dokunmaz. Hiçbiri hasar vermez, imleci oynatmaz, flaş yapmaz.
- Sarsıntı kapalıysa A ve B durur, C hareketsiz belirir. `Presence()` bugün bu ayara bakmıyor.
- B için `Juice.Ring` olduğu gibi kullanılmaz: HUD öğelerini de zıplatıyor. Yalnız shader halkasını süren bir seçenek gerekir.

## 3. Bölüm başına bozulma

Eşikler tek sabit (0,27 / 0,56 / 0,82) yerine bölüme göre. Taban değerler (`BaseRot`) aynı kalır.

| | B1 | B2 | B3 | B4 |
|---|---|---|---|---|
| Kimlik | Yeşil bahçe, ilk mor lekeler | Yarısı mor | Dama kenardan içeri | Yitik dosya |
| `StageOne` | 0,325 | 0,325 | 0,325 | 0,325 |
| `StageTwo` (9 = kapalı) | 9 | 0,63 | 0,585 | 0,74 |
| `StageThree` | 9 | 9 | 9 | 0,765 |
| `RiseMax` (kart + zamanla artış toplamı) | 0,09 | 0,09 | 0,10 | 0,10 |
| `CleanDrop` (oda temizlenince) | 0,12 | 0,24 | 0,30 | 0,36 |
| `HealFade` (adım başına) | 0 | 0,0005 | 0,001 | 0,0015 |

Ölçüm, hücre yüzdesi (temiz / mor / dama / yitik), kademe sınırı ve anlık darbeler hariç, 200 rastgele oda:

| An | B1 | B2 | B3 | B4 |
|---|---|---|---|---|
| Girişte | 95/5/0/0 | 56/42/2/0 | 14/51/35/0 | 1/54/6/39 |
| En kötü | 85/15/0/0 | 36/57/7/0 | 5/38/57/0 | 0/33/5/62 |
| Temizlenince, kartsız | 99/1/0/0 | 95/5/0/0 | 73/26/1/0 | 43/57/0/0 |
| Temizlenince, en kötüden | 97/3/0/0 | 85/15/0/0 | 52/43/5/0 | 23/73/1/3 |

Giriş satırı `palette.md` §2 hedeflerine en çok 2 puan uzak. Bugün kartlar sınırsız ekleniyor: 12 kart +0,42 eder ve 4. bölümün tamamını yitik dosya yapar.

**Temizlik ödülü**

| An | Kural | Alan |
|---|---|---|
| Öldürme | Mevcut yama (1,4 birim). Artık `HealFade` ile daha yavaş kapanır; 1. bölümde hiç | `HealFade` |
| Son öldürme | Son düşmanın yerinden halka yayılır, geçtiği hücre bir adımda temizlenir. Dalga bitene kadar yeni kademe başlamaz | `CleanWaveSpeed` 14 birim/sn |
| Dalgadan sonra | Oda `CleanDrop` düzeyinde kalır, geri dönünce de temizdir | `CleanDrop` |
| Hasar | Mevcut `Break`, temiz odada çalışmaz | – |
| Patron ölümü | Aynı dalga 2 kat yavaş; `CleanDrop` 2 kat | `BossCleanScale` 2 |

`Pulse` (kart, patron) sınırın üstüne çıkabilir ama 1 sn içinde söner. `FloorStage` ve `EdgeStage` güvenlik sınırı olarak kalır.

## 4. Koşu süresi

**Öneri: oda sayısını artırma.** Sorun sayıdan çok sıra. `Fights` listesi derinliğe göre hep aynı sırayla dağıtılıyor; her koşu aynı dövüşlerle aynı sırada açılıyor.

| | B1 | B2 | B3 | B4 |
|---|---|---|---|---|
| Oda | 7 | 9 | 11 | 12 |
| Zorunlu oda, giriş ve patron dahil (ölçüm, ortalama) | 6 | 7 | 8 | 8,4 |
| Dövüşlü oda, patron hariç | 5 | 7 | 9 | 10 |
| Toplam düşman / dalga, patron hariç | 12 / 9 | 24 / 13 | 32 / 17 | 42 / 19 |
| Hedef süre (**tahmin**, P11 bot ölçümü gerekir) | 3–4 dk | 4–5 dk | 5–6 dk | 6–7 dk |

Zorunlu oda ölçümü planlayıcının Python'da yeniden yazılmış halinden (3. ve 4. bölüm 1500 plan). Toplam hedef 18–22 dk.
Karar kuralı: bot medyanı hedefin altındaysa önce dalga ekle; oda ekleme son çare. Üstündeyse önce `Rooms` 11→10 ve 12→11.

**Tekrarı kıran, yeni sistem istemeyenler (etki sırasıyla).** Mobilya ve anlık olaylar zaten torbadan çekiliyor (`RoomLayout`, `VirusDirector`), onlara dokunma.

| # | Kural | Ayrıntı |
|---|---|---|
| 1 | Dövüş sırası karışır | İlk dövüş `FirstFightMax` düşmanı aşmaz, içinde L ve G olmaz. Oturumun ilk koşusunda 1. bölüm karışmaz (öğretici) |
| 2 | Her dövüşün ikinci bölünmesi | Aynı düşmanlar, başka dalga; aşağıdaki tablo. %50 |
| 3 | Bölüm başına bir garanti sürpriz | Olay görülmeden zorunlu odaların yarısı geçildiyse sonraki uygun odada `LongChance` = 1 (`LongRooms` sınırı ve art arda gelmeme kuralı geçerli) |
| 4 | Seçim görünür | Risk ve Dosya kapısının rozeti haritada zaten var; yanına ödül: ×3 coin / kalıcı dosya |

| Bölüm | Bugün → ikinci bölünme |
|---|---|
| 1 | `T\|H` → `H\|T` · `HH\|S` → `HS\|H` |
| 2 | `E\|HH` → `HE\|H` · `HHS\|E` → `HE\|HS` · `TT\|G` → `T\|TG` |
| 3 | `HM\|E` → `ME\|H` · `SG\|H` → `HG\|S` · `HHH\|ET` → `HHE\|HT` · `MM\|S` → `MS\|M` · `GE\|HH` → `HG\|HE` |
| 4 | `HHE\|M` → `HM\|HE` · `LG\|H` → `HL\|G` · `SSE\|HH` → `HSE\|HS` · `MMG\|E` → `ME\|MG` · `HHHH\|S` → `HHS\|HH` · `LE\|GH` → `LH\|GE` |

## 5. VirusTuning alanları

```csharp
[Header("Desktop after a run")]
public int RetreatCopies = 6;
public float[] DeskTimes = { 0f, .6f, 1f, 1.2f };      // trails, head, cards, toast
public float DeskHeadEvery = 6f, DeskClockEvery = 12f, DeskClockTime = 3f;

[Header("Between events, per level")]
public float[] LabelEvery = { 0f, 18f, 14f, 10f };     // 0 = never
public int[] LabelPerRoom = { 0, 1, 2, 3 };
public float LabelTime = .8f;
public float[] ShiverEvery = { 9f, 7.5f, 6f, 5f };
public float ShiverRing = .05f, PresenceGap = 2f, ClearSilence = 3f;
public float DoorHandAfter = 4f, DoorHandTime = 1.6f;
public float[] StillTime = { 3f, 2.5f, 2f, 1.5f };

[Header("Rot stages, per level")]
public float[] StageOne = { .325f, .325f, .325f, .325f };
public float[] StageTwo = { 9f, .63f, .585f, .74f };
public float[] StageThree = { 9f, 9f, 9f, .765f };
public float[] RiseMax = { .09f, .09f, .10f, .10f };   // caps cards + creep
public float[] CleanDrop = { .12f, .24f, .30f, .36f };
public float[] HealFade = { 0f, .0005f, .001f, .0015f };
public float CleanWaveSpeed = 14f, BossCleanScale = 2f;

[Header("Variety")]
public bool ShuffleFights = true;
public float AltWaveChance = .5f;
public int FirstFightMax = 4;
// LevelPlan: public string[] AltFights;
```

`RiseMax` toplamı keser: `min(kart × RotPerCard + creep, RiseMax)`. `CreepMax` 0,16 bu yüzden etkisizleşir.

## 6. Sıra ve kabul

| Sıra | İş | Kabul |
|---|---|---|
| 1 | §3 eşikler ve temizlik | Dört bölümün giriş ve temiz oda görüntüsü yan yana; dört ayrı yer gibi okunuyor |
| 2 | §1 `LastLevel`, kartlar, kafa | 1., 2. ve 3. bölümde ölünen üç koşu, üç farklı masaüstü; hiçbir ikon ve düğme örtülmüyor |
| 3 | §4 madde 1–2 | Art arda 5 koşuda 2. bölümün dövüş sırası en az 3 farklı |
| 4 | §2 A–E | 60 sn'lik kayıtta 3 sn'den uzun hareketsizlik yalnız temizlenmiş odada; sarsıntı kapalıyken A ve B yok |
| 5 | P11 bot süresi | Bölüm başına medyan, hedefle karşılaştırılmış |

"Bunaltıcı ama okunur" hissini yalnız insan testi söyler.

## AÇIK SORULAR

1. **Kayıptan sonra masaüstü ölünen bölümün halini mi göstersin?** (a) Evet, virüs orayı tutuyor (Önerilen): kayıp görünür, sonraki koşuda geri çekilme ödül olur; kolay geri alınır. (b) Hayır, hep 1. bölüm hali: daha temiz, ama koşular birbirine benzer. (c) Açık bırak.
2. **Oda sayısı?** (a) 7/9/11/12 kalsın, çeşit artsın (Önerilen). (b) 3. ve 4. bölüm 10'a insin: daha kısa koşu, daha az kart ve olay yeri. (c) Bot ölçümüne kadar açık bırak.
3. **4. bölümde temizlenen oda yeşile dönsün mü?** (a) Kısmen, %23–43 yeşil (Önerilen): ödül en çok burada hissedilir. `palette.md` 4. bölümde yeşil istemiyor; bu yalnız temizlenmiş oda için bir istisna. (b) Yalnız mora dönsün: palete tam uyar, ödül zayıflar. (c) Açık bırak.
