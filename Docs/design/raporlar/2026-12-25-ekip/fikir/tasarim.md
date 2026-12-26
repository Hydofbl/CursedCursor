# Tasarım: her şeyin bir amacı olsun
Kodu ve kareleri okudum, oyunu elle oynamadım. 1 birim = 108 px. Bütün sayılar başlangıç değeridir.

## A. Üç derin neden
1. **Sonuç yok:** pencere, klasör ve kurulum çubuğu, oyuncu dokunsa da dokunmasa da aynı şekilde gidiyor.
2. **Kural yok:** bir pencere kesiliyor, yanındaki kesilmiyor, masaüstündeki değince kırılıyor.
3. **Karar yok:** kartın laneti seçerken hissedilmiyor, "Hayır" demenin de karşılığı yok.

## B. Öneriler

### 6, 12 · Tek kural: "Ok tıklar, kılıç keser"
- **Masaüstünde** imleç düz Windows oku. Hiçbir şey kesilmez, geri dönüşüm kutusu dahil.
- **Oyuna gir**'e basınca ok kılıca döner (0,4 sn). Kural imlecin şeklinde yazılıdır.
- **Oyunda:** *Çit durdurur. Kırmızı yakar. Gerisi kesilir.* İstisna yok.
- **Kutu:** çift tıkla açılır. İçinde son koşuda kaybedilen kartlar (veri `LostCards`'ta var). Boşsa "Kutu boş."

### 15 · Geçilmeyen duvarlar
**Malzeme:** a) donmuş pencere, b) arenanın kendi çiti. **Oyum b.** Oyuncu kenardaki çitin geçilmediğini zaten biliyor. Çit bölümle bozuluyor, 4. bölümde üstünde "Wall.PNG NOT FOUND!" yazıyor. Sanatçının çizimi olduğu için zemine de oturur (21); kopyadan parça alınır, asıl dosyaya dokunulmaz.

**Hareket**
- El serbest. Kılıç her kare eski yerinden ele doğru yürütülür, duvarda durur, yüzey boyunca kayar.
- Tünelleme olmasın: bütün yol parçası kutuya karşı sınanır (`Touches` bunu yapıyor), karede en çok 3 kayma. Kesik ve mermi testi elin değil **kılıcın gerçek yolunu** kullanır.
- El köşeyi dönünce kılıç yetişir: en çok 6500 px/sn, ışınlanma yok. Yetişirken keser, 0,1 sn hasar almaz.
- Fark birikmez. Önü açılınca kılıç yine tam elin altındadır.

**Görünüş:** fark 24 px'i geçince kılıç duvara yaslanır, %12 ezilir. Elin yerinde içi boş küçük bir ok, arada nane renkli ince ip. Hareketi azalt açıksa ezilme yok, ip var.

**Sıkışma ve kilitlenme**
- Çit en çok 300 px uzun. Çitler arasında ve kenarda en az 110 px boşluk; L ve U şekli yok.
- Her kapının önünde 170 px boş alan. Pencere de buraya açılamaz.
- Çit mermiyi de keser: yaslanan oyuncu bir yandan korunur. Yakan kareler çite 110 px'ten yakın olmaz.
- Nesne kılıcın üstünde belirirse kılıç en yakın boş kenara itilir, hasar yok. Oda geçişinde ve duraklatmadan dönüşte de aynısı.
- Belli süre sonra duvardan geçirme **yok**: o zaman beklemek hile olur.

Donmuş pencere, körelme ve uyarı yazısı silinir.

### 13, 14 · Dövüş penceresi: önünü kapatan sana öder
- En önde, uzun kenarı 345 px. Kılıcı, mermiyi ve düşmanı durdurur. İmlece 270 px'ten, düşmana 130 px'ten yakın açılmaz.
- **Kesmek:** kenarına hızlı vur (860 px/sn üstü). 1–2. bölümde 2, 3–4. bölümde 3 vuruş. Yavaş değersen yalnız durdurur; yanlışlıkla kırılmaz.
- **Alt şerit hep görünür:** solda kalan vuruş kadar kutucuk, sağda ödül: coin resmi "+30" ya da kalp "+15".
- **Bırakırsan:** şeridin üstünde eski dosya kopyalama çubuğu dolar, "Kopyalanıyor". 8 sn'de yanına bir kopya açılır; en çok 3 pencere. Vurmak çubuğu sıfırlar. Kopya 1 vuruşta gider ve üstünde dürüstçe "+0" yazar.
- **Savaş bitince** kendiliğinden kapanmaz. Kopyalama durur, asıl pencere yine öder.
- Oda başına 1 / 1 / 2 / 2 pencere. Duvar oldukları için bugünkünden az.
- Hansette'nin seçim kutusu içindeki pencereyi de siler. Açık pencere varken kırpma ve mavi ekran başlamaz.

Gerçek seçim bu: siper olarak tut ya da kırıp ödülü al.

### 16 · Kurulum çubuğu: "Boş kısmı senin"
- Sol: "Hansette kuruluyor %62". Sağ: o an kazanacağın para, canlı: "+19". Çubuğun ucunda, dolunca gelecek küçük düşmanın kafası bekler.
- Her kesik 2 blok (%10) siler. Para = boş yüzdenin yarısı; tam boşalırsa +50.
- **Savaş biterse kaybolmaz:** durur, "Kurulum iptal. +19" yazar, para sayaca uçar, 1,2 sn sonra kapanır.
- %100: "Kuruldu. +0", bugünkü iki mermi halkası ve küçük düşman.

