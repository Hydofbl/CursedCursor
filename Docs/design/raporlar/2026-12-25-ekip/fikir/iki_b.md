# 2B sanat, B: malzeme, imleç, mermi, kart resmi, hasar ve iyileşme

Kanıt kareleri (gerçek zeminde, 1920x1080 boyunda deneme): `iki_b/malzeme.png`, `iki_b/imlec.png`, `iki_b/mermi.png`. Betik: `iki_b/malzeme.py`.

## A. Üç derin neden
1. Ada'nın kafaları bozulan bir malzemeden yapılmış, bizimkiler temiz çıkartma: ekranda kafa derisinin greni 18-25, bizim duvar ve kanatların greni **0**.
2. Beyaz kenarı her şeye verdik; imleçte namlu da beyaz olduğu için kılıcın en önemli yeri, ucu, kenarın içinde kayboldu.
3. Can yalnız alt çubukta duruyor; oyuncunun baktığı tek nesne, kılıç, hasarı hiç göstermiyor.

## B. Öneriler

### 21. Bizim çizimlere Ada'nın malzemesi (önce bu)
Temiz kafa ile sv2/sv3 kafasını aynı piksellerde karşılaştırdım. Ada'nın yaptığı şey ölçülebiliyor:

| | Seviye 2 | Seviye 3 ve 4 |
|---|---|---|
| Renk (0-255, her kanal) | `c*0,67 + 30` | `c*0,82 + 15` (yaklaşık) |
| Gren, ekranda std | 18 | 22 |
| Dama yaması, alanın payı | %13-17 | %15-43 |
| Dama karesi | boyun %4'ü, ekranda ~7 px | aynı |
| Dama rengi | #A24AF4 + siyah | aynı |
| Siluet | tam | parça eksik: gövdenin %41-96'sı duruyor |

Siyah çizgi de grileşiyor (0 → ~25). Bizimki saf siyah kaldığı için öne fırlıyor.

**Tarif (tek sprite shader'ı, `Wear`):**
1. `rgb = rgb*k + b` (tablodan).
2. Gren: nesne uzayında sabit gürültü, hücre 0,01 birim (~1 px). Nesneyle birlikte döner, kaynamaz.
3. Yama: çizim başına bir maske PNG'si, 2-4 düz kenarlı üçgen ya da dörtgen. Çizgiyi keser; göze, ağza, X'e ve kilit deliğine değmez.
4. Beyaz kenar malzeme almaz: altta `ad_r.png` ham, üstte `ad.png` malzemeli. Denememde kenara gren binince kirlendi.
5. Aşama kafalarla aynı kuraldan gelsin: `seviye + kayıp can` (`ShowHealth`). Böylece 1. seviyede de vurulan kilit, vurulan kafa gibi bozulur.

Kapsam: kafaların taktığı parçalar (kanat, çöp kutusu, kilit), klasör, çerçeve, kum saati, patron parçaları. Şu an L4'te kafa grenli, kanadı düz; aynı düşman iki ayrı oyundan gelmiş gibi.
**Kapsam dışı:** kırmızı olan her şey, coin, imleç, yazı. Bunlar bozulursa tehlike okunmaz.
Yer: klasör ve çerçeveye de kafalardaki yer gölgesi (`ground_shadow`).
- a) Shader + maske. b) PNG'leri betikle pişirmek. **Oyum a:** can aşaması bedava gelir, dosya sayısı üçe katlanmaz.

### 22. Oyuncunun imleci
Neden kötü: 8 beyaz kopya, her yönde 5 px; dosyada mipmap kapalı, küçülünce kenar tırtıklı.
- a) Yalnız 2,5 px koyu mürekkep (#1A0810). Temiz, ama mor zeminde biraz geri çekiliyor.
- b) 2,5 px mürekkep + dışında 1,5 px beyaz. **Oyum b:** beş zeminde de uç okunuyor, beyaz "NOT FOUND" üstünde bile.

