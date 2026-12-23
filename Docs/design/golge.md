# Cursed Cursor · Fotoğraftaki gölge

23 Aralık 2026 · D009 onaylandı · [İlk uygulama](../production/jobs/J-261223-golge.md)

**Kullanıcının düzeltmesi.** Haritadaki odalar ve kapılar iç içe pencere kullanmaz. Avcı, çift saldırı çizgisi ve dosya işareti bölümdeki değişimi gösterir. Pencere tekrarları yalnızca masaüstü sahnelerinde kullanılabilir. Aşağıdaki uzman yorumları ilk fikirlerin kaydıdır. Uygulamada bu düzeltme geçerlidir.

[Dört karelik konsept panosu](golge.html) · [Mevcut oyun tasarımı](av-ve-kacis.md) · [Geçerli kararlar](../production/DECISIONS.md)

## Ekranda ne görürüm?

Oyun başlarken fotoğraftaki kişinin omzunun arkasında siyah bir şey var. İlk kilidi açıp döndüğümde omuz boş. Sıraç bana aynı fotoğrafı yollamış. Yanındaki küçücük çevrimiçi simgesinde o siyah şekil duruyor. Çayıra geri girince bir düşmanın arkasından uzanıp az önce yaptığım hareketi tekrarlıyor. **Kopyala'yı ben seçtim. O da öğrendi.**

Bugünkü masaüstünde yeşil tepe, sohbet ve fotoğraf birbirine ait görünüyor. Odada bu bağ kopuyor. İleride çiçekler, zemin ve karikatür yüzler birlikte parazite gömülüyor. Finalde tepenin yerini kırmızı bir açıklama alıyor. Fotoğrafı, çayırı, yüzleri, görev çubuğunu ve kapı işaretlerini tutalım. Değişimi önceden bildiğimiz bir nesne üzerinde gösterelim.

## Dört an

| An | Kadraj ve hareket | Oyunla bağı |
| --- | --- | --- |
| 1 · Fotoğraf | Parlak gökyüzü, eski fotoğraf görüntüleyicisi, birkaç kişisel kısayol. Kişinin arkasında çentikli bir gölge. İmleç kıpırdadığında çerçeve sabit kalır. | İlk çayırın kenarında fotoğraftaki kırpma köşeleri seçilir. Tamamı güvenli alanın dışında kalır. |
| 2 · İlk dönüş | Gölge fotoğraftan çıkıp sohbet avatarına yerleşir. Kopyala alındıysa ayrı bir ikinci baskı ve arkaya doğru taşan en fazla üç mavi çubuk görünür. | İlk kilit gölgeyi serbest bırakır. İzinler taklit edeceği hareketi belirler. Dosya almayan oyuncuda da yer değişimi görülür. |
| 3 · İkinci bölüm | Çatalda dosya işareti değişir. Avcının pozu, gölgesi ve çift çizgi ikinci hamleyi haber verir. Çayır ve kilidin çevresi açık kalır. | Oyuncu dosya yoluna giderek o bölümdeki taklidi susturabilir. Kendi gücünü korur. Kayıtlı dosyayı yeniden ziyaret etmek de anlam kazanır. |
| 4 · Son kilit | Aynı tepe ve aynı saat. Avatar boş. Gölgenin biçimi kadar gökyüzü silinmiş. Başlık çubukları deliğin içine doğru küçülür. Sohbetteki Hansette adı tersine döner. | Son kilit Ettesnah'ı çıkarır. Yeni oyun düğmesi yerinde kalır. Ölümde ve yeni koşuda izler temizlenir. |

Bu kareler hikâyenin dört anını gösterir. İlk uygulama iki bölümdeki oynanış değişikliğini ve finale kadar masaüstü ilerlemesini kapsar. [Unity denemelerinin sonuçları](../production/log/Codex.md) ayrı tutulur.

## İlk oynanabilir deneme

