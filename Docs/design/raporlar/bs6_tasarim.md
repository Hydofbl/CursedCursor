# bs6 · Gerçek virüs gibi davransın

**Ana kural: virüs hiçbir şeyi kendi kendine yapmaz, senin hareketine karşılık verir.** Kapatırsan çoğaltır, beklersen dürter, kaçarsan çağırır. Kendi kendine dönen her şey süs sayılır ve ya karşılık verir ya durur.
**Oyunun şakası: X onun düğmesi, kesmek senin düğmen.** X'e basınca pencere kapanır ama yenileri gelir. İmleci hızla üstünden geçirince pencere ikiye ayrılır ve yenisi gelmez. Oyuncu savaşta kullandığı fiili masaüstünde kendi keşfeder.

Bakılan: `t.jpg` (15 kare), koddaki masaüstü, el, izler, olaylar, oda düzeni, pencereler; `bs4_oyuncu.md`. Hareketi ve oyunu canlı görmedim. Sayılar başlangıç değeridir.
**Karelerin gösterdiği:** izler launcher'ın arkasında kalıyor, son pencerenin X'i ve "Tamam"ı tıklanabilir görünüyor ama tıklanmıyor. `DesktopSwarm` 7 sn dinlenip kopyaları siliyor ve baştan oynatıyor; şikâyet edilen rutin bu.

## A. Sahneler: içgüdü ve karşılık
🔁 = kendi kendine dönen süs, karşılık vermiyor.

| Sahne | Oyuncu içgüdüsü | Oyun şu an | Gerçek virüs | Öneri |
|---|---|---|---|---|
| Masaüstü, ilk giriş | Hata pencerelerini kapatmak | 🔁 İzler altta, tıklanmaz, 7 sn'de bir baştan. Launcher ve toast kapanıyor, kimse aldırmıyor | Kapatanın üstüne yığar | Pencere savaşı (§B). Launcher X'lenirse 1,2 sn sonra kendisi geri açılır, bir kez |
| Ölüm sonrası | Hemen yeniden başlamak, neye öldüğüne bakmak | Baskılar, kafa ve el tepki veriyor (iyi). Pencere yok | Yenilgiyi yüzüne vurur, ama acele edeni durduramaz | Kısa savaş: tek pencere, öldüren kafanın reklamı. Oynat'a basan hiçbirini görmez |
| Dükkân | Fiyat karşılaştırmak, en ucuzunu almak | Alınca izler 7 pencere geriler (iyi, ama arkada) | Paran varken teklif sokar, almayınca küser | Her alışveriş öndeki 3 reklamı kapatır. Alışveriş = temizlik |
| Sakin (temiz) oda | Nefes almak, kapı seçmek | El kapıyı gösteriyor (iyi), sonra sessizlik | Kapıya reklam yapıştırır | 3 sn sessizlik kalır. Sonra en çok bir reklam, geçilecek kapının üstünde; içinden geçmek onu keser |
| Savaş | Kesmek, kaçmak; pencerenin X'ine vurmak | 🔁 Engel pencerelerin kum saati döner. Kesilmez, keskinliği alır | Kapatılmaya çalışılınca yer değiştirir | Arena reklamı (§C). Engel pencereye 3 kesikte kum saati düşer, "Yanıt vermiyor" olur; engel kalır |
| Kart seçimi | Bedeli okumak, "Hayır"a gitmek | Alınan kart zıplar, diğerleri düşer | "Hayır"ı zorlaştırır | "Hayır"ın üstüne gelince el kartlardan birini öne iter. Düğmeler oynamaz, metin örtülmez |
| Uzun olaylar | Çubuğu durdurmak, köşeyi geri itmek | Kesmek çubuğu ve kulpu geriletiyor. En iyi karşılıklılık burada | Aynı | Dokunma. Kesilince Hansette söylenir (§D) |
| Patron | X'ine vurmak | Sağlığa göre evre. X özel değil | Kapatılınca kendini yeniden açar | 1. patronun yarı evresi: pencere kapanır, 0,8 sn sonra iki pencere açılır, biri boş. Boş olan zarar vermez, bir kesikte gider |
| Ölüm ekranı | Hızla geçmek | Durağan pencere, dürüst liste | Sevinir | Kaybedilen kartı el alıp götürür, bir kez. Düğme ilk kareden açık, reklam yok |
| Sonuç | Kazandığını görmek | Sayaç sayar. 🔁 Hansette'nin yüzü sallanır | Bozulur, bahane bulur | Yüz sayaç bitince somurtur; üstüne gelince arkasını döner. Reklam yok, zafer oyuncunun |
| Duraklatma | Mola, ayar değiştirmek | Hareketsiz | Kaçtığını sanar | Pencere **dışında** tek laf. Ayarların üstüne asla bir şey gelmez |
| Oyun sonu | X'e basıp bitirmek | Kırık camlı son sahne; pencerelerin X'i bilerek yok | Son kez yalvarır | Son bir reklam. X'e basınca **gerçekten kapanır, yenisi gelmez**. Bütün oyunun karşılığı |

