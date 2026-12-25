# Oyun içi art direction, 3. tur

**Yargı: GEÇMEZ.** Çizim dili artık doğru: sanatçının kafaları, düz Windows nesneleri, beyaz kenarlı mermiler. Düşüren şey zemin ve duvar: kafalar mor zeminde kayboluyor, 2. ve 3. bölüm birbirine benziyor. 1. bölüm tek başına geçer.

**Neye baktım:** a1, a2 (1. bölüm), a3 (2. bölüm), a4 (3. bölüm), 25 Aralık. 4. bölümün yeni karesi yok; `v_l34.jpg` (24 Aralık, eski düşmanlar) kullanıldı. `Temp/shots` klasörü bulunamadı, bu yüzden kareler yarım boy ve JPEG. Küçük ayrıntılarda güvenim orta. Hareketi görmedim. Öneriler Unity'de denenmedi, sanatçının dosyalarıyla kurulmuş maketlerde ölçüldü.

## 1. Kusurlar, önem sırasıyla

| # | Kusur | Ölçüm | Düzeltme | Önem |
|---|---|---|---|---|
| 1 | Kafalar mor zeminde kayboluyor. Beyaz kenar takılan nesnede var (`EnemyWear.cs:127`), kafada yok; göz kanada gidiyor, yüze gitmiyor | Dış hattın kaybolan payı: B2 %79, B3 %59, B4 %60 (açıklık farkı 20 L* altı) | Bölüm 2 | Engelleyici |
| 2 | 2. ve 3. bölümün duvarı aynı görünüyor | Duvarların ortalama renk farkı 3 dE (B1-B2 57, B3-B4 23) | Bölüm 3 | Engelleyici |
| 3 | 3. bölümün duvarı arenadan gürültülü, 4. bölümün görünüşünü erken gösteriyor | Yerel açıklık oynaması: duvar 21,2, zemin 7,9. Ekranın %12'si beyaz | NOT FOUND yalnız 4. bölümde | Engelleyici |
| 4 | Gözlüklü düşmanın 3. bölümde yüzü yok (sanatçının çizimi böyle). Kamera, gözlük ve üç dama parçası ayrı çöpler gibi okunuyor | `sv3_tunca_enemy.png`: ten ve kontur yok | Çizim aynı kalır; kenar 2. bölüm kafasının dış hattını izler (`bs3_ad_gozluklu.png`) | Önemli |
| 5 | Tehlike karosu hâlâ koyu kırmızı ve siyah, zemin sanılıyor | #651211 mor üstünde 1,0-1,3; #EE222B 2,2-2,9 | Açık kareler #EE222B, dışta 4 px beyaz kenar. Alevler turuncu değil aynı kırmızı | Önemli |
| 6 | 3. bölüm zemini karlı televizyon gibi | 15 px içinde açıklık oynaması 10,1 (B2 5,5) | Bölüm 2 değerleri | Önemli |
| 7 | Coin kahverengi, ödül gibi durmuyor, mermiyle aynı daire biçiminde | #BF9A52: çimde 1,5, morda 3,6 | #FFD700, siyah kontur, beyaz kenar. Çimde renk tek başına yetmez (1,3); ayıran kontur ve kenar | Önemli |
| 8 | Hansette'nin imleci mor üstünde kayboluyor, etiketi ekran kenarında kesiliyor | #6D4A9C: zeminde 1,4, dama morunda 1,6, mor çitte 1,5 | 4 px beyaz kenar; etiket ekran içinde kalsın, sağda sola dönsün | Önemli |
| 9 | Virüs olayları (mavi ekran, beyaz seçim kareleri) düşman ve merminin olduğu yeri kaplıyor; yazı mermilerin altında | Gözle, a2-a3 | Olay katmanı mermi ve kafaların altında. Yazı üst %25'te. Ortada en çok %20 örtü | Önemli |
| 10 | Tek kalan yeşil ya da mor kareler piksel gibi duruyor, gözü boşa çekiyor | B3'te yeşil %4, zemindeki en parlak alan | En küçük leke 2x2 çim karesi. Duvarda sınır yaprak biçimli, kare değil | İsteğe bağlı |

Sanat dışı not: a2'deki bölüm sonu penceresinin başlığında `result.title` ham anahtar olarak yazıyor. Anahtar `TextTable.asset`'te var; kare eski olabilir, bakılmalı.

