# Yönetmen: sahneleme ve göz

Ölçüler 1920×1080. Süreler başlangıç değeridir, testte ayarlanır. Film şeritlerinde hareketi kareden okudum.

## A. Üç kök neden
1. **Olay gözün olmadığı yerde geçiyor.** Göz kılıçta; hasar alt solda, ödül alt sağda, söz sağ altta, hedef üstte.
2. **Sebep ile sonuç aynı karede değil.** Pencere kırılıyor, bar kayboluyor, can düşüyor; kimin yaptığı görünmüyor.
3. **Derinlik kuralı yok.** Reklam düşmanın altında, kamyon yandan, zemin tepeden; ön ve arka karışıyor.

## B. Öneriler

### 1-3 Açılış
**Bulgu:** Açılış silinmemiş. `MainMenuScene` içindeki "İntro" (Mindows XP logosu, yapımcılar, yükleme çubuğu) yerinde duruyor. `İntroController` onu Start'ta kapatıyor. Sahnedeki eski süreler: 1 sn siyah, 4 sn logo, 2 sn kararma. Yeniden çizme, geri aç.

Göz yolu: çubuk → aynı noktadaki mor kutu → fotoğraf → oyun simgesi. Kamera sabit.

| # | Sn | Görünen | Göz | Neden |
|---|---|---|---|---|
| 1 | 0,0-1,0 | Siyah, ses yok | Orta | Başlangıç duygusu |
| 2 | 1,0-4,2 | Ada'nın Mindows ekranı, mavi kutular akıyor | Çubuk | Tanıdık, güvenli |
| 3 | 4,2-5,0 | Son geçişte üçüncü kutu **mor**. Çerçevenin sonunda duruyor | Mor kutu | Tekrarın kırılması dikkat çeker |
| 4 | 5,0-5,6 | Logo kararıyor, mor kutu **yerinde kalıyor** | Mor kutu | Virüs kesmeden sağ çıkıyor |
| 5 | 5,6-7,0 | Temiz masaüstü, XP açılış sesi. Kontrol oyuncuda | Kutu | Önce düzen görülmeli ki bozulsun |
| 6 | 7,0-8,2 | Yalnız Sıraç'ın penceresi açılıyor | Yüz | Neyi kurtaracağız |
| 7 | 8,2-9,2 | Kutu üç sıçrayışta fotoğrafın köşesine gidiyor, kilit oluyor | Kilit | Suç oyuncunun önünde işleniyor |
| 8 | 9,6 | Balon: "Fotoğrafın bende. Gel de al." Kapatılana dek kalıyor | Balon | Tek söz, tek amaç |
| 9 | 15 | Oyuncu bir şey açmadıysa İmlecin Laneti simgesi bir kez zıplıyor, sonra 10 sn'de bir | Simge | Pencere açmadan yol göstermek |
| 10 | Oyuncu girince, 0-1,2 | Oyun penceresindeki çim büyüyüp ekranı dolduruyor, ok kılıca dönüyor | Kılıç | Aynı el, yeni alet |
| 11 | 1,2-2,2 | Boş oda. Altta yalnız can | Kılıç | Nefes |
| 12 | 2,2 | Tek düşman, kılıçtan 500 px ötede | Düşman | Tek dikkat noktası |
| 13 | İlk kesik | 0,08 sn donma, "+5" kesikten çıkıp coin sayacına uçuyor; sayaç **o an** ekrana giriyor | Kesik → sayaç | Her gösterge ilk işiyle tanışır |

Tık 1-4'ü geçer. Oyun her açıldığında bir kez oynar; odadan dönünce oynamaz.
**Play:** Editor hep MainMenuScene'den başlasın; patron testleri hariç.

### 8-9 Hansette'nin imleci
Boy 48 px (şimdi yaklaşık 170). Sürekli isim yok. Yalnız iş yaparken sarı XP ipucu kutusu: "taşıyor", "kilitliyor".