**Diğer süsler:** 🔁 launcher'daki gösteri dönebilir (kuralı öğretiyor). 🔁 ikon dürten el 9–15 sn'de bir aynı işi yapıyor: imleç yaklaşınca ikonu yandaki yere taşısın, kesilince bıraksın. Peek kafası imleçten kaçtığı için canlı.

## B. Masaüstü pencere savaşı

**Katman:** `DesktopAds`, `_view`'in üstünde, `_corner`'ın altında. Böylece launcher'ı ve dükkânı örter, laf balonunu ve eli örtmez. Bu canvas'a `GraphicRaycaster` gerekir; `Swarm` canvas'ında yok, o yüzden bugün tıklanamaz.
**Yılan kalır, davranışı değişir:** iz bir kez dizilir ve durur; `_removing` döngüsü kalkar. Ucundaki pencere savaşın ilk penceresidir: X'lenince yılan uyanır, yeni pencereler izden kopup 0,28 sn'de öne fırlar. İz stoktur, her fırlayan pencere onu kısaltır.

| Konu | Kural |
|---|---|
| Başlangıç | Girişten 2,5 sn sonra 1 pencere. El ve baskı gösterisi varsa o bitince. Aynı anda tek gösteri |
| X'e basınca | 1. kapatmada 1, 2. ve 3.'de 2, sonrakilerde 3 yeni pencere. 0,07 sn arayla gelir |
| Kesince | Hız 2200 px/sn üstü (elin eşiği) ve pencere genişliğinin %60'ı geçilir. Yenisi gelmez, stoktan 1 düşer. Tek çizgi birden çok pencere keser |
| Öğretme | 5. X'ten sonra el bir pencereyi kesip gösterir, kazara. Yazılı ipucu yok |
| Stok (bölüm 1/2/3/4) | 14 / 18 / 22 / 26 pencere. Ölümden sonra her bölümde 7 |
| Aynı anda en çok | 7 / 9 / 10 / 12. Ölümden sonra 4. Hareket kapalıysa 4 |
| Nereye | 1.: merkezi imlecin 40–90 px yanı. 2.: son bakılan pencerenin üstü. 3.: en son pencereden (28, 28) px kayık. Ekrandan en çok %15 taşar, X hep içeride |
| Yanlış tık koruması | Yeni pencere ilk 0,25 sn tık almaz |
| Beklerse | 9 sn hareketsizlikte 1 pencere, bu yolla en çok 3 |
| Kaçan X | Her 5 pencereden biri. İki kez en çok 120 px **pencere** kaçar, üçüncüde pes eder. İlk 2 pencere ve hareket kapalıyken kaçmaz. İmlece dokunulmaz |
| Boy | 340×176 – 520×320 px. X en az 48 px |

**Eğri** (yalnız X ile, hesap): 1. bölümde açık pencere 1, 2, 3, 5, 7, 7, 7, 6 … 0. 14 kapatma; saniyede bir tıkla ~15 sn. 4. bölüm 26 kapatma, tepe 12. Ölümden sonra 7 kapatma, tepe 3. Keserek belirgin kısa. Yığılma ilk 5 tıkta hissedilir, sonra oyuncu kazanmaya başlar.

**Oyuna gir asla kilitlenmez**
1. Düğme alanına (636–1156 × 604–724) 24 px payla hiçbir pencere giremez; yerleştirici ve kaçış pencereyi dışarı iter. Yığının içinden yeşil düğme görünür, bu da şakanın parçası.
2. Enter her zaman oyunu başlatır; reklam klavye seçimini almaz.
3. Oynat'ın üstüne gelince 1,5 sn yeni pencere açılmaz. Basılınca reklamlar kendi yığınına çöker, giriş süresi uzamaz.
4. Launcher görev çubuğuna indiyse ve 6 sn hareket yoksa kendisi geri gelir.
5. Dükkânın üstünde en çok 2 pencere. Oyuncu bir şey alınca o ziyarette dükkâna yenisi gelmez.

**Taklit düğmeler:** gerçek X hep sağ üstte, hep çalışır. Yalan yalnız pencerenin **içinde**: iki düğme de "Evet" (ikisi de kapatır, 2 pencere açar); "Hayır" imleç gelince küçülür ama tıklanır; "Bir daha gösterme" işaretlenince aynısının ikizi gelir. Gerçek marka, şifre, para, telefon, indirme ya da "bilgisayarın bozuldu, bizi ara" taklidi yok; pencere hep oyunun içinde çizilir.

