# Codex oturumları

## 2026-12-24 · CC-001–CC-006 devir kaydı

Son commit `e6acd33` sonrasında proje takibi kuruldu, Web modülü eksikken Windows editör derlemesini engelleyen hata düzeltildi ve Unity MCP 10.3.0 eklendi. Vuruş tepkileri, avcılar, kartlar, rota, kalıcı dosyalar ve değişen masaüstü birlikte çalışıyor. Sahne dosyaları değişmedi. Sahneye bağlı çalışma zamanı davranışları MainMenuScene ve Level1–Level4'ü etkiliyor.

CC-005 ve CC-006'nın ilk uygulaması oyuncu değerlendirmesine geçti. Unity 6000.3.27f2'de 300 yerleşim, dört bölüm, final ve yeni koşudan ilk odaya giriş otomatik olarak sınandı. İkinci bölümdeki geri atılış ve dosya kontrollerinin ayrıntıları aşağıda. Yerel görüntüler ve test çıktıları Logs/PlayTest altında, başka bilgisayara Git ile gitmez.

Devralırken [panoyu](../BOARD.md) ve [D006–D009 kararlarını](../DECISIONS.md) oku. Unity paketlerinin temiz yüklenmesini ve Quick Test kapalıyken gerçek fareyle kart, rota ve saldırı okunurluğunu doğrula. Ses dengesi, performans, Windows ve WebGL paketleri açık. Sonraki rota ve kart fikirleri henüz uygulanmadı.

Kapanışta Git değişiklikleri yalnızca okundu. Paket bildirimi ile kilit dosyası birlikte değişti. Commit ve push kullanıcıya bırakıldı.

## 2026-12-23 · CC-006 ilk uygulama

D009 onaylandı. [İş kartındaki](../jobs/J-261223-golge.md) ilk deneme Unity 6000.3.27f2 üzerinde çalışıyor. İç içe pencere yalnız masaüstünde. RecoveryDesktop fotoğrafı ve sohbeti gösteriyor. ShadowArt aynı çentikli silüeti hem masada hem avcıda kullanıyor. RoomAtmosphere çayırın rengini ve sınırını değiştiriyor. Harita bağlantıları korunuyor. İkinci ve üçüncü bölümde sekiz düşman görselinin küçültme ayarları değişti.

- Quick Test kapalıyken otomatik oda geçişleri, vuruşlar ve düğmelerle dört bölüm, final ve yeniden başlatma denendi. İlk bölümde Kopyala, sonrakilerde pas. İkinci bölümde bilinen dosyayı almak gölgeyi susturdu. Yeniden başlatınca iki kalıcı dosya korundu, izinler sıfırlandı. Yeniden oyuna girince ilk odada bir hedef doğdu. Başta ve sonda dosya maskesi 3, dil sistem varsayılanında.
- İkinci bölümde normal beş avcılı odada Kopyala yokken ve dosya kurtarıldığında ek atılış olmadı. Kopyala ile dosyayı atlayınca tek geri dönüş gerçekleşti. İlk ölçümde toparlanma 600 ms, uyarı yaklaşık 452 ms, başlangıç noktasına dönüş hatası 0. İlk avcı ölünce hak aktarılmadı. Kalkan ve yana kaçış testlerinde ilk hamleden sonra diğer avcılar devre dışı bırakıldı.
- Gerçek ilk vuruşta can 40'tan 36'ya indi. 182 ms sonra 34 oldu. Aynı anda erkenden öldürülen diğer hedefe ek iz çıkmadı. Ses son kesik kaydını %30 düzeyinde kullanıyor. Ses dengesi kulakla değerlendirilmedi.
- Türkçe ve İngilizce masaüstü kontrolleri 1920×1080. İngilizce açılış ayrıca geçici kamera hedefinde 1280×960 ve 1280×800. Çift görünen dosya sayısı kaldırıldı. Kapatılan iki pencere görev çubuğundan tekrar açıldı. Kalkan kutusu iki kez değiştirilince önceki haline döndü.
- Yerel kanıtlar Logs/PlayTest içinde CC006Trip.txt, CC006Replay.txt, CC006-*.txt, CC006ReturnB.png, CC006Ratios.png ve Golge-*-PW2.png. Bu görüntüler Git'e dahil edilmiyor. Oynanış süresi, insan testi, performans ve dağıtım paketleri açık.

### İlk sanat ve oynanış önerisi

[Fotoğraftaki gölge](../../design/golge.md) 13 ajanın kaynak ve görüntü incelemelerini içeriyor. [Karşılaştırma panosu](../../design/golge.html) repo içindeki görselleri kullanır. Üstteki üç seçimle aynı dört anı karşılaştır. Kaynak 77 görsel ve beş sessiz klip kullanıcının bilgisayarında kaldı.

Playwright ile 320, 390, 1024 ve 1440 pikselde yerel panoyu kontrol ettim. Eksik görsel ve yatay taşma yok. İlk sürümde tünelle birleşen gölgeyi ve saldırı işaretini ayırdım. 64 piksel genişlikte göz çizgisini gizleyerek silüeti kontrol ettim. Bu aşamada Unity kodu veya sahne değişmedi. CC-005'in oyuncu testi hâlâ açık.

Sonraki denemede dosya yolunun anlamı ve geri atılışın okunurluğu değerlendirilecek. Alternatif halka ve diğer kartların taklitleri henüz uygulanmadı.

## 2026-12-23 · CC-005 av ve kaçış

