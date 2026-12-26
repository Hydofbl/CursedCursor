# Düşmanlar ve patronlar: kendi tasarımı, hâlleri, saldırı stili (26 Aralık 2026)

İstek: `2026-12-26-tur2-ada-sozleri.md`, "Ek istek". Ada patronlardaki süreci beğendi; aynısı saldıran her varlığa ve diğer patronlara uygulanacak.
Durum: bitti. Oyunda açık olanlar avcı, fırlatan, kilit ve patron numaraları; gerisi süzmede kapatıldı (`2026-12-26-suzme.md`).

## Bugün oyunda (koddan, `MeleeEnemyManager`, `RangedEnemyManager`, `PatternEnemy`, `BossEnemy`)
| Varlık | Bölüm | Görünüş | Bugünkü saldırı | Dayanıklı hâli |
|---|---|---|---|---|
| Avcı (H) | 1–4 | arkadaş kafası | çizgi gösterir, atılır; gölge kartıyla geri de döner | karpuz kabuğu, 1–2 kesik |
| Fırlatan (T) | 1–4 | arkadaş kafası | çarpıyı başının üstünde büyütür, atar; çarpı atılmadan kesilirse kendi üstüne düşer | karpuz kabuğu |
| Reklam (S) | 1–4 | kafa + açılır pencereler | 12 mermilik halka | küçülür, düğme olur, geri açılır |
| Göz / kamera (E) | 2–4 | kafa + kamera | nişan çizgisi, 3 kez üçlü yelpaze | yok |
| Kaydırma çubuğu (G) | 2–4 | kafa + çubuk | boşluklu mermi duvarı | yok |
| Çöp kutusu (M) | 3–4 | kafa + kutu | 3 mayın | ölen ilk düşmanı yutar, geri verir |
| Kilit (L) | 4 | kafa + asma kilit | 2 kollu sarmal, yalnız açıkken kesilir | 3 sürgü |
| Patron 1 Hata | 1 | hata pencereleri | halkalar, yelpaze, Hang, sahte pencereler | 3 evre |
| Patron 2 Gölge | 2 | bıçak imleç | oyuncunun hamlesini tekrarlar, halka, iz sürer | 3 evre: bütün, ikiye bölünmüş, ince bıçak |
| Patron 3 Muhafız | 3 | karpuz zırhlı antivirüs | duvarlar, tarama, karantina, koşu | 3 evre |
| Patron 4 Hansette | 4 | Hansette | halka, yelpaze, duvar, karantina, hamle tekrarı, sarmal | 3 evre, çevresinde pencereler |

## Sınırlar
- Yüzler kesilmez, bozulmaz, örtülmez. Çizimler elle çizilmiş sticker dili: siyah çizgi, düz renk, parlama yok. Piksel değil. Windows XP nesneleri.
- Beyaz = geliyor, kırmızı = yalnız can yakan, mor = Hansette. Saniyede 3'ten hızlı yanıp sönme yok. Azaltılmış harekette de okunur.
- Ada'nın sevdikleri kalır: küçülen reklam, sahte pencereler, bölünen küçük düşmanlar, seçim kutusu.
- Yeni çizim yalnız var olan çizimlerin parçalarından ya da düz çizgi/şekil olarak yapılabilir.

## Adaylar (konsept, his, oyun tasarımı ve hikâye önerilerinin birleşimi)
Ortak: ikinci hâl can %50 altında başlar. Aynı odada aynı anda tek özel kural çalışır. Beyaz uyarı, kırmızı vuruş. Her şaka koşuda bir kez.

| Varlık | A | B |
|---|---|---|
| Avcı | **Koçbaşı:** 3 Hz takılan sürükleme gibi yürür. İkinci hâlde uzun atılır; klasöre ya da duvara toslarsa 1,4 sn sersemler, 2 kat hasar alır. Kabuk alnına kayar | **Çift tık:** ikinci hâlde 0,35 sn yeni çizgiyle bir daha atılır, sonra 1,2 sn açık kalır. Kabuk iki boynuz olur |
| Fırlatan | **Bumerang çarpı:** çarpı 0,4 sn durur, noktalı yoldan geri döner; dönerken kesersen senin mermin olur. Kabuk sapan çatalı olur | **Hedef kapat:** yere 1,2 birimlik beyaz çarpı, 1 sn sonra kırmızı |
| Reklam | **Pencere kalkan:** tek kanat büyür, sana döner (120 derece); yandan ya da arkadan kesilir. Halka atarken iner. Küçülme kalır | **Dört kanat:** çift halka |
| Kamera | **Kayıt konisi:** görüntüsü 8 kareyle takılır, kamera başın üstüne çıkar, 60 derecelik beyaz koni süpürür. Konide 0,8 sn kalırsan en yakın düşman hemen hazırlanır | **Fotoğraf karesi:** seni izleyen kare kilitlenir, içi kırmızı kapanır |
| Kaydırma çubuğu | **Sayfayı kaydır:** beyaz ok, sonra mermiler ve düşmanlar 2 birim kayar, imleç kaymaz. Çubuk ortadan kırılır | **Kayan boşluk:** duvarın boşluğu tutamakla birlikte kayar |
| Çöp kutusu | **Emme:** yana devrilir, ağzını açar, mermileri yutar. Doluyken kesersen patlar; kesmezsen tek büyük, yavaş top atar | **Kapak fırlatma:** kapak gidip döner, o arada 2 kat hasar alır |
| Kilit | **Zincir:** bir düşmana zincir takar, o düşman kesilemez; zincir tek kesikle kopar ya da 5 sn'de düşer. Halka kanca gibi yana açılır | **Dört kollu sarmal:** anahtar çark olur |
| Patron 1 | **Yanıt vermiyor:** X düğmesi kopar, odada 4 sn gezer; X'i kesersen halkalar biter, patron 1,5 sn açık kalır | — |
| Patron 2 | **Geri al:** halka açılır, 0,6 sn beyaz durur, aynı yoldan geri döner | — |
| Patron 4 | **Kopyala / Yapıştır:** çevrende kesikli kutu, sonra aynı kutu üç yere yapışır | — |

## Hasar tepkisi (Ada'nın 2. ek isteği)
Vurulan düşman %16 (patron %7) büyüyüp geri oturur, çevresinde 0,2 (patron 0,3) birimlik beyaz çerçeve 0,3 sn'de açılıp kapanır, ayakta kalan küçük düşmanın altında 1,6 sn can çubuğu görünür, patronda 0,05 sn duraklama ve daha tok ses var.

## Oylama sonucu
Bütün düşmanlarda A (Avcı 6-1, Kamera 6-1, Kaydırma çubuğu 6-1, diğerleri 7-0). Patron 1, 2 ve 4 fikirleri: evet.
Denge (oyun tasarımcısı): LevelHealth 46/62/80/104 · can payları S 1,3 · E 1,2 · G 1,4 · M 1,3 · L 1,8 · geri açılan reklam %45 · avcının beklemesi en az 0,5 sn · düşen çarpı fırlatanın en yüksek canının %60'ı.
