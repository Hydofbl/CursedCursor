# UI/UX raporu · PC, fare · oyun içi 1920x1080

Kareler, kod ve metin tablosuna baktım; oyunu oynamadım.

## A. En derin üç neden
1. **Olay var, cümlesi yok:** oyun "ne oldu, kim yaptı, ne kazandım" üçlüsünü hiçbir yerde birlikte söylemiyor.
2. **Yazıda tek ses var:** oyun içi HUD, kart ve sonuç yazıları tek kalın fonttan geliyor (`HudFont` = Condensed-**Bold**). Üstüne `<b>` basılan başlıklar iki kez kalınlaşıp harf arası açılıyor (`boldSpacing: 7`). "Eski UI da durmuyor, kötü duruyor" hissinin ölçülebilir yarısı bu.
3. **Lanet, güçle aynı sesle konuşuyor:** Ada "ilk ölen ikiye bölünür" satırını kendi gücü sanıp aldı.

## B. Maddeler

**2 Açılış.** Ekibin eski "Mindows / Gereğinden fazla professional" ekranı dönsün. `introObj` hâlâ duruyor, `İntroController` onu açılışta kapatıyor. 3,2 sn; altta kayan üç blok. Tık ya da tuş geçer. Uygulama açılışında bir kez; oyundan dönüşte yok.

**3 İlk masaüstü.**
- a) Yalnız Sıraç'ın sohbeti. b) Fotoğraf solda, sohbet sağda, ikisi de Sıraç. **Oyum a**; Ada'nın son cümlesi "Sıraç açık gelsin sadece".
- Sohbet 600x606, sağ alt; "Oyuna gir" düğmesi orada kalır (248x76).
- İlk 20 sn Hansette, pop-up ve bildirim yok. İlk pencere, oyuncu bir şeyi açıp kapatınca gelir: virüs harekete cevap verir.

**4 X.** X pencereyi ve sekmesini 0,12 sn'de simgesine doğru küçültür. "_" yalnız küçültür, sekme kalır. Çift tık yeniden açar.

**5 Menüler.** Başlık boşluklu tek yazı olmaktan çıksın; her sözcük ayrı düğme. Satır 32 px, yazı 24, liste 260 px geniş, üstünde gezinen satır mavi. Pasif satır gri ama okunur.

| Menü | İçindekiler |
|---|---|
| Dosya | Aç · Kapat |
| Düzen | Kopyala (gerçekten ikinci pencere açar, en çok 3) · Sil → "Bu dosya kullanımda: Hansette" |
| Görünüm | Büyük · Küçük · Tam ekran |
| Yardım | Tutorial.txt'yi açar |

**6 Kırılma.** Masaüstünde kılıç yok, düz ok var. Kılıç "Oyuna gir"e basınca çizilir. Ok tıklar, kılıç keser.

**7 Pop-up'lar.** Kendiliğinden giden yok. Üst sınır 8; sekizincide yenisi gelmez, en alttaki öne çıkar. Yenisi en üst pencerenin düğmesini asla kapatmaz. Başlıktan sürüklenir.

**11 Belgeler.** Her biri en çok 4 satır. Tutorial.txt: "Tıklama. Üstünden geç. / Kırmızı can yakar. / Önce anahtar, sonra bekçi. / Kart alırsan laneti de alırsın."

**12 Çöp kutusu.** Boş kutu yerine liste penceresi (640x420): oyuncunun son kapattığı 5 pencerenin adı, saatiyle. "Geri yükle" o espriyi yeniden açar. Bir satır silinemez: "sen.lnk". Kırılmaz, açılır.

**14 Pop-up ödülü.** Başlık sayar: `Reklam (3)` → `(2)` → `(1)`. Her kesik kenardan bir parça koparır. Sonuncuda başlık 0,8 sn "+15 coin" yazar, sonra pencere düşer. Miktar ayar dosyasında.

