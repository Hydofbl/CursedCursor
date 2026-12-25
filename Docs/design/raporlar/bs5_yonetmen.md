# bs5 · Yönetmen: kamera dili, geçişler, patron girişleri

**Ana fikir: oda bir fotoğraf baskısı, kamera onu tutan el.** Kaldırılır (kadraj 5,0 → 4,8), kaydırılır, bırakılır (4,8 → 5,0). İmleç hiç yerinden oynamaz; altından bilgisayar geçer. Portal'daki baskı dili böylece bütün oyuna yayılır ve kopukluk hissi buradan çözülür.

**Baktığım:** 25 kare (run1'den 12, Temp/shots'tan 13; 3. ve 4. bölümün yeni zemini dahil) ve kod. **Görmediğim:** hareketin kendisi, Portal çalışırken, oda kayması, patronun doğuş anı, oyuncu ölümü ve oyun bitti ekranı, 3-4. bölüm patronları yeni zeminde. Unity'de hiçbir şey denenmedi; süreler başlangıç değeridir. bs4_feel ile çelişen madde yok: orada nesneler, burada kadraj ve odak var.

## 0. Koddan ve karelerden çıkan beş kopukluk
| Bulgu | Kanıt | Sonuç |
|---|---|---|
| Oda kayması ilk karede en hızlı, sonra sürünüyor | Transposer damping 1: hesapla başta ~83 birim/sn, yatay ~0,93 sn, dikey ~0,80 sn | Hazırlık ve iniş yok; kamera "çekiliyor" |
| Kayarken imleç resmi elin gerisinde kalıyor | `_shown` Update'te eski kamerayla hesaplanıyor, kamera LateUpdate'te kayıyor: başta 60 fps'de ~1,4 birim (~150 px) | Gözün tek sabit noktası kopuyor |
| Patron ölünce temizlenme dalgası yarıda donuyor | Hız 14/2 = 7 birim/sn, 0,7 sn sonra zaman duruyor: en çok 4,9 birim. 061 karesinde sol ve sağda mor kareler kalmış | Zafer görüntüsü yarım, sonuç ekranı statik |
| Sonuç → sıradaki bölüm baskısı ekran ortasından, hiçbir şeye bağlanmadan çıkıyor | `Portal.In`, `photo == null` yolu | Basılan düğmeyle ilişkisi yok |
| Patron vuruldukça tamamen beyaz | 0,07 sn beyaz, vuruş arası en az 0,22 sn: saniyede 4,5'e kadar. 8 patron karesinin 3'ünde patron beyaz siluet | 3/sn sınırı aşılıyor, patronun çizimi görünmüyor |

## 1. Kamera dili
1. **İmleç sabit, bilgisayar kayar.** Her geçişte eşleşme noktası imleçtir: ekrandaki yeri kesim boyunca aynı kalır. Oyuncunun gözü zaten orada.
2. **5,0 = vuruş serbest.** Kadraj 4,8'deyse sahne oynuyor, 5,0'a oturduysa savaş var. 5,0'ın üstü hiç yok (oda dikeyde tam 10 birim).
3. **Odak ışıkla değil, rengin çekilmesiyle.** Eski Windows'un kapanma ekranı gibi çevre dört basamakta griye döner, konu renkli kalır. Spot, vinyet, bulanıklık, parlama yok.
4. **Kamerayı hep biri oynatır:** oyuncu, patron ya da Hansette'nin eli. Boşta salınan kamera yok; akan hareket nesnelerin işi (bs4).
5. **Tam durma yalnız ölümde.** Oyun hiç durmadığı için 0,2 sn'lik tek duruş en sert vurgu olur. Her yerde kullanılırsa değeri biter.

**Kadraj payı** (oda 18 x 10 birim; bunun dışı komşu odayı gösterir)
| Boy | Yatay kayma | Dikey kayma | En çok eğim (kayma 0 iken) |
|---|---|---|---|
| 5,0 | ±0,11 | 0 | 0° |
| 4,9 | ±0,28 | ±0,10 | 0,6° |
| 4,8 (%4) | ±0,46 | ±0,20 | 1,3° |

**Yön tablosu:** oyuncu = imleç, ekranda nerede bırakıldıysa orada. Patron = oda merkezi. Hansette'nin eli = sağ ya da sol kenar (`_handSide`), sahne içinde kenar değiştirmez. Kapıdan sağa geçilirse dünya sola akar; dikeyde de aynı.