Yapım: tek `cursor_rim.png` arkada durur, 8 kopya silinir, mipmap açılır. Ada'nın çizimi değişmez. Boy 90 px kalır.

### 15. El ile kılıç ayrılınca
Kılıç duvara yaslanır, ucu duvara döner, yüzeyde kayar. Mesafe 24 px'i geçince elin yerinde 18 px siyah-beyaz artı çıkar; aradaki bağ, Windows'un seçim çerçevesi gibi 2 px noktalı çizgidir. El dönünce kılıç 0,12 sn'de yetişir. Artı kesmez, hasar almaz.

### 20. Mermiler
Beş kırmızı biçim; hepsinde #EE222B dolgu, siyah çizgi, 2 px beyaz kenar. Biçim kimin attığını söyler:

| Biçim | Boy | Atan |
|---|---|---|
| Kapat düğmesi (kare, X) | 36 px | sıradan fırlatıcı |
| Kaydırma oku; ok uçtuğu yönü gösterir | 36 px | kaydırma çubuğu |
| Parola yıldızı `*` | 40 px | kilit |
| Ünlemli üçgen | 44 px | hata patronu |
| Yuvarlak hata simgesi | 52 px | büyük mermi |

Dost mermi: yeşil onay işareti, 36 px. Renk körü oyuncu biçimden ayırır.
Hareket: X yarım vuruşta bir 90° döner, sürekli fırıl fırıl değil; ok dönmez. Çarpışma yarıçapı değişmez.
**Ada'nın "kafasındaki çarpı" sözü:** düşman ateşten önce 0,35 sn X'i başının üstünde büyütür, sonra **o X'i** atar. Uyarı ile mermi aynı çizim olur.

### 17. Hasar
Aynı karede, kılıcın olduğu yerde:
1. Oyun 0,07 sn durur.
2. Kılıç boynundan ikiye ayrılır (`cursor_broken_top/bottom` hazır), parçalar 14 px açılır, 0,2 sn'de aşarak birleşir.
3. Yanında 44 px kırmızı "-10" (gerçek hasar), siyah çizgili; 0,7 sn.
4. Can çubuğunda kaybolan dilim 0,5 sn beyaz kalır, sonra düşer.

Zemindeki kırılma kalsın. Bulanık kırmızı kenar yerine çalı kenarı 0,25 sn #EE222B'ye boyansın: bizim dünyamız, dört yandan görünür. Azaltılmış hareket: kılıç ayrılmaz, yalnız sayı, dilim ve çalı.

### 19. Can yenileme
Kaynak: her odada en çok bir düşman Ada'nın `kalp.png` çizimini düşürür (44 px, +5 can; sayı playtest'le dengelenir). Geri Dönüşüm kartının çöpü kalır.
Görünüş: kalp kılıca 0,25 sn'de yayla çekilir, yeşil "+5" çıkar, altındaki 3x3 zemin karesi 1 sn **çime döner**. İyileşme rengi zaten oyunda var: ilk seviyenin yeşili.

### 18. Kazanç
Her kesikte 26 px beyaz hasar sayısı, öldürünce 34 px altın "+12" ve coin çizimi. Hasar beyaz, coin altın, can yeşil, kayıp kırmızı; başka renk yok.

### 23. Kart resmi
Kart 300x430. Üst %60 beyaz: güç simgesi **190 px** (şimdi ~150), altında tek satır. Alt %40 yırtık kenarla ayrılır, zemini koyu mor #2B1440: bedel resmi 110 px, yanında beyaz tek satır.
- a) Güç simgesinin bozuk, ters ikizi. Şık, ama ne olacağını söylemez.
- b) Oyunda karşına çıkacak şeyin kendisi (mayın, mermi, yanan kare), malzemeli. **Oyum b.** Oyuncu onu odada görünce tanır.

"Hansette de alır" başlığı her karttan kalkar; pencerede bir kez "Alttaki lanet de gelir." yazar.

