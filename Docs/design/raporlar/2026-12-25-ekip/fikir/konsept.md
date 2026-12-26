# Konsept raporu

Baktıklarım: Ada'nın sözleri, 32 madde, STYLE.md, tam ekran kareler, `PatternEnemy`, `BossEnemy`, `Bullets`, `RangedEnemyManager`, `RoomLayout`, `ArenaAds`. Ölçü: 1 birim = 108 px. Siluet denemesi: `C:/Users/vyxnyv/AppData/Local/Temp/claude/s/022962577802/scratchpad/kons/sil.png` (kaba şekiller, final çizim değil).

## A. Üç derin neden
1. **Nesne ne olduğunu söylemiyor.** Beş farklı düşman aynı kırmızı topu atıyor; saldırının kimden geldiği belli değil.
2. **Aynı görünen şey farklı davranıyor.** Pencere bir yerde kırılıyor, bir yerde kesiği köreltiyor, bir yerde yalnız duruyor.
3. **Hansette bir şey yapmıyor, yalnız adı yazıyor.** Dev el, etiket ve bildirim onun varlığını duyuruyor ama sonucunu göstermiyor.

## B. Maddeler

### 20. Saldırılar
Kodda Ada'nın şikâyetinin nedeni var: fırlatıcının başında büyüyen nesne atış anında siliniyor, yerine başka bir top çıkıyor. **Büyüyen nesnenin kendisi uçmalı.**

| Atan | Attığı | Neden o | Hareket |
|---|---|---|---|
| Fırlatıcı kafa | **X**: kapat düğmesi | Sen pencereyi kapatırsın, o seni | 0,12 sn'de bir 90° döner |
| Pop-up (kelebek) | **Konuşma balonu**, boş | Mesaj yağdırıyor | 12'li halka, kuyruk geride |
| Göz / webcam | **Oynat üçgeni** | Kamera, video | 3'lü yelpaze, ucu gittiği yönde |
| Kapı / kaydırma çubuğu | **Çubuğun kendisi** | Aşağıda | Yekpare duvar |
| Çöp kutusu | Mayın aynı; patlayınca 8 **bayrak** | Mayın Tarlası | Dışa uçar |
| Asma kilit | **Yıldız** `*` | Gizli şifre karakteri | İkili sarmal |
| Kartların ek mermileri | X | Yeni şekil öğretmeyelim | |

- **Kaydırma çubuğu:** 78 px'lik parçalar bitişik dizilir, boşluğun iki ucuna ▲ ve ▼ düğmesi gelir. Boşluk eksik tutamak gibi okunur, oyuncu oradan geçer. Çarpma alanı da kapsül olmalı; bugünkü yuvarlaklar kalırsa dolu görünen yerden geçilir.
- **Mayından rakam çıkmasın.** 18. maddedeki hasar sayılarıyla karışır.

**Patronlar**
- **Hata:** halkalarda X; büyük mermi yerine 72x56 px minik hata penceresi. Hata, hata doğurur.
- **Gölge:** kırmızı imleç oku, ucu gittiği yönde. Senin savuruşunu senin şeklinle geri yollar.
- **Güvenlik Duvarı:** 64x32 px tuğla. Düşen tuğlalar zaten var; artık onları atar.
- **Hansette:** kendi şekli yok. Halka X, yelpaze üçgen, duvar çubuk, sarmal yıldız. Son dövüş öğrendiklerinin sınavı olur, yeni çizim istemez.

**Ortak kural:** 40 px gövde, #EE222B düz dolgu, 3 px siyah mürekkep, 2 px beyaz kenar. Hasar çapı bugünkü 24 px kalır, zorluk değişmez. Bir saldırıda tek şekil.
**Deneme:** 40 px'te sekiz şekil (top dahil) dört zeminde de seçiliyor. Kare X, siluet olarak topa en yakını (%81 örtüşme); onu beyaz çarpı ve dönüş ayırır. Çarpı en az 5 px kalın olmalı.

### 15. Farenin geçemediği duvar
- a) Donmuş pencere. Pop-up ile karışır.
- **b) Monitör çerçevesi. Oyum bu.** Fareyi gerçekte durduran tek şey ekranın kenarıdır.