## 2. Çekim listesi
Bütün çekimler sabit ortografik kamera, cepheden. "Boy" = `orthographicSize`.

### Ç1 · Masaüstü → arena
*Elenen:* fotoğrafın içine zum, tünel, beyaz patlama. *Ayrıca:* çimden arenaya erime (kesintiyi saklar, bağlamaz).
**Seçilen: ok imleci de baskıyla birlikte döner.** Baskı ters dönerken masaüstünün düz oku lanetli imlece çevrilir. *Şaka:* girdiğin an faren de "çevrilmiş" olur.
- **Başlangıç:** fotoğraf penceresi, 314 px baskı. **Varış:** oda, boy 5,0.
- **Süre:** Portal'ın süresi aynı (ilk 1,04 sn, sonra 0,42 sn + yükleme). İniş eklenir: 5,0 → 4,8 0,16 sn yavaşlayarak, 4,8 → 5,0 0,30 sn yumuşak.
- **Bakış:** fotoğraf → imleç → ilk düşman işareti. **Eşleşme:** imlecin yeri + zemin dokusunun ölçeği. Baskı büyürken gelen hız kadrajda aynı yönde sürer.

### Ç2 · Oda → oda
*Elenen:* hızlı savrulma ve bulanıklık, kararma, bugünkü yırtılma efekti.
**Seçilen: baskıyı kaldır, kaydır, bırak.** İmleç akıntıya karşı yatar. *Şaka:* bs4'teki rozet imlece yapışır; odayı dosya gibi sürüklersin. İkinci şaka gerekmez.
- **Kaldır** 0,06 sn (5,0 → 4,8 toplam 0,10 sn). **Kaydır** yatay 0,44 / dikey 0,34 sn, SmoothStep, hedefi 0,18 birim aşar. **Bırak** 0,14 sn: aşım 0, boy 5,0. Toplam 0,64 / 0,54 sn; bugünden ~0,3 sn kısa.
- **Bakış:** kapı → imleç (sabit) → yeni odanın ortası. **Eşleşme:** imleç; çitler sırt sırta geldiği için kesim yok.
- **Bekçi odası:** kaydırma x1,35 (0,59 / 0,46 sn). Sayfa ağır gelir; patronu söylemeden hissettirir.

### Ç3-6 · Patron girişleri
*Ortak elenen:* yavaş çekim, yüze zum, siyah bant, kükreme ve sarsıntı, isim kartı. Hepsi oyunu durdurur ve patronu yabancı bir filmden gelmiş gibi gösterir.
Ortak süre: işaret 0,61 sn (değişmez) + doğuştan sonra 0,35 sn'de 5,0'a dönüş. İlk uyarı doğuştan 1,0 sn sonra, yani kadraj savaştan önce oturur. Çevre 0-0,30 sn'de griye, doğuşta 0,20 sn'de renge döner. Hedef şeridi (780 px) patron barına (960 px) **uçmaz, iki yana 90'ar px uzar**: aynı çubuk.

| # | Patron | Kadraj | Bakış ve eşleşme | Kameranın şakası |
|---|---|---|---|---|
| Ç3 | Beklenmeyen Hata | Boy 0,21 sn'de üç sert basamak: 4,93 / 4,87 / 4,80. Yatay, payın izin verdiği kadar soldan (en çok -0,40) 0'a, altı kopyayla aynı anda (0,07 sn), basamaklı. Dikkat simgesi düşünce 0,10 birim aşağı, 0,12 sn'de geri | Kenardan gelen pencere → üst üste kopyalar → simge | Kamera da takılır: "yanıt vermeyen" yalnız pencere değil |
| Ç4 | Gölgen | 0-0,10 imlece yanaşır (fark x 0,06; en çok ±0,40, ±0,15). 0,10-0,40 gölgeyi merkeze izler. 0,40-0,60 gölge kalkarken dikey -0,18 → +0,18; sonra 0 | **Bakış imleçte başlar**, gölge onu merkeze taşır. En temiz eşleşme bu | Kamera senden ayrılıp gölgenle gider |
| Ç5 | Güvenlik Duvarı | 5,0'da başlar ki dört kapı da görünsün. 0,15-0,45 kapılarla aynı eğride 4,80'e. Alev yanınca (0,50) 0,08 sn'de 5,0'a geri teper | Dört kenardan merkeze, çizgiler gözü taşır. Kapı yaprakları gri çevrede renkli kalır | Yaklaşan kamera kapıya çarpar |
| Ç6 | Hansette | 0-0,20 boy 4,80 ve elin geldiği kenara 0,30 kayma. 0,20-0,45 eğim 1,2° elin yönüne, dikey kayma 0 (pay 0,02 kalır), yatay 0'a döner. Bırakınca 0,22 sn'de 0°, bir kez -0,4° aşar | El → sürüklenen Hansette → baş aşağı düşüş → düzelme | Kadrajı da kolundan çekiştirir. **Eğim oyunda yalnız burada** |

