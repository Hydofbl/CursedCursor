# Sahne hiç durmuyor (bs4)

Pano: `bs4_concept.png`. Yeni parçalar: `art4/objects/`. Kareler makettir. Hareket Unity'de denenmedi; süreler başlangıç değeridir, playtest ile ayarlanır.
Ölçü: 1 birim = 108 px (1080p). 1 vuruş = 0,476 sn (126 BPM).

## Elenen klişeler
- Bölümler: salınma, yaprak ve parçacık yağmuru, titreme, nefes alan çit, bulut gölgesi, takip eden gözler, akan yazı şeridi, CRT kapanışı, parıltı, yıldız alanı. Ateşböceği çizimleri yumuşak ışık lekesi olduğu için kullanılmadı.
- Nesneler, ilk üç fikir: (1) her nesneye kol, bacak ya da göz takmak, (2) kesilince hata penceresi açmak (D009: harita içinde iç içe pencere yok), (3) nesneyi glitch ile titretmek.

## Etki sırası
| # | Fikir | Neden | İş |
|---|---|---|---|
| 1 | B4 NOT düşer | Şaka sanatçının kendi yazısından çıkıyor | orta |
| 2 | Tehlike: Mayın Tarlası | Zaten olan kapalı/uyarı/açık döngüsünü anlatır, okunurluk artar | orta |
| 3 | Kum saatli pencere: biriken tıklar | Oyuncunun kendi hareketine geç gelen cevap | küçük |
| 4 | Mermi: okunmamış bildirim | Bütün oyunda görünür, yalnız sprite ve sayaç | küçük |
| 5 | Mavi oda donması | Hep akan sahne ilk kez durur | küçük |
| 6 | B3 dama rafları | Duvar ile saha arasında zincir | orta |
| 7 | Swarm senin izinden kopar | Saldırı oyuncudan doğar | küçük |
| 8 | B1 çim birleştirme | Sakin, sürekli, zeminin kendi deseni | orta |
| 9 | Doğuş dosyası | Uyarı aynı zamanda sayaç | küçük |
| 10 | Klasör kopyalama | İki klasörü birbirine bağlar | orta |
| 11 | Solitaire kulak arkası | Kısa sihirbazlık | küçük |
| 12 | B2 kaçan çiçek | Sevimli, ama kenarda kalır | orta |
| 13 | Kırpma, Kurulum, Seç ve sil | Var olan olaya giriş ve çıkış | küçük |

## Bölümler
| | Ana hareket (sürekli) | Arka plan hikâyesi | Süre |
|---|---|---|---|
| **B1 Çim birleştirme** | Disk birleştiricisi gibi, bir satırın kareleri sırayla komşu tonu alır | Satır çite varınca oradaki MSN kelebeği kalkar. Konduğu yerdeki satır sıradaki satır olur | kare 0,24 sn, satır ~3,6 sn, uçuş 0,48 sn |
| **B2 Kaçan çiçek** | Mor çit bir çiçeğini kopyalar, yanına yapıştırır, duvar boyunca ilerler | Son yeşil çiçek yerinden itilir, kenardan yuvarlanır, ileride kök salar, kopyalar yine gelir | yapıştırma 1 vuruş, yuvarlanma ~4,5 birim, 1,4 sn |
| **B3 Dama rafları** | Dama satırları birer kare yana kayar. Tek satırlar kayınca desen kısa süre dikey şerit olur, çiftler kayınca yine dama | Kayan satırdan taş taşar, kafaların üstünden atlar, karşı duvara girer, o satırı iter, yeni taş çıkar | kayma 0,24 sn, 2 vuruşta bir; atlayış 0,48 sn |
| **B4 NOT düşer** | Duvarda sırayla bir NOT kopar, geriye FOUND! kalır | Duvar bulunur: orada çit açar, kelebek çıkar. NOT geri tırmanır, çit silinir | gevşeme 0,24, düşme 0,36, döngü 8 vuruş (3,8 sn) |

