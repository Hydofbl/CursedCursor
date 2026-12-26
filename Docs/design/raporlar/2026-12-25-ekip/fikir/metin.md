# Metin: oyuncunun gördüğü her yazı

Okunan: Ada'nın sözleri, 32 madde, metin tablosu, ekran görüntüleri, metni ekrana basan kod.

## A. Üç asıl neden

1. **Sözler bir olaya cevap vermiyor, hava yaratıyor.** Geçen tur "kısa ve tuhaf olsun" kuralı konmuştu; kısa oldu ama konusu kalmadı.
2. **Şaka, talimat ve bedel aynı sesle ve aynı boyda konuşuyor.** Oyuncu hangisinin işine yaradığını seçemiyor, hepsini atlıyor.
3. **Metin yanlış yerde ve çok.** 45 dırdır, 28 Hansette sözü, 55 zincir ve 51 pencere satırı var. Hiçbiri oyuncunun o an ne yaptığını adıyla ya da sayısıyla söylemiyor.

### Tablodan teşhis

| Şimdiki yazı | Neden çalışmıyor |
|---|---|
| "Elin nerede?" | Boşta kalınca çıkan bir söz. Kod aynı sözü 8 saniye kapatılmayan pencerenin **içine de** yazıyor ve düğmeyi "..." yapıyor. Ada büyük ihtimalle bunu gördü: sorusu silinmiş, cevabı olmayan pencere. |
| "Soğuk oldu." "Azaldın." "Şşt." "Nefesini duyuyorum." | Yalnız hava. Bağlamsız okuyunca "ne?" dedirtiyor. |
| "Öbürü." | Kart penceresinin **başlığına** yazılıyor. Oyuncu kartları okurken başlık değişiyor. |
| Neredeydin > "Saat kaç?" > Hiçbir yerde > "İsim ver." > "Faren sıcak." | Her adım yeni konu açıyor. Düğme cevap değil, şaka birikmiyor. |
| "Kıl payı kaçtığın mermileri kopyalar, ilk vuruşta fırlatır." | 8 kelime, iki kural. İngilizcesi 12 kelime. |
| "Hansette de alır:" | Ne aldığını söylemiyor. Alttaki cümle oyuncunun başına gelecek şey, ama öyle okunmuyor. |
| "Üstünden geç. Kırmızıdan kaç. Kalan düşman: 3" | Talimat her bölümün ilk odasında yineleniyor. Değişen tek bilgi (3) en sonda. |
| "Virüs %32" | Neyin yüzdesi, iyi mi kötü mü belli değil. |

**Kalsın, bunlar insan gibi:** "Olum burayı nasıl açmayı becerdin." · "Gereğinden fazla professional" · "Dur, kaydetmemiştim!" · "Her şey yolunda." [Eyvah] · "Ortalığı topladım. Teşekkür etme." [Ne eksik] · "Satılık klasör. İçinde biri var." · _son_GERÇEK · "Ben de çıktım."

## Ses kuralı (6 satır)

1. Hansette eve yerleşmiş, gitmeye niyeti olmayan misafirdir: her şeyi sahiplenir, her yenilgiyi kendi planı sayar.
2. Söz, oyuncunun az önce yaptığı şeyin adını ya da sayısını içerir. Olay yoksa söz yok.
3. Kalıp: olanı söyle, sonra yüzsüzce yorumla. En çok 8 kelime.
4. Sözü bağlamsız bir arkadaşına oku. "Ne?" diyorsa sil. Nefes, soğuk, karanlık, bakış yok.
5. Oyun düz konuşur, Hansette şaka yapar. Talimat, bedel ve ayar satırında şaka olmaz.
6. Pencerede soru ciddi, şaka düğmededir. Sonraki pencere basılan düğmeye cevap verir.

## B. Öneriler ve hazır metinler

### 23 · Kartlar: güç + lanet, en çok 5'er kelime