### 10 Kamyonun yerine
- **a (oyum):** Odayı zemin temizler. Son düşmanın öldüğü kareden çim dalgası 0,9 sn'de kapılara yürür, kâğıt ve kırıntıyı önüne katar. Değdiği kapı açılır. Göz son kesikten çıkışa kendiliğinden gider ve Ada'nın sevdiği zemin iş görür.
- **b:** Kırıntılar 0,5 sn'de kılıca çekilir. Kolay, ama kapıyı göstermez.

Masaüstünde kamyonun yerine hiçbir şey gelmez.

### 13-14 Dövüşte pop-up
1. **0,00:** İneceği yerde 4 px kesik çizgili pencere çerçevesi belirir. Kılıçtan en az 260 px uzakta.
2. **0,45:** Pencere 1,15'ten 1,0'a 0,12 sn'de iner. En çok 460×340 px. Düşman, mermi ve tehlikenin üstünde, göstergelerin altında. Sert gölge: 10 px sağ-alt, siyah %35, bulanıklık yok.
3. **İniş anı:** Altındaki düşmanları kenara **iter**. Arkasında gizli tehdit kalmaz.
4. **Dururken:** Duvardır. Mermi çarpınca camına yapışır, düşman çevresinden dolaşır.
5. **Kesmek:** Düğmesi sayaçtır: "Kapat (3)", "Kapat (2)", "Kapat (1)". Birinci kesik başlığı düşürür, ikinci çerçeveyi yamultur, üçüncü ikiye böler.
6. **Ödül:** "+15 coin" pencerenin ortasında 0,6 sn durur, sonra sayaca uçar.

Aynı anda bir tane; 4. bölümde iki. Oda bitince kaybolmaz: "Kapat (1)" olur, istersen kesersin; kapılar açıktır.

### 15 Duvarda el ve kılıç ayrılınca
Kılıç kenarda durur ve kayar. El duvarın içindeyse orada 28 px boş çerçeveli sade ok görünür. Hasar yalnız kılıçta hesaplanır.
- **a (oyum):** El açık alana çıkınca kılıç 0,08 sn'de ona gelir; bu dönüş kesmez, duvardan geçmez, kenarını dolaşır.
- **b:** Arada gergin ip. Hoş ama ekrana bir çizgi daha ekler.

### 17 Hasar almak
- **a (oyum): Windows yanıt vermiyor.** 0,12 sn her şey durur ve oda griye döner. Yalnız **kılıç ile ona vuran şey** renkli kalır. Kimin vurduğu tek karede okunur, renk körlüğünde de çalışır. Ardından kılıcın üstünde 52 px "−14" 0,7 sn kalır; can çubuğundan kopan dilimler düşer. Dokunulmazlık boyunca kılıç ikiye kırık durur (`cursor_broken` hazır), bitince kapanır.
- **b:** Ekran kenarında 40 px kırmızı mürekkep çerçeve. Tanıdık, ama suçluyu göstermez.

Hansette'nin seçme sahnesi de griyi kullanıyor. Orada griyi koyulaştırmayla değiştirelim; gri yalnız hasar demek olsun. Kalkan yazısı ortada değil, kılıcın üstünde: "Engellendi". Az hareket ayarında donma yok, gri kalır.

### 18, 27 Göz bölgesi
Kesik, can ve coin sayıları olayın yerinde doğar, en çok 0,7 sn. Dövüşte sağ alttaki balon çıkmaz; Hansette sözünü kendi imlecinin ipucu kutusunda söyler. Balon masaüstüne ve patron girişine kalır.