Bej plastik (#D8D0B8), siyah mürekkep, altta 22 px koyu yan yüz (#A79F88), köşede küçük yeşil güç ışığı. Kalınlık en az 80 px, boy en çok 300 px, aralarında en az 130 px geçit. Tek 9 dilim çizim yeter. Yalnız düz çubuk; L ya da U yok, kılıç cebe sıkışmasın. Mermi de geçemez.

**El ile kılıç ayrılınca:**
1. Kılıç yüzeyde kalır, yüzey boyunca kayar, ele doğru en çok 14° yatar. Değdiği an kısa tık ve üç bej kırıntı.
2. El 24 px'ten fazla uzaklaşınca elin yerinde Windows'un **yasak imleci** (28 px, siyah halka ve çizgi) çıkar. Hasar almaz, kesmez.
3. Araları açılınca kılıç 0,08 sn'de ele döner. Bu dönüş **kesmez ve hasar almaz**; yoksa duvar bedava saldırı düğmesi olur.

Bugünkü "pencere kesiği köreltir" kuralı ve gri imleç silinir. Pencere bloklarının hepsi çerçeve olur. Klasörler kırılabilir kalır.

### 13, 14, 7. Pop-up duvar
Beyaz pencere = kırılır. Bej plastik = kırılmaz. Oyuncunun öğreneceği tek ayrım bu.
- Yaklaşık 300x240 px, en önde, HUD'un altında. Kılıç ve mermi geçemez: hem engel hem siper.
- **Üç düğme = üç can.** Her kesik başlık çubuğundan birini düşürür: küçült, büyüt, en son X. Sayaç yazmaya gerek kalmaz. Düğmeler oyunda 30 px.
- X düşünce pencere kesik çizgisinden ikiye ayrılır, "+15 coin" çıkar.
- Kendiliğinden gitmez. Oda bitince de durur; kapıya 220 px'ten yakın açılmaz. Aynı anda en çok 2.
- Çıkarken 0,5 sn yalnız çerçevesi görünür. İmlecin üstünde açılmaz.

### 8, 9. Hansette'nin varlığı
- a) Dev el yerine küçük imleç ve sürekli isim etiketi. Yine ortak belge imleci gibi durur.
- **b) Seçim kutusu + dosya ipucu. Oyum bu.** Ada'nın sevdiği kutu çizme, onun bedeni olur.

Sahne: noktalı seçim kutusu açılır (0,4 sn), bir simgeyi içine alır, simge mavileşir ve kayar. Köşedeki imleci oyuncununkiyle aynı boyda (yaklaşık 48 px), siyah mürekkepli, yeşil çizgili; düşman uzuvlarındaki çizgi. Yalnız iş yaparken görünür, sonra gider.