- Pencere başlığı: `HANSETTE.exe - Erişim isteği` (sabit, bir daha değişmez).
- Üst satır: **Bir kart seç. Laneti de seninle gelir.** / **Pick a card. Its curse comes with it.**
- Kartta iki eşit bölüm, etiketler **GÜÇ / POWER** ve **LANET / CURSE**. İkisi de 34 px kalın, lanet güçten küçük olamaz. Lanet bölümü mor, solunda Hansette'nin yüzü (kırmızı yalnız hasarın rengi).
- Düğmeler: **Kart alma** / **Take nothing** · **Kartları değiştir ({0})** / **Reroll ({0})**
- Etiket: a) LANET, b) HANSETTE ALIR. **Oyum a:** oyunun adı İmlecin Laneti, lanetin ne olduğu ilk kez burada anlaşılır.
- Sayılar ayar dosyasından gelsin, elle yazılmasın.

| Kart | GÜÇ | LANET | POWER | CURSE |
|---|---|---|---|---|
| Kopyala / Copy | İlk kesik tekrar vurur: %50 | Bir avcı iki kez atılır | First cut repeats at 50% | One hunter dashes twice |
| Karantina / Quarantine | Yavaşlat, sonra 1,5 kat vur | Odada yakan bir alan gezer | Slow them, hit 1.5x harder | A burning patch roams around |
| Geri Al / Undo | Odadaki ilk darbe sayılmaz | Sayılmayan darbe 8 mermi saçar | First hit doesn't count | That hit fires 8 bullets |
| Çatalla / Fork | Kesik yandakine de sıçrar | Odada ilk ölen ikiye bölünür | Cuts jump to a neighbour | First kill splits in two |
| Sürükle / Drag | Hızlı savur, 2 kat vur | Mermiler %15 hızlı | Fast swipes hit 2x harder | Bullets fly 15% faster |
| Pano / Clipboard | Sıyıran mermiyi düşmana geri atarsın | Atıcılar çift atar | Near misses become your bullets | Throwers fire double |
| Birleştir / Defrag | Çevrende dönen 2 blok keser | Bir düşman mermi halkasıyla gelir | Two blocks circle and cut | One enemy brings orbiting bullets |
| Otomatik Kayıt / Autosave | 4 saniyede bir: 3× hasar | 8 saniyede bir: 5 mermi | Every 4 seconds: 3× damage | Every 8 seconds: 5 bullets |
| Değişiklikleri İzle / Track Changes | İmlecinin izi de keser | 6 saniyede bir izine mayın | Your trail cuts too | Mine on your trail: 6s |
| Geri Dönüşüm / Recycle | Ölenin çöpünü topla: +2 can | Almadığın çöp mermi atar | Grab their trash: +2 health | Trash you leave shoots bullets |
| Sıkıştır / Zip Bomb | Ölen patlar, yakınındakine 15 hasar | Her ölen 6 mermi saçar | Kills explode for 15 damage | Every kill scatters 6 bullets |

Ayrıntı (yarı hasar, süre, oda sınırı) yalnız Duraklat > Kartların penceresinde durur.

### 26, 27 · Hansette: 25 söz, 25 olay

**Sıklık:** dövüş sırasında oda başına en çok 1 söz, iki söz arası en az 20 sn. ★ önceliklidir, sırayı böler. Her söz bir oturumda bir kez; liste biterse Hansette susar. Masaüstünde yeni söz yeni bildirim açmaz, var olan bildirimin yazısını değiştirir.

