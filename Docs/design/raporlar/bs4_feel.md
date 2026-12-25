# bs4 · Hareket: her sahnenin bir masaüstü şakası var (feel director)

Koddan ve 25 Aralık 03:34 karelerinden (77 kare, 16'sına baktım) yazıldı. Hareketi görmedim, derlemedim. Sayılar başlangıç değeridir, `VirusTuning`'e konur.
**S(hz, sönüm)** = `Spring.Step`. **vuruş** .476 s, **qb** .119 s. **Sakin** = `Juice.Motion == 0`.

**Her satır:** *Elenen* ilk üç fikir · *Aday* üç beklenmedik fikir (koyu olan seçildi) · *Nesne* · *Şaka* kurulum → sürpriz · *Neden* · *Reçete*.

## Ortak kurallar
1. Hareket bir nesnenin işidir. Nesnenin adı söylenemiyorsa hareket çıkar.
2. Her hareketin sebebi görünür: biri iter, biri düşer, biri bakar.
3. Şaka ilk üç seferde tam oynar, sonra 3–4 seferde bir. Her seferinde aynı olan şaka gürültüdür.
4. Uyarı ve mermi sırasında şaka susar (`Bullets.I.Count > 40` ise yenisi başlamaz). Çarpışma, saldırı anı, mermi yolu değişmez.
5. D013 renkleri: kırmızı hasar, sarı coin ve anahtar, mor virüs, nane oyuncu. Şaka nesneleri gri, mavi, kâğıt beyazı.
6. Parlama en çok 3/sn. Nesneler bir kez kurulur, havuzdan gelir; `Update` içinde yeni liste, metin ve `Find` yok.
7. Oyuncunun faresi, canı, coin'i ve düğmesi yalan söylemez, kaçmaz (D012).

---
# 1. TEK AKIŞ: "Başlık çubuğu hiç ölmez"
Bugün her ekranın zaten bir başlık çubuğu var: başlatıcı, üstteki hedef şeridi, patron barı, kart, sonuç, oyun bitti, duraklatma. Hepsi ayrı ayrı belirip kayboluyor; kopukluğun nedeni bu.

**Kural:** bütün oyunda tek başlık çubuğu vardır. Ekran kapanırken pencerenin gövdesi çubuğa toplanır, çubuk uçar, yeni ekran o çubuğun altından açılır. XP'nin küçültme hareketinin aynısı.
**Şaka:** bilgisayarda her şey çöküyor → çalışan tek şey bir başlık çubuğu. Yolda yazısı "(Yanıt vermiyor)" olur, varınca yeni adını alır.

| Geçiş | Çubuk nereden → nereye |
|---|---|
| Masaüstü → arena | Başlatıcının çubuğu → hedef şeridi (fotoğrafın beyaz kenarı altında açılırken) |
| Oda → oda | Geçilen kapının yazı plakası ("Savaş") → hedef şeridi. Kamera kayarken sürer |
| Patron girişi | Hedef şeridi → patron barı |
| Savaş → kart | Hedef şeridi → kart penceresi; seçince geri |
| Patron ölümü → sonuç | Patron barı → sonuç penceresi |
| Ölüm → oyun bitti | Hedef şeridi yerinden kopar, 12° yan düşer, pencere olur |
| Duraklat | Hedef şeridi → pencere; devamda geri |
| Sonuç / oyun bitti → masaüstü | Pencere → başlatıcının çubuğu |

**Reçete.** Yeni `UI/TitleBar.cs`, `DontDestroyOnLoad`, kanvas sırası 32001 (Portal'ın üstü), `raycastTarget` kapalı.
```csharp
// from, to: ekran pikseli. Süre .34 s, unscaled. dt en çok .034
float k = t < .18f ? -.05f * Mathf.Sin(t / .18f * Mathf.PI) : Mathf.SmoothStep(0f, 1f, (t - .18f) / .82f);
Vector2 at = Vector2.LerpUnclamped(from.center, to.center, k) + side * (Mathf.Sin(Mathf.Clamp01(k) * Mathf.PI) * 70f);
bar.sizeDelta = Vector2.LerpUnclamped(from.size, to.size, k);              // yükseklik 44 px altına inmez
bar.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(k * Mathf.PI) * tilt); // tilt: son vuruşun yönü, en çok 8°
```
Kapanan gövde .10 s'de y 1→0 (pivot üst). Açılan gövde y 0→1, S(5,.5). `side` ve `tilt` işaretini `CursorManager.LastStroke` verir: her geçiş oyuncunun son vuruşunun yönüne savrulur. Boyut değişirken metin yeniden yazılmaz; yalnız kalkışta ve varışta.
**Kancalar:** `SceneManager.LoadSavedLevel/LoadMainMenu`, `DungeonController.CurrentRoom`, `BossEnemy.Start`, `PermissionPanel` açılış/kapanış, `RunWindow.OnEnable`. Yeni sahnede hedef hazır değilse çubuk üst ortada en çok 1 s bekler.
**Sakin:** uçuş yok, yeni pencere .1 s solar.
**Neden bozmaz:** 44 px'lik tek çubuk; oda geçişinde mermi ve kesme zaten kapalı.

---
# 2. MASAÜSTÜ

### Masaüstü boşta
*Elenen:* simge nefesi · bulut kayması · pencere salınımı.
*Aday:* **demo penceresi dışarı taşar** · simgeler sırayla birbirinin adını dener · ekran koruyucu kafaları gezdirir.
*Nesne:* geri dönüşüm kutusu. *Şaka:* tanıtımdaki imleç bir düşman kesip coin kazanır → coin pencereden dışarı yuvarlanır ve kutu onu yutar. Reklamdaki kazanç çöpe gider.
*Neden:* demo zaten 4.4 s'de bir dönüyor; sonucu ilk kez masaüstüne ulaşır.
*Reçete:* `LauncherDemo` ikinci kesikte (t = 1.48) olay verir. Başlatıcı ve dükkân kesik yönünde 4 px, S(4,.4). Uzağa göre `uzaklık/2400` s gecikmeyle simgelere `Knock(0, 60)`. Her 3. turda bir soluk coin (%70, sayaçla karışmasın) çerçevenin alt kenarından çıkar: .5 s yuvarlanır, düşer, 2 sekme (60, 18 px), kutuya girer; kutu 1.15/.87, S(6,.35). Coin tıklanmaz ve sayılmaz. *Sakin:* yok. `LauncherDemo.cs`, `RecoveryDesktop.cs`.

### Dükkân: alındı
*Elenen:* yeşil parıltı · konfeti · satırın büyümesi.
*Aday:* **kopyalama animasyonu** · fiş yazıcısı · satır kendini sepete atar.
*Nesne:* klasörden klasöre uçan kâğıtlar. *Şaka:* yükseltme "kopyalanıyor" → kâğıtlar kendi imlecine değil, demodaki imlece gider; ilk kullanan o olur.
*Neden:* satın alınanın ne işe yaradığını yazısız gösterir, iki pencereyi bağlar.
*Reçete:* 4 `folder_sheet`, .09 s arayla, satırdan demo imlecine .38 s, tepe 90 px, dönüş 45°'lik adımlarla. İlki varınca demo imleci 1.35 olur, S(6,.35), sıradaki iki kesiği o boyda atar. Satır tepkisi önceki turdaki gibi. *Sakin:* yalnız kutu dolar. `RecoveryDesktop.ShopRow`, `LauncherDemo`.

### Dükkân: ret
*Elenen:* sağa sola sallama tek başına · kırmızı yanma · "yetersiz" sesi.
*Aday:* **iptal edilen sürükleme** · coin'in cebini ters çevirmesi · fiyatın saklanması.
*Nesne:* sürükle-bırak hayaleti. *Şaka:* coin kahramanca fiyata doğru yola çıkar → yarı yolda parasının yetmediğini görüp sessizce yerine döner.
*Reçete:* coin'in %50 saydam kopyası ve noktalı çerçevesi düğmeye doğru yolun **sahip olunan/fiyat** oranı kadar gider (en çok %85), .22 s ease-out; .12 s bakar; .20 s ease-in geri; asıl coin 6 px hoplar. Ne kadar yaklaştığın görülür. Düğme tıklanabilir kalmalı (`interactable` açık, görünüş gri). *Sakin:* eksik yazısı 1.12. `RecoveryDesktop.ShopRow`.

### Fotoğrafa giriş
*Elenen:* girdap · beyaz patlama · tünel.
*Aday:* **çöp kutusu sığmaz** · simgeler sıraya girer · Başlat düğmesi kaçar.
*Nesne:* geri dönüşüm kutusu. *Şaka:* bütün masaüstü fotoğrafa sığar → kutu ağzında takılır, iki kez itilir, "pop" diye girer.
*Reçete:* Portal'ın yutma aralığında (.08–.58) kutu son gelen olur. Kenarda .12 s: ölçek .3, ezilme 1.25/.8, iki itme (8 px, 14 px), sonra .06 s'de 0. Kâğıt `gulp.Speed += 3`. Toplam süre değişmez. Fotoğrafa dokunulmaz. *Sakin:* .2 s solma. `Portal.cs`.

### Masaüstüne dönüş
*Elenen:* ters oynatma · solma · pencerelerin düşmesi.
*Aday:* **kutu yine en son çıkar** · simgeler karışık dizilir · fotoğraf kusar.
*Nesne:* aynı kutu. *Şaka:* girişteki takılmanın devamı → çıkarken de takılır, bu kez kapağı ayrı gelir.
*Reçete:* pencereler .04 arayla dönünce .25 s boşluk; kutu fotoğraftan fırlar, .42 s yay, yerine 1.2/.8 iner S(5,.35). Bir çöp kâğıdı .15 s geç düşer, üstünde durur. Kaybedince çöpten bir kart simgesinin ucu görünür. *Sakin:* .15 solma. `Portal.cs`, `RecoveryDesktop.cs`.

---
# 3. ARENA BOŞTA: dört bölüm, dört arızalı program
Tek yeni dosya `Virus/ArenaLife.cs` + `Rot.shader`'a dört global. Ek nesne yalnız B2'de (1 sprite). `RoomDecay._pixels` bugün aynı değeri R, G, B'ye yazıyor, gölgelendirici yalnız R'yi okuyor: **G boş, veri taşıyabilir.**

### B1 çim: "Disk Birleştirici"
*Elenen:* çimin dalgalanması · kelebek · taç yaprağı.
*Aday:* **çim birleştiriliyor** · çim biçme robotu · güneşi izleyen çiçekler.
*Şaka:* disk birleştirici çimi sabırla düzgün şeritlere dizer → her savuruşun onu yine dağıtır, o da baştan başlar.
*Neden:* boşta kendi akar, oyunda oyuncunun izini gösterir. Yalnız ±%6 parlaklık; kırmızı mermiye karşı çimin değeri değişmez.
*Reçete:* `RotStep` (.125 s) başına bir sütun ilerler, üç satır birden; bir satır 4.5 s. G: 128 nötr, 160 açık, 96 koyu, satır satır sırayla. `CursorManager` konumunun geçtiği hücre savuruş yönüne göre açık ya da koyu olur, 6 s kilitli kalır. Etkin hücre bir adım %12 açık. Yalnız temiz hücrede:
`c.rgb *= (_Sway == 0 && rot < .2) ? 1 + (g - .5) * .5 : 1;`
*Sakin:* boşta ilerlemez, oyuncu izi kalır.

### B2 mor çit: "Gizli dosya"
*Elenen:* çitin nabzı · spor · sis.
*Aday:* **çitin arkasında gezen gizli klasör** · çitin fısıldaşması · çiçeklerin sana dönmesi.
*Şaka:* gizli dosyalar XP'de yarı saydamdır → bu da kendini görünmez sanıyor. Bakınca donar, bakmayınca yürür.
*Neden:* oyuncu ikinci fark edişte güler; bölüm boyunca izlenme hissi verir.
*Reçete:* bir nokta oda kenarında 2.2 birim/s döner. Gölgelendiricide Wake'in aynısı: `_Crawl.zw * exp(-dot(p,p) * 2.2)`, itme .11 birim, yalnız `_Sway > 0`. Aynı noktada `block_folder`, saydamlık .45, çitin arkasında (sıra 3), iç kenardan .25 birim taşar, qb adımlı ±6° yürüyüş. İmleç 2.5 birimden yakınsa: .08 s'de siner (S(7,.5)), imleç uzaklaşınca 1.2 s bekler, önce bir köşe çıkar. Oda temizse girilmemiş en yakın kapıda durur. *Sakin:* kapıda durağan.

### B3 dama: "Kaydırmalı yapboz"
*Elenen:* damanın yanıp sönmesi · renk kayması · satır titremesi.
*Aday:* **duvar kendini çözen bir yapboz** · dama taşları birbirini yer · silgi arka planı siler, Geri Al getirir.
*Nesne:* masaüstü aracı (kaydırmalı yapboz). *Şaka:* duvar yapbozu saatlerce çözer → son karo hep yanlıştır, hepsini baştan karar.
*Neden:* tek hareketli hücre, yalnız duvarda; karanlık odada göze yer gösterir ama dikkat çalmaz.
*Reçete:* `_Slide = (hücre x, hücre y, yön, p)`. Seçili .5 birimlik hücrede uv, yön boyunca `(1-p)*.5` birim kayar. Kayma .18 s: ease-in, %6 aşım, yerine 1 qb. Vuruşta bir hamle; boş hücre komşuya geçer, yolu imlecin olduğu kenara yaklaşır. 16 hamlede bir 2 vuruş durur, sonra .12 s aralıkla 6 hızlı hamle ("karıştır"). Dalga arasında durmaz. *Sakin:* 4 vuruşta bir, kaymasız.

### B4 NOT FOUND: "Hatırlamaya çalışan resim"
*Elenen:* karıncalanma · harf düşmesi · renk ayrılması.
*Aday:* **resim satır satır yüklenir** · yazı kendini düzeltir · duvar başka dosya dener.
*Nesne:* ağır internette yüklenen resim + minik kum saati. *Şaka:* duvar eski yeşil çiti satır satır yükler → %99'da "NOT FOUND". İnsanın içi de biraz burkulur.
*Neden:* tek ince şerit; oyuncuya neyi geri aldığını hatırlatır. Oda temizlenince ilk kez sonuna varır: ödül.
*Reçete:* `_Recall = (satır y, ön x, yükseklik .5, açık)`; `rot > .8` ve ön'ün solunda `c = clean * .8`. 8 vuruşta bir satır; ön 1.6 s'de basamaklı ilerler (8–14 % sıçrama, arada .1–.3 s takılma). Vardığı yer = ölen düşman oranı, en çok %90. .3 s bekler, .15 s'de sağdan sola silinir. Oda temizlenince bütün şeritler .05 arayla tamamlanır, 1.5 s kalır, biri kapanmayı unutur. *Sakin:* savaşta yok, temizlenince bir kez.
*Not:* bs3_ad B4 duvarında yeşil 0 diyor. Şerit duvarın %5'ini geçmez ama kuraldan sapmadır, bkz. AÇIK SORULAR.

---
# 4. ODA

### Odaya giriş
*Elenen:* düşen bloklar · sis açılması · odanın büyümesi.
*Aday:* **simge durumundan geri yüklenen pencereler** · mobilya taşıyan el · odanın ölçüsünü değiştirmesi.
*Nesne:* küçült / geri yükle düğmesi. *Şaka:* engeller senin unuttuğun açık pencerelerdir → biri yanlış boyda açılır, bakar, düzeltir.
*Neden:* engeller bugün bir karede beliriyor. Açılış, düşman işaretinden (.55 s) önce biter.
*Reçete:* `RoomLayout.Place` sonunda blok alt kenarda ince çubuk (y .15), giriş kapısına uzaklık × .03 s gecikme, .26 s'de y 1, S(5,.45). Sonuncu 1.25 boyda açılır, .12 s sonra 1'e döner. `On = false` ilk .25 s: görünmeyen pencere kesmeyi köreltmez. *Sakin:* anında. `RoomLayout.cs`.

### Kapı (yaprak kopyası yazıldı; bu, rozet ve plaka)
*Elenen:* rozetin parlaması · okun zıplaması · kapının nefesi.
*Aday:* **rozet dosya gibi sürüklenir** · Alt+Tab kutusu · dosya adı düzenleme.
*Nesne:* sürükle-bırak hayaleti. *Şaka:* kapıdan geçerken rozet imlece yapışır → odayı dosya gibi taşırsın, haritaya düşünce yer eder.
*Reçete:* geçişte rozetin %50 saydam kopyası imleci S(5,.4) ile +.5,-.5 izler; kamera durunca haritadaki oda karesine .26 s ease-in uçar, kare 1.25'ten 1'e S(6,.35) (karelerin bugün kendi yayı yok, yalnız harita penceresinin var). Plakası aynı anda Bölüm 1'deki çubuk olur. Yakında (2.2 birim) bekleme davranışı: Savaş rozeti 2 vuruşta bir içeriden dürtülür (1 px, 1 px, 3 px), kilitli bekçi rozeti sana sırtını döner (y ekseninde .16 s çevrilme), Coin rozeti sana 6° eğilir. *Sakin:* hayalet yok. `Door.cs`, `RoomMap.cs`.

### Düşman doğuşu
*Elenen:* yerden çıkma · büyüyerek belirme · ışık sütunu.
*Aday:* **Hansette dosya bırakır** · yapıştır (Ctrl+V) · resmin yukarıdan yüklenmesi.
*Nesne:* sürükle-bırak hayaleti + el. *Şaka:* Hansette düşmanları özenle taşır gibi yapar → son dosyayı baş aşağı bırakır, kafa kendi düzelir.
*Neden:* her dalganın sahibi belli olur; el zaten çitin dışında duruyor.
*Reçete:* işaret süresinde (.55 s) el .16 s dışarı çekilir (-.5), doğuş anında .12 s içeri şaklar (+.9). Resim el yönünden .8 birim ötede %50 saydam başlar, .20 s'de yerine (ease-out, 8 % aşım), iniş 1.2/.83 S(6,.35). Dalganın sonuncusu 180° doğar, .25 s sonra S(4,.35) ile düzelir. Çarpışma bugünkü yerde ve anda. *Sakin:* bugünkü gibi. `EnemyVisual` (doğuş kayması), `VirusDirector.MoveHand`, `Room.Spawn`.

### Dalga arası
*Elenen:* geri sayım · nabız · sessizlik karartması.
*Aday:* **kum saati ilk kez biter** · Hansette parmak tıklatır · pencere "Lütfen bekleyin" der.
*Nesne:* kum saati. *Şaka:* hiç bitmeyen kum saati nihayet biter → bittiği için yeni düşman gelir.
*Reçete:* `WaveBreath` (.7 s): bütün kum saatleri .12 s'de dik durur, .30 s kıpırdamaz, sonra birlikte bir tur 360° (.28 s, %10 aşım) ve el şaklar. Kum saati olmayan odada görevi yalnız el yapar. *Sakin:* yalnız durur. `RoomLayout.Update`, `Room.Spawn`.

### Oda temizlendi
*Elenen:* konfeti · halka · çiçek açması.
*Aday:* **pencereler görev çubuğuna küçülür** · "Güncellemeler yüklendi" balonu · oda kendini kaydeder.
*Nesne:* küçült düğmesi + "Yanıt vermiyor". *Şaka:* bütün engeller kibarca küçülür → biri yanıt vermez, beyazlar, ısrarla durur, sonra utanıp gider.
*Neden:* girişin tersi: açılan her şey kapanır. Boşalan oda kapıları öne çıkarır.
*Reçete:* `_cleanFront` bloğa varınca: 1.03 (.05 s), görev çubuğuna doğru .22 s ease-in (y, x'ten .04 önce), hedef kart yuvalarının altı; `On = false`, `Solid` da `On`'a bakmalı. Bir blok %35 beyaz örtüyle .9 s kalır, 2 px titrer, gider. Klasörler yerinde kapanır. *Sakin:* .15 solma. `RoomLayout.cs`.

---
# 5. DÜŞMANLAR

### Boşta ve ilişkileri: "Bakış trafiği"
*Elenen:* nefes · salınma · göz kırpma.
*Aday:* **kafalar oyuncuya değil birbirine bakar** · sıraya girerler · birbirini taklit ederler.
*Şaka:* seni öldürmeye geldiler → aralarında daha önemli meseleleri var. Uyarı gelince hepsi susup sana döner.
*Neden:* okunurluğu **artırır**: bugün hepsi her an imlece bakıyor, uyarı ayrışmıyor. Artık sana bakan = saldıracak olan.
*Reçete:* `EnemyVisual`'a tek alan. Hedef önceliği: olay (1 s) > uyarıda oyuncu > arkadaş > oyuncu.
```csharp
internal Vector2 Gaze; internal float GazeUntil;   // dünya konumu
Vector2 eye = Warning > 0f || Time.time > GazeUntil ? pointer : Gaze;   // Look hesabındaki imleç yerine
```
Yönetici (`Enemy/EnemyGossip.cs`, statik dizi, saniyede 4 kez) 6–10 vuruşta bir çift seçer: ilki döner; 1 qb sonra öteki döner; ilki iki kez başını sallar (y -.04, +.02), öteki yok der (±5°, iki kez); sonra ikisi birden sana. En çok bir sohbet. *Sakin:* yalnız dönüş.

| Düşman | Nesne | Şakası | Hareket |
|---|---|---|---|
| Göz | Web kamerası | Güvenlik kamerası → dedikodu kaydediyor | Boşta mercek en son vurulan arkadaşa döner, olay yoksa sohbet edene. Uyarıda sana |
| Kilit | Asma kilit | Tek işi beklemek → uyuyakalıyor | 12 vuruşta gövde 7° öne düşer, kulp "tık" diye tutar, S(4,.3). Yanında biri ölünce sıçrar (`Kick(20)`) |
| Çöp kutusu | Geri dönüşüm | Düşman sanıyorsun → temizlik görevlisi | 3 birim içinde ölen, içine düşer (bkz. ölüm). Yuttuktan sonra 1.12/.9 geğirir, bir kâğıt fırlar |
| Kapı | Kaydırma çubuğu | Başını kaydırır → yanındakiler de kayar | Boşta en yakın arkadaşın y'sini izler; 3 birimdeki kafalar ters yönde .05 birim kayar, 1 qb geç. Uyarıda yalnız boşluğu gösterir |
| Popup | Açılır pencere | Reklam → kimse bakmıyor diye üste çıkıyor | 2 birimdeki arkadaşın önüne 5° eğilir; arkadaş 4° öteki yana kaçar, başını uzatıp yine bakar |
| Düz kafa | Kullanıcı hesabı resmi | Nesnesi yok → herkesinkine özenir | Nesneli arkadaşa bakar, onun son hareketini 2 qb geç ve küçük taklit eder |

### Düşman ölümü
*Elenen:* patlama · parçalanma · duman.
*Aday:* **eşya haberi geç alır** · "Dosya kullanımda, silinemiyor" · kafa kendi silme penceresini kapatır.
*Nesne:* geri dönüşüm kutusu + kopyalama kâğıtları. *Şaka:* kafa silinir → taktığı nesne bir an havada kalır, sahibine bakınır, sonra düşer. Odada çöp kutusu varsa düşen her şeyi toplar.
*Reçete:* `LeaveBodies` parçaları .12 s gecikir (yerinde, 0→4° bakınma), sonra .30 s düşer. Çöp kutusu düşmanı 3 birim içindeyse kafa .28 s yayla onun ağzına uçar, kutu S(6,.35). Sağ kalanlar: hepsi ölene bakar (1 vuruş), sonra 1 qb arayla sana. Uyarıdaki bakmaz. *Sakin:* yalnız bakış. `EnemyWear.LeaveBodies`, `Fx` (gecikme alanı), `BaseEnemyManager.Die`.

---
# 6. OLAYLAR

### Seç ve sil
*Elenen:* ekran sarsılması · lazer · kutunun parlaması.
*Aday:* **seçilenler seçildiğini anlar** · sağ tık menüsü açılır · seçim dosya sayar.
*Nesne:* seçim karesi, XP seçim mavisi. *Şaka:* Hansette her şeyi seçip sil der → kendi arkadaşlarını da seçmiştir; onlar elini görür.
*Reçete:* kutuya giren düşman `Tint` #9DB8E8, eline bakar, kutunun yakın kenarına 7° eğilir. Silince sağ kalanlar 1 vuruş ele bakar; el .25 s donar, çitin arkasına yavaş (.7 s) kaçar. Kutunun boyu ve anı aynı. *Sakin:* renk ve bakış. `VirusDirector.SelectBox`.

### Solitaire
*Elenen:* kartların parlaması · ateş izi · konfeti.
*Aday:* **kötü kaybeden desteyi toplar** · kafalar kartları izler · kart yanlış desteye konur.
*Şaka:* ünlü zafer animasyonu oynar → kartı kesersen zafer iptal: el kartları tek tek geri toplar ve küsüp gider.
*Reçete:* kesilince kopyalar zararsızlaşır, sondan başa .02 s arayla ele uçar (.22 s ease-in), her varışta el 2 px iner; deste ele sığmaz, son kart yere düşer, el döner alır. Boşta: kart her sekince alt çit ve 2 birimdeki kafalar 1 kez zıplar. *Sakin:* kartlar .15 solar. `VirusDirector.Solitaire` (`break` sonrası).

### Sürü (Swarm)
*Elenen:* girdap · kuyruklu yıldız · yanıp sönme.
*Aday:* **biri meşgul imleçtir** · hepsi çift tıklar · biri ters yöne bakar.
*Nesne:* kum saati imleci. *Şaka:* sekiz imleç aynı anda nişan alır → sonuncusu hâlâ "yükleniyor", telaşla yetişir.
*Reçete:* son sıradaki, uyarının ilk %50'sinde ucunda .35 birimlik `block_hourglass` taşır, iki kez çevirir; %50'de kum saatini atar, .15 s'de hizaya girer. Uçuş sırası (`i * .06`), çizgisi, hızı aynı. *Sakin:* yok. `VirusDirector.SwarmRing`.

### Kurulum çubuğu
*Elenen:* çubuğun titremesi · blokların parlaması · yüzdenin büyümesi.
*Aday:* **düşen bloklar yürüyerek geri gelir** · süre "3 dk, 47 yıl, 5 sn" · sihirbaz "İleri"ye basar.
*Şaka:* ilerlemeyi kesip düşürürsün → bloklar yerden kalkıp sırayla yerlerine döner. İlerleme çubuğunun neden hep dolduğu anlaşılır.
*Reçete:* kesikte düşen 1–2 blok zemine .35 s düşer, 2 sekme, yatar (saydamlık .7, mermi altında). `value` o hücreye gelince blok 2 qb kıpırdar, .3 s yayla yuvaya zıplar. Aynı 20 hücre kullanılır, yenisi yok. %99'da son blok kapının önünde bekler, sığmaz. *Sakin:* düşen blok kaybolur. `VirusDirector.Install`.

### Mavi oda
*Elenen:* mavi parlama · tarama çizgisi · yazının dökülmesi.
*Aday:* **düşmanlar da mavi ekrandan korkar** · satırlar birbirini suçlar · hata kodu "0xDEAD" olur.
*Şaka:* çöken bilgisayar onun silahı → kendi adamları yanacak satırdan ayak kaldırır.
*Neden:* şerit uyarısını ikinci kez, başka yolla söyler.
*Reçete:* uyarı başlayınca o şeritteki düşman resmi +.14 birim kalkar S(6,.4), qb'de bir ayak değiştirir ±5°, satıra bakar; yanma bitince iner. `Visual.Reach`. *Sakin:* yalnız kalkar. `VirusDirector.BlueRoom`.

### Kırpma
*Elenen:* kenarın titremesi · duvarın kapanma tozu · köşe parlaması.
*Aday:* **kimse fotoğraftan kırpılmak istemez** · tutamaklar kol olur · kırpılan yer sağda beklemede.
*Nesne:* kırpma tutamağı. *Şaka:* kenar daralır → grup fotoğrafında dışarıda kalacaklar kendini içeri sıkıştırır, gülümseyerek ortaya bakar.
*Reçete:* yeni kenara 1 birimden yakın düşman uyarıda içeri 9° eğilir, daralınca .8/1.2 cama yapışır .15 s, S(5,.35), ortadakine bakar. Tutamak kesilip kenar açılınca hepsi 1.1/.92 rahatlar. *Sakin:* yalnız eğilme. `VirusDirector.Crop`.

---
# 7. PATRONLAR
Giriş, `Room.Spawn` içindeki işaret süresinde (.61 s) oynar: patron henüz yoktur, boş yere kesilmez, saldırı anı değişmez. Ölüm, sonuç penceresinden önceki `screenDelay` (.7 s) içinde biter. Yeni `Virus/BossShow.cs`: `Enter`, `Phase`, `Die`.

### Ortak faz geçişi: "son_SON_gerçek"
*Elenen:* kükreme · kızarma · ekran sarsılması.
*Aday:* **dosya adını değiştirir** · yeniden başlatır · yama yükler.
*Şaka:* ölmek üzere olan patron yenilenmez → kendini başka adla kaydeder: "Güvenlik Duvarı" → "…_son" → "…_son_GERÇEK".
*Reçete:* ezilme (`Blow(8)`) sırasında bardaki ad seçim mavisi olur .15 s, `rename_caret` yanında, ek üç adımda belirir (3 × .06 s), bar `Punch(5)`. Bölmeler ve can doğru kalır. Metin tablodan. *Sakin:* ad bir kerede değişir. `RunHud`, `BossEnemy.OnHurt`.

| | Giriş (.61 s) | Faza özel (.5 s) | Ölüm (.7 s) |
|---|---|---|---|
| **B1 Beklenmeyen Hata** | *Elenen:* düşme, titreme, uyarı sesi. *Aday:* **donan pencere izi**, hata yığını yağmuru, "Tamam" kaçar. *Şaka:* takılan pencere iz bırakır → patronun gövdesi zaten o izdir. Pencere kenardan ortaya 6 kopya bırakarak gelir (.07 s arayla), kopyalar sondan başa çekilip yığına oturur (.15 s), en son Dikkat simgesi düşer, eğri durur | Dikkat simgesi yığından kayar (12°, .2 s), baş eğilip bakar, simge geri oturur ama ters yöne eğri | *Aday:* **pencereler tek tek kapanır**, mavi ekran, "Hata bildirilsin mi". Altı pencere .07 s arayla kendi X'inden kapanır; kafa her birinde bir basamak iner; son pencerede başını sallar, X'e kendi basar |
| **B2 Gölgen** | *Elenen:* duman, yerden sızma, kopya belirmesi. *Aday:* **imlecin gölgesi istifa eder**, ışık söner, fare izi. *Şaka:* "İşaretçi gölgesi" bir ayardır → gölge ayrılmaya karar verir. B2'de imlecin altında `ground_shadow` vardır; .1 s senden geç kalır, .3 s'de ortaya kayar, .2 s'de y 0→1 ayağa kalkar. Savaş boyunca imlecin gölgesi yoktur | Son vuruşunun yönünde 25° eğilip düzelir, S(3,.35): seni taklit eder | *Aday:* **gölge işine döner**, silgiyle silinir, ışığa kaçar. Yere yatar (.18 s), sürünerek imlece gelir (.35 s, imleci izler), altına yerleşir. Yarım kalmış bir "özür" gibi 2 px hoplar |
| **B3 Güvenlik Duvarı** | *Elenen:* alev, yerden yükselme, tuğla yağmuru. *Aday:* **kapıların çiti patron olur**, güncelleme indirir, bölmeler kayar. *Şaka:* güvenlik duvarı kapıları korur → kapıların kendisini söküp giyer. Dört kapı yaprağının kopyası (alt kapı önce, .08 arayla) .3 s'de ortaya kayar, üst üste oturur, alev en son "çak" diye yanar | Üst sıra 6 px hoplar, biri yanlış oturur; iki kez vurup düzeltir | *Aday:* **sonunda birine izin verir**, söner, yıkılır. Ortasında boşluk açılır (.12 s), bir kâğıt (`folder_sheet`) sakince geçer (.25 s), duvar buna dayanamayıp öne devrilir (y 1→.1, .2 s ease-in), alevler kâğıda bakar gibi eğik söner |
| **B4 Hansette** | *Elenen:* ışık, büyüyerek gelme, gülme. *Aday:* **el sahibini içeri sürükler**, pencereden tırmanır, profil resmi iner. *Şaka:* dört bölümdür gördüğün el nihayet işe gelir → kendini dosya gibi sürükler ve baş aşağı bırakır. El ortaya gider, Hansette %50 hayalet olarak arkasından, S(3,.45); bırakınca 180°→0 S(3,.35). Artık dışarıda el yok | El tekrar çıkar, elbisesini çekiştirir gibi resmi 1.08/.93 düzeltir, geri girer | *Aday:* **X'e tutunur**, kendini siler, ekran koruyucuya döner. Yukarı kayıp patron barına asılır (.15 s), sarkaç ±10° S(1.6,.2), parmağı X düğmesine gelir; tuttuğu şey onu kapatır. Bar kapanır, Hansette düz aşağı .2 s |

*Sakin (hepsi):* giriş ve ölüm .15 s solma, B2 gölgesi yine gelir gider. *Neden bozmaz:* girişte mermi yok, ölümde `Bullets.Clear` çalışmış olur; çarpışma alanı resme hiç bağlı değil.

---
# 8. PENCERELER VE SON

### Kart seçimi (uçuş yazıldı; bu, seçimden öncesi)
*Elenen:* kartın parlaması · eğilme · fiyatın yanması.
*Aday:* **ısrarcı kurulum sihirbazı** · önceden işaretli kutu · okunmayan sözleşme.
*Şaka:* Hansette "Hayır, izin yok" düğmesini sinsice kenara iter → bakınca ıslık çalar gibi bırakır, düğme yerine döner.
*Reçete:* 5 s kararsız kalınca el sağ alttan girer (S(2.2,.7)), düğmeyi iki dürtmede 16 px iter. İmleç 220 px'e girince el .12 s'de siner, düğme S(6,.5) ile yerine döner: imleç varmadan yerindedir. Tıklama alanı hiç kaymaz (yalnız çocuk resim). Kart üstündeyken eldeki işaret parmağı en pahalı kartı 2 kez gösterir. *Sakin:* el gelmez. `PermissionPanel.cs`.

### Anahtar (uçuş yazıldı; bu, varış)
*Elenen:* parıltı · dönme · halka.
*Aday:* **yanlış yuva** · pusula gibi kilitli kapıyı gösterir · kilit düşmanı imrenir.
*Şaka:* anahtar yuvasına uçar → önce kalkan yuvasını dener, sığmaz, sağa sola bakar, doğrusunu bulur. Her anahtarın ilk denemesi gibi.
*Reçete:* uçuş hedefi önce `_shield`; .10 s'de iki dürtme (5 px), 180° çevirip bir daha (USB gibi), sonra 52 px sağa .16 s, `Punch(7)`. Haritadaki bekçi odasının karesi aynı anda 1.3'ten 1'e. *Sakin:* doğrudan. `RunHud.ShowStatus`.

### Bölüm sonu penceresi
*Elenen:* yıldızlar · konfeti · sayının büyümesi.
*Aday:* **portre sonraki bölüme kaçar** · "Hata raporu gönder" · resim görüntüleyicide "Sonraki".
*Şaka:* yendiğin Hansette çerçevesinde hüzünle durur → coin sayımı biterken çerçeveden sıvışır; "Seviye 2: Gir" düğmesi içeriden tıkırdar.
*Neden:* göz tam basılacak düğmeye gider.
*Reçete:* sayım sırasında portre sayıya bakar (3° eğik); bitince .5 s; .10 s bir göz atar (8 px yukarı), .22 s'de çerçevenin altına iner (`RectMask2D`), boş çerçeve kalır; .35 s sonra düğme iki kez içeriden dürtülür (`Knock(3)`, `Knock(4)`). Son bölümde kaçmaz, resim kırık resim simgesi olur. *Sakin:* durur. `RunWindow.Result`.

### Ölüm ve oyun bitti
*Elenen:* karartma · kırılma · yavaş çekim.
*Aday:* **Kes / Yapıştır** · imleç "Yanıt vermiyor" · düşmanlar başına toplanır.
*Şaka:* Hansette kartlarını Ctrl+X ile alır: kesilen dosyalar gibi solarlar → birini unutur, pencere açıldıktan sonra geri dönüp alır.
*Neden:* "Alınanlar" listesinin nereden geldiği görülür; ceza anlaşılır.
*Reçete:* `screenDelay` (.7 s) içinde görev çubuğundaki kartlar .05 arayla %45 saydam olur. Pencere açılınca simgeler yuvalarından "Alınanlar" paneline .05 arayla uçar (.30 s, 80 px yay, S(6,.4) iniş). Sonuncusu 1.4 s sonra, el eşliğinde. Düğmeler baştan basılabilir. *Sakin:* panelde hazır. `RunWindow.GameOver`, `RunHud`. Zaman durduğu için unscaled.

### Duraklatma
*Elenen:* bulanıklık · pencerenin nefesi · yavaş dönen simge.
*Aday:* **ekran koruyucu** · düşmanlar mola verir · el pencereyi tıklatır.
*Şaka:* oyunu durdurursun → 6 s sonra ekran koruyucu açılır, dört kafa oradan oraya seker. Fareye dokununca yakalanmış gibi yerlerine kaçarlar.
*Reçete:* pencerenin arkasındaki karartmada 4 kafa (120 px), 150 px/s düz yol, kenarda ezilme .8/1.2 S(6,.35), çarpışınca birbirine bakar. İmleç kıpırdayınca .2 s'de en yakın kenara. Köşeye tam denk gelen bir kez döner. Oyun sahnesindeki gerçek konumlar değişmez. *Sakin:* yok. `RunWindow.Pause`.

### Final
*Elenen:* patlayan ışık · yazı akışı · havai fişek.
*Aday:* **grup fotoğrafı** · bilgisayar kapanır · Hansette arkadaş isteği gönderir.
*Nesne:* boyutlandırma tutamağı. *Şaka:* bölüm boyunca kırpan Hansette → bu kez köşeden tutup fotoğrafı **büyütür**, kendine yer açar. Kıskançlığın çözümü bir kırpma tutamağıdır.
*Reçete:* `Ending()` içindeki 364×380 görüntüleyicinin yanında boş baskı kartı (kod çizer; gerçek fotoğrafa dokunulmaz). Kafalar .25 arayla zıplayıp dizilir (.35 s, 1.15/.87). El köşe tutamağını iki çekişte 90 px genişletir (önceki turdaki çekiş sayıları). Hansette boşluğa kayar, 12° eğik; yanındaki kafa ona bakar, sonra hepsi öne. Beyaz kenar 6 px kapanıp açılır (deklanşör, parlama yok). Toplam 3.2 s, tıklayınca atlanır; "Baştan başla" ilk kareden çalışır. *Sakin:* bitmiş hâli. `RecoveryDesktop.Ending`.

---
# 9. JENERİK → MASAÜSTÜ NESNESİ
| Bugün | Yerine | Dosya |
|---|---|---|
| `Fx.Shards` mor parçalar (ölüm, seçim, sürü, Solitaire) | `folder_sheet` kâğıtları, en çok 5; kopyalama animasyonunun yayıyla | `Fx.Shards` içinde tek yer |
| Kapıdaki yeşil kırıntı | Üç pencere düğmesi (_ □ X) sırayla düşer | `Door.Move` |
| Beyaz imleç ölüm parçaları (16) | `cursor_broken_top` + `cursor_broken_bottom`, iki parça | `GameFeel.PlayCursorDeath` |
| Ölüm dumanı (`puffPrefab`) | Küçük kum saati bir kez döner, ya da duman kalkar | `GameFeel.PlayEnemyDeath` |
| `Juice.Ring` | Kalsın: çizilmiyor, yalnız çiti büküyor | |
| Doğuş işareti, tehlike karosu, uyarı çizgisi | **Değişmez.** Uyarı şaka yapmaz | |
| Kurulum çubuğundaki dalga (`wave`) | Yürüyen bloklar gelince kaldır | `VirusDirector.Install` |

# 10. YENİ ÇİZİMLER (hepsi düz, siyah konturlu, `_r` kopyasıyla)
| Dosya | Tarif | Kim için | Yedeği |
|---|---|---|---|
| `win_buttons` | Yan yana küçült, büyüt, kapat düğmesi; üç ayrı kare, bölümün çerçeve renginde | Kapı, B1 ölümü | `X BUT` |
| `cursor_wait` | Yalnız kum saati imleci, 48 px, elle çizilmiş | Sürü, B4 duvarı | `block_hourglass` |
| `broken_image` | Köşesi kırık boş resim simgesi | Son bölüm portresi | Beyaz kutu |
| `hansette_hang` | Hansette iki eliyle yukarı tutunmuş, bacaklar sarkık | B4 ölümü | Mevcut çizim, döndürülmüş |
İlk üçü için A listesi beklemez. Windows'un kendi simgesi, bayrağı ve sesi kopyalanmaz (D023 açık).

# 11. SIRALAMA
**A · bu gece (12), yazma sırasıyla**
| # | İş | Kapsadığı satırlar | Dosya | Çekirdek |
|---|---|---|---|---|
| 1 | Bakış trafiği | Düşman boşta, uyarı okunurluğu | `EnemyVisual`, yeni `EnemyGossip` | `Gaze` alanı + tablo. 8, 10 ve 11 buna bağlı |
| 2 | Eşya yaşar | Odaya giriş, dalga arası, oda temiz | `RoomLayout` | Üç durum, tek yay |
| 3 | Arena boşta B1, B4 | İki bölüm | `ArenaLife`, `Rot.shader`, `RoomDecay` | G kanalı, `_Recall` |
| 4 | Arena boşta B2, B3 | İki bölüm | aynı | `_Crawl` + 1 sprite, `_Slide` |
| 5 | Başlık çubuğu | Bütün geçişler | yeni `TitleBar` | Önce oda → oda ve patron → sonuç; sonra kalanı |
| 6 | Jenerikleri değiştir | Kapı, ölüm, olaylar | `Fx`, `Door`, `GameFeel` | Tek noktadan |
| 7 | Hansette dosya bırakır | Düşman doğuşu | `EnemyVisual`, `VirusDirector`, `Room` | Yalnız resim kayması |
| 8 | Eşya haberi geç alır | Düşman ölümü | `EnemyWear`, `Fx`, `BaseEnemyManager` | Gecikme alanı, çöp kutusu hedefi |
| 9 | Patron girişi ×4 | Dört patron | yeni `BossShow`, `Room.Spawn` | .61 s içinde |
| 10 | Patron ölümü ×4 + ad ekleri | Dört patron, faz | `BossShow`, `RunHud` | .7 s içinde |
| 11 | Olaylara tepki | Seç ve sil, mavi oda, kırpma | `VirusDirector` | Üçü de bakış + eğilme |
| 12 | Demo taşar + kopyalanan yükseltme | Masaüstü boşta, dükkân alındı | `LauncherDemo`, `RecoveryDesktop` | Tek olay |

Gece yetmezse kesme sırası: 12, 11, 10'un faza özel sütunu, 4'ün B3'ü. 1, 2, 3 ve 5 kesilmez: "statik" 1–4'le, "kopuk" 5'le çözülür.

**B · sonra, etki sırasıyla:** oyun bitti Kes/Yapıştır · çöp kutusu takılır (giriş ve dönüş; Portal bağlanınca) · bölüm sonu portresi · kurulum blokları · Solitaire destesi · anahtar yanlış yuvada · ret hayaleti · kapı rozeti sürükleme · kart sihirbazı · final fotoğrafı · ekran koruyucu · sürüde meşgul imleç · patronun faza özel hareketi.

# 12. YENİ METİNLER (öneri)
| Anahtar | TR | EN |
|---|---|---|
| title.busy | (Yanıt vermiyor) | (Not responding) |
| boss.suffix.1 | _son | _final |
| boss.suffix.2 | _son_GERÇEK | _final_REAL |

# 13. ONAY
Koddan onay verilmez. İstenen kayıt, 30 fps: her bölümden 10 s boşta oda · bir odanın girişten temizlenmesine kadar tamamı · dört patronun girişi ve ölümü · oda → oda ve patron → sonuç geçişi · üç olay · aynıları Sakin açıkken. **Geçme ölçütü:** durdurulan rastgele bir karede en az bir nesne hareket hâlinde olmalı; sesi kapalı izleyen biri uyarı veren düşmanı 1 saniyede göstermeli; iki sahne arasında çubuksuz kare olmamalı.

# AÇIK SORULAR
1. **B4 duvarında yeşil şerit** (bs3_ad "yeşil 0" diyor). (a) %5 sınırıyla izin ver **(Önerilen)**: bölümün tek duygusal hareketi. (b) Yeşil yerine bir önceki görünüş (dama): kural bozulmaz, anlam zayıflar. (c) Açık bırak.
2. **Patron adına ek** ("_son_GERÇEK"). `VirusDirector` yorumunda "patron asla yalan söylemez" yazıyor. (a) Ek yalan sayılmaz, ad yanında kalır **(Önerilen)**. (b) Ek yalnız Hansette'de. (c) Açık bırak.
3. **B2'de imlecin altına gölge** (patron girişi buna dayanıyor). (a) Yalnız 2. bölümde ekle **(Önerilen)**. (b) Bütün bölümlerde: her yerde derinlik, ama 1. bölümün görünüşü değişir. (c) Açık bırak.