| Kart | Güç satırı | Lanet resmi | Lanet satırı |
|---|---|---|---|
| Değişiklikleri İzle | İzin düşman keser | izde mayın | İzine mayın düşer |
| Karantina | İlk kesik yavaşlatır | yanan kare | Odada ateş gezer |
| Çatalla | Kesik komşuya sıçrar | bölünen kafa | İlk ölen ikiye bölünür |
| Geri Al | İlk darbe silinir | 8 mermilik halka | Silinen darbe patlar |
| Pano | Sıyırdığın mermi senin | çift X | Fırlatıcı çift atar |
| Kopyala | İlk kesik iki kez | çift hız izi | Avcı iki kez atılır |
| Sürükle | Uzun savuruş iki kat | eğik çizgili X | Mermiler hızlanır |
| Birleştir | İki blok seninle döner | halkalı kafa | Bir düşman halka taşır |
| Otomatik Kayıt | 4 saniyede bir 3 kat | kenardan 5 X | 8 saniyede 5 mermi |
| Geri Dönüşüm | Çöp topla, +2 can | çöpten çıkan X | Kalan çöp mermi olur |
| Sıkıştır | Ölen patlar | 6'ya saçılma | Patlama mermi saçar |

Çoğu hazır sprite'ların dizilişi; sıfırdan yeni çizim gerekmez. Kopyala'nın yarı güç ayrıntısı ve kesin sayılar üstüne gelince çıkan ipucunda.

### 29. Masaüstü
Simgelere ve pencere **çerçevelerine** aynı `Wear` uygulansın, pencere içindeki yazıya asla.

## C. Yeni fikirler
1. **Can kılıçta görünür** (küçük): %66'nın altında sapa, %33'ün altında gövdeye Ada'nın mor daması yamanır; iyileşince yama düşer. Uç hep temiz kalır.
2. **Yama kesilince düşer** (orta): düşmanın dama yaması son kesikte ayrı parça olup yere yapışır, oda boyunca kalır. Dövüşün izi zemine işler.
3. **Atan, attığını kaybeder** (küçük): pencere giyen düşman X'ini atınca köşesi 1 sn boş kalır, sonra yenisi biter. Vurma anı görünür.
4. **Seçilen lanet mühürlenir** (küçük): kartın mor alt parçası yırtılır, uçup alt çubuğa 40 px simge olarak yapışır.

## D. Silinecekler
- İmlecin 8 kopyalı kenarı, yuvarlak kırmızı toplar, kamyon.
- Bulanık kırmızı ekran kenarı (dosya kalır, kullanım kalkar).
- Küçük beyaz dolu kareler: ekranda ödül gibi duruyor. Yol uyarısıysa kırmızı kesik çizgili boş çerçeve olsun.
- Kart içindeki kart başlığı bantları ve Hansette'nin küçük yüzü.
- Dövüşte klasör ve çerçevenin aynı anda ikiden fazlası.

## E. Yayını durduracağım tek şey
Aynı karede grenli kafa ile grensiz nesne. Ölçüt: L2, L3 ve L4 karelerinde bizim nesnelerin greni kafanınkinin ±6'sı içinde; kırmızılar hariç. Bu geçmeden yeni çizim eklemeyelim, yeni çizim aynı kusuru çoğaltır.

## Emin olmadıklarım
- sv3'teki `0,82 + 15` göz kararı bir ortalamadır: Ada o kafalarda bölge silmiş, tek denklem tam oturmuyor.
- Denemelerdeki yama yerleri taslak. Son yerleri Ada görmeli.
- Lanet kartı için dış kaynak taraması yapmadım; 23 bu oyunun ekranlarından çıktı.
- Ada'nın 4. seviye için ayrı piksel kafaları var (`sv4_pixelated_enemy_export`), dövüşte kullanılmıyor. Bilerek mi bırakıldı, Ada'ya sorulmalı.
