# OY PUSULASI: İmlecin Laneti, Ada'nın oyun testi

11 rapor okundu (`../fikir/*.md`). Aşağıda önce herkesin birleştiği noktalar, sonra ayrıştığınız sorular var.
**Ölçüt:** senin fikrin olması değil, Ada'nın kendi sözlerini (Docs/production/jobs/2026-12-25-oyun-testi-ada-sozleri.md) en iyi karşılayan seçenek. Başka birinin seçeneği daha iyiyse ona oy ver. Hepsi tek turda yapılacak: yapımı küçük, etkisi büyük olan değerlidir.

## A. Uzlaşılanlar (itirazın varsa yaz: `İTİRAZ K<no>: neden`)
- K1 Ekibin eski Mindows açılışı geri gelir, oyun açılışında bir kez, tıkla geçilir, ~3 sn. Play hep başlangıç sahnesinden başlar.
- K2 Açılışta yalnız Sıraç'ın sohbeti açık. İlk saniyeler sakin; ilk pencere oyuncu masaüstünü gördükten sonra gelir.
- K3 Masaüstünde imleç düz oktur, hiçbir şeyi kırmaz; pencereler yalnız düğmeyle kapanır. "Oyuna gir"de ok kılıca döner. Ok tıklar, kılıç keser.
- K4 Pencereler kendiliğinden gitmez, yazısı kendi değişmez. Aynı anda en çok 3/4/5/6 (bölüme göre). Kapatınca cevap ~0,45 sn sonra.
- K5 Kamyon iki yerden de silinir. "Son görülen", Hansette'nin dev eli ve sabit isim etiketi silinir.
- K6 Oyundaki pencere en önde, opak, gerçek duvar; kesikle kırılır; ödülü üstünde yazar. Oda bitince kaybolmaz: duvarlığı biter, ilk kesikte öder. Donmuş/körelten pencere ve gri kılıç silinir.
- K7 Kılıç duvarda durup kayar, el serbest; bütün yol sınanır (sıfır geçiş); hasar yalnız kılıçta; L/U şekil yok, kapı önü boş.
- K8 Hasar: ses + "−sayı" + kılıçta tepki aynı karede. Hasar sesi başka hiçbir yerde çalmaz (Thud/Tick/Pop düzelir).
- K9 Fırlatıcının başında büyüyen X'in kendisi uçar; toplar gider. Atışlar kırmızı UI parçaları, çarpışma yarıçapı aynı.
- K10 Kart: güç + LANET, eşit ağırlık, yarım başına en çok 5 kelime; "Hansette de alır", yüz, yüzde, uzun metin gider. Ayrıntı duraklatmada. Lanet ilk çalıştığı yerde adını yazar.
- K11 Sahte kalın yazı düzelir (`<b>` üstüne Bold yok, boldSpacing 0); gövde Regular, başlık Bold; simge adlarının hapı gider; XP renkleri.
- K12 Bizim çizimler Ada'nın kafalarındaki bozulmayı ve yer gölgesini alır; kırmızılar, coin, imleç, yazı temiz kalır.
- K13 Masaüstü Ada'nın kendi ds_ görselleriyle, 108 px kareler hâlinde bozulur; ulaşılan en ileri bölüme göre; zaferden sonra temizlenir. Pencere içi yazılar temiz.
- K14 `nag.*` silinir. Söz ancak oyuncunun yaptığı bir şeye bağlıysa çıkar.
- K15 Üst satır ilk odadan sonra yalnız "3 düşman kaldı". Alt çubukta parçaların adı yazar.
- K16 Kurulum çubuğu asla sessiz kaybolmaz; her sonu yazıyla ve parayla biter.
- K17 Tutorial.txt şakasız ve hep doğru; menüler gerçekten çalışır; kutu açılır.
- K18 Dört küçük patron sahnesi gerçek bölümü açar, yalnız patron odasını kurar, güç yüksek, kayıt yazmaz.