1. Aynı haritada iki başlangıç hazırla. Birinde Kopyala hiçbir zaman alınmaz. Diğerinde ilk bölümde alınır. Kapıları, hasarı ve diğer kartları sabit tut.
2. İlk bölümde fotoğraf ve gölgeyi tanıt. Kopyala'nın ilk kesikteki gerçek ek hasarı geldiğinde 180 ms gecikmeli kısa bir iz ve alçak bir kesik sesi kullan. Hedef erken öldüyse iz çıkmaz. Gerçek imleç hiç gecikmez. İlk kilitten sonra gölgeyi sohbete taşı.
3. İkinci bölümde dosya kapısındaki çift çerçeveyi oyuncu içeri girip dosyayı alınca teke indir. Bekçi girişinde de bu işaret değişsin. Uzakta kalan oyuncu, tercihin sonucunu dövüş başlamadan okuyabilsin.
4. Kopyala etkinken ve o bölümün dosyası alınmamışken bekçi odasında ilk atılan avcı tek tekrar hakkını tüketir. Atılışın gerçek başlangıç ve bitiş noktalarını sakla. Sağ kalırsa bitişte 600 ms toparlanır, 450 ms boyunca eski hattı çift çizgiyle gösterir ve gölgeye dönüşüp **aynı hattı geriye doğru** kat eder. İmlecin yeni konumuna sapmaz. Sonra normal takibe döner. Ölürse tekrar başka düşmana geçmez. Önceki bölümde alınmış güç sonraki kartı reddedince korunur.
5. Aynı koşuda başka bölüme, ölüme veya yeni oyuna taşınan yerel oda etkisi olmamalı. Kurtarılan dosyalar ve açılımları D007'ye göre kalır. D008 geçerli. Tüm olaylar oyun penceresinin içinde kalır.

## Koşuyu nasıl uzatırız?

Önce oyuncunun dosya yoluna bilerek sapıp sapmadığını ölçelim. Zaten geçilmiş odaya dönüşte yeni bir ipucu, daha önce kurtarılmış dosyada yeni bir fayda var. Bunlar işe yararsa ikinci bölümün dosya kolunu anahtara bağlayıp iki farklı rota deneyelim. Mevcut anahtar, bekçi ve kilit koşulları korunur.

| Sonraki denemeler | Oyuncunun kararı | Risk |
| --- | --- | --- |
| 2 · Dosya çevrimi | Çataldan doğrudan anahtara ya da dosyadan geçerek anahtara git. | Bitişik odaların yanlışlıkla kısa yol açmasını denetle. |
| 3 · Arşiv | Karantina aldıysan kilitli albümün içinden bir avcının uyarı pozunu önceden gör. Dosyayı alırsan önizlemenin arkasındaki kurtarılabilir kareyi öğren. | Sahte düşmanla gerçek tehdidi karıştırma. Önizleme yalnızca çatışma dışında olsun. |
| 4 · Son oturum | Geri Al'ın emdiği ilk darbe görev çubuğunda bir kareye dönüşsün. Çatalla seçildiyse ikinci süreç bu kareyi karşı tarafta taşısın. Son kilitte kaydedilen görüntülerin içinden geç. | İzin almayan koşu için boş karelerle de aynı çıkış okunmalı. |

Bu aşamada oda ve dakika sayısı hedefi yok. İlk karşılaşmaya kadar geçen süreyi, dosya yoluna sapma oranını, geri dönüşteki boş yürüyüşü ve ikinci koşuda değişen kararı karşılaştır. Süre artarken karar sayısı aynı kalıyorsa o ek yolu çıkar.

## Görüşler ve itirazlar

Bu bölüm, 13 ayrı ajanın incelemesinden derlendi. Görüşler ekran görüntülerine, referanslara, tasarım belgelerine ve proje koduna dayanıyor. Ajanlar yeni bir sürüm oynamadı.