| Reklam türü | Davranışı | Eldeki görsel |
|---|---|---|
| Hata penceresi | Düz, en çok gelen | `trail_1..4` |
| "Yakınında 4 kafa var" | Oyunun kafaları; üstüne gelince sana döner | `Heads` |
| Sahte tarayıcı | 1 tehdit bulur: sen. Çubuk hep %99 | `uyari icon`, dolum kutusu |
| Memnuniyet anketi | Beş yıldızın beşi de aynı yıldız | düz kutu |
| İmleç mağazası | Oyuncunun imlecini ona satmaya çalışır | `Pointer` |
| Öldüren kafanın reklamı | Yalnız ölümden sonra, o kafa "müşteri yorumu" yazar | `KillerHead` |
| Hansette'nin fotoğrafı | Kapanmaz, küçülür; üçüncüde kapanır. Ziyarette 1 | `hansette_face` |

Sarı yalnız coin, kırmızı yalnız hasar (D013); reklamlar mavi, beyaz, yeşil ve mor kullanır. Görünüm art director ve concept onayından geçer.

**Bitiş: virüs pes eder.** Stok bitip son pencere kapanınca 0,4 sn sessizlik, sonra kapatılan bütün pencereler Solitaire zaferi gibi ekrandan zıplayıp düşer (`DesktopSwarm` hareketi, ama bu kez **oyuncunun** zaferi; 2,5 sn, tıklamayı kesmez). Ardından bir itiraf lafı ve o ziyaret boyunca temiz, sessiz masaüstü.
**Ödül:** Geri Dönüşüm Kutusu'na o ziyaretin ödül reklamı düşer. 5 ayrı bitiş, oturumda her biri bir kez: Solitaire · kendi penceresini yanlışlıkla kapatır · "Hepsini kapat?" diye sana sorar · görev çubuğunu üstüne düşürür · istifa mektubu. MVP'de yalnız ilki. Coin yok (açık soru 1).

**Her ziyaret farklı:** açılış (ilk türün kimden ve nereden geldiği), tür sırası ve bitiş ayrı torbalardan çekilir; son iki açılış tekrar etmez. **Ölüm sonrası sıkmasın:** ilk pencere 4 sn'de gelir, çağrılmadan ikincisi gelmez. Art arda 3 ölümde virüs susar, yalnız X'e basılırsa oynar.

## C. Arena reklamı
Masaüstünün tersi: **orada kapatmak çoğaltır, burada ihmal çoğaltır.** Savaşta oyuncu cezayı oyunu oynadığı için yememeli.

| Konu | Kural |
|---|---|
| Ne zaman | Dalga yaşı ≥ 2,5 sn, mermi ≤ 40, can > 25, kısa ya da uzun olay yok, son hasardan ≥ 2 sn. Başlangıç, bekçi ve kart odasında yok |
| Sıklık | Oda başına 1 / 2 / 3 / 3, dalga başına 1, arada ≥ 12 sn |
| Nerede | İmleçten ≥ 2,5, düşmandan ≥ 1,5 birim uzakta. 0,6 sn boş çerçeve, sonra pencere. 2,4×1,5 – 3,4×2,1 birim |
| Neyi örter | Yalnız zemini. Çizim sırası: zemin < reklam < tehlike uyarısı < düşman < mermi < imleç |
| Zarar | Hasar, çarpışma, yavaşlatma yok; keskinliği almaz. İçinden geçilir |
| Kapatma | Bir hızlı kesik (`Cutting`), neresinden olursa. Düşmanı kesen çizgi reklamı da keser |
| İhmal | 6 sn'de bir kopya, zincir en çok 3. Oda temizlenince hepsi kendiliğinden kapanır |
| Bedeli | Yalnız dikkat. İlk sürümde coin bile saklamaz |

**D009:** çelişki yok; reklamın içinde oynanan ya da canlı görüntü olmaz, yalnız durağan resim. Ama D015'in geçici izin listesinde "reklam penceresi" yok; eklenmesi gerekir.
**Karışıklık riski:** oyuncu testinde engel penceresiyle kapatılan pencere karışmıştı. Ayrım: **X'i olan kesilir, X'i olmayan engeldir.** `block_frame` çiziminde X varsa kaldırılmalı.

## D. Dırdır tetikleyicileri