İsim etiketi yok. İmleç bir şeyin üstünde durunca sarı Windows ipucu (#FFFFE1, 1 px siyah kenar, düz yazı) çıkar:

> Tür: JPEG resmi
> Sahibi: Hansette

Üstünde durduğu şeye göre yalnız ilk satır değişir. Oyuncu kendi simgesinin üstünde durursa "Sahibi: Sen" görür; Hansette dokunduysa adı değişmiştir. Etiket böylece ne kaybettiğini anlatır.

### 19. Can veren şey: YAMA
Yazılım yaması ile yara bandı aynı nesne; "patch" İngilizcede de iki anlamlı.
- a) Kalp. Kırmızı, "kırmızıdan kaç" kuralıyla çelişir. **b) Yama. Oyum bu.**
- 64x26 px, 35° eğik, yeşil kumaş (#46BE6E), iki uçta krem dikiş. Yerde durur, dönmez, beyaz kenarı yoktur. Saldırılar ise hep uçar. Renk görmeyen de hareketten ve şekilden ayırır.
- Üstünden geçince: zemindeki bozuk karolar kapanır, "+15 can" çıkar, can çubuğunun dolan yeri 0,6 sn dikişli görünür.
- Kaynak: can 60'ın altındayken odanın son düşmanı bırakır, iki odada bir. Patron kapısından önce bir tane garanti. Sayılar oynayarak ayarlanır.
- Geri Dönüşüm kartındaki buruşuk kâğıt aynı kalır, "+2 can" yazar.

### 23. Lanet kartı
Kaynak: Hades'in Chaos kartları laneti ve ödülü iki ayrı parça olarak yazar ([game8](https://game8.co/games/Hades-2/archives/453813)). Slay the Spire'da lanetin kendi kart zemini var ([wiki](https://slaythespire.wiki.gg/wiki/Decay)). Ders: lanet dipnot değil, kartın yarısı.

**Nesne: Solitaire'in iki başlı kartı.** Üst yarı senin, alt yarı onun.
- 300x440 px, üç kart, arada 48 px. Pencere çerçevesi ve başlık çubuğu yok.
- Üst yarı krem: 130 px simge, ad 30 px, tek satır 22 px.
- Ortada çapraz yırtık.
- Alt yarı koyu mor (#2A1038), yeşil çizgili kenar. Hansette'nin portresi iskambildeki gibi **baş aşağı**. Yazı düz durur, 22 px, açık renk.
- **Lanet resimle anlatılır:** güçlenen düşman ve attığı şey. Pano kartında fırlatıcı kafa ve iki X; okumadan anlaşılır.
- Üstüne gelince kart 12 px kalkar. Seçince alt yarı yırtılır, HUD'daki lanet sırasına uçar ve orada 32 px simge olarak kalır.

| Kart | Sen | Hansette |
|---|---|---|
| Kopyala | İlk kesik iki kez vurur | Avcılar iki kez atılır |
| Karantina | Kestiğin yavaşlar | Odada ateş gezer |
| Geri Al | İlk darbeyi siler | Silinen darbe patlar |
| Çatalla | Kesik yandakine sıçrar | İlk ölen ikiye bölünür |
| Sürükle | Uzun savuruş 2 kat | Mermiler hızlanır |
| Pano | Sıyrılan mermi senin | Fırlatıcılar çift atar |
| Birleştir | İki blok çevrende keser | Bir düşman kalkanlı gelir |
| Otomatik Kayıt | 4 saniyede bir 3 kat | 8 saniyede bir 5 mermi |
| Değişiklikleri İzle | Arkandaki iz keser | İzine mayın düşer |
| Geri Dönüşüm | Çöp topla, can al | Kalan çöp mermi olur |
| Sıkıştır | Ölen patlar | Patlama mermi saçar |

Üstte tek satır: "Üstü senin, altı Hansette'nin." Atla düğmesi: "Kart alma".

### 21, 22
Çerçeve, pop-up, klasör ve yama, Ada'nın kafalarıyla aynı yer gölgesini ve aynı bölüm efektini alır. Oyuncu imlecinde kalın beyaz kenar yerine 3 px siyah mürekkep, altında yer gölgesi; koyu zeminde yalnız 1 px açık çizgi.

## C. Yeni fikirler
1. **Geri dönen X** (küçük): fırlatıcı atmadan başındaki X'i kesersen X ona düşer.
2. **Patronun üç düğmesi** (küçük): Hata patronu her form değişiminde bir başlık düğmesi kaybeder. Pop-up kuralı patronda da geçer.
3. **Çerçeve bölümle yaşlanır** (küçük): yeşil ışık, sarı ışık, çatlak plastik, 4. bölümde ışık sönük.
4. **Kapanan kart** (orta): oyun bitince aldığın kartlar Solitaire gibi sekerek dökülür.

## D. Silinecekler
Kırmızı top. Kamyon. Dev el ve isim etiketi. Kesiği körelten pencere ve gri imleç. Kart pencerelerinin başlık çubukları. "Hansette de alır:" satırı. Kendi kendine kopyalanan arena reklamı.

## E. Yayını durduracağım tek şey
**Dolu görünen her şey dolu olmalı.** Duvar, pop-up ya da kaydırma çubuğu bir kez bile içinden geçirirse Ada yine "kırabiliyor muyum, karar ver" der. Ölçüt: hızlı savuruşla 50 denemede sıfır geçiş.