| Uzmanlık | İtiraz veya öneri | Öneriye etkisi ve dayanak |
| --- | --- | --- |
| Sanat yönetimi | Son iki odadaki mor parazit, avcıyla zemini birbirine karıştırıyor. | R28, R31, R70. Fotoğraftan eksilen şekil çayırda ve tepede büyür. Gökyüzü mavi kalır. |
| 2D yaratık tasarımı | Ters ok başı, sağ kapı işaretiyle karışır. | R05, R07 ve Hub1. Başın bir kenarında çentik, yüzünde tek beyaz yarık. Mevcut komik yüzler, gölgenin dayandığı tanıdık biçim olarak kalır. |
| Arayüz yönetimi | Üst üste gelen hata kutuları oyuncuyu gereksiz yere kapatma düğmesi aramaya itebilir. | R23 ve R33. Fotoğrafın arkasında en çok üç başlık izi. Etkileşim öndeki pencerede. Dosya işareti üçüncü karede görünür. |
| Senaryo | Mevcut fotoğrafta kaybolduğunu anlayacağımız bir gölge yok. | Açılışta görünür bir şekil ekle. Kopyala'yı reddeden de Sıraç'ın sorusunu görür. Finalde iki kelime yeter. |
| Tasarım arşivi | Günlük, izin vermeyen ya da BeniOku'yu açan oyuncu için yanlış bilgi veriyor. Fotoğraftaki kişinin kimliği belirsiz. | `TextTable.asset` ve D007. Günlüğü kilit sırasına bağla. Fotoğraftaki kişiye isim verme. |
| Oyun hissi | Kliplerdeki sürekli renk atlaması avcı uyarısını bastırır. | V02. İlk kesikteki gerçek yankıyla aynı anda kısa bir iz. Seste son 60 ms'yi daha kısık ve boğuk tekrarlama fikri denenecek. |
| Seviye tasarımı | Çatalın yönü değişse de karar tekrarlanıyor. | R10, R18 ve `DungeonCrawlerController.GenerateDungeon`. Önce dönüşte çiçeğin yerini dosya alsın. Dosya kolundan anahtara ikinci bağlantıyı ayrı dene. |
| Oyun tasarımı | Bilinen dosyanın yoluna tekrar sapmaya değmiyor. | `RunProgress.RecoverFile`. Virüs izni taklit eder. Dosyayı o bölümde geri almak taklidi susturur. |
| Teknik sanat | Her imleç hareketini yankılamak sahte isabetler gösterir. | `BaseEnemyManager` ve `Door`. Görüntüyü gerçekleşen hasardan üret. Tüneli kapı işaretinin arkasında çiz. İlk denemede tam ekran efekt gerekmez. |
| Oynanış mimarisi | Hızlı testte bir avcı var. Normal ikinci bölümün bekçi odasında beş avcı var. | `DungeonLv2.asset`. Tekrar hakkını oda tutar. Kayda yeni alan açma. Normal modda da dene. |
| Oynanış programlama | Yeniden hedef alan avcı zaten normal döngüsünde tekrar saldırıyor. İlk temastan sonra bir saniye dokunulmazlık var. | `Level2.unity`, `CursorManager` ve `MeleeEnemyManager`. İkinci hamleyi ters yöne sabitle. Mevcut gövde dönsün. Görsel ve hasar aynı izi takip etsin. |
| QA | Kalıcı dosya kontrolü her koşuda bedelsiz koruma verebilir. Bilinen dosyada erken çıkış, tekrar kurtarmayı da boşa çıkarabilir. | `DungeonController` içindeki dosya odasının bu bölümde temizlenip temizlenmediğini kullan. `Files` sayısını kullanma. |
| Yapım | Hem harita hem bekçi değişirse oyuncunun hangi nedenle saptığı anlaşılmaz. | İlk testte aynı haritayı üç koşulda göster. Rota değişikliği ve sonraki kartları sonuca göre sırala. |

## Kaynak görüntüler neyi değiştirdi?

R kodları 23 Aralık'ta aynı grupta gelen 77 görselin, V kodları beş klibin sıra numarası. Aynı saniyede önce eksiz dosya, sonra parantezli kopyalar gelir. Orijinaller makinede kalır. Panoda oyun projesinin kendi görselleri ve yeni çizilmiş arayüz biçimleri kullanılır.

