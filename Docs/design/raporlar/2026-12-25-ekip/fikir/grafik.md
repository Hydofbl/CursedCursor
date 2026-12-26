# Grafik tasarım raporu: yazı, pencere, kart, açılış

Deneme görseli: C:/Users/vyxnyv/AppData/Local/Temp/claude/s/022962577802/scratchpad/grafik_test/m.png (yön taslağıdır, onaylı tasarım değil). Font karşılaştırması: aynı klasörde f.png.

## A. En derin üç neden

1. **Yazı iki kez kalınlaştırılıyor.** Oyun içindeki HudFont zaten DejaVu Condensed Bold. Kod üstüne `<b>` ya da `FontStyles.Bold` ekliyor. Bold fontun ağırlık tablosu boş olduğu için TMP harfi şişiriyor ve arayı açıyor (`boldSpacing: 7`). Ada'nın gördüğü "efekt" büyük olasılıkla bu.
2. **Her şey kalın, o yüzden hiçbir şey önemli değil.** Kart adı, güç, bedel ve düğme 26-32 px arasında ve hepsi kalın. Göz nereden başlayacağını bilmiyor.
3. **Pencere XP, içi web kartı.** Yuvarlak lila kutu, lacivert yazı ve ince mavi çerçeveli satırlar Windows'a ait değil.

## B. Maddeler

### 25. Yazı ve pencere

Tahoma, Trebuchet ve Franklin Gothic Microsoft'un; oyuna konmaz. Sekiz serbest fontu Türkçe harflerle yan yana bastım.

- **a (oyum):** DejaVu Sans Condensed kalsın, doğru kullanılsın. Tahoma'ya en yakını o: aynı cümle normalde %4, kalında %2 daha geniş. Sorun fontta değil, kullanımında. Yeni dosya gerekmez.
- **b:** PT Sans Caption. Trebuchet'ye yakın ve sıcak, ama düz yazısı belirgin geniş; Türkçe satırlar taşar.
- Yalnız "Mindows" logosu ve Başlat için **Libre Franklin Bold Italic** (OFL). İndirme için Ada'nın onayı ve lisans dosyası gerekir. Onay gelmezse logo DejaVu Bold ile yazılır.

Yapılacak:
- HudFont normal kesime döner. Normal fontun ağırlık tablosu gerçek Bold'a zaten bağlı; `<b>` o zaman doğru çalışır.
- İki fontta `boldSpacing` 0. Normal fontta ve Shadow materyalinde `_FaceDilate` 0,12 yerine 0.
- Bold font doğrudan kullanılan yerde `<b>` ve Bold stili kalkar.
- Otomatik küçültme son çaredir, alt sınırı %90. Sığmayan metin kısaltılır.

XP'nin ölçüleri yaklaşık 2,4 kat büyütülmüş hâliyle tek ölçek:

| Yer | Boy | Kesim |
|---|---|---|
| Pencere başlığı | 32 | kalın, 2 px sert gölge |
| Ana cümle (pencerede bir tane) | 40 | kalın |
| Gövde, menü, düğme, görev çubuğu | 28 | normal |
| Yardımcı satır, ipucu | 26 | normal, en küçük boy |

Renk: gövde #111111, zemin #ECE9D8, beyaz alan #FFFFFF, kutu kenarı 2 px #7F9DB9. Lacivert gövde yazısı kalkar. Pencere içinde yuvarlak köşe olmaz; yuvarlaklık yalnız başlığın üstünde. Ada'nın çerçeve çizimleri aynen kalır. Simge adlarının gri hapı gider: beyaz yazı, 2 px sert siyah gölge; seçilince #316AC5 dolgu. Bulut üstünde kontrast 4,5'in altına düşerse gölge koyulaşır.

### 23. Kartlar

Okuma sırası: simge, güç, lanet. Hepsi bir saniyede.