### Ç7 · Patron ölümü → sonuç
*Elenen:* yavaş çekim + beyaz patlama, konfeti, ekran titremesi.
**Seçilen: kadraj, kapanan pencere gibi davranır.** *Şaka:* patron ne yaparsa kamera nazikçe ona uyar, sonunda çubuk ona kapıyı gösterir.
- **0-0,06** boy 4,80, ölen patrona doğru kayma (fark x 0,15; en çok ±0,46, ±0,20); çevre gri. **0,06-0,55** patrona özel: B1 altı pencere kapandıkça altı çentikte 4,80 → 5,0 · B2 gölgeyi imlece izler · B3 devrilirken dikey +0,18 → -0,18 · B4 bara asılınca +0,20, düşünce -0,20, 0,12 sn. **0,55-0,70** kadraj 5,0; renk geri gelir.
- **Bakış:** patron → üstteki bar → pencere. **Eşleşme:** patron barı 960 px, sonuç penceresi 1080 px, ikisi de ortada: çubuk ~166 px iner ve 60'ar px uzar. Savrulmaya gerek yok.
- Temizlenme dalgası pencerenin arkasında sürer; sonuç ekranı canlı kalır.

### Ç8 · Oyuncu ölümü
*Elenen:* kırmızı ekran, kararma, cama çatlak, katile zum.
**Seçilen: bilgisayar rengini kapatır.** *Şaka:* dünya kapanırken katil hâlâ renkli durur, kimin yaptığı ortadadır.
- **0-0,20** hiçbir şey kıpırdamaz (kural 5). **0,20-0,28** boy 4,80, imlece doğru kayma (fark x 0,06). **0,20-0,50** çevre dört basamakta gri; kafalar ve iki parça imleç renkli kalır. **0,30** kırık parçalar düşer, katil bir kez başını eğer. **0,70** hedef şeridi kopup pencere olur (bs4).
- **Bakış:** kırık imleç → en yakın renkli yüz → pencere. **Eşleşme:** imlecin yeri; pencere açıkken kadraj 4,80'de kalır, dönüş baskısı oradan çekilir.

### Ç9 · Bölüm sonu → sıradaki bölüm
*Elenen:* yükleme ekranı, harita üstünde ilerleyen simge, kararma.
**Seçilen: bastığın düğme arkasını döner.** "Seviye 2: Gir" düğmesi çevrilir, arkasında 2. bölümün zemini vardır, büyür ve oda olur. *Şaka:* bs4'te Hansette o düğmenin arkasına kaçmıştı; düğme dönünce arkasından onun bahçesi çıkar.
- **Başlangıç:** düğme 424 x 96 px, merkez (1252, 780). **Varış:** oda, boy 5,0. **Süre** 0,42 sn + yükleme + Ç1 inişi.
- **Bakış / eşleşme:** imleç zaten düğmenin üstünde; göz hiç yer değiştirmez. "Yeniden dene" düğmesi de aynı yolu kullanır.

### Ç10 · Masaüstüne dönüş
*Elenen:* Ç1'i ters oynatmak, ekranı aşağı atmak (bugünkü ölümsüz dönüş: hedefi yok).
**Seçilen: baskı, çıktığı çerçeveye geri oturur.** *Şaka:* 4° yamuk oturur, bir an durur, kendini düzeltir.
- **Kaybedince** bugünkü yol kalır (albüme düşer). **Diğer dönüşlerde** hedef fotoğraf çerçevesi: 1920 → 334 px, 0,50 sn, tepe -160 px. Son 0,16 sn'de döner (genişlik 1 → 0), yerinde fotoğraf açılır (0 → 1, 0,14 sn). Fotoğrafın resmine dokunulmaz.
- **Bakış:** tam ekran → çerçeve → "Oyuna gir" düğmesi. **Eşleşme:** beyaz kenar; giriş ile dönüş birbirinin aynası.