| Girdi | Korunan özellik | Sınır |
| --- | --- | --- |
| R18, R33, R59, R62 | Birinin kullandığı bilgisayar hissi. Kişisel adlar, son açık dosya, bildik sohbet ve eski araç çubukları. | Her ekranda bir ana eylem. İkinci pencere hikâyeyi taşır. |
| R10, R23, R31, R70 | Kopyalar masaüstünde derinlik yaratır. Önce basit bir pencere izi, sonra gökyüzünde bir tünel. | D009 gereği oynanabilir haritada pencere tekrarı yok. |
| R34, R36, R43, R75 | Yazılım oyuncunun yaptığını fark etmiş gibi davranır. | Gerçek cihaz adına, dosyalarına, kamerasına veya masaüstüne erişilmez. |
| R12, R17, R35, R64, R76 | Aynı öğenin taşıp parçalanması. | Sadece kaynağın kenarında. Oyuncu, isabet ve seçim yazıları sabit. |
| V01 · 1,68 sn | Değişen renkli kareler. | Sürekli parlak geçişler kullanılmaz. |
| V02 · 1,12 sn | Pencere sabitken içindeki çizgiler kayar. | İlk izin için fotoğrafın içiyle sınırla. |
| V03 · 1,44 sn | Aynı nesne farklı yönlerde görülür. | Başlıkta tek bir dosya simgesinin ters dönmesini dene. |
| V04 · 0,80 sn | Birden çok penceredeki satırlar birlikte eğilir. | Çatışma bitince tek geçişe sakla. |
| V05 · 1,60 sn | Simgeler yüzeyi doldurur. | Finalde kenarda birikim. Ortada gölge kalır. |

Beş klibin de ses kanalı yok. Ses ve zamanlama önerileri oyun için yeni denemeler. Hareketi azaltma seçeneğinde pencere doğrudan son konumuna yerleşmeli. Çift köşe ve çift saldırı çizgisi yine görünmeli.

### Metin provası

| Anahtar | TR | EN | Çevirmen notu ve karakter sınırı |
| --- | --- | --- | --- |
| `recovery.reply` | Arkandaki nereye gitti? | Where did the one behind you go? | Sıraç, ilk kilit sonrası, 32 |
| `final.body` | Ben de çıktım. | I got out too. | Ettesnah, hem çıkış hem kaçış, 24 |
| `logbook.body` | İlk kilit açıldı. Beni hâlâ fotoğrafta sanıyor. | First lock open. They still think I'm in the photo. | İlk dönüş, gözlemcinin niyeti, 64. Okunma ve izin varsayımı yapma. |

## Deneme ve doğrulama

| Aynı ikinci bölüm | Fazladan geri atılış | Ne değişir? |
| --- | --- | --- |
| İlk iki kart da reddedildi | 0 | Gölge sohbette. İkinci fotoğraf ve vuruş yankısı yok. |
| İlk bölümde Kopyala, ikincide pas, dosya yolu atlandı | 1 | İlk avcı sağ kalırsa başladığı noktaya geri atılır. Diğer avcılar normal davranır. |
| Kopyala, dosya bu bölümde alındı | 0 | İkinci fotoğraf ve oyuncunun gücü korunur. Bilinen dosyayla da aynı sonucu bekle. |

- İlk hasardan sonra hedefi 180 ms dolmadan öldür. Sağ kalan avcıyı ilk hamleden sonra öldür. İki durumda da hayalet saldırı çıkmamalı.
- İlk teması kalkanlı ve kalkansız dene. İkinci uyarı boyunca yana kaçan oyuncu güvende kalmalı. Çizgide kalanın dokunulmazlığı bitmiş olmalı. Kenarda gösterilen hat ile hasar alanını karşılaştır.
- Dosyayı al, öl, yeniden başla. Birikmiş dosya sayısı korunmalı. Önceden alınmış dosya yolunu bu defa atla. Kopyala varsa geri atılış yeniden mümkün olmalı.
- Gölgeye ne olduğunu ve ikinci saldırıyı hangi seçimin kaldırdığını açıklamadan sor. Oyuncu bir sonraki koşuda rotasını buna göre seçebiliyor mu? Ses kapalıyken de dene.
- Halka eklendiğinde en az 100 üretimde anahtara kilitsiz erişim, dosyayı atlayarak ve alarak bitiriş, komşu odalar ve yön işaretleri yeniden sınanmalı.

