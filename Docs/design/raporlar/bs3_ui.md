# Masaüstü, dükkân ve arena arayüzü (üçüncü tur)

Ölçüler 1920x1080, sol üst köşeden: x, y, w, h. `RecoveryDesktop.At()` bu düzeni doğrudan alır. Pencere içi parçalar pencere merkezine göre yerleşir: `yerelX = x + w/2 - merkezX`, `yerelY = merkezY - (y + h/2)`. Başlatıcının merkezi 750,408; dükkânınki 1550,408.

Durum: bunlar mockup. Oyundaki hali henüz görülmedi, öbür sanat skilleri de bakmadı. Uygulanınca ekran görüntüsüyle yeniden onay gerekir.

| Görsel | Ne gösterir |
|---|---|
| bs3_ui_desktop_L1.png | Seviye 1, TR, 0 coin |
| bs3_ui_desktop_L2.png | Seviye 2, TR |
| bs3_ui_desktop_L4_en.png | Seviye 4, EN, kayıptan sonra |
| bs3_ui_shop_states.png | Dükkân, oynat düğmesi ve görev çubuğu durumları |
| bs3_ui_4x3.png, bs3_ui_16x10.png, bs3_ui_21x9.png | Ekran oranları (4:3 = 1920x1440, 16:10 = 1920x1200, 21:9 = 2580x1080) |
| bs3_ui_arena.png | Yükleme penceresi ve Hansette etiketi (iki kenarda; oyunda tek el var) |
| bs3_ui_event_title.png | Olay başlığı: %45 ve %99, TR ve EN, üç farklı zeminde |
| bs3_ui_boss_entry.png | Patron barının girişi, dört an |

## Önce yapılacaklar

1. Yükleme olayının başlığını dolu zemine al (bölüm 4a). Yazının arkasında bugün 1,15:1 ölçtüm.
2. Hansette etiketi (4b).
3. Dükkânda satın alma ve ret anı (bölüm 2).
4. Masaüstü yerleşimi (bölüm 1).
5. Ekran oranları (bölüm 3).
6. Patron barı girişi (4c).

## 1. Masaüstü

### Simgeler (`Shortcuts`)

| Simge | Merkez x, y | Boy |
|---|---|---|
| Geri Dönüşüm | 86, 78 | 88 |
| Eğitim.txt | 232, 78 | 88 |
| BeniOku.txt | 86, 264 | 88 |
| İmlecin Laneti | 232, 264 | 88 |
| Günlük (iki hali de) | 86, 450 | 88 |
| Heart of Null (varsa) | 232, 450 | 88 |

Ad: 20 px kalın, beyaz, en çok 134 px genişlik, sığmazsa iki satır. Arkasında #0A0014 %85 plaka: yazıdan her yana 6 px geniş, köşe 5, üst kenarı simge merkezinin 52 px altında. Tek satırda 30, iki satırda 54 px yüksek. Plakasız yazı bugün 2,1:1; plakayla en kötü 14,4:1.

### Başlatıcı (`Launcher`): 316, 56, 868, 704

