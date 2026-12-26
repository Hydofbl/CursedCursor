# Sanat yönetmeni raporu

Kanıt görseli: `../ad_tmp/mock.png` (solda bugünkü hâl, ortada önerim, sağda imleç: bugün / sade / önerim).

## A. Üç kök neden

1. **Bozulma yalnız Ada'nın çizimlerine uygulanmış.** Kafalar seviyeyle birlikte yıpranıyor, bizim çizdiklerimiz her seviyede tertemiz kalıyor.
2. **Çakışmaları kontur ekleyerek çözmüşüz.** İmlecin, kartların ve patronların çevresindeki beyaz kenar okunurluk için kondu, sahneyi çıkartma albümüne çevirdi.
3. **Ada'nın hazır bozuk Windows seti masaüstünde görünmüyor.** Mor tepeli duvar kâğıdı, kırmızı Başlat paneli, yeşil, mor ve çelik pencereler projede duruyor; incelediğim masaüstü karelerinde hiçbiri yok.

## B. Öneriler

### 21. Yeni çizimler neden oturmuyor

1920x1080 karelerde ölçtüm. "Doku", düz alandaki piksel oynaması (L* medyanı). Kutuları elle seçtim.

| Öğe | Doku |
|---|---|
| Kafa teni, 2. seviye | 0,98-1,28 |
| Kafa teni, 4. seviye (sv3 kafa) | 0,70 |
| Zemin, 2. / 3. / 4. seviye | 0,34 (mor) / 0,59 / 0,41 |
| Hansette kartı, tehlike karesi, Gölge patronu | 0,00 |
| Güvenlik Duvarı, kelebek kanadı, reklam | 0,00 |

Kelebek düşman bunu tek karede gösteriyor: yüz dokulu, kanat dümdüz. Aynı düşman iki ayrı elden çıkmış gibi.

Ada'nın dosyalarından çıkan tarif:

- **2. seviye:** piksellerin yaklaşık %36-41'i rastgele renge dönmüş. Küçülünce renk soluyor, siyah çizgi koyu griye açılıyor.
- **3. seviye:** oran benzer, kumlanma daha hafif. Siyah-mor dama yamalar duruyor, saç ya da kontur yer yer silinmiş.
- **4. seviye:** kafa yaklaşık 36 piksel genişliğe inmiş. Ekranda bir blok 3,6 px.

**Yapılacak:** oyun içindeki bütün yeni çizimler bu tariften geçsin. Bir betik her PNG'den `_s2`, `_s3`, `_s4` kopyası üretir, kod seviyeye göre seçer.

- s2: görselin uzun kenarı 1500-2000 px iken piksellerin %40'ı rastgele renk. Sonra oyundaki boya, saydamlığı bozmadan küçült.
- s3: %22 rastgele renk + 1-3 dama yaması. Yamanın karesi ekranda 8 px, renkler siyah ve #A24AF4. Yama gövdenin en çok %15'i.
- s4: s3'ü ekranda 4 px blok olacak şekilde küçült, yumuşatmadan büyüt. Bu bizim piksel sanatımız değil, Ada'nın sv4 kafalarının dili.
- **Temiz kalacaklar:** mermi, kırmızı uyarı, oyuncunun imleci, yazılar. Kural oyuncuya da yarar: *temiz olan ya sensin ya da canını yakacak şey.*

Duvar (%22) ve klasörle (%40) denedim; ikisi de kafanın yanına oturdu. s3 yamasını ve s4'ü denemedim.

**Gölge:** kafaların altında 150x45 px elips var. Reklamın, klasörün ve patronların altında göremedim. Hepsi aynı gölgeyi alsın. Pencere duvar olunca gölgesi elips değil, 10 px sağa ve aşağı kaymış düz koyu dikdörtgen olsun.

**Beyaz kenar:**
- a) Hepsinde incelt.
- b) Yalnız vurulabilen şeylerde kalsın, s2'den itibaren gürültüyle birlikte kirlensin. **Oyum b.**

**Reklam:** 1. seviyede kafalar da düz, orada sorun doku değil. Sarı zeminin doygunluğu 87, çiminki 80; en parlak büyük alan reklam oluyor. Zemini krem #F2EFE2 yapalım, sarı yalnız fiyat etiketinde kalsın.

### 22. Oyuncunun imleci

İki neden buldum:

- Ada'nın çiziminde zaten ince beyaz kenar var. Üstüne 5 px kaydırılmış sekiz beyaz kopya daha koymuşuz; kılıcın ucu çatallı görünüyor.
- Dosya 412 px yüksek, ekranda yaklaşık 95 px. `enableMipMap: 0` olduğu için kenarlar tırtıklı.

**Yapılacak:** sekiz kopyayı sil, mipmap aç, boyu 95 → 117 px yap. Arkasına 6 px sağa, 8 px aşağı kaymış %45 koyu gölge koy. Üç zeminde baktım, seçiliyor. 4. seviyede beyaz çerçevenin üstünde uç kaybolabilir; orada denenmeli.

**El ve kılıç ayrılınca (15):** kılıç duvarda kalır, ele doğru en çok 12° eğilir. Elin yerinde etiketsiz, 18x28 px küçük Windows oku görünür. Aradaki mesafe 40 px'i geçince görünsün, kavuşunca kaybolsun. Araya ip ya da çizgi çekmeyelim.