**Oyuna bağ:** öldürme ana hareketi o noktadan tetikler (B1 satırı oradan başlar, B4'te en yakın NOT düşer). Olay sürerken ana hareket bekler. `Juice.Motion` sıfırsa son karede durur.

**Örtü (makette, oklar dahil, oyun alanında değişen piksel):** B1 %9,5 · B2 %2,0 · B3 %3,1 · B4 %2,8. Sınır %20. B1'deki değişim örtü değil, zeminin kendi iki tonudur.
**Kurallar:** taş ve NOT mermilerin ve kafaların altında çizilir, oyuncuya 1,2 birimden fazla yaklaşmaz, çarpışması yoktur. (Panoda taş, atlayış okunsun diye kafanın üstünde gösterildi.) B3 taşının kenarı gri, tehlike sanılmasın.

**Shader (`Rot.shader`):** B1, B3 hücre ya da satır başına UV kayması. Alfa özgün UV'den, yalnız rgb kaymış UV'den alınır; siluet ve çarpışma değişmez. B2 kopyaları ve B4'teki NOT ayrı sprite. NOT, B4 duvar çiziminin kopyasından kesilir; altı #EBEBEB (duvarın o alandaki beyazı) ile örtülür.

## Olaylar
| Olay | Giriş | Çıkış |
|---|---|---|
| Seç ve sil | El önce kendi kafasını seçer, vazgeçer, sana döner. 0,4 sn (elin mevcut geliş süresi) | Silinen dikdörtgen kalkar, altta masaüstü duvar kâğıdı. Eğri yapıştırır, düzeltir. 0,7 sn |
| Solitaire | El kartı bir kafanın kulağının arkasından çeker. 0,5 sn (0,9 sn'lik yol uyarısının içinde) | Kopyalar ters sırayla ele toplanır. 0,6 sn. Kart kesildiyse domino gibi devrilir |
| Swarm | İmleçler oyuncunun son 2 sn'lik izinden kopar, halkadaki yerlerine gider. 0,8 sn (mevcut nişan süresi) | Geçen imleç beyazlar, kum saati alır, kapanır. 0,6 sn. Beyaz = artık zararsız |
| Kurulum | Çubuk %100 yazar, bloklar dökülür, %40'a iner (gerçek başlangıç). 0,6 sn | Kalan bloklar tek tek coine döner. 0,7 sn |
| Mavi oda | Bölümün ana hareketi 0,35 sn donar. Şeritler jaluzi gibi döner. 0,75 sn | Oyuncu maviyi imleciyle siler. 1,2 sn sonra kalanı kendi kapanır. Bu sırada hasar yok |
| Kırpma | Beyaz fotoğraf kenarı eğri düşer, düzelir, köşe tutamaçları oturur. 0,6 sn | Bantlar çekmece gibi kapanır, biri elini sıkıştırır. 0,5 sn |

## Arenadaki nesneler
| Nesne | Masaüstü nesnesi mi | Şakası ve tepkisi | Yeni parça |
|---|---|---|---|
| **Kum saatli pencere** ★ | Evet | "Yanıt Vermiyor": kesik işlemez, beyaz tık olarak üstünde birikir (en çok 5). Kum saati dönünce (2 sn'de bir) hepsi bir anda oynar, pencere sarsılır | `queued_click` |
| **Klasör** ★ | Evet | Kağıtlar iki klasör arasında durmadan kopyalanır. Biri kırılınca havadakiler geri dönüp öbürüne tıkılır, o şişer. Tek klasörlü odada kağıt kendi içine döner | `spawn_full` küçük boyda |
| **Tehlike karosu** ★ | Hayır, dama deseniydi | Mayın Tarlası. Kapalı: soluk zemin, sakin yüz. Uyarı: bayrak ve şaşkın yüz. Açık: kırmızı. Oyuncu yanarsa yüz ölür, oda bitince gözlük takar | `ms_floor_off/on`, `ms_flag`, `ms_face_*` |
| **Mayın** ★ | Yarım | Aynı oyundan: ömrü boyunca 3, 2, 1 sayar (1,5 sn) | `ms_num_1/2/3` |
| **Mermi** ★ | Hayır, düz toptu | Okunmamış bildirim. Aynı kafa kesilmedikçe her salvoda sayı artar (1, 2, 3), kesince sıfırlanır. Büyük mermi 99 | `bullet_1/2/3`, `bullet_big_99` |
| **Doğuş işareti** ★ | Hayır, boş kareydi | Boş dosya aşağıdan dolar (0,55 sn, mevcut `SpawnMarker`), çift tıklanır, kafa fırlar | `spawn_empty`, `spawn_full` |
| **Uyarı işareti** ★ | Hayır | Windows "imleci bul" halkası. Vurulacak noktada kalır; kaçınca eski yerini gösterir | `locate_ring` |
| **Coin** | Evet, imleçli disk | "Simgeleri otomatik düzenle": düşen coinler 0,12 sn ızgaraya dizilir, sonra köşeye uçar. Toplam 0,55 sn aynı | yok |
| **Anahtar** | Evet | Parola: arkasında her vuruşta bir siyah nokta yazılır (en çok 4), kapı açılınca silinir | `key_dot` |
| **Kapı rozetleri** | Evet | Masaüstü kısayolu. Kilitliyken çarpılırsa yanlış parola gibi iki yana sallanır (0,3 sn) | `shortcut_arrow` |
| **Ölüm parçaları** | Yarım | Kafa olduğu gibi kalır. Saçılanlar dosya kırıntısıdır, durunca buruşup geri dönüşüme gider | `scrap_text`, `scrap_title` |

★ panoda çizili (mayın ile uyarı işareti tek panelde). Alan, çarpışma, hasar ve zamanlama değişmiyor.

## Parçalar
22 PNG, 256 px = 1 birim, en çok 4 düz ton. 20'si saydam zeminli, 4 px beyaz kenar ve siyah konturlu.
- `ms_floor_on/off` saydam değil: 2x2 hücrelik döşeme. Beyaz kenarı alanın çevresine `Fx.Edge` verir. Hücre boyu alana **tam sayı** sığacak şekilde ayarlanmalı (panoda 0,4 birim), yoksa hücre yarım kalır.
- `locate_ring` konturlu beyaz halka, ek kenarı yok. `key_dot` kenarı 5 px.
- `bullet_*` tuvali ve top boyu mevcut mermiyle aynı.
- Rakam ve "99" dışında görsele gömülü yazı yok; rakamlar iki dilde ortak. Yeni metin anahtarı gerekmiyor.

## AÇIK SORULAR
1. **B4'te yeşil çit.** `bs3_ad.md` "B4'te yeşil 0" diyor; NOT fikri kısa süre bir yama açıyor (maketteki en geniş anda duvarın %7,6'sı). a) 2 vuruşluk istisna **(Önerilen: şakanın sonucu bu)** b) Yeşil yerine dama yaması: kural korunur, şaka zayıflar c) Açık bırak.
2. **Mayın Tarlası yüzü.** Sanatçı daha önce yüzlü nesneleri ve şeker rengi sarıyı reddetti. Bu yüz oyunun gerçek düğmesi ama aynı itiraza açık. a) Yüzsüz, yalnız bayrak ve mayın **(Önerilen: bilinen geri bildirime uyar, okunurluğu bozmaz)** b) Yüzle c) Açık bırak.
3. **Mermi sayısı.** 0,22 birimlik topta rakam yaklaşık 20 px kalıyor, hızlıyken okunmayabilir. a) Oyunda bir ekran görüntüsüyle bak **(Önerilen)** b) Yalnız büyük mermide kullan c) Açık bırak.