## B. Sorular (her biri için TEK harf)
1. **Geçilmez duvarın malzemesi:** a) bej monitör çerçevesi · b) Ada'nın kendi çiti (bölümle bozulur) · c) düğmesiz Windows penceresi
2. **El kılıçtan ayrılınca elin yerinde:** a) küçük düz beyaz Windows oku · b) yasak imleci · c) artı + noktalı seçim çizgisi · d) içi boş ok + ince ip
3. **Kılıç ele dönerken:** a) ne keser ne hasar alır · b) keser, hasar almaz
4. **Oyundaki pencerenin kalan kesiği nasıl okunur:** a) başlıktaki üç düğme tek tek düşer (_ □ X) · b) düğmede sayaç "Kapat (3)" · c) üç dilimli kurulum çubuğu
5. **Pencerenin ödülü:** a) sabit "+15 coin" · b) can azsa kalpli gelir (+can), değilse coin · c) X'i kes +2 / Tamam'ı kes espri sürer, +4, +8, kalp
6. **Pencere uzun süre bırakılırsa:** a) yalnız durur · b) 8 sn'de bir "+0" kopyası çıkar, en çok 3
7. **Hasarın ana imzası (K8'e ek, TEK):** a) can çubuğunun yeşil blokları kılıçtan dökülür + vuran şey kırmızı çizgili kalır · b) oda 0,12 sn griye döner, yalnız kılıç ve vuran renkli · c) kılıç kırmızı kenar giyer, altında mini can çubuğu, müzik susar · d) kılıç ikiye kırılıp birleşir
8. **Kesikte düşmana verilen hasar sayısı:** a) yazar (tek sayıda toplanır) · b) yazmaz, yalnız ölümde "+coin"
9. **Can nereden gelir:** a) can azken odanın son düşmanı yerde can bırakır · b) kalp ucu görünen klasör · c) kalpli pencere · d) odada bir düşman can taşır
10. **Canın görünüşü:** a) Ada'nın kalbi · b) yeşil yama (yara bandı) · c) can çubuğunun yeşil blokları
11. **Kartın biçimi:** a) tek pencere, üstü beyaz altı mor, arada yırtık · b) güç penceresi + üstüne açılan X'siz mor pencere · c) iki ayrı kart, zımbalı · d) çerçevesiz, iki başlı iskambil kartı
12. **Alt çubuktaki virüs yüzdesi:** a) silinsin (hiçbir şeyi etkilemiyor) · b) "BULAŞMA %32" olsun
13. **Hansette'nin imlecinin görünüşü (oyuncuyla aynı boy):** a) sıradan ok, içi yeşil karpuz çizgili · b) siyah dolgu, beyaz kenar (ters renk)
14. **Hansette'nin imleci işine göre Windows imleç takımından biçim değiştirsin (kum saati, artı, dört yönlü ok):** a) evet · b) hayır
15. **Sarı ipucu kutusu ne yazar:** a) yaptığı işi "Taşınıyor: IMG_0022.jpg" · b) nesnenin sahibini "Sahibi: Hansette" · c) iş yaparken a, üstünde durunca b
16. **Hansette'nin sesi:** a) az söz, çok iş (hikâye) · b) misafir, 25 olaya 25 söz (metin) · c) davranış a'dan, söz b'den; dövüşte oda başına en çok 1
17. **Açılış olayı:** a) yalnız Mindows, sonra Sıraç · b) a + yükleme çubuğundaki mor kutu yerinde kalır, fotoğrafa gidip kilit olur · c) a + fotoğraftaki gölge yaklaşır, sonra kilit
18. **Çizimlere bozulma nasıl:** a) shader + maske (can azaldıkça da bozulur) · b) PNG'leri betikle pişirmek (_s2/_s3/_s4)
19. **Oyuncunun imleci:** a) 8 kopya silinir, mipmap, sert gölge; başka kenar yok · b) 2,5 px koyu + 1,5 px beyaz ince kenar
20. **Atış şekilleri:** a) X, kaydırma oku, parola yıldızı, ünlemli üçgen, yuvarlak hata · b) X, konuşma balonu, oynat üçgeni, yıldız, bayrak + kaydırma çubuğunun kendisi
21. **Oda bitince kamyonun yerine:** a) son kesikten çim dalgası kapılara yürür ve açar · b) hiçbir şey
22. **Klasörler:** a) odalarda kalır, 3. vuruşta açılıp "+5" verir · b) yalnız dosya odasında
23. **Kurulum çubuğunun parası:** a) kesersen +40, düşman biterse yarısı · b) "boş kısmı senin", canlı artan sayı
24. **Geri dönüşüm kutusunun içi:** a) son kapattığın 5 pencere, geri yüklenir · b) kaybettiğin kartlar · c) 7 komik dosya · d) Hansette'nin sakladıkları, bölümle artar
25. **Kart almamak +20 can versin mi (Ada'ya ayrıca sorulacak):** a) evet · b) hayır

## C. Yeni fikirler: bu tura girecek EN ÇOK 3 tanesini seç
N1 ölüm penceresi seni neyin bitirdiğini yazar · N2 zaferde "Virüs silindi" > "çıktı" düzeltilir · N3 "Hansette yazıyor..." yazar, bazen göndermez · N4 ekran koruyucu: kestiğin kafalar seker · N5 fırlatıcının başındaki X'i kesersen ona düşer · N6 sapan: gerilen kılıç köşeden kurtulunca 2 kat vurur · N7 atılan düşman pencereye çakılır, sersemler · N8 pencere gerçekten son kesik çizginden ikiye ayrılır · N9 açılış sesi bölümle kalınlaşır · N10 dama yamaları kılıçta: can kılıçtan okunur · N11 dosya adını Hansette harf harf değiştirir · N12 düşmanın attığı X pencereyi kapatır · N13 ölünce Hansette suçluyu kutuya alır

## D. Oy dosyan: `oy/<rapor adın>.txt`, tam bu biçimde
```
1=b
...
25=a
YENI=N1,N8,N5
ITIRAZ K4: tek cümle
GEREKCE 11: tek cümle (yalnız güçlü hissettiğin en çok 5 soru)
```