| # | Oyuncu ne yaptı | Türkçe | English |
|---|---|---|---|
| 1 | İkinci pencereyi kapattı (yerine gerçekten 2 tane açılıyor) | Kapattın. Yerine iki tane açtım. | You closed one. I opened two. |
| 2 | 6. pencereyi kapattı | 6 pencere kapattın. Maaş da istersin şimdi. | Six windows closed. You'll want a salary next. |
| 3 | Pencereyi 1 sn'den önce kapattı | Okumadın bile. Hediye çekiydi o. | You didn't even read it. It was a gift card. |
| 4 | Bütün pencereleri bitirdi | Masaüstün tertemiz oldu. Rica ederim. | Look how clean your desktop is. You're welcome. |
| 5 | Coin'i yetmedi | {0} coin eksik. Bana bakma. | You're {0} coins short. Don't look at me. |
| 6 | Hasar yükseltmesi aldı | Hasar mı aldın? Kime karşı, bana mı? | More damage? Against who, me? |
| 7 | Geri dönüşüm kutusunu açtı | Çöpünü karıştırdım. Güzel şeyler atmışsın. | I went through your trash. You throw out good stuff. |
| 8 | Kilitli fotoğrafa tıkladı | Tıklayınca açılsa kilit demezdik. | If clicking worked, it wouldn't be a lock. |
| 9 | 3 ölümden sonra Tutorial'ı açtı | Üç kere öldün, şimdi mi okuyorsun? | Three deaths in and now you read it? |
| 10 | Sesi kapattı | Sesimi kıstın. İyi, yazarım ben de. | You muted me. Fine, I'll type. |
| 11 | Hasar aldı (bölümün ilki) | Kırmızıya dokunma demiştik. | We did say don't touch the red. |
| 12 | ★ Canı 25'in altına indi | {0} canın kaldı. Masaüstünde görüşürüz. | {0} health left. See you on the desktop. |
| 13 | Hansette'nin imlecini kesti | Elime vurdun. Ekran görüntüsünü aldım. | You hit my hand. I took a screenshot. |
| 14 | Kurulum çubuğunu kırdı | Kurulumu iptal ettin. Tamam, gece kurarım. | You cancelled the install. Fine, I'll do it overnight. |
| 15 | Kurulum %100 oldu | Kurulum bitti. Şartları kabul etmiştin. | Install complete. You did accept the terms. |
| 16 | Oyundaki pop-up'ı kesti, coin aldı | O reklamın parası benimdi. | That ad money was mine. |
| 17 | Odayı 7 sn'den kısa sürede bitirdi | {0} saniye mi? Bir daha bu ekibi tutmam. | {0} seconds? I'm not hiring them again. |
| 18 | ★ İlk kartını seçti | Kabul ettin. Alttaki laneti okudun, değil mi? | Accepted. You did read the curse, right? |
| 19 | Kart almadı | İzin vermedin. Kibarlıktan sormuştum zaten. | No? I was only asking to be polite. |
| 20 | Anahtarı aldı | Anahtarı aldın. Bekçiye haber verdim. | You took the key. I told the guardian. |
| 21 | Geri Al kartı darbeyi sildi, 8 mermi çıktı | Geri mi aldın? Al sana sekiz tane. | Undo? Here, have eight more. |
| 22 | ★ 1. patron (Beklenmeyen Hata) geldi | Bunu Tamam'a basıp kapatamazsın. | You can't just click OK on this one. |
| 23 | ★ Patronun ikinci formu | O _son'du. Bu _son_GERÇEK. | That was _final. This is _final_REAL. |
| 24 | ★ Öldü (en az 1 kartla) | Öldün. {0} kartın bana kaldı, sağ ol. | You died. I get your {0} cards. Thanks. |
| 25 | Dövüşte hiç kıpırdamadı, zemin bozuldu | {0} saniyedir duruyorsun. Altını çürütüyorum. | {0} seconds standing still. I'm rotting your floor. |

"Elin nerede?"nin yerine 25 geliyor: ne yaptığını, ne olduğunu ve neden kıpırdaman gerektiğini söylüyor.

### 7 · Dört pencere zinciri

Bugün hangi düğmeye basılırsa basılsın aynı pencere geliyor. Bu metinler ona göre yazıldı: her düğmeden sonra anlamlı, kodda dallanma gerekmez. `>` sonraki pencere. Son satır yığın olarak dökülen penceredir.