- **a:** Tek pencere, iki kat. Üstü beyaz, altı mor. Temiz, ama bugünkünün büyütülmüşü.
- **b (oyum):** Lanet, kartın üstüne açılan ikinci pencere. Güç penceresi 400x470, simge 200, cümle 42 px kalın. 0,35 sn sonra sağ alttan mor "Hansette" penceresi çıkar ve 32 px taşarak kartın altına yapışır: 400x248, simge en az 120, cümle 34 px kalın. İkisi tek düğmedir. X'i yoktur; oyuncu bedeli kapatamayacağını görür.

b, laneti açıklamak yerine gösterir: virüsün penceresi gücün üstüne biner. Bedel zemini #EADFFB, yazısı #3B0F5C (ölçüm 11,7:1).

"Hansette de alır" etiketi ve yüz resmi gider. Üst satır "Bir güç seç. Laneti de gelir." olur. Ayrıntılı kural, üstüne gelinen kart için pencerenin durum çubuğunda tek satır, 26 px.

| Kart | Güç | Lanet |
|---|---|---|
| Kopyala | İlk kesik bir daha vurur | Avcılar iki kez atılır |
| Karantina | İlk kesik yavaşlatır | Odada ateş gezer |
| Geri Al | Odada ilk darbe silinir | Silinen darbe 8 mermi olur |
| Çatalla | Kesik yakındakine sıçrar | İlk ölen ikiye bölünür |
| Sürükle | Uzun, hızlı savuruş 2 kat | Mermiler %15 hızlı |
| Pano | Kıl payı kaçtığın mermi senin | Fırlatıcı 2 mermi atar |
| Birleştir | Çevrende 2 blok döner | Bir düşman mermi halkalı |
| Otomatik Kayıt | 4 saniyede bir 3 kat vuruş | 8 saniyede bir 5 mermi |
| Değişiklikleri İzle | İmleç izi keser | 6 saniyede bir mayın |
| Geri Dönüşüm | Çöp topla, 2 can al | Kalan çöp mermi olur |
| Sıkıştır | Ölen düşman patlar | Patlama 6 mermi saçar |

"İzin keser" yazmayın: "izin" kelimesi "permission" diye okunuyor. Taslakta ben de bu hataya düştüm.

### 2. Açılış

Malzeme projede var: panda logosu, yükleme çerçevesi, mavi blok, XP açılış sesi ve "Mindows / Gereğinden fazla professional" metni.

Siyah ekran. Panda ortada, 300 px. Altında "Mindows" 96 px, slogan 28 px. En altta 280x30 çubuk; içinde üç mavi blok soldan sağa üç tur kayar. Toplam 2,6 sn; ilk 0,4 sn'den sonra tıklama geçer. Yumuşak kararma yok: siyah kare, sonra masaüstü tak diye gelir. Azaltılmış harekette bloklar durur, ekran 1,2 sn kalır.

### 9. İsim etiketi

Etiket imlece yapışık isim olmaktan çıkar, **XP ipucu kutusu** olur: #FFFFE1 zemin, 2 px siyah kenar, köşeler düz, 26 px normal yazı, imlecin sağ altında 24 px ötede.

Sürekli görünmez. Hansette bir işe başlayınca 0,5 sn sonra çıkar, iş bitince gider. İsmi değil işi yazar: "Taşınıyor: IMG_0022.jpg", "Kopyalanıyor: 3 / 12", "Erişim engellendi". Ada isim de istediği için yalnız ilk görünüşte "Hansette" yazar.

### 7. Masaüstü pencereleri

Kendi kendine kapanmaz. Üç kalıp yeter:
- **Mesaj:** 560x260. Solda 80 px simge, sağda 28 px metin, altta ortada 150x52 Tamam.
- **Reklam:** 480x360. Resim alanı kenardan kenara, tek cümle 40 px kalın.
- **Soru:** 560x300, iki düğme.

Yeni pencere 32 px sağa ve aşağı kayarak açılır. X hep açıkta kalır, başlıklar okunur.