**16 Kurulum çubuğu.** Ödül baştan yazılı: solda coin ikonu ve "Kes: +40", sağda kırmızı uçta "Dolarsa: 36 mermi" (kod iki halka, 18'er mermi atıyor). Üç son da görünür:

| Son | Çubukta 1,2 sn |
|---|---|
| Kesildi | "İptal edildi. +40" |
| Düşman bitti | "Yarım kaldı. +20", yarım ödül öder |
| Doldu | "Kuruldu.", çubuk kırmızıya döner ve oradan ateşler |

**17 Hasar: can blokları dökülür.** Can çubuğunda bir blok 5 can. Vurulunca aynı yeşil bloklar kılıçtan dökülsün.
- 0 sn: 0,07 sn duruş. Kılıcın 60 px üstünde "−10": 44 px beyaz, #C4122F plaka (6,0:1).
- 0–0,45 sn: 10 can = 2 blok, vuruşun ters yönüne sıçrar; çubuktan aynı 2 blok eksilir.
- 0–0,25 sn: ekranın dört kenarında 20 px kırmızı çerçeve. Tam ekran kırmızı yok.
- Vuran düşman ya da mermi 0,3 sn kırmızı çizgiyle kalır: "beni bu vurdu".
- 1 sn'lik dokunulmazlıkta kılıç bugün bembeyaz oluyor, kalkan karesinde de öyle. Hasarda kılıç yanıp sönsün; kalkanda mavi kalkan ikonu çıksın, ekran ortasındaki "Kalkan darbeyi engelledi" yazısı kalksın.
- Az harekette blok sıçramaz; çerçeve sabit, sayı kalır.

**18 Vuruş ve kazanç.** Kesikte hasar 30 px beyaz, siyah çizgili, 0,5 sn. 0,25 sn içindeki vuruşlar tek sayıda toplanır. Ölümde "+12" 38 px sarı, yanında coin; sayı düşmandan sekmeye uçar. Ekranda en çok 6 sayı. Hasar beyaz, kazanç sarı ve ikonlu, can yeşil ve kalpli: renk tek başına anlam taşımaz.

**19 Can.** Hasarın tersi: yeşil bloklar yerden kılıca, oradan çubuğa girer; "+10" kalple. Kaynak:
- a) Oda temizlenince 5 can. b) Yaralıyken (can yarının altında) her odadaki bir düşman yeşil blok taşır; onu kesmek 10 can verir. **Oyum b**: can bir hedef olur, zorluk sahibi oyuncuda bozulmaz.

**23 Kartlar: iki kâğıt, bir zımba.**