| Davranış | Tetik | Yer |
|---|---|---|
| X'e basmak | 1., 3. ve 7. kapatma | Masaüstü |
| Kesmeyi keşfetmek | İlk kesilen reklam; tek çizgide ≥ 3 | Masaüstü |
| Lafı kapatmak | Balonun X'i: iki kez geri gelir, üçüncüde susar | Masaüstü |
| Beklemek | 9 sn hareketsiz (masaüstü); mevcut `idle` (savaş) | İkisi |
| Oynat'ta oyalanmak | Üstünde 2 sn, basmadan çekilmek | Masaüstü |
| Cimrilik | En ucuz yükseltmeye parası var, almadan Oynat'a gelir. Ziyarette 1 | Masaüstü |
| Harcamak | Alışveriş | Masaüstü |
| Iskalamak | 4 sn'de ≥ 5 hızlı çizgi, vuruş 0 | Savaş |
| Hasar almak | 6 sn'de 2 hasar; mevcut `low` | Savaş |
| Aynı kafaya ölmek | `Blame` 2 ve 4 olunca | Ölüm sonrası |
| Hızlı ölmek | Odaya girdikten ≤ 8 sn sonra | Ölüm sonrası |
| Hasarsız oda | Oda hasarsız biter: keyfi kaçar | Savaş sonu |
| Duraklatmak | Açılış, sonra 20 sn. Aynı koşuda 3. duraklatma ayrı | Duraklatma |
| Olayı bozmak | Çubuğu ya da kulpu kesmek | Uzun olay |
| Kartı reddetmek | Mevcut `no` | Kart |

**Sıklık:** masaüstünde laf bitince ≥ 4 sn, savaşta mevcut ≥ 8 sn. Bir tetik 40 sn'de bir; her tetikte ≥ 4 satır, torbadan, aynı oturumda tekrar en son. Öncelik: patron > ölüm > hasar > davranış > bekleme. Sıra tutulmaz: konuşamayan laf düşer.
**Susma:** masaüstünün ilk 1 sn'si, kart metni okunurken, patron uyarısında, mermi > 60'ken, temiz odanın ilk 3 sn'sinde. Balon 3 kez kapatılınca 60 sn susar. Sarsıntı ayarı lafı kesmez; ayrı bir "Hansette'nin lafları: çok / az" ayarı açık soru.
**Hedefi:** oyuncunun oynayışı ve masaüstü. Beden, kimlik, aile, gerçek hayat ve cihaz bilgisi hedef olmaz.

## E. Bu gece, etki sırasıyla

| # | İş | Bitti sayılır |
|---|---|---|
| 1 **MVP** | `DesktopAds`: öne gelen pencere, çalışan X, çoğalma, stok, üst sınır, Oynat koruması. 3 tür: hata, kafalar, tarayıcı | Kayıtta 14 kapatmada masaüstü boşalıyor; hiçbir karede Oynat örtülmüyor; Enter çalışıyor |
| 2 **MVP** | Yılanın döngüsü kalkar, ucu ilk pencere olur, stok izden azalır | 60 sn dokunulmayan masaüstünde aynı hareket iki kez oynamıyor |
| 3 | Masaüstünde kesmek + Solitaire bitişi + sessiz masaüstü | Tek çizgide 3 pencere gidiyor, yenisi gelmiyor |
| 4 | Masaüstü lafları: X, bekleme, cimrilik, balon kapatma | 2 dk'da en az 6 farklı laf, tekrar yok, ≥ 4 sn ara |
| 5 | Arena reklamı (§C) | Bot koşusunda hasar farkı yok; uyarıların üstünü örtmüyor |
| 6 | Iskalama, duraklatma ve hasarsız oda lafı | Her biri kayıtta bir kez |

Sayılar `VirusTuning`'e: `AdStock {14,18,22,26}`, `AdStockAfterLoss 7`, `AdMax {7,9,10,12}`, `AdSpawn {1,2,2,3}`, `AdFirst 2.5`, `AdFirstAfterLoss 4`, `AdIdle 9`, `AdCutSpeed 2200`, `ArenaAds {1,2,3,3}`, `ArenaAdGap 12`, `ArenaAdCopy 6`, `NagGapDesktop 4`.

## AÇIK SORULAR
1. **Savaşı kazanınca coin?** (a) Hayır, şaka ve temiz masaüstü (Önerilen): ekonomi değişmez, dükkândan önce zorunlu işe dönüşmez. (b) Ziyarette bir kez 25 coin. (c) Açık bırak.
2. **Arena reklamı D015 listesine eklensin mi?** (a) Evet, hasarsız (Önerilen). (b) Reklam yalnız masaüstünde kalsın. (c) Açık bırak.
3. **Laf sıklığı ayarı?** (a) Duraklatmaya "çok / az" (Önerilen). (b) Ayar yok, yalnız balonu kapatmak susturur. (c) Açık bırak.