**1. Güncelleme** (kaynak: Windows'un "daha sonra" penceresi)

| Başlık | Yazı | Düğme |
|---|---|---|
| Güncelleme hazır | Hansette 2.0 kurulsun mu? | [Hayır] [Sonra] |
| > Ertelendi | 1 saniye sonrası uygun mu? | [Uygun değil] |
| > Kuruldu | Uygun değilmiş, haklısın. 4 hata çıktı. | [Geri al] |
| > Geri alınıyor | Geri almak için Hansette 3.0 lazım. | [Kurma] |
| yığın: Güncelleme hazır | Hansette 3.0 kurulsun mu? | [Hayır] |

EN: Update ready / Install Hansette 2.0? [No] [Later] > Postponed / Is one second from now OK? [It isn't] > Installed / You were right, it wasn't. 4 errors. [Undo] > Undoing / Undo requires Hansette 3.0. [Don't] > pile: Install Hansette 3.0? [No]

**2. Memnuniyet anketi** (kaynak: müşteri hizmetleri anketi)

| Başlık | Yazı | Düğme |
|---|---|---|
| Memnuniyet anketi | Virüsünüzden memnun musunuz? | [Hayır] [Hiç] |
| > Teşekkürler | Cevabınız kaydedildi: "Çok memnunum." | [Öyle demedim] |
| > Yorumunuz alındı | "Öyle demedim." 5 yıldız. | [Sıfır yıldız] |
| > Anket sonucu | 1 kişiye sorduk. %100 memnun. | [O kişi benim] |
| yığın: Anket sonucu | %100 memnun | [Değilim] |

EN: Satisfaction survey / Are you happy with your virus? [No] [Not at all] > Thank you / Your answer was saved: "Very happy." [I didn't say that] > Review received / "I didn't say that." 5 stars. [Zero stars] > Results / We asked 1 person. 100% happy. [That was me] > pile: 100% happy [I'm not]

**3. Program kaldır** (kaynak: "yönetici izni gerekiyor")

| Başlık | Yazı | Düğme |
|---|---|---|
| Program kaldır | Hansette kaldırılsın mı? | [Evet] [Hemen] |
| > Yönetici izni gerekli | Yönetici: Hansette | [İzin iste] |
| > İstek gönderildi | Hansette düşünüyor. | [Bekle] |
| > Cevap geldi | Hayır dedi. | [Üstüyle görüşeyim] |
| yığın: Hansette'nin üstü | Buyurun, ben Hansette. | [Kapat] |

EN: Remove program / Remove Hansette? [Yes] [Now] > Admin approval needed / Admin: Hansette [Ask] > Request sent / Hansette is thinking about it. [Wait] > Reply / She said no. [Get me her manager] > pile: Hansette's manager / Hello, Hansette speaking. [Close]

**4. 1.000.000. ziyaretçi** (kaynak: 2000'lerin ödül reklamı + robot testi)

| Başlık | Yazı | Düğme |
|---|---|---|
| TEBRİKLER! | Bu masaüstünün 1.000.000. ziyaretçisisin! | [Burası benim] |
| > Kanıtla | Duvar kâğıdında kaç bulut var? | [3] [Ne bileyim] |
| > Yanlış | Seninse bilirdin. | [Bir daha sayayım] |
| > Ödülün hazır | 1 bulut kazandın. Kargo senden. | [Bulut zaten benim] |
| yığın: Kargo | Bulutun yolda. | [İade et] |

EN: CONGRATULATIONS! / You are visitor no. 1,000,000 to this desktop! [I live here] > Prove it / How many clouds are in the wallpaper? [3] [No idea] > Wrong / You'd know if it were yours. [Let me recount] > Your prize / You won 1 cloud. You pay shipping. [It's already my cloud] > pile: Shipping / Your cloud is on its way. [Return it]

**Oyum:** oyuncunun gördüğü ilk zincir 3 olsun. Oyuncu zaten Hansette'yi silmek istiyor, şaka onun isteğinden başlıyor.

### 12 tekli pencere

| # | Başlık | Yazı | Düğme | English | Davranış / kaynak |
|---|---|---|---|---|---|
| 1 | Virüs taraması | 1 virüs bulundu. Selam. | [Sil] [Selam] | Virus scan / 1 virus found. Hi. [Delete] [Hi] | antivirüs penceresi |
| 2 | Bilgisayardan anlayan kuzen | Format atalım, geçer. | [Atmayalım] | Cousin who knows computers / Let's just wipe it. [Let's not] | her Türk ailesi |
| 3 | Düğme sıkıştı | 5 kere bas. | [Bas (5)] | Stuck button / Press it 5 times. [Press (5)] | sayı her basışta azalır |
| 4 | Klavye bulunamadı | Devam etmek için bir tuşa bas. | [Hangi tuşa] | Keyboard not found / Press any key to continue. [On what] | gerçek BIOS hatası |
| 5 | Donanımı güvenle kaldır | Fareyi artık çıkarabilirsin. | [O benim kılıcım] | Safely remove hardware / You can unplug the mouse now. [That's my sword] | XP bildirimi; kuralı da öğretir |
| 6 | Kopyalanıyor | Kalan süre: 47 yıl | [Beklerim] | Copying / Time left: 47 years [I'll wait] | süre 47 yıl > 5 sn > 3 gün atlar |
| 7 | Araç çubuğu | Bu da kurulsun mu? | [Evet] [Evet] [Olur] | Toolbar / Install this too? [Yes] [Yes] [Sure] | "ileri, ileri, ileri" kurulumları |
| 8 | Devam | Devam etmek için Devam'a bas. | [Devam] soluk | Continue / Press Continue to continue. [Continue] greyed | yalnız X çalışır |
| 9 | Disk doldu | Yer açmak için Başlat'ı silebilirim. | [Silme] | Disk full / I could delete Start to free up space. [Don't] | disk temizleme |
| 10 | Son uyarı | Bu pencere bir daha açılmayacak. | [Dün de dedin] | Last warning / This window won't open again. [You said that yesterday] | "bir daha gösterme" |
| 11 | Hata | Her şey yolunda. | [Eyvah] | Error / Everything is fine. [Oh no] | eldeki, kalsın |
| 12 | Ortalığı topladım | Teşekkür etme. | [Ne eksik] | I tidied up / Don't thank me. [What's missing] | eldeki, kalsın |

### 11 · BeniOku.txt (Hansette yazdı, tamamı)

> **FOTOĞRAFIN BENDE**
>
> Merhaba.
>
> IMG_0022.jpg'yi kilitledim. Geri istiyorsan İmlecin Laneti'ni aç. İlk bekçiyi yenersen fotoğrafı veririm. Öbür dosyaların için üç bekçi daha var.
>
> Yolda sana kart vereceğim. Üstte sana ne verdiğim yazar, altta laneti. Altı kimse okumuyor, sen de okuma.
>
> Ölürsen kartların bende kalır. Coin'lerin sende kalsın, o kadar da kötü değilim.
>
> Para istemiyorum. Masaüstün güzelmiş, kalmaya geldim.
>
> Hansette
>
> Not: Nasıl oynandığı Tutorial.txt'de. Onu ben yazmadım, işe yarıyor.

> **I HAVE YOUR PHOTO**
>
> Hello.
>
> I locked IMG_0022.jpg. If you want it back, open Cursed Cursor. Beat the first guardian and it's yours. There are three more guarding your other files.
>
> I'll offer you cards on the way. The top says what you get, the bottom is the curse. Nobody reads the bottom, so don't bother.
>
> If you die, I keep your cards. You can keep the coins, I'm not a monster.
>
> I don't want money. You have a nice desktop and I'm staying.
>
> Hansette
>
> P.S. Tutorial.txt tells you how to play. I didn't write it, so it's useful.

### 11 · Tutorial.txt (oyun yazdı, şakasız, tamamı)

> **NASIL OYNANIR**
>
> VUR: Fareyi düşmanın üstünden geçir. Tıklama yok. Bir daha vurmak için dışına çık, yeniden geç.
>
> KAÇ: Beyaz işaret uyarıdır. Kırmızı olunca can yakar.
>
> DURMA: Durduğun yerde zemin çürür.
>
> HEDEF: Sarı anahtarı bul, kilitli kapıyı aç, bekçiyi yen. Dört seviye var.
>
> KAPILAR: Oda temizlenince açılır. Üstündeki simge içeride ne olduğunu gösterir.
>
> KARTLAR: Her kart bir güç ve bir lanet verir. İstemezsen alma.
>
> ÖLÜNCE: Kartların gider, 1. seviyeden başlarsın. Coin'lerin ve yükseltmelerin kalır.
>
> Esc oyunu duraklatır.

> **HOW TO PLAY**
>
> HIT: Swipe the mouse through an enemy. No clicking. To hit again, move out and swipe back in.
>
> DODGE: White marks are a warning. Once they turn red, they hurt.
>
> KEEP MOVING: The floor rots where you stand still.
>
> GOAL: Find the yellow key, open the locked door, beat the guardian. There are four levels.
>
> DOORS: They open when the room is clear. The icon above a door shows what's inside.
>
> CARDS: Every card gives you a power and a curse. You can say no.
>
> WHEN YOU DIE: You lose your cards and start from level 1. You keep your coins and upgrades.
>
> Esc pauses the game.

13. ve 15. işler kabul edilirse DURMA'dan sonra: **PENCERELER: Yolunu ve kılıcını keser. Kesip kırarsan coin verir.** / **WINDOWS: They block you and your sword. Cut them down for coins.**

**L???o??.txt (Hansette'nin günlüğü, bölüm başına bir satır):**
1. Fotoğrafı kilitledim. Hâlâ çift tıklıyor. / I locked the photo. They're still double-clicking it.
2. Fotoğrafı geri aldı. Kopyası bende. / They got the photo back. I have a copy.
3. Messenger'a onun yerine ben yazdım. Benden kibarmış. / I answered Messenger for them. Turns out they're more polite than me.
4. Bir kilit kaldı. O da benim. / One lock left. It's me.
5. Ben de çıktım. (kalsın) / I got out too.

### 12 · Geri dönüşüm kutusu

Karar: kutu kırılmaz, açılır. XP klasörü gibi liste; çift tıklayınca tek pencere.

| Dosya | Çift tıklayınca | English |
|---|---|---|
| Kapat düğmesi.lnk | Hansette sildi. Lazım olmaz demiş. | Close button.lnk / Hansette deleted this. Said you wouldn't need it. |
| Hansette.exe | 12 kez silindi, 13 kez geri yüklendi. | Hansette.exe / Deleted 12 times. Restored 13 times. |
| hansette_nasil_silinir.txt | 1. Hansette'yi sil. 2. Olmadıysa 1'e dön. | how_to_remove_hansette.txt / 1. Remove Hansette. 2. If that failed, go to 1. |
| antivirüs_deneme.exe | 30 günlük deneme süresi 2007'de bitti. | antivirus_trial.exe / Your 30-day trial ended in 2007. |
| ödev_son_SON_bu.doc | Bu son değilmiş. | homework_final_FINAL.doc / It wasn't. |
| Yeni Klasör (3) | İçinde Yeni Klasör (4) var. | New Folder (3) / Contains New Folder (4). |
| çimen.dll | Geri yüklensin mi? [Geri yükle] | grass.dll / Restore it? [Restore] |

[Kutuyu boşalt] > **Kutu boşaltıldı. Hansette.exe geri geldi.** / **Bin emptied. Hansette.exe came back.** Kutuda yalnız o kalır.

### 14, 16, 17, 18, 19, 24 · Oyun içi etiketler

| Yer | Şimdi | Türkçe | English |
|---|---|---|---|
| Üst kutu, başlık | Hedef: Sarı anahtarı bul | **Anahtarı bul** · Oda 1/9 | Find the key · Room 1/9 |
| Üst kutu, altı | Üstünden geç. Kırmızıdan kaç. Kalan düşman: 3 | **3 düşman kaldı** | 3 enemies left |
| Yalnız oyunun ilk odası | aynı | **Fareyi üstlerinden geçir** | Swipe through them |
| Oda temiz | Oda temiz. Bir kapı seç. | **Bir kapı seç** | Pick a door |
| Anahtar alınınca | Kilitli kapı açıldı. Bekçiye git. | **Bekçiye git** | Go to the guardian |
| Sol alt | ♥ 79 | **CAN 79** | HEALTH 79 |
| Kalkan yuvası | yazısız | **KALKAN**: hazır / bitti | SHIELD: ready / used |
| Anahtar yuvası | yazısız | **ANAHTAR**: yok / sende | KEY: none / got it |
| Kart simgeleri | yazısız | **KARTLAR** | CARDS |
| Virüs çubuğu | Virüs %32 | **BULAŞMA %32** | INFECTED 32% |
| Kart seçerken çubuk | Virüsün payı: %36 > %40 | **BULAŞMA %36 > %40** | INFECTED 36% > 40% |
| Sağ alt | 23290 Coin | **23290 coin** | 23290 coins |
| Kurulum çubuğu | Hansette yükleniyor / Barı kes! | **Kes! Dolarsa mermi yağar** | Cut it! Bullets if it fills |
| Çubuk kırılınca | yok | **İptal edildi: +40 coin** | Cancelled: +40 coins |
| Çubuk dolunca | yok | **Kuruldu!** | Installed! |
| Pop-up'a her kesik | yok | **2 kesik daha**, sonra **+{0} coin** | 2 cuts left, then +{0} coins |
| Hasar, imlecin üstünde | yok | **-14 can** | -14 health |
| Can gelince | yok | **+2 can** | +2 health |
| Kalkan tutunca | Kalkan darbeyi engelledi | **Kalkan tuttu!** | Blocked! |
| Düşman ölünce | yok | **+25 coin** | +25 coins |

Etiket 20 px büyük harf, değer 30 px kalın. İlk oda dışında üst kutu tek cümleyi aşmaz.

### Öbür maddeler

- **3 (açılış):** Yalnız Sıraç'ın penceresi açıldığına göre hikâyeyi o başlatır: **"IMG_0022'yi yolladım, sende açılıyor mu?"** > **"Bende Hansette diye bir şey çıktı."** [Oyuna gir]. EN: "Sent you IMG_0022. Does it open for you?" > "I just got something called Hansette." Sıraç gerçek kişi; ağzına söz yazıldığı için **önce Ada onaylasın**.
- **5 (menüler):** Dosya: Aç, Kapat. Düzen: Kopyala (Hansette panoyu almış: "Panoda ben varım."). Görünüm: Büyük yazı. Yardım: Nasıl oynanır (Tutorial'ı açar), Hansette Hakkında ("Sürüm 2.0. Kaldırılamaz.").
- **8, 9 (Hansette'nin imleci):** Sabit isim yok. Yalnız iş yaparken sarı XP ipucu kutusu çıkar, ne yaptığını yazar: **Seçiyor · Kuruyor · Siliyor · Taşıyor** / Selecting · Installing · Deleting · Moving. Boştayken kutu yok.
- **28:** `desk.lastSeen*` üç satırı silinsin.

## C. Beş yeni fikir

1. **Şartları gerçekten yazan sözleşme** (küçük): kart penceresinde küçük "Şartlar" bağlantısı. İçinde alınan bütün lanetler düz dille listelenir; son madde: "Okuduğun için teşekkürler, ilk sensin."
2. **çimen.dll'i geri yükle** (küçük): masaüstündeki mor lekenin bir parçası yeniden çimen olur. Kutu işe yarar, 29. işle bağlanır.
3. **Pencere hafızası** (orta): "Selam" düğmesine basan oyuncuya sonraki açılışta "Virüs taraması: 1 virüs bulundu. Yine selam."
4. **Ölüm penceresi neyin öldürdüğünü söylesin** (küçük): "Seni bitiren: Atıcı, 3. oda." Gerçek kişi adı değil, düşman türü yazılır.
5. **Hansette'nin yorumu** (küçük): seviye sonu penceresinde tek satır, gerçek veriden: "8 pencere kestin, 2 kez öldün. Ortalama." Değer yoksa satır yok.

## D. Silinecekler

- `nag.*` 45 satırın tamamı ve pencere yazısını 8 saniyede değiştiren kod (`PopupStorm.Live`, ilk iki blok).
- Kart penceresi başlığına söz yazan davranış.
- `chain.*` 55 satır (yerine yukarıdakiler), `spread.*` (Benim, Kal, Bak), `win.14` (BAKBAKBAK).
- `trail.*`: "Bu hata bulunamadı", "Duvarı ben ördüm" gibi satırlar. Yalnız çizim kalsın.
- `hans.level2-5`, `hans.lost`, `hans.album`, `hans.frame`, `hans.crop`, `hans.solitaire`: olayı söylemiyorlar.
- Aynı şeye iki ad verme: yalnız **seviye** (bölüm değil), **oyun** (koşu değil), **lanet** (bedel, pay, izin değil).

## E. Yayını durduracak tek şey

**Kartı ilk kez gören biri 5 saniyede "gücü bu, laneti bu" diyemiyorsa çıkmaz.** Deneme: oyunu bilmeyen 3 kişiye kart ekranını 5 saniye göster, kapat, sor. Üçü de laneti söylemeli.

## AÇIK SORULAR (Ada'ya)

1. Sıraç'ın açılış sözleri: yukarıdaki iki satır kalsın mı (önerim), yoksa Ada kendi mi yazsın?
2. Hansette'nin "misafir" kişiliği uygun mu? Önerim evet: toksik dırdır kalıyor, ama artık hep oyuncunun yaptığı bir şeye bağlı.
