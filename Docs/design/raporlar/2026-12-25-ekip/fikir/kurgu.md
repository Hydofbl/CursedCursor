# Kurgu, ses ve doz

"Ölçtüm" dediğim sayılar kodda ya da ses dosyasında duruyor. Sesleri duyamıyorum: tını kararı Ada'nın. Öteki süreler başlangıç değeridir, ayar dosyasında kalsın.

## A. Üç kök neden

1. **Ses yalan söylüyor.** SoundBank'te `Thud`, hasar sesinin aynısı (Cursor Hit). `Tick` kılıç sesi (Cursor Attack 4). `Pop` düşmanın atış sesi (Projectile Throw). Patron adımı ve masaüstünde sallanan pencere de "hasar aldın" diyor; gerçek hasar bu yüzden duyulmuyor.
2. **Yazının süresini okuma değil, olay belirliyor.** Oda bitince reklam 0,3 sn'de düşüyor, masaüstünde fare değince pencere kırılıyor.
3. **Neden ile sonuç arasında es yok.** Hansette dövüşte 8 sn'de bir konuşabiliyor; aynı anda olay, reklam, mermi ve sayı geliyor.

## B. Öneriler

**Okuma kuralı (her yazı).** Türkçede üst sınır 17 karakter/sn. Oyuncu dövüşürken göz ucuyla okur, orada 10 al.
- Sakin ekran: 0,5 sn + karakter/17, en az 1,5 sn.
- Dövüş: 1 sn + karakter/10, en az 2 sn, en çok 4,5 sn.
- Kırılan ya da kapanan pencerede yazı ilk 1 sn kesilmez.

| Öğe | Bugün | Öneri |
|---|---|---|
| Hansette balonu (en çok 28 karakter) | 4 sn | 2,5–3,8 sn |
| Oda ortası söz ("Kalkan darbeyi engelledi", 24) | 1,3 sn | "Kalkan tuttu" (12), 2,2 sn |
| Kart penceresi, tümü | yaklaşık 370 karakter = 22 sn | en çok 150 karakter = 9 sn |
| Alınan hasar sayısı | yok | 1 sn |
| Coin ve can sayısı | yok | 1 sn |
| Düşmana vuruş sayısı | yok | son kesikten sonra 0,5 sn |

**2. Açılış.** Yükleme 3 sn, tıklayınca geçer. Startup sesi masaüstünün ilk karesinde başlar.

**6, 7. Masaüstü ritmi.** Pencere yalnız düğmeyle kapanır, kendi gitmez, yazısını kendi değiştirmez (bugün 8 sn sonra değiştiriyor).
- İlk pencere 4. sn'de (bugün 2,5). Oyuncu önce masaüstünü görsün.
- Kapatınca cevap 0,45 sn sonra gelir; ikinci pencere ondan 0,35 sn sonra. Bu es "ben kapattım, o yolladı" dedirtir.
- Cevap sayısı 1, 1, 2, 2. Aynı anda en çok 3/4/5/6 (seviyeye göre, bugün 7–12). Toplam 8/10/12/14 (bugün 14–26): kılıçla topluca kesmek kalkınca eski sayı angarya olur.
- Dokunulmazsa 12 sn'de bir yeni pencere, en çok 2.
- Yeni pencere tıklamayı ilk 0,35 sn duymaz, çift tık okunmamış espriyi kapatmasın.
- Son pencereden sonra 2 sn hiçbir şey olmaz. Sonra tek cümle.

**13, 14. Dövüşte pop-up.** Oda başına 1; 3. ve 4. seviyede 2, arası en az 15 sn. Dalganın 4. saniyesinden önce gelmez. Uyarı, Hansette olayı ya da 20'den çok mermi varken gelmez.
1. 0,6 sn boş pencere çerçevesi: nereye ineceği belli olur, içindeki düşman dışarı itilir.
2. Pencere iner, 0,12 sn. En öndedir ve duvardır.
3. Üç kesik. Başlık çubuğunda üç X durur, her kesikte biri düşer. Ses `Cut`, perde 1 / 1,12 / 1,26. İki kesik arası en az 0,15 sn, tek savuruş üçünü yemesin.
4. Üçüncüde pencere ikiye ayrılır, "+15 coin" 1 sn kalır.

Oda temizlenince:
- a) Pencere kalır, duvarlığı biter, ilk kesikte coin verir. **Oyum bu.** Ada'nın "kendinden kayboluyor" sorunu biter.
- b) Kendi patlar ve coin verir. Kolay, ama emeği siler.

6 sn'de bir kopyalanma kalksın.

**16. Kurulum çubuğu.** Düşmanlar bitince çubuk donar, 0,3 sn sonra "Kurulum iptal. +40 coin" yazar, 2,5 sn kalır, sonra gider.

**17, 18, 19, 23. Ses ve görüntü eşleme.** Önce banka düzelir:
- `Tick` → Windows Navigation Start. Gerçek Windows tıkı; ölçtüm, 0,04 sn. Kılıç sesinden yaklaşık 7 dB kısık, ses değerleri iki katına çıkar.
- `Thud` → Door Open; bugünkü perdeler 1,5 ile çarpılır. Cursor Hit yalnız hasara kalır.
- Enum'a yeni `Message` → msn-sound_1: yalnız açılan pencere ve Hansette sözü. `Pop` düşman doğuşunda kalır. Başında 0,136 sn sessizlik var (ölçtüm): klip 0,13'ten başlatılır, yoksa pencere sesten önce açılır.
- Yeni `Curse` → Windows XP Shutdown. `_lastAt` dizisi 8 elemanlı, büyütülmeli.