### 23 Kart sahnesi
Büyük pencereyi kaldır. Oda düz %70 kararır, ortada üç kart: 400×600 px, arada 60 px.
- **Kart:** Üst üçte iki güç (ikon 200 px, ad 44 px, tek satır 30 px). Alt üçte bir Hansette'nin mor parçası. Arada **delikli yırtma çizgisi**.
- **Üstüne gelince:** Kart 24 px kalkar, öbürleri %45'e söner.
- **Seçince (1,2 sn):** Kart ortaya gelir (0,2). Hansette'nin eli mor parçayı **yırtar** (0,4). Parça Virüs göstergesine uçar, gösterge artar (0,3). Güç ikonu alt çubuğa düşer (0,3).

"Hansette de alır" cümlesi gerekmez; aldığını görürüz.
Örnek, Çatalla: "Kesiğin yandakine sıçrar" / "İlk ölen ikiye bölünür".

### 29 Masaüstünün çürümesi
Zeminin 108 px karesiyle, sol alttan sağ üste:
- **2. bölüm:** Tepe mor çime döner, gökyüzü sağlam.
- **3. bölüm:** Mor-siyah dama gökyüzünün yarısını yer. Görev çubuğu bölüm rengini giyer.
- **4. bölüm:** Beyaz. "Duvarkağıdı.PNG BULUNAMADI!" Yalnız sağ üstte son bir parça gökyüzü kalır.

Dönüşte önce eski hali 0,6 sn görünür, sonra kareler 1,4 sn'de çevrilir: bozulma **izlenir**. Sınırda her 0,5 sn'de 2-3 kare oynar. Pencere içleri ve simge adları temiz kalır. Sahnedeki "Desktop Level 2/3" ve `ds_` görselleri başlangıç olsun.
Ölçüt: **a (oyum)** ulaşılan en ileri bölüm; **b** son oyunun bölümü. Ada "4. seviyeye kadar gelmiş birisi" dedi. Zaferden sonra temizlenir.

### 21 Perspektif hataları
| Ekran | Hata | Düzeltme |
|---|---|---|
| Oda, kamyon | Tepeden zeminde yandan araç | Sil |
| `tam_L1_reklam` | Pencere yerde yatıyor, kafa üstünde yüzüyor | 13'teki katman |
| `tam_L3` | Güvenlik Duvarı'nın gölgesi yok, zemine değmiyor | Ortak gölge |
| `tam_masaustu_2` | Uzak tepede simge boyunda çiçekler; çalı ne önde ne arkada | Çalıyı kaldır, 29'daki kareler gelsin |

**Ortak gölge:** Ada'nın kafalarından gözle ölçtüm: genişlik gövdenin %75'i, yükseklik genişliğin üçte biri, aynı koyuluk. Yerde duranda gölge tabana değer, uçanda 20 px altındadır.

## C. Yeni fikirler
1. **Mor kutu** (küçük): 3-7. çekimler. Virüs yükleme çubuğundan girer.
2. **Kapanış açılışa bağlansın** (küçük): Son patron ölünce ekran kararır, projedeki XP kapanış sesi çalar, Mindows yeniden yüklenir. Bu kez bütün kutular mavi. Sonra bugünkü final.
3. **Suçluyu çerçeveler** (küçük): Ölünce Hansette son vuranın çevresine kutu çizer, 0,8 sn, sonra sonuç penceresi.
4. **ekran_1.png** (orta): Patronun son kesiği gerçek ekran görüntüsü olur, masaüstüne dosya olarak düşer, açılır.

## D. Silinecekler
- Kamyon, iki yerde de.
- Masaüstünde çalı, yaslanan fotoğraf, dökülen harfler.
- Açılışta kendiliğinden gelen reklam yığını. İlk pop-up ilk oyundan sonra gelsin, kapatılana dek kalsın.
- Dövüşte sağ alt balon ve ortadaki siyah yazı şeridi.
- "Üstünden geç. Kırmızıdan kaç." İlk odadan sonra yalnız "Kalan: 3".

## E. Yayını durduracağım tek şey
**17, hasar.** Sınama: alt çubuğu kâğıtla kapat, üç kişi birer oda oynasın. Kaç kez ve neyden vurulduklarını söyleyemiyorlarsa yayın yok.