**Yapılan kontrol.** İlk panoda üçüncü karede göz pencere tüneline karışıyordu. Gölgeyi ayırıp gözün üzerinden geçen saldırı köşesini taşıdık. Çift çizgi ve dosya etiketi eklendi. Son panoda üç seçim, klavye, görsel yükleme ve yatay taşma 320, 390, 1024 ve 1440 pikselde kontrol edildi. Dar görünümde küçük pencere yazılarını okumak için yakınlaştırma gerekebilir.

**Silüet ve seçim kontrolü.** Panoda gölge 64 piksel genişliğe indirildi. Parlak çizgi ve parazit kapanınca sağdaki çentik korunuyor. İzin yok, Kopyala, Kopyala ve dosya sırasıyla 0/3/3 kopya başlığı, 1/2/1 saldırı işareti ve 0/0/1 kurtarma etiketi gösteriyor. Bu sayılar panodaki işaretler. Gerçek hasarı veya saldırı sayısını ölçmüyor.

**Pano sonrası kontrol.** Unity'de hareket ve isabetler, 16:9 görünümde Türkçe ve İngilizce metinler, 4:3 ve 16:10 oranlarında İngilizce açılış sınandı. Dar ekranlarda tam koşu, ses dengesi, performans, oyuncu tepkisi ve süre açık.

## Hangi rehber hangi kararı etkiledi?

| Rehber | Çalışmaya katkısı |
| --- | --- |
| Panpoko Studio ve Director | CC-005'in açık oyuncu testini koru. Henüz kabul edilmeyen yeni dövüş kuralını ayrı tut. |
| Panpoko Mechanic | Öğrenilen hareketi tetikleyen koşulu, iptali ve kayıt ömrünü ayrı tanımla. |
| Panpoko Polish Pass | Hasar geldiği anı, görünür izi ve sesi karşılaştır. Hareket kararını kayıttan sonra ver. |
| Game Art Director | Başlangıç ve finalde aynı gökyüzünü kullan. En büyük farkı şeklin boyutu anlatsın. |
| Concept Artist | Fotoğraf, avatar ve tünel aynı varlığın geçtiği üç ayrı ölçek. |
| 2D Digital Art | Düşmanın silüetini göz çizgisi kapalıyken sınayıp kapı işaretinden ayır. |
| UI/UX Artist ve Panpoko UI Lane | Eylem düğmesini sabit tut. Dosyanın kurtarıldığı bilgisini ancak seçimden sonra göster. |
| Level Design Eleştirmeni | Çatalın yönünü değiştirmek oyuncunun kararını ne kadar değiştiriyor? Önce aynı haritayı karşılaştır. |
| Watch Video ve Video Geliştirme | Her klipten altı zaman örneğinde çerçeve, içerik ve hareketi ayrı incele. |
| Grafik Tasarım | Panonun dar ve geniş görünümünde aynı işaretleri karşılaştır. Üçüncü karedeki gölgeyi tünelden ayır. |
| Web Tasarımı ve Impeccable | Seçimi panonun dışına yerleştir. Üç farklı sonuç arasında sayfa değişmeden geçiş yap. Impeccable motoru yerel olarak kurulu değildi. Yazılı rehber kullanıldı. |
| Accessibility Review | Klavye ile seçimi, tek ve çift çizgi ayrımını ve dar ekranda taşmayı kontrol et. Tam bir erişilebilirlik denetimi yapılmadı. |
| UX Copy ve Humanizer | Penceredeki uzun açıklamayı kısalt. Mesajı bir arkadaşın sorabileceği kadar sade tut. |

Unity eklentisinin iş akışı ve Unity MCP ile editörün ana menüde ve Play dışında olduğu doğrulandı. Context7 ile Playwright ekran görüntüsü yöntemi kontrol edildi. Video Understanding bağlantısı hazırdı. Yerel dosyaları yüklemeden incelemek için kare ve ses kanalı kontrolü FFmpeg ve FFprobe ile yapıldı. Playwright yalnızca konsept ve referans sayfasını sınadı.