| Olay | 0. karede | Sonra |
|---|---|---|
| Vuruş | kılıç sesi, kesik izi, 0,025 sn duruş (kalsın) | Sayı 0,03 sn'de. Aynı düşmana 0,35 sn içindeki kesikler **tek sayıda toplanır**; ekranda en çok 4 sayı |
| Ölüm | Enemy Death, puf | "+5" sesin tepesinde çıkar: 0,19 sn (ölçtüm) |
| Hasar alma | Cursor Hit, 0,07 sn duruş, imleç kırmızı, yanında "−10" | Müzik 0,14'e iner, 0,35 sn. İmleç 1 sn yanıp söner; bu zaten dokunulmazlık süresi, saniyede 2 sönüş. Can çubuğunda giden parça 0,35 sn beyaz bekler |
| Coin | sessiz, coin çubuğa uçar | Varınca `Tick`, perde 1,6'dan yükselir (düzen var, sesi değişiyor) |
| Can | "+2" yeşil, imlecin yanında | Çubuk dolarken kutu başına bir `Tick`, 0,07 sn arayla, perde 1 / 1,2 / 1,5; en çok 6 |
| Lanet | mor damga karta iner, `Curse` ilk 1,2 sn, 0,3 sn kısılma | Bu sürede başka ses yok |

Can ve coin aynı anda gelirse coin 0,25 sn bekler. Azaltılmış hareket açıkken duruş, sarsıntı ve yanıp sönme yok; sayı ve ses kalır.

**23. Kart seçimi iki vuruştur.**
- Üç kart 0,12 sn arayla iner (bugün 0,35). 0,5 sn yalnız güçler görünür. Sonra üç lanet **birlikte** damgalanır. Göz önce ödülü, sonra bedeli okur. Tıklama lanetten 0,4 sn sonra açılır.
- Kart başına: ad + güç en çok 18 + lanet en çok 18 karakter ("İzin düşmanı keser" 18).
- Seçince güç yuvasına uçar (0,45 sn). Lanet ortada tek başına 1,5 sn kalır, sonra Hansette'nin çubuğuna girer.
- Lanet dövüşte ilk çalıştığında, olduğu yerde adı 2 sn yazar. Ada lanetleri 30–40 dakika sonra okumuş; asıl öğretim burada.
- Başlık çubuğunda kendi yazan "Öbürü." kalksın. Okurken hareket eden ikinci yazı okumayı böler.

**24. Üst satır.** "Üstünden geç. Kırmızıdan kaç." ilk odadan sonra gider. Yalnız "Kalan düşman: 3" kalır; sayı değişince bir kez zıplar.

**27. Hansette ne sıklıkla konuşur?**
- a) Dövüşte hiç, yalnız oda bitince.
- b) Dövüşte oda başına en çok 1 ve yalnız şu anlarda: ilk kez görülen olay, can 30'un altı, patron. İki söz arası en az 25 sn. **Oyum bu**; patronda susması yazık olur.

Iskaladın, hızlısın, acıdı mı, kıpırdasana: dövüşte hepsi susar. Oda bitince en çok iki odada bir konuşur, son ölümden 1 sn sonra. Bir söz aynı oyunda ikinci kez gelmez. Masaüstünde açılışta 1, sonra en az 30 sn arayla.

**Ekranda en çok (dövüş).** Bir Hansette olayı, bir pop-up, bir cümle. İkisi çakışırsa pop-up 3 sn bekler, cümle hiç söylenmez. `tam_L2_olay.png` karesinde 10'dan çok kırmızı kart ile kalkan yazısı üst üste; yazı kartları örtüyor. Kırmızı kart izi aynı anda en çok 8.

**28.** Kalksın. Kayıpta tek satır yeter.

## C. Yeni fikirler

1. **Hansette yazıyor...** (küçük) Söz gelmeden 1,2 sn görev çubuğunda "Hansette yazıyor..." görünür. Üç seferden birinde yazar, durur, hiçbir şey göndermez. Messenger'ın gerçek gerginliği; hem daha az söz ister.
2. **Açılış sesi hastalanır** (küçük) Startup perdesi seviyeyle iner: 1 / 0,94 / 0,86 / 0,75. 29'un kulaktaki karşılığı.
3. **Pencerelerin notası** (orta) Her pencerenin açılışta bir notası olur, kapanırken aynısını çalar. Açılış sırasıyla kapatan küçük ezgiyi tamamlar ve Hansette bozulur: "Şarkımı bozma."
4. **Nefes** (küçük) Patron ikinci formdan önce 0,6 sn müziksiz ve hareketsiz durur. Dönüşüm daha büyük duyulur.

## D. Silinecekler

Reklam kopyalama · kendi değişen pencere yazısı · dövüşteki gündelik laf · oda ortasında bilgi vermeyen söz · vuruş başına ayrı sayı · kart başlığına yazılan fısıltı · hasar dışında Cursor Hit · kamyon ve tıkırtısı · okuma anında kıpırdayan kart ikonları.

## E. Yayını durduracağım tek şey

Hasar sesi başka hiçbir yerde çalmayacak ve her hasarda ses, "−sayı" ve imleç aynı karede gelecek. Sınama: Ada çubuğa bakmadan bir oda oynar, kaç kez vurulduğunu söyler. Sayı tutmazsa çıkmaz.

## Ada'nın dinleyip onaylayacakları

Shutdown sesi lanete yakışıyor mu · Door Open çarpma gibi duyuluyor mu · can tıkları coin tıklarından ayrılıyor mu · MSN sesi masaüstünde yoruyor mu.
