# Virüs reklamları (bs6)

Pano: `art6/ads_pano.png`. Görseller: `art6/ads/` (16 PNG, 2x). Maket; Unity'de ve hareketli olarak denenmedi. Süre ve sayılar başlangıç değeridir.
**Ortak fikir:** şaka reklamın kendisinde değil, onu kapatma eyleminde. Oyuncu ne kadar temizlemeye çalışırsa virüs o kadar memnun olur.

## Elenen klişeler
Bölgendeki yalnız imleçler · 1.000.000'uncu ziyaretçi · bedava imleç · RAM indir · kafa büyütme · çarkıfelek ve kumar · "bilgisayarında virüs var" taraması · bedava telefon · yanıp sönen yıldız patlaması · geri sayım sayacı.
Marka: MSN kelebeği, panda ve XP simgeleri kullanılmadı. "Sahibinden" gerçek bir site adı olduğu için metinden çıkarıldı.

## Reklamlar
Yazı alanı **2x PNG pikseli**, sol üstten `x, y, g, y`. Ekranda yarısı. Punto da 2x; örnekler TR ve EN'de bu alana sığdı, zemin düz, kontrast en düşük 6,2:1.

| # | Dosya | Boy (1x) | Yazı alanı ve punto | TR | EN |
|---|---|---|---|---|---|
| 1 | `ad1_kart` + `ad1_damga` | 420x260 | 36,22,768,126 · 50 beyaz | 10 pencere kapat, 11. pencere bedava! | Close 10 windows, get the 11th free! |
| 2 | `ad2_satilik_x_a/b` | 300x300 | 30,22,540,128 · 46 siyah | Satılık kapatma düğmesi. Az basılmış. | Close button for sale. Barely pressed. |
| | | | etiket 470,284,82,48 · 34 siyah (yalnız a karesi) | 2 X | 2 X |
| 3 | `ad3_klasor_a/b` | 420x260 | 30,16,780,84 · 48 siyah | Acil satılık klasör | Folder for sale, urgent |
| | | | tabela 512,190,280,142 · 36 siyah | 2 alt klasör, çit manzaralı | 2 subfolders, hedge view |
| 4 | `ad4_once_sonra` | 420x260 | 24,20,390,110 · 42 siyah | 7 günde damalı cilt! | Checkered skin in 7 days! |
| | | | sol 76,434,260,50 · 38 siyah | Önce | Before |
| | | | sağ 506,434,260,50 · 38 siyah | Maalesef | Sadly |
| 5 | `ad5_coin_banner` + `ad5_coin_a/b` | 640x120 | 24,24,524,192 · 50 siyah | Coini yakala, coin senin! | Catch the coin, keep the coin! |
| 6 | `ad6_bekleme_a/b` | 420x260 | 26,20,520,140 · 48 beyaz | Beklemekten sıkıldın mı? Daha iyi bekle. | Tired of waiting? Wait better. |
| | | | 56,396,208,104 · 36 siyah | Bekle | Wait |
| | | | 316,336,208,164 · 36 siyah | Bekle Plus | Wait Plus |
| | | | 576,276,208,224 · 36 siyah | Aile boyu bekle | Family size wait |
| 7 | `ad7_destek_a/b` | 300x300 | 24,14,300,122 · 38 siyah | Uzaktan destek | Remote support |
| | | | 30,484,540,104 · 42 siyah | Bağlanmanıza gerek yok. İçerideyiz. | No need to connect. We are inside. |
| 8 | `ad8_engelleyici_a/b` | 640x120 | 500,24,750,192 · 52 siyah | Reklamlardan bıktın mı? Bu reklama tıkla! | Sick of ads? Click this ad! |