| Parça | x, y, w, h | Ayrıntı |
|---|---|---|
| Başlık yazısı | 388, 62, 718, 44 | 34 px kalın beyaz. Bugünkünden 2 px yukarıda dursun: başlık şeridinin alt ucu açık mavi (4,1:1) |
| Kapat | 1131, 65, 42, 42 | |
| Fotoğraf çerçevesi | 344, 141, 334, 334 | #5179AF, içi beyaz 330 |
| Fotoğraf | 356, 153, 310, 310 | Dosyaya dokunulmaz |
| Canlı örnek | 702, 141, 454, 334 | 3 px siyah kenar, içi 448x328 (`LauncherDemo` alanı 452x308'den büyür) |
| Kilit | 650, 418, 64, 80 | `badge_lock`, yalnız seviye 1. Fotoğrafın köşesine asılı |
| Söz | 344, 504, 812, 88 | 34 px, #13264E, en çok iki satır |
| "Seviye 1 / 4" | 344, 616, 268, 40 | 28 px kalın |
| Seviye kutuları | 344, 666, 54x30, adım 62 | Biten #92D825, şimdiki #F0A028, sonraki beyaz; 3 px #13264E kenar |
| Oynat | 636, 604, 520, 120 | Aşağıda |

**Oynat ekrandaki tek yeşil ve tek büyük düğme.** `UiKit.PlateButton` ile kurulur; yazı 48 px kalın beyaz, kutu 480 px, autosize 34 ile 48 arası. Elle yazılmış 40'lık kenar kalkar: plakanın kenarları eşit değil (L48 B52 R48 T44) ve bugün köşeler eziliyor. Üzerinde: `play_plate_hover`. Basılı: `play_plate_pressed`, yazı 4 px iner.

"Seviye x / 4" satırı benim eklemem. Oyuncu ilerlemesini bugün yalnız düğme yazısından anlıyor. Metin tablosuna bir anahtar ister: `launcher.progress` = "Seviye {0} / 4" / "Level {0} / 4". İstenmezse çıkar, düzen bozulmaz.

### Upgrade.exe (`Shop`): 1204, 56, 692, 704

| Parça | x, y, w, h | Ayrıntı |
|---|---|---|
| Coin | 1232, 129, 56, 56 | `shop_coin` |
| Bakiye | 1308, 129, 200, 56 | 44 px kalın |
| Son oyun | 1528, 129, 344, 56 | 28 px, sağa dayalı, yalnız kayıptan sonra |
| Satır i (0-5) | 1228, 205 + i x 90, 644, 84 | 2 px #5179AF kenar |

Satır içi (satırın sol üstüne göre):

| Parça | x, y, w, h | Ayrıntı |
|---|---|---|
| İkon | 14, 10, 64, 64 | shop_damage, shop_health, shop_coin, shop_reroll, shop_restore, shop_admin |
| Ad | 88, 8, 340, 36 | 28 px kalın |
| Açıklama | 88, 44, 382, 32 | 24 px |
| Seviye kutuları | sağ kenar 466, y 16, 20x20, adım 26 | Dolu #92D825, boş beyaz, 3 px #13264E kenar |
| Düğme | 478, 14, 154, 56 | |

İki metin değişikliği önerisi. Karar metni yazanın:
- "Yenile" yerine "Kartları yenile" / "Reroll cards". Tek başına "Yenile" dükkânı yeniliyor gibi okunuyor.
- "Oyun başına bir kez öldüğünde geri dön" yerine "Ölünce bir kez geri dön". Eskisi 382 px'e sığmıyor. Kısa hali "her oyunda" bilgisini bırakıyor; bu bilgi kalacaksa iki satır gerekir, satır yüksekliği yetmez.

### Hansette bildirimi (`Toast`): 1350, 840, 560, 176

Arenadaki bildirimle aynı parça: `msn notification`, `RunHud`'daki dilim ayarıyla. Bugün masaüstünde başka, arenada başka pencere var.

| Parça | x, y, w, h | Ayrıntı |
|---|---|---|
| Yüz | 1380, 868, 104, 104 | Seviye 1-2 `hansette_face`, 3-4 `hansette_face_ds` |
| Ad | 1502, 866, 300, 34 | 26 px kalın #0F4CBF |
| Söz | 1502, 902, 372, 76 | 28 px #13264E, iki satır, üste dayalı |
| Kapat | 1836, 860, 44, 44 | Çizimde var, tıklanınca kapanmalı |

`SlideIn` hareketi aynen kalır.

### Seviye 1'deki hata penceresi (`DesktopSwarm.First`)

Başlatıcı büyüyünce konuşan son pencerenin başlığı altında kalıyor. `First` = {1400, 640, -50, **10**, 8, 17} olsun (bugün -24). Son pencere y 793'te durur ve yazısı tam okunur. Öbür yollar aynı kalır.

### Görev çubuğu: y 1022, h 58

| Parça | x, y, w, h | Ayrıntı |
|---|---|---|
| Sekme i | 196 + i x 292, 1026, 284, 50 | Yazı 25 px beyaz, 16 harften uzunsa 23 |
| Kapalı ya da simge durumunda | | #1D4FC4, kenar #2C62D6 |
| Açık pencere | | #12357F, kenar #0B2A73 |
| Dil | 1672, 1034, 40, 34 | 20 px kalın |
| Saat | 1782, 1026, 130, 50 | 36 px kalın **#0A0014**. Bugünkü 3,5 ile 3,9:1 |

Dört sekme de 284 geniş olur (bugün ikisi 262). Pencere kapatılınca sekmesi "kapalı" görünüşe döner.

Program pencereleri her seviyede temiz mavi kalır: onlar oyuncunun, bozulan her şey Hansette'nin.

## 2. Dükkân durumları

| Durum | Satır zemini | Düğme | Not |
|---|---|---|---|
| Alınabilir | #FFFFFF | `xp button`, 30 px coin + fiyat 28 kalın | |
| Üzerinde / odakta | #FFFFFF, dışında 3 px #F0A028 halka + 2 px #13264E | `xp button hover` | İkon 6 px zıplar |
| Basılı | #FFFFFF | `xp button pressed` | İçerik 2 px iner |
| Para yetmiyor | #F2F1E4 | `xp button disabled`, "550 eksik" 24 px #5A5A5A | Tıklanabilir kalır |
| En üst seviye | #DCEBFA | Düğme yok, "En üst seviye" 24 kalın #146F42 | Bütün kutular dolu |

Durum yalnız renkle anlatılmıyor: her birinin yazısı ya da biçimi de farklı.

### Satın alma anı (0,75 sn)

| Zaman | Ne olur |
|---|---|
| 0,00 | Düğme basılır. Para ve seviye **hemen** kaydedilir, gerisi yalnız görüntü |
| 0,05-0,40 | 4 coin (34 px) 0,05 sn arayla bakiyeden yeni kutuya yay çizerek uçar. Bakiye sayarak iner |
| 0,40 | Yeni kutu 1,6 kattan 1'e yayla oturur, ikon 14 px zıplar, satır #BAFFE2 parlar ve 0,30 sn'de söner. Düğme yeni fiyata geçer |
| 0,75 | Biter. Diğer satırlar yeni bakiyeye göre güncellenir |

Kod: `ShopRow` bugün `Refresh()` çağırıp bütün masaüstünü yeniden kuruyor; bu yüzden an hiç görünmüyor. Satır yerinde güncellenmeli. Animasyon sürerken ikinci tıklama gelirse önceki hemen bitirilir.

### Ret anı (0,28 sn)

Düğme yatayda 8, -8, 5, -5, 0 px sallanır. Düğmenin ve bakiyenin zemini #13264E, yazıları beyaz olur; bakiye 6 px zıplar. Göz eksik sayıdan bakiyeye gider. **Kırmızı yok**, kırmızı yalnız hasar. Kod: `buy.interactable = affordable` kalkmalı, yoksa tıklama hiçbir şey yapmıyor.

Azaltılmış harekette sallanma, zıplama ve uçan coin yok; renk değişimi kalır.

## 3. Ekran oranları

Ana kural: masaüstünde ve `RunHud`'da CanvasScaler **Expand**, 1920x1080. Hiçbir şey küçülmez, yalnız alan genişler. Tuval W x H; `d = (W-1920)/2`, `b = H-1080`, `v = b x 0,35`.

| Oran | W x H | d | v | Başlatıcı x, y | Dükkân x, y | Bildirim x, y |
|---|---|---|---|---|---|---|
| 16:9 | 1920x1080 | 0 | 0 | 316, 56 | 1204, 56 | 1350, 840 |
| 16:10 | 1920x1200 | 0 | 42 | 316, 98 | 1204, 98 | 1350, 960 |
| 4:3 | 1920x1440 | 0 | 126 | 316, 182 | 1204, 182 | 1350, 1200 |
| 21:9 | 2580x1080 | 330 | 0 | 646, 56 | 1534, 56 | 2010, 840 |

- Simgeler sol üste bağlı, hiç oynamaz. Görev çubuğu altta tam genişlik, saat sağda.
- Duvar kâğıdı oranını koruyarak alanı kaplar (bugün 1920 sabit, geniş ekranda yetmez).
- `FitDesktop`: `_view.localScale` satırı kalkar.
- `DesktopSwarm`: `Floor` = H - 52 (sabit 1028 yerine). `First`, `Ground` ve `Flood` başlangıcı x + 2d, y + b. `Corner` x + 2d. `Top` x + d. Çit y 695 + b; 1920'den genişte yanına aynalanmış kopyası gelir. `hedge_4b` sağ üste bağlı.

**Arena:** `GameFeel.FitRoom` kamerayı zaten 16:9'a sabitliyor, oda hiçbir oranda kesilmiyor; kameraya dokunmayın. HUD Expand olunca 4:3 ve 16:10'da görev yazısı ile görev çubuğu odanın üstündeki ve altındaki şeride, 21:9'da harita sağ şeride çıkar ve odayı açar. Bugün HUD genişliğe göre ölçekleniyor, 21:9'da odaya göre yaklaşık 1,3 kat büyük kalır (hesap; oyunda denemedim). Şeritlerin rengi #0A0014 olsun. Arenanın bu oranları için mockup çizmedim.

## 4. Arena

### 4a. Yükleme olayı (`VirusDirector.Install`)

Yazı artık açıkta durmuyor, olay seviye 3 çerçeveli (mor) gerçek bir pencere.

| Parça | px: x, y, w, h | Dünya birimi |
|---|---|---|
| Pencere | 658, 108, 604, 150 | merkez y 3,31, boy 5,59 x 1,39 |
| Başlık sol | 675, 117, 330, 26 | y 3,80; punto yaklaşık 2,4 |
| Başlık sağ | 964, 117, 280, 26, sağa dayalı | aynı |
| Kuyu | 676, 162, 568, 76, #2A1440; dışında 4 px #0A0014 | merkez y 3,15, boy 5,26 x 0,70 |
| Blok i (0-19) | 683 + i x 28, 170, 22, 60 | adım 0,259, boy 0,204 x 0,556 |

- Blok #A349F5. %99'da #F6F6F6 ile #EE222B arasında yanıp söner. Beyaz bugün krem kuyuda kayboluyor, koyu kuyuda 15,3:1.
- Başlık her seviyede mor: yükleyen Hansette.
- Kesme alanı kuyuyla aynı olsun: `size` = 5,26 x 0,70. **Kodda 2,9 iki yerde geçiyor** (`root` ve `area`), ikisi birden 3,15 olmalı, yoksa bar göründüğü yerden kesilmez.
- Sağdaki yazı yeni: `event.install.cut` "Barı kes!" / "Cut the bar!", `event.install.last` "Son şans, kes!" / "Last chance!". Bugün barın kesilebildiğini hiçbir şey söylemiyor.
- Genel kural: arenada hiçbir olay başlığı zemine doğrudan yazılmaz, hep dolu bir başlık şeridinde durur.

`BlueRoom`: son satırın başı çitin altında kalıyor. Yazı kutusu x -5,6'dan başlasın (13 yerine 11,8 geniş, merkez x 0,3).

### 4b. Hansette etiketi (`BuildHand`, `MoveHand`)

Kodda isim sağ kenarda içe kayacak biçimde değiştirilmiş (03:29). Baktığım 03:28-03:34 karelerinde kesilme hâlâ var; bu kareler o değişiklikten önceki derlemeden olabilir. Kayma tek başına yetmez: elin çiziminde boş bir etiket var, isim kayınca o açıkta kalır. Solda da çizimdeki etiket ismin üstüne biniyor, çünkü ikisi de 12. sırada.

- Etiket çizimdeki boş etiketi her zaman örter. Yerel konum: x = min(0,95; 8,09 - (el x - oda merkezi x)), y = -0,85. Sağda beklerken x 0,34 olur, ekran kenarına 12 px kalır.
- Boy 1,39 x 0,36 (150x40 px), köşe 6, renk **#6220A8** (masaüstündeki elle aynı), yazı beyaz 25 px.
- Sıra: el 12, etiket **13**, yazı **14**.
- Etiketin dönüşü sıfırlanır (`_tag.transform.rotation = identity`), el eğilse de isim düz kalır.

### 4c. Patron barı girişi (`RunHud`)

Yeri aynı: 480, 8, 960, 92. Bugün bir karede beliriyor.

| Zaman | Ne olur |
|---|---|
| 0,00-0,30 | Boş pencere y -110'dan iner |
| 0,30-0,50 | y 20'ye taşar, 8'e yayla oturur |
| 0,36-0,56 | Ad 1,4 kattan 1'e iner (28 px) |
| 0,50-0,98 | Üç blok soldan sağa dolar, her biri 0,16 sn |
| 0,95-1,15 | Görev yazısı 24 px sağdan kayarak gelir |

- Giriş sırasında hasar gelirse gösterilen can = min(giriş dolumu, gerçek can). Oyun durmaz, patron beklemez.
- Yalnız yeni patronda oynar; duraklatıp dönünce tekrar etmez. Azaltılmış harekette tek adımda belirir.

## 5. Ölçülen kontrast

| Yazı | Oran |
|---|---|
| Beyaz / #6220A8 etiket | 9,16 |
| Beyaz / mor pencere başlığı (çizimde en kötü) | 11,1 |
| Beyaz / açık ve kapalı sekme | 11,40 ve 7,08 |
| Beyaz / oynat plakası (en kötü; üzerindeyken) | 5,27; 5,01 |
| Beyaz / Başlat, yeşil (en kötü) | 5,07 |
| Beyaz / mavi pencere başlığı, yazı hizası | 4,5 ile 7,0 |
| #13264E / beyaz, kâğıt, buz, nane satır | 14,8; 13,1; 12,2; 13,1 |
| #5A5A5A / kapalı düğme | 6,21 |
| #146F42 / buz satır | 5,12 |
| #0F4CBF / bildirim zemini | 5,90 |
| #0A0014 / saat mavi, pembe | 5,90; 5,25 |
| Şekil, yazı değil (sınır 3:1): mor ve kırmızı blok / kuyu | 3,79; 3,85 |

Tek sınırda değer mavi pencere başlığı: yazı 2 px yukarı alınmazsa harflerin alt ucu 4,1'e düşer.

En küçük yazı 20 px (simge adı, dil, hata penceresinin düğmesi). TR ve EN metinler mockup'larda taşmadı. Ölçüm DejaVu Sans Condensed ile yapıldı; masaüstünün TMP fontu daha dar.

## 6. Önceki rapordan (ui_overhaul.md) sapmalar

1. Ekran oranı: orada sürünün 0,80 küçülmesini önermiştim. Artık hiçbir şey küçülmüyor, Expand kullanılıyor.
2. "Fotoğraf geri döndü yazmayın" demiştim, yanlıştı. Oyunun kendi metni seviye 2'de "Fotoğraf sende" diyor; bu metin kalır, kilit de seviye 2'de kalkar.
3. Başlatıcı, dükkân ve bildirim ölçüleri değişti; geçerli olan bu belge.

## 7. Bakmadıklarım

- Masaüstünün yeni çizimlerle oyundaki hali: elimde güncel masaüstü görüntüsü yoktu. Mockup'lar proje çizimlerinden kuruldu; fotoğraf, canlı örnek ve not simgeleri eski görüntüden kesildi.
- `DesktopHand` başlatıcıyı sürüklüyor. Yeni, daha büyük pencereyle ekran dışına taşıp taşmadığı oyunda görülmeli.
- Hareketler zaman tablosu olarak yazıldı, oynatılıp hissedilmedi.
- Patronun ilk saldırısının 1,15 sn'den önce gelip gelmediği.