Araştırmadan aldığım:
- [Slay the Spire](https://slaythespire.wiki.gg/wiki/Decay): lanetin kendi kartı ve kendi zemini var. → Lanet kutucuk değil, ayrı kart.
- [Hades, Chaos](https://primagames.com/gaming/hades-chaos-realm-chaos-blessings): adın ilk yarısı lanet, ikinci yarısı nimet. → İki yarı bir bütün. (Orada lanet geçici; bkz. C2.)
- [Inscryption](https://inscryption.fandom.com/wiki/Sigils): kural kartta işaret, uzun metin kural kitabında. → Kartta ikon ve tek satır, ayrıntı duraklatmada.

Ölçü (420x620 yuva, aralık 24):

| Parça | Yer | Biçim |
|---|---|---|
| Güç kartı | üst, 420x340 | beyaz; ad 34 px kalın, ikon 150, satır 30 px düz |
| Zımba | birleşme çizgisi, 64x18 | ikisi birlikte gelir |
| Lanet kartı | alt, 396x250, 2° eğik | zemin #2A0F45; "LANET" 24 px #D9B8FF (9,8:1), ikon 96 (vuran düşman), satır 30 px beyaz |

- Pencere başlığı: "Birini al. Laneti de gelir." Alt başlık, virüs payı ve üç kez tekrarlanan "Hansette de alır" gider. Sağ altta "Hiçbiri".
- Seçince zımba kopar: güç senin çubuğuna, lanet Hansette'nin eline uçar (0,45 sn).

Bütün satırlar 30 px'te 384 px'e tek satır sığıyor (ölçüldü, en uzunu 376). EN ölçülmedi.

| Kart | Güç | Lanet |
|---|---|---|
| Kopyala | İlk kesik bir daha vurur | Avcılar iki kez atılır |
| Karantina | İlk kesik yavaşlatır | Yakan bir alan gezer |
| Geri Al | Odada ilk darbe silinir | Silinen darbe 8 mermi olur |
| Çatalla | Kesik yandakine sıçrar | İlk ölen iki düşman olur |
| Sürükle | Uzun savuruş 2 kat vurur | Mermiler %15 hızlanır |
| Pano | Sıyıran mermi senin olur | Fırlatıcılar çift atar |
| Birleştir | İki blok dönüp keser | Bir düşman mermi kuşanır |
| Otomatik Kayıt | 4 saniyede bir 3 kat vuruş | 8 saniyede bir 5 mermi |
| Değişiklikleri İzle | İzin düşman keser | İzine mayın düşer |
| Geri Dönüşüm | Ölenin çöpü 2 can verir | Kalan çöp mermi olur |
| Sıkıştır | Ölen patlar: 15 hasar | Her patlama 6 mermi saçar |

**24 Alt çubuk.** 58 → 72 px (yalnız çit payından alır). Üstte 20 px ad, altta 44 px içerik. Bütün parçalar #140A24 kuyuda, beyaz yazı 19:1; 2. ve 3. bölümün asit sarısı yalnız aralarda görünür.

| x | Ad | İçerik |
|---|---|---|
| 8–420 | CAN | kalp, "79 / 100", blok çubuk |
| 432–520 | KALKAN | dolu / boş |
| 532–620 | ANAHTAR | dolu / "yok" |
| 640–1180 | KARTLARIN | 11 yuva, 44 px; altında 6 px mor lanet şeridi |
| 1720–1912 | COIN | ikon, sayı; altta "bu oda +36" |

- Lanet işlediğinde o kartın mor şeridi 0,3 sn zıplar: "bu mayın İzle'den geldi".
- "Virüs %20" silinsin. Kodda yalnız bölüm ve kart sayısından hesaplanıyor, hiçbir şeyi etkilemiyor.

**25 Yazı ve pencere.**
- a) DejaVu Condensed kalsın; gövde Regular, başlık Bold, `<b>` kalın fonttan temizlensin, `boldSpacing` 0. b) Tahoma'ya yakın, lisansı açık yeni font. **Oyum a, hemen**; b ancak yan yana kareyle. Windows'taki Tahoma dosyasını oyuna koymayalım, dağıtım izni doğrulanmadı.
- XP'de başlık Trebuchet kalın, gövde Tahoma idi. Bizde de iki ses: başlık kalın, gövde düz. Pencere boyları 32 / 28 / 20.
- Pencere: başlık 44 px, kenar 4 px, X 32x32, iç boşluk 24. Gövde yazısında gölge ve kontur yok.
- 2. bölümün yeşil başlığında yazı koyu kalsın: ölçüm 6,1:1; beyazı eşikten kalır.

**9 Etiket.** İmlece yapışık isim yok. XP ipucu kutusu: sarı #FFFFE1, 1 px siyah çizgi, 22 px düz yazı. 0,6 sn durunca çıkar, eylemi yazar: "Taşınıyor: fotoğraf.jpg". Ad yazmaz; imlecin yeşil çizgisi kim olduğunu söyler.

## C. Yeni fikirler
1. **Ölüm sebebi satırı** (küçük): kayıp penceresinde "Seni bitiren: mayın. Kaynak: Değişiklikleri İzle".
2. **Süreli lanet** (orta): lanet 3 oda sürer, şeridi oda oda kısalır, sonra düşer; güç kalır. Hades'ten. Dengeyi değiştirir, Ada'ya sorulur.
3. **Kartı masada deneme** (orta): üstüne gelince pencerenin altındaki 420x120 şeritte kendi kılıcın gücü bir düşman üstünde oynar.

## D. Silinecekler
- Virüs yüzdesi, "Virüsün payı", kart ekranındaki Hansette fısıltısı.
- Ortadaki lacivert bildirim plakası.
- "Üstünden geç. Kırmızıdan kaç." ilk odadan sonra. Yerine yalnız "Kalan: 3".
- Dövüşte sağ alt Hansette balonu; yalnız bekçide kalsın.
- Kamyon, isim etiketi, "Son görülen".

## E. Yayını durduracağım tek şey
**Hasar.** Test: 5 kişi, 3 dakika. Her vuruştan sonra durdur, "canın azaldı mı, ne vurdu?" diye sor. Her kişi 5 vuruşun 4'ünü çubuğa bakmadan bilemiyorsa yayın yok.