## Davranış
| # | Boşta hareket | İçine basınca | X ile kapatınca |
|---|---|---|---|
| 1 | Son damga vuruşta bir hafif zıplar | Kart sallanır, damga vermez | Kapanmaz sayılır: **her kapatılan pencere** karta bir damga basar. 10 damgada ödül olarak yeni pencere açılır, kart sıfırlanır |
| 2 | a/b, 1,2 sn'de bir basılır | b karesi, tık sesi, yanında aynı reklamdan bir tane daha | Normal kapanır. Sahte X ile gerçek X farkı şakanın kendisi |
| 3 | 3 sn'de bir b: ev sahibi 0,6 sn bakar | Kapı açılır gibi b karesi, klasörden küçük bir reklam çıkar | Bir "alt klasör" açılır: aynı reklam %70 boyda, en çok 2 kez |
| 4 | Ok sağa 6 px gider gelir (kodla tüm görsel 1 derece sallanabilir) | Pencerenin çerçevesi 1 sn sonraki bölümün çerçevesine döner | Normal kapanır |
| 5 | Coin a/b ile kesik çizgide zıplar | Coin imleçten kaçar, sağdaki ele girer. 3 denemede yakalanırsa gerçekten 1 coin | Coin kapanan pencereden düşer, en yakın pencereye atlar |
| 6 | a/b, 2 sn'de bir kum saatleri döner | Pencere 1 sn donar, sonra teşekkür eder gibi zıplar | Kapanmadan önce 0,5 sn bekletir. Bir kez |
| 7 | a/b, 0,3 sn arayla iki sallanış, 1,5 sn dur | El ahizeyi kapatır, köşeden yeni pencere atar | Yeni pencereyi el **oyuncunun imlecinin yanına** koyar |
| 8 | b karesi 2 sn'de bir: kalkana bir reklam daha yapışır | 2 yeni reklam | 1 yeni reklam. Bu sonuncuysa hiçbir şey açılmaz, kısa sessizlik |

**Kare yerleşimi (2x):** Damga 120x120, merkezleri x = 128, 232, 336, 440, 544; y = 256 ve 374; her biri −18 ile +14 derece arası eğik. Coin 180x180, sol üstü y = 14, x 640 ile 980 arası.

## Yığılma ritmi (öneri)
1. **Merak:** tek pencere, köşede. X çalışır, 0,25 sn'de kapanır.
2. **Pişmanlık:** kapanınca 0,3 sn sonra 1 yeni, sonraki kapanışta 2 yeni. Her yenisi öncekinin üstüne, 40-80 px kayık.
3. **Yığın:** en çok 8 açık pencere. Sınıra gelince yenisi en eskisini öne getirir.
4. **Rahatlama:** toplam 12 kapatmadan sonra hepsi birden domino gibi kapanır, her pencere bir coin düşürür. Kaçış hep var; sonsuz döngü yok.

Hızlı kapatma da işe yarasın: 1 sn içinde art arda kapatılan 3 pencere yeni açmaz. Böylece oyuncu virüsün ritmini bozmayı öğrenir.

## Kurallar
- Pencere can yakmaz, kırmızı yok (kırmızı = hasar). X oyunun mevcut parçasıdır.
- Panodaki 8 pencere arenanın çoğunu örtüyor. **Dövüş sürerken bu kadar yığılmamalı:** oyuncunun çevresi (yarıçap ~220 px) boş kalsın ya da büyük yığın masaüstünde ve oda arasında gelsin.
- Aynı reklam aynı anda iki kez açılmaz (2 ve 3'ün kendi şakası hariç).
- `Juice.Motion` sıfırsa a karesi durur, kapatma davranışı aynı kalır. b karesi hiçbir reklamda saniyede 3'ten sık değişmez (7: 0,3 sn sınırda, sakin modda kapalı).
- Yazılar koddan, TR ve EN anahtarla. Daha uzun dilde punto 2x 26'nın altına inmesin.
- Benim çizdiğim alanlar reklam başına en çok 5 düz ton. Kafa, coin, klasör, kum saati ve el sanatçının/oyunun kendi çizimi, kendi renkleriyle.

## AÇIK SORULAR
1. **Dövüşte yığılma.** a) Dövüşte en çok 3 pencere, 8'li yığın masaüstünde ve oda aralarında **(Önerilen: okunurluk korunur)** b) Dövüşte de 8 pencere: his en güçlü, haksız ölüm riski c) Açık bırak.
2. **Reklam 4'teki kafa.** Gerçek bir arkadaşın çizimi "önce/maalesef" şakasında. Oyunun kendi bozulmuş hali ve metin kişiyi değil virüsü hedefliyor. a) Kişinin haberi olsun, sonra kullan **(Önerilen)** b) Kafa yerine klasör kullan c) Açık bırak.