İlk avcı pasif hedefin ardından aynı odada doğuyor. Yakın düşman takip ediyor ve 450 ms uyarıdan sonra kilitlediği noktaya atılıyor. Atıcılar açı arıyor. Oyuncu saldırısı ekran üzerinde süpürülen yolu kullanıyor. CC-004 tepkileri korundu.

Unity'de Quick Test kapalıyken oda, vuruş ve düğme çağrılarını otomatik tetikleyerek dört bölümü ve finali tamamladım. 5, 7 ve 8 odalık haritalarda 100'er tohumun her biri benzersiz koordinatlar ve bağlantılı yollar üretti. Anahtar öncesi bekçi kapısı kapalıydı. Dosya odasına girilen ve girilmeyen iki rota da bitti. Bir kapıyı imlecin gerçek çarpışma alanıyla ayrıca sınadım.

- Süpürme testi 30 canla başladı. Sabit 30, giriş 15, çıkış 15, ters geçiş 0. Avcı köşedeki sabit imlecin kalkanını kırarken kendi canı 30 kaldı.
- Kopyala, Karantina, Geri Al, ardından pas seçildi. Seçim boyunca zaman ölçeği 0, imleç hasarı 0. Tekrar aynı bölüme girmek yeni kart vermedi.
- İki dosya Play Mode yeniden başlatmasında korundu. Ölümden sonra seviye 1, puan ve izinler 0, dosya 2. Test öncesi yerel kayıt geri kondu. CursedCursor.Recovered.v1 anahtarının değeri 1, dil sistem varsayılanında. Eski Level ve Coin anahtarlarına yeni döngü yazmıyor.
- Kartlarda HUD yazı tipi bağlantısı, eski mağaza penceresi ve üst üste gelen simge düzeltildi. Türkçe ve İngilizce görüntüler incelendi. Unity Game görüntüleri yerel Playwright kontrolünden geçti. 16:9, 16:10 ve 4:3 denendi. Geçici ekran ayarı kaldırıldı. Play Mode kapalı.

Yerel kanıtlar Logs/PlayTest altında TRCards, Hub1, TRDesk2, TRDesk5, FinalDesk, FinalDesk3 ve Cards43. Gerçek fareyle uzun oyun, kart dengesi, kart etkilerinin tüm kombinasyonları, farklı kare hızları, paketlenmiş oyun ve ses miksinin insan değerlendirmesi açık.

## 2026-12-22 · CC-004

BaseEnemyManager vuruş yönünü EnemyVisual'a iletiyor. Görselin önceki sabit konumuna eklenen hareket 30 ms'de +0,10, 90 ms'de −0,02, 160 ms'de 0 dünya birimi. GameFeel ve SpriteEffect üzerinden yalnız düşman ölüm dumanının başlangıcı 0'dan 40 ms'ye alındı. Kamera, hasar, ödül ve çarpışma alanı korunuyor.

Level1 ve Level3'te gerçek düşman görselleriyle yatay, dikey ve ölüm tepkileri 0/30/60/90/160 ms'de örneklendi. İlk 30 ms boyunca duman görünmedi. Normal kare akışında son düşman duraksaması sırasında 37,3 ms'de gizli, 40,1 ms'de görünürdü. Art arda iki adet 1 hasarlı GetHit çağrısı toplam 2 can düşürdü. Kök konumu sabit kaldı. Play Mode kapatıldı. Console'da hata veya uyarı yoktu.

His ve sanat yönetmenleri kontrollü örnekleri uygun buldu. Gerçek fareyle hızlı süpürme ve kalabalık odada okunurluk oyuncu testine kaldı. Yerel kanıtlar Logs/PlayTest/CC004Before.png, CC004After.png ve CC004Purple.png.

## 2026-12-21 · CC-003 ve CC-002 açılış testi

Unity Package Manager üzerinden com.coplaydev.unity-mcp v10.3.0 kuruldu. Geçici kurulum betiği Assets dışına alındı. Editörü MCPForUnity.Editor.McpCiBoot.StartStdioForCi ile açtım. MainMenuScene Play modunda yüklendi. Console 0 hata ve 0 uyarı döndürdü. Play modundan çıktım. Yeni Editor.log içinde CS hatası veya DirectoryNotFoundException yok. Temiz içe aktarma ve ilk bölüme geçiş denenmedi.

## 2026-12-21 · CC-002

Windows hedefinde Web modülü yokken ReleaseBuild.cs iki CS0234 hatası veriyordu. Web'e özel kodu UNITY_WEBGL koşuluna aldım. Unity'nin Roslyn derleyicisi ve Bee yanıt dosyalarıyla editör derlemesinin çıkış kodu 1'den 0'a düştü. Oyun kodu da 0 döndürdü. Web derlemesi denenmedi.

Editor.log içinde 260–292 karakterlik 23 farklı paket yolu için DirectoryNotFoundException görüldü. Dosyaların tamamı diskte mevcut. Unity'de yeniden içe aktarma ve MainMenuScene Play testi henüz doğrulanmadı.

## 2026-12-21 · CC-001

README'ye [iş panosu](../BOARD.md) bağlantısını ekledim. [Karar günlüğüne](../DECISIONS.md) D001 ve D002'yi kaydettim. İlk oyun işi D003'te açık kaldı.

Git geçmişi, Unity sürümü ve sahne yollarını kontrol ettim. Kod, sahne ve proje ayarlarını değiştirmedim. Unity testi veya build çalıştırmadım.

Oturum başında `ProjectSettings/MultiplayerManager.asset` Git takibinde değildi. Dosyaya dokunmadım. CC-001 yalnızca belgeleri kapsıyor.

Diğer bilgisayarda devir kontrolü için son commit açıklamasından panoya gidip D003'ün açık olduğunu doğrula.