### Klasörler
Normal odalardan kalksın. Yalnız **dosya odasında**, kurtarılacak dosyanın çevresinde dursun: dosya aradan görünür, amaç bellidir. 2 vuruş: birinde kapağı açılır, ikincide kâğıtlar saçılır ve "+10" çıkar.

### 19 · Can nereden gelir
Bugün tek kaynak Geri Dönüşüm kartı ve 2 can veriyor; darbe 10–20 iken görünmüyor. Üç kaynak olsun:

| Kaynak | Can | Ne zaman |
|---|---|---|
| Kalpli pencere | +15 | Can 50 ya da altındaysa sıradaki pencere kalpli gelir, odada 1 |
| Kartı reddetmek | +20 | Her teklifte |
| Geri Dönüşüm kartı | 2 yerine 5 | Odada en çok 2 |

Oda temizlemek can vermez, zorluk kalsın. Görüntü: nane renkli "+15" kılıcın üstünde, can çubuğu o kadar dolar. Kırmızı hasara ayrılmış kalır.

### 23 · Lanet seçim anında tartılsın
a) Güç ve lanet sabit çift. b) Lanetler her teklifte karışık dağıtılır. **Oyum a**: öğrenmesi kolay, bu tura sığar.
- Kartın yarısı güç, yarısı **LANET**: eşit alan, eşit resim, en çok dört-beş kelime.
- Başlık: "Bir güç seç. Laneti de senin." Düğme: **"Hayır (+20 can)"**. Reddetmek artık gerçek seçenek.
- Lanet savaşta ilk vurduğunda üstünde bir kez mor yazı: "Lanet: çift atılış". Sebep ile sonuç bağlanır.
- "Virüsün payı %36" karttan kalksın; oynanışa etkisi yok (D027).

| Kart | Güç | Lanet |
|---|---|---|
| Kopyala | Kesiğin bir daha vurur | Avcılar iki kez atılır |
| Karantina | Kestiğin yavaşlar | Ateş karesi gezer |
| Geri Al | İlk darbe sayılmaz | O darbe 8 mermi saçar |
| Çatalla | Kesik yandakine sıçrar | İlk ölen ikiye bölünür |
| Sürükle | Uzun savuruş iki kat | Mermiler hızlanır |
| Pano | Sıyıran mermi senin olur | Atıcılar çift atar |
| Birleştir | Çevrende iki bıçak döner | Bir düşman halkalı gelir |
| Otomatik Kayıt | 4 saniyede bir üç kat | 8 saniyede bir 5 mermi |
| Değişiklikleri İzle | İzin düşmanı keser | İzine mayın düşer |
| Geri Dönüşüm | Çöpü topla, +5 can | Kalan çöp mermi olur |
| Sıkıştır | Ölen patlar | Patlama 6 mermi saçar |

### 18 · Sayı
Ekranda tek tür kazanç sayısı: **coin**. Ölen düşman "+25". Kesik hasarı sayı değil, çizik olur; yoksa ekran rakam dolar.

### 27 · Tek sıra
Hansette aynı anda tek iş yapar: olay, pencere **ya da** söz.

### 30 · Patron sahneleri
- `Patron1`–`Patron4`: içinde tek başlatıcı olan küçük sahneler. Gerçek bölümü açıp yalnız patron odasını kurar; bölüm kopyalanmaz, ikinci bir sürüm doğmaz.
- Can 500, hasar 45, Geri Al + Birleştir. 4. patron (1400 can) yaklaşık 31 vuruş: güçlüsün ama bütün evreleri görürsün.
- 1 / 2 / 3 evreye atlar, R baştan, G normal güce döner. Tuşlar köşede yazar.
- Coin ve kayıt yazılmaz. Yayın sürümüne girmez.

## C. Yeni fikirler
1. **Sapan** (küçük): el duvarın arkasında 160 px'ten fazla gerilip kılıç kurtulursa ilk vuruş iki kat. Duvar engelken silah olur.
2. **Avcıyı reklama çaktır** (küçük): pencereye atılan avcı bir vuruş sayılır ve 1 sn sersemler. Avcı duvarda zaten duruyor.
3. **Kutudan bir kart kurtar** (orta): öldükten sonra kutudan bir kart geri alınır, yeni koşu onunla ve lanetiyle başlar. D007'yi değiştirir, Ada karar verir.
4. **Kapıda sıradaki lanet** (küçük): kapı rozetinde, o odada lanetin etkileyeceği düşmanın kafası mor çerçeveli durur.

## D. Silelim
Kamyon · donmuş pencere, kum saati, körelme · normal odadaki klasörler · masaüstünde kesme · karttaki virüs yüzdesi · savaş bitince pencereyi kapatan kod · "ıskaladın" ve "durma" lafları · virüs etiketinin isim değiştirmesi.

## E. Yayını durduracağım tek şey
**Kılıç elden ayrıldığı için yenen, oyuncunun nedenini göremediği bir hasar.** Sınama: 30 ve 144 karede çite 50 hızlı savuruş, sıfır geçiş; her çit şeklinde yaslanıp mermiden kaçış; açık pencereyle her kapıdan çıkış.

## Karar defterine
D012 (el gecikmez, kılıç durur), D032 (pencere artık duvar), D015 (çit ve pencere izni) değişir. Kart reddine can yeni kuraldır.
`Haber: Oğuzhan — duvar, pencere ödülü, kart reddi`

**AÇIK SORU (Ada):** Kartı reddetmek can versin mi? Evet, +20 (Önerilen; ayarı kolay) · Evet, coin (zorluk değişmez) · Hayır · Açık bırak.