## 2. Kafalar: ikisi birden

Kenar okunurluğu, sakin zemin odağı düzeltiyor. Kanıt: `bs3_ad_kafalar.png`.

| Deneme | B2 kayıp | B3 kayıp |
|---|---|---|
| Şimdi | %79 | %59 |
| Yalnız sakin zemin (parlaklık .5, doygunluk .6, grenin .35'i) | %85 | %63 |
| Yalnız kenar, 3 px | %0 | %7 |
| Kenar 4 px | %0 | %7 |

3 px'ten sonra kayıp değişmiyor; 4 px'te fark daha güçlü (açıklık farkı 54'ten 66'ya), 5 ve 6 px bir şey katmıyor.

**Kenar**
- Renk #F6F6F6, düz, bulanıksız. 1080p'de **4 px** (0,037 birim). Dünya biriminde sabit: kafa büyüse de kalınlaşmaz.
- Kafanın **dışına** eklenir, ayrı katman olarak en altta. Kafa ve taktığı nesne tek ortak dış hat alır, parçaların arasına beyaz girmez.
- 2, 3 ve 4. bölümde var, 1. bölümde yok (çimde siyah kontur 10,4 kontrast veriyor).
- Hasar anında kenar beyaz kalır. Tehlikeyi kırmızı mermi ve uyarı çizimi söyler.

**Zemin** (yalnız bozuk zemine, bu sırayla)

| | Parlaklık çarpanı (doğrusal, `Dim`) | Doygunluk çarpanı | Gren | Sonuç rengi | L* | Doygunluk | Kırmızı kontrastı |
|---|---|---|---|---|---|---|---|
| Şimdi B2 / B3 / B4 | .50 | 1 | 1 | mor | 29 / 28 / 27 | %65-67 | 2,3-2,4 |
| B2 | **.65** | **.60** | **.35** | #524177 | 32 | %44 | 2,0 |
| B3 | **.42** | **.70** | **.30** | #423166 | 25 | %51 | 2,6 |
| B4 | **.60** | **.22** | **.30** | #4A4257 | 30 | %24 | 2,2 |

Gren: dokunun, 14 px yarıçaplı bulanık hâlinden farkı bu oranla çarpılır (1080p). Oyunda her karede hesaplama; dokunun sakin bir kopyasını üret, asıl dosya kalsın. B2'de kırmızı 2,4'ten 2,0'a iniyor; merminin beyaz kenarı ve siyah halkası bunu taşıyor.

## 3. Görünüş merdiveni

3. bölümün duvarı **evet, çok gürültülü**. Nedeni kod: çürüme eşikleri dört görünüşü her bölümde açık bırakıyor. Kaba benzetimimde 3. bölümün duvarı kart ve süre ilerledikçe %37-83 NOT FOUND oluyor, 2. bölümünki %27-69 dama.

**Kural: her bölümde tek yeni görünüş, en çok iki görünüş yan yana.**

| Bölüm | Duvar | Zemin | İlk bakışta |
|---|---|---|---|
| 1 | Yeşil 90, mor 10 | Yeşil 95, mor 5 (bekçide en çok 15) | Aydınlık çim |
| 2 | Mor çit 85, yeşil 15 | Mor 65, yeşil 35 | Hasta bahçe |
| 3 | Dama 88, mor çit 12, yeşil 0, NOT FOUND 0 | Koyu mor, tek parça | Karanlık oda |
| 4 | NOT FOUND 90, dama 10, yeşil 0 | Rengi çekilmiş gri mor | Beyaz boşluk |

Bu tablo `palette.md`'deki merdivenin yerine geçer.

**Duvar değerleri:** B2 mor çit parlaklık .80, doygunluk .75. B3 dama parlaklık .55. B4 NOT FOUND .92 (değişmez).

**Maket sonucu** (`bs3_ad_merdiven.png`)

| | Şimdi | Öneri |
|---|---|---|
| Komşu duvarların renk farkı (1-2, 2-3, 3-4) | 57, **3**, 23 | 44, **22**, 41 |
| Komşu zeminlerin farkı | 44, 21, **5** | 59, 12, **12** |
| Duvar gürültüsü (B1-B4) | 10,0 / 10,6 / 21,1 / 29,7 | 11,7 / 7,9 / 16,7 / 30,8 |

4. bölümün duvarı gürültülü kalıyor: son bölümün imzası bu. Karşılığında zemini en renksiz zemin.

**Kodda en küçük yol:** aşamayı bölüme göre sınırla, `stage = Clamp(stage, alt, üst)`: B1 0-1, B2 0-1, B3 1-2, B4 2-3. Bu sınırlarla toplam çürüme (`rot`, kart ve süre dahil) şu aralıkta kalmalı: B1 .00-.06, B2 .26-.30, B3 .56-.62, B4 .86-.92. B2 zemini tablodaki %65 mora varmak için zeminde +.06 ister. Virüsün payı arttıkça duvar değil olaylar ve müdahaleler artsın. Zemin ayrı sınır ister: B3 ve B4'te tek görünüş. Oranlar benzetim, Unity'de ölçülmeli.

## 4. Fotoğrafa giriş ve değişen masaüstü: sınırlar

Konsept ve UI taslaklarının o anki hâline göz attım; aşağıdaki kararlar onları da kapsıyor.

**Fotoğrafa giriş**
1. Fotoğrafa dokunulmaz: renk, bozulma, kesme, üstüne çizim yok. Yalnız bütün olarak taşınır, döner, büyür, küçülür. Virüs çerçevede ve önündeki pencerelerde oynar.
2. Taşıyıcı öge **beyaz baskı kenarı**: fotoğrafın kenarı arenanın kenarı olur, kafalardaki kenarla aynı #F6F6F6. Baskının dönüp arkasından çimin çıkması doğru fikir; fotoğraftan çime doğrudan erime yok.
3. Fotoğraf tam ekrana büyütülecekse en çok 0,15 sn görünsün. Kaynak küçük (`barBEn.jpg` 700x700), uzun kalırsa bulanıklığı görünür. Baskı çevrilirse bu sorun hiç doğmaz.
4. Süre en çok 1,3 sn, ikinci girişte 0,45 sn, tıklayınca atlanır. Azaltılmış harekette 0,2 sn sade geçiş.
5. Yasak: ışıma, renk kayması (RGB ayrılması), piksellenme, girdap, beyaz patlama, tünel. Tam ekran parlaklık sıçraması saniyede 3'ü geçmez.
6. Bölümün zemini baskının arkasında görünür: hangi bölüme girildiği kapıdan okunur.

**Her koşudan sonra değişen masaüstü**
1. Yalnız sanatçının dosyaları birikir: çit, dama, NOT FOUND, kafalar. Yeni doku ailesi yok.
2. Sıra oyundaki merdivenle aynı: B1 çim, B2 mor çit, B3 dama, B4 NOT FOUND. Masaüstü oyundan ileri gitmez.
3. Bozulma **alttan ve kenardan** gelir. En çok alan: B1 %10, B2 %20, B3 %30, B4 %40. Gökyüzünün en az yarısı temiz kalır.
4. Oyun penceresi, mağaza ve giriş düğmesi örtülmez ve yer değiştirmez. Simge adı ve düğme yazısı en az 4,5:1.
5. Bir dönüşte **tek** büyük değişiklik, en çok iki küçük. Oyuncu "ne değişti" sorusunu bir bakışta cevaplamalı.
6. Ölüm baskıları iyi iz: kim öldürdü ve hangi zeminde, ikisi de okunuyor. En çok 5 baskı, eğim en çok 6 derece, hepsi aynı kenar. Baskıda sanatçının kafası var, gerçek fotoğraf çoğaltılmaz.
7. Yığılan hata pencereleri ile ölüm baskıları aynı alt bandı istiyor. **Aynı anda biri**: kaybedince baskılar, bölüm geçince pencereler.
8. Kırmızı masaüstünde de hasar demek; kapatma düğmesinin turuncu kırmızısı ve can kalbi dışında kullanılmaz.
9. Pencere simgelerinde eski kelebek düşman çizimi duruyor (`bs3_ui_desktop_*`). Oyundaki yeni kafalarla değişmeli.

## Sıra

1. Kafalara beyaz kenar. 2. Aşama sınırları. 3. Zemin değerleri. 4. Tehlike karosu ve coin. 5. Hansette'nin imleci ve olay katmanı. Sonra her bölümden bir savaş karesi, 1920x1080 PNG; yargıyı onlarla yenilerim.

**Geçme şartı:** her bölümde dış hat kaybı %10 altı, komşu duvar farkı 20 dE üstü, 3. bölüm duvar gürültüsü 17 altı.