### 13 ve 14. Oyundaki pencere

480x300, bütün düşmanların önünde. L1_reklam karesinde düşman başı metni örtüyor; ilk düzeltilecek yer orası. Metin en çok 5 kelime, 40 px.

Can göstergesi pencerenin kendi kurulum çubuğu: üç dilim, her kesikte biri boşalır. Yanına sayı yazmaya gerek yok. Kesik yeri çizik olarak kalır. Üçüncü kesikte pencere iki parçaya ayrılır, içinden "+15" ve coinler çıkar. (15 geçici ayardır.)

### 14, 17, 18, 19. Sayılar

Hepsi DejaVu Bold, düz renk, sert kontur, gölge yok. Kontur kalınlığı iki yanın toplamıdır; font atlasının payı (7 px) buna yeter.

| Ne | Boy | Renk | Nereden |
|---|---|---|---|
| Vuruş | 40 | beyaz, 6 px siyah | kesik noktası |
| Güçlü vuruş | 56 | beyaz, 8 px siyah | kesik noktası |
| Coin | 48 | #FFD83A, 8 px siyah, "+" | ölen düşman, coin kutusuna uçar |
| Benim hasarım | 72 | beyaz, 10 px #A50E1A, "-" | imlecin yanı |
| Can | 56 | beyaz, 8 px #1E7A1E, "+" ve kalp | imleçten can çubuğuna |

Anlamı işaret ve simge taşır, renk destekler. Aynı düşmana 0,25 sn içindeki vuruşlar tek sayıda toplanır. Ekranda en çok 8 sayı olur; benim hasarım hep en öndedir.

### 24. Alt çubuk

"Coin" kelimesi gider; coin simgesi ve sayı kalır. Kalkan ve anahtar yuvalarının altına ad sığmaz; üstüne gelince değil, ilk kazanıldığında 2 sn ipucu kutusu çıkar: "Anahtar: bekçinin kapısını açar".

## C. Yeni fikirler

1. **Dördüncü blok (küçük).** İlk yenilgiden sonra açılış çubuğunda üç mavi bloğun arkasına bir mor blok takılır. Her bölümde bir mavi daha mor olur.
2. **Slogan bozulur (küçük).** Bölüm 3'ten sonra "Gereğinden fazla professional" yerine "Gereğinden fazla Hansette".
3. **Başlıkta dosya adı düzeltmesi (küçük).** Hansette bir pencerenin adını F2 ile değiştirir: mavi seçim kutusu, yanıp sönen imleç, yeni ad.
4. **Lanet yığını (orta).** Duraklatınca alınan lanetler gerçek mor pencereler olarak üst üste durur. Kaç bedel ödendiği yığının boyundan görünür.

## D. Silinecekler

- Kartlardaki yüz, "Hansette de alır:" ve lila yuvarlak kutu.
- Üst çubukta "Üstünden geç. Kırmızıdan kaç."; ilk odadan sonra yalnız "Kalan düşman: 6".
- "Hedef:" ön eki. Cümle zaten hedef.
- Simge adlarının gri hapları.
- Ortadaki koyu "Kalkan darbeyi engelledi" kutusu; yerine kalkanın kendisi parlar.
- İsim etiketinin mor şeritli plakası.

## E. Neyi durdururum

**Sahte kalın yazı düzelmeden çıkmaz.** Birkaç ayarlık iş, ama oyundaki her pencereyi etkiliyor. Kontrol: L1 üst çubuğu düzeltmeden önce ve sonra yan yana basılır; harf arası açık kalıyorsa geçmez.

## Doğrulanmayanlar

Yazı düzeltmesi Unity'de denenmedi; neden kod ve font dosyalarından okundu, taslakta CSS ile taklit edildi. Kart b, dört kartlı "Yönetici" yükseltmesinde denenmedi: 32 px taşmayla 4 x 432 = 1728 px, 1920'ye sığmalı. Sayı boyları hareketli karede görülmeli.