## 3. Bu gece: 6 madde, etki sırasıyla

**1. Kadraj çekirdeği + oda kayması** · `GameFeel.cs`, `DungeonController.MoveCameraToRoom`, `CursorManager.cs`
- `GameFeel.Frame(Vector2 lean, float size, float roll, float seconds)`: ölçeksiz zaman, SmoothStep, o anki değerden başlar. `LateUpdate`'te Cinemachine'den sonra, sarsıntıdan önce uygulanır. Kaymayı `ShakeOffset`'e **ekleme**: imleç kayar.
```csharp
size = Mathf.Clamp(size, 4.8f, 5f); float w = size * 16f / 9f, r = Mathf.Abs(roll) * Mathf.Deg2Rad;
float x = Mathf.Max(0f, 9f - w * Mathf.Cos(r) - size * Mathf.Sin(r)), y = Mathf.Max(0f, 5f - size * Mathf.Cos(r) - w * Mathf.Sin(r));
lean = new Vector2(Mathf.Clamp(lean.x, -x, x), Mathf.Clamp(lean.y, -y, y));   // eğim en çok 1,3°, yalnız boy 4,8'de
```
- Kayma: `Follow` boş bir `_rail` nesnesine; `CinemachineTransposer` X/Y damping 0. İlk odada `_rail` doğrudan yerine. Sonra Ç2 süreleri: `from → hedef + yön * .18f` SmoothStep, ardından 0,14 sn'de aşım ve `Frame(0, 5, 0, .14f)` **aynı eğriyle** (aşım 0,18 her an 0,20'lik payın içinde kalır). `InTransition = false` en sonda; 0,25 birimlik erken bitiş kalkar.
- İmleç: `GameFeel.LateUpdate` sonunda `CursorManager.Settle()`; son piksel ile `_shown` ve `_picture.position` yeni kameradan yeniden hesaplanır. Vuruş hesabı değişmez. Kayarken `MovePicture` hızına `kamera hızı * .35f` eklenir (yatma zaten 18°'de sınırlı).
- Sakin: kayma yok, doğrudan kesme, 0,10 sn bekleme; `Frame` hep (0, 5, 0).

**2. Renk çekilmesi (odak)** · `Rot.shader`, `GameFeel.Focus(Vector2 at, float half, float amount, float seconds)`
```hlsl
float4 _Focus;   // dünya x, y, yarım kenar, miktar. CBUFFER dışında, _Ring gibi. return'den hemen önce:
float2 away = abs((cell + .5) * .5 + _Room.xy - _Focus.xy);
half grey = dot(c.rgb, half3(.2126, .7152, .0722)) * (_Sway > 0 ? .6 : .8);
c.rgb = lerp(c.rgb, grey.xxx, (_Sway > 0 ? 1 : step(_Focus.z, max(away.x, away.y))) * _Focus.w);
```
- Miktar dört eşit basamakla, tek yönde değişir (0,30 sn gidiş, 0,20 sn dönüş): parlama sayılmaz. Patronda yarım kenar 2,5, ölümde 1,5; miktar 0,85.
- Çit hep bütün olarak grileşir, kare sınır çitte görünmez (bs3_ad kuralı). 4. bölümde asıl iş beyaz duvarın kararması: ekranın en parlak yeri orası.
- `OnDisable` ve sahne açılışında miktar 0. Kapı yaprağı kopyaları aynı malzemeyi kullanır; B3 girişinde onlara başka malzeme ver. Sakin: hareket değil, kalır; tek basamak.

**3. Patron girişi x4** · yeni `GameFeel.BossShot(int level, Vector2 at)`, `Room.Spawn` içinde `letter == 'B'` satırından çağrılır
- Ç3-6 tablosu. `BossShow` (bs4) yazılmadan da çalışır; yazılınca aynı saniyeleri kullanır. Doğuşta `Frame(0, 5, 0, .35f)` (B3 hariç) ve `Focus` kapanır.
- Aynı işte beyaz yanma: `EnemyVisual` içinde `Heavy` ise iki yanma arası en az 0,34 sn; aradaki vuruş yalnız `Kick` ile ezilir.

**4. Patron ölümü + biten temizlik** · `GameFeel.BossEnd`, `BaseEnemyManager.Die` (`guardianDefeated`), `RoomDecay.Update`
- Ç7 süreleri, hepsi `screenDelay` 0,7 sn içinde. `Destroy`'dan önce konum kopyalanır.
- `RoomDecay.Update`: `GameManager.Instance.IsLevelEnd` iken `Time.unscaledTime` kullan (`_next` geçişte sıfırlansın). Hız 7 birim/sn kalabilir: dalga pencerenin arkasında 1,5 sn'de biter.

**5. Portal'ın üç bağı** · `Portal.cs`, `RunWindow.Play`, `RecoveryDesktop`
- *Düğmeden çıkış:* `internal static RectTransform From`; `Play()` ana düğmeyi verir. `From` varsa `_front` kapalı; ilk 0,14 sn düğme boyu → 560 px, genişlik 1 → 0; kalanı aynı. Düğme o anda gizlenir.
- *İmleç:* dönüşün ortasında (g = 0,14) `Cursor.visible = false`, kâğıdın üstünde lanetli imleç resmi, genişlik 0 → 1 0,14 sn, her karede `Input.mousePosition`. Boyu arenadakiyle aynı. `Finish`'te kalkar.
- *Dönüş hedefi:* `target` yoksa `RecoveryDesktop`'ın `_photo` çerçevesi (`internal` erişim), Ç10. Çerçeve kapalıysa bugünkü yol.
- *İniş:* beyaz kenar çıkarken `Frame(0, 4.8, 0, .16f)`, sonra `Frame(0, 5, 0, .30f)`. İlk düşmandan (0,61 sn) önce biter.

**6. Oyuncu ölümü** · `GameFeel.PlayCursorDeath`
- Ç8. `Glitch.Kick(1f, .8f)` → `(.5f, .2f)` ve 0,20 sn sonra; yoksa duruş ve gri basamaklar yırtılmanın altında kalır. Sarsıntı da 0,20'de başlar. Zaman durduğu için hepsi ölçeksiz.

**Gece yetmezse:** 6, sonra 5'in imleç bağı bırakılır. 1 ve 2 kesilmez; 3, 4 ve 6 onlara dayanır.

## 4. Onay için kare dizisi
1920x1080 PNG, HUD açık, dosya adında saniye. Kod bitti diye onay vermem.
| Dizi | Aralık | Baktığım |
|---|---|---|
| Oda → oda, sağ ve yukarı | 0,04 sn, 18'er kare | İmleç ekranda aynı pikselde mi, kenarda komşu oda ya da boşluk var mı |
| Dört patron girişi | işaretten -0,1 → +1,1 sn, 0,06 sn arayla 20 kare | 0,3. saniyede göz patrona gidiyor mu; doğuş + 0,35'te boy 5,0 mı |
| Dört patron ölümü → sonuç | 0,06 sn, 16 kare + 1,5 sn sonraki kare | Çubuk kesintisiz mi, temizlik bitmiş mi |
| Masaüstü → arena, sonuç → 2. bölüm, dönüş | 0,05 sn, 24'er kare | Zemin ölçeği sıçrıyor mu, imleç kayboluyor mu |
| Oyuncu ölümü | 0,05 sn, 20 kare, 1. ve 4. bölüm | Duruş okunuyor mu, katil seçiliyor mu |
| Ç2 ve bir patron, "Screen shake" kapalı | 6'şar kare | Boy hep 5,0, kayma yok |

**Geçme ölçütü:** kayarken imleç sapması en çok 2 px · hiçbir karede oda dışı yok · patron 0,25 sn'den uzun kapalı kalmıyor · tam ekran parlaklık değişimi 3/sn altında. His için ayrıca 60 fps kayıt ve sahibinin oynaması gerekir.

## AÇIK SORULAR
1. **Her oda girişindeki yırtılma** (`DungeonController`, `Glitch.Kick(.35 + ...)`) yeni kaymayı örter. (a) Yalnız bekçi odasında kalsın **(Önerilen)**: patron öncesi uyarı değeri kazanır. (b) Her odada kalsın, kayma bitince başlasın. (c) Açık bırak.
2. **Ölümde 0,2 sn tam duruş** "her an akan hareket" isteğinin tek istisnası. (a) Kabul **(Önerilen)**. (b) Bir kum saati dönmeye devam etsin. (c) Açık bırak.
3. **Savaş sarsıntısı** (0,18-0,25) boy 5,0'da üstten en çok ~20-27 px oda dışını gösterebilir (hesap, karede görmedim). (a) Bu gece dokunma, dizide bak **(Önerilen)**. (b) Dikey sarsıntıyı sınırla. (c) Açık bırak.