### 25. Eski Windows görünümü

Çerçeveler Ada'nın, onlar doğru. Bozan bizim koyduklarımız: harf arası açılmış kalın yazı, kocaman punto, koyu yeşil üstüne turuncu halkalı düğme, simgelerin altındaki siyah hap etiketler.

- **Yazı:** gövde DejaVu Sans Condensed normal, 24 px, harf arası 0. Kalın yalnız başlık çubuğunda ve düğmede. Bir pencerede en çok iki boy: 24 ve 32.
- **Başlık çubuğu:** 44 px yükseklik, 24 px beyaz kalın yazı, 1 px koyu gölge. Yeşil çerçevede yazı siyah kalsın.
- **Düğme:** Ada'nın `xp button` dosyası. Ana düğmenin farkı renk değil, 2 px turuncu odak çizgisi. "Oyuna gir" 300x64 px.
- **Kutular:** her satıra ayrı çerçeve çizmeyelim. Upgrade penceresi tek beyaz liste olsun, satır arası 1 px #D6D2C2, seçili satır #316AC5 zemin üstüne beyaz yazı.
- **Simge adı:** siyah hap yok. Beyaz yazı + 1 px koyu gölge, seçilince mavi zemin.

### 13. Duvar olan pencere

Zeminle aynı katmanda durmasın: 10 px düz gölge, tam opak, en önde. Çerçevesi o seviyenin Ada çerçevesi: mavi, yeşil, mor, çelik. Her kesikte pencerede gerçek bir yarık açılır ve arkasındaki zemin görünür. Kaç kesik kaldığını sayı söyler.

### 29. Masaüstü seviyeyle bozulsun

Ada'nın dosyalarıyla, zemindeki kare kare yenme biçiminde:

| Ulaşılan seviye | Duvar kâğıdı | Görev çubuğu | Pencereler |
|---|---|---|---|
| 1 | temiz | mavi | mavi |
| 2 | %35'i `ds_grass bg`: turuncu gök, mor tepe | sarı, Başlat kahverengi | yeşil |
| 3 | tamamı `ds_grass bg`, %25'i mor dama | + saat pembe | mor |
| 4 | dama, üstünde beyaz `Wallpaper.BMP NOT FOUND!` alanları | hepsi | çelik; Başlat paneli kırmızı |

Masaüstüne dönünce ilk 1,2 saniyede yeni kareler sırayla döner, sonra durur. Pencerenin içi ve yazılar hep temiz kalır. Hareket azaltma açıksa son hâli hemen gelir.

- a) Son oyunda ulaşılan seviye.
- b) Şimdiye kadar ulaşılan en ileri seviye. **Oyum b:** Ada "4. seviyeye kadar gelmiş birisi" diyor, kaybedince geri temizlenmesi ilerlemeyi siler.

Oyun bitince masaüstü 1. hâline döner; fotoğrafı geri almanın ödülü bu.

### 8, 9. Hansette'nin imleci

Mor dolgu ve isim etiketi gitsin. Standart Windows oku, 27x42 px, renkleri ters: siyah dolgu, beyaz kenar. Kim olduğunu rengi değil yaptığı iş anlatır. Durunca Windows ipucu kutusu açılır (#FFFFE1, 1 px siyah kenar, 20 px yazı) ve yaptığı şeyi yazar: "Fotoğraf taşınıyor".

### 20. Saldırılar

Ada'nın `X BUT` düğmesi mermi olsun, 40x40 px, dönerek uçsun. Zaten kırmızı, tehlike kuralına uyuyor. Büyük mermi 64 px uyarı üçgeni. Aynı odada en çok iki tür.

## C. Yeni fikirler

1. **Çerçeveye bulaşma (küçük):** 2. seviyeden sonra bir düşman pencerenin yanında ölünce, pencerenin o köşesi sonraki seviyenin çerçevesine döner.
2. **Ekran koruyucu (küçük):** masaüstünde 40 saniye durunca kestiğin kafalar sırayla siyah ekranda köşeden köşeye seker. Fare oynayınca kapanır.
3. **Simgeler de yıpransın (küçük):** masaüstü simgeleri 21'deki betikten geçer. Aynı araç, sıfır yeni çizim.
4. **Görüntü Özellikleri penceresi (orta):** ulaştığın seviyelerin masaüstünü duvar kâğıdı olarak seçersin.

## D. Silinecekler

- Kamyon, mor büyük el, isim etiketi, imlecin sekiz beyaz kopyası.
- Final masaüstündeki yatay siyah-turkuaz çizgiler ve beyaz çatlaklar. Ada'nın dilinde yoklar, hazır "glitch" efekti gibi duruyorlar.
- Aynı Hansette resminin yan yana 10 kez dizilmesi. En çok 4 olsun, araları açılsın.
- Oyunda üst üste binen bilgi: aynı anda en çok bir bildirim ya da bir orta yazı.

## E. Yayını durduracağım tek şey

2, 3 ve 4. seviyede Ada'nın kafasının yanında **dokusu 0,00 olan tek bir oyun nesnesi** kalırsa yayınlanmaz (mermi, kırmızı uyarı, imleç ve yazı hariç). Sınama: aynı kareden kafa ve nesne kesilip yan yana konur, ikisi de ölçülür.
