# His yönetmeni raporu: "oyuncu feedback'i yok"

Sayılar başlangıç ayarıdır. 1 birim = 108 px. Kod ve kareler okundu; oyun oynanmadı.

## A. Üç kök neden

1. **Tepki var, ama göz orada değil.** Hasar ekran kenarında ve sol altta gösteriliyor; oyuncu kılıca bakıyor. Kılıçta ise yalnız resim soluyor, beyaz kenar solmuyor: hasar alınca kılıç *parlıyor* (`tam_L2_kartlar.png`).
2. **Farklı olaylar aynı dili konuşuyor.** Kalkan, sekme ve kurulum çubuğu aynı kısık kılıç sesini çalıyor; hepsi beyaz kırıntı atıyor.
3. **Olaylar sonuçsuz bitiyor.** Son düşman ölünce `StopAll` çubuğu ödülsüz ve sözsüz kaldırıyor; kırılan pop-up da bir şey vermiyor.

## B. Öneriler

### 17, 18, 19, 14, 16: geri bildirim tablosu

**Kural: her olayın yalnız ona ait bir imzası var.** Sayılar kılıcın 60 px üstünde, koyu konturlu, işaretli (+/−). Renk tek başına anlam taşımaz.

| Olay | İlk 100 ms | Sonraki 300 ms | Sonra | İmza |
|---|---|---|---|---|
| **Kesik değdi** | Bugünkü 25 ms donma, esneme. Beyaz "10", 34 px, kesik yönüne fırlar | 0,5 sn içindeki kesikler aynı sayıda toplanır: 10, 20, 30 | Yüz bozulur (var) | Tırmanan kılıç sesi |
| **Kesik sekti** | Donma yok. Kılıç 24 px geri teper | Hedef 10° sallanır, kilidi parlar | – | Tok ses (Thud, perde 1,6); **sayı yok** |
| **Öldürme** | 40 ms donma, beden kesik yönüne uçar | Coin simgesi + "+25", 48 px | Coin çubuğa varınca sayı artar | **Zemin yeşerir** (var, yarıçap 1,4 → 1,8) |
| **Pop-up 1. kesik** | Kesik çizgisi pencerede kalır, pencere 6 px itilir | "_" düğmesi kopup düşer | Çizgi durur | Tık, perde 1,0 |
| **Pop-up 2. kesik** | İkinci çizgi | "□" düşer, pencere 7° yamulur | Yamuk kalır | Tık, perde 1,2 |
| **Pop-up 3. kesik, kırıldı** | X düğmesi basılı görünür, 60 ms donma | Pencere son çizgiden ikiye ayrılır. "+15" | 3 coin uçar, yol açılır | Pop + kağıt |
| **Coin** | Simge sıçrar | Çubuğa uçar | Sayı varınca artar (var) | Yükselen tık (var) |
| **Hasar** | 110 ms donma. Kılıç kırmızı #EE222B kenar giyer. "−10", 56 px | **Müzik 0,25 sn susar.** Vuran şeyden kılıca kırmızı çizgi | Kılıcın altında 96×12 px can çubuğu 1,2 sn durur, giden parça düşer | Sessizlik |
| **Az can (≤30)** | Mini çubuk kalıcı olur | Her vuruşta kalp gibi atar | Kılıcın altında zemin 2 vuruşta bir çatlar | Kısık kalp tıkı |
| **Can yenileme** | "+5" ve kalp, 48 px | Yeşil blok kılıçtan can çubuğuna uçar | Blok yerine oturur | **Kılıcın altında çim açar**, iki yükselen nota |
| **Kalkan** | 96 px kalkan önde belirir. Beyaz **"0"** | Kalkan ikiye ayrılır, yakın mermiler silinir (var) | Yuvası söner | Tok metal |
| **Duvara bastırma** | Kılıç durur, duvara paralel yatar | Hızla artan kağıt kırıntısı | Aşağıda, 15 | Sürtünme tıkları, en çok 12/sn |
| **Kurulum çubuğu kesildi** | İki mor blok çubuktan kopar | Bloklar yere düşer | Yüzde geriler | Tık, her kesikte incelir |
| **Kurulum bitti** | Pencere donar | "Kurulum iptal edildi. +40" | 1,2 sn okunur, sonra düşer | Upgrade alma sesi |
| **Dosya kırıldı** | 3. vuruşta kapak açılır | Kağıtlar + "+5" coin | Kalpli dosyada can çıkar | Kağıt + pop |
| **Lanet alındı** | Hansette kartın alt yarısına tıklar | Kart yatay yırtılır: güç çubuğa, lanet kılıca uçar | Virüs çubuğu dolar | Kalın Thud |

- **16:** Düşmanlar önce ölürse çubuk kaybolmaz: "Yarıda kaldı. +20". Dolarsa: "Hansette kuruldu." ve mermiler. +15, +5 ve +20 denge kararıdır; oyun tasarımcısı onaylasın.
- **19, can kaynağı:** *a)* oda bitince +5. *b)* Klasör yığınlarının birinden **kalp ucu görünür**, kıran +5 alır. **Oyum b:** Ada "dosyaları kırıyorum, bir şey çıktı, anlamadım" dedi; bu ikisini birden çözer. Bugünkü +2 can hissedilmez; çubukta bir blok 5 candır.
- **Hareketi azalt:** sayı, renk, çizgi ve ses kalır; tepme, sallanma ve donma gider.
- **Hata:** hasar yanıp sönmesi saniyede 5 kez; D012 sınırı 3. Yerine 1 sn sabit kırmızı kenar.

### 13 ve 15: duvarlar

**Tek kural: düğmesi olan pencere kırılır, düğmesi olmayan duvardır.** Kum saatli donmuş pencereler gerçek duvar olur. Pop-up üç düğmesiyle gelir; kalan düğme, kalan kesiktir. Yazı gerekmez.

**El ile kılıç ayrılınca:** kılıç duvarda kalır. Elin olduğu yerde lanetsiz, **düz beyaz Windows oku** çıkar (32 px). Laneti duvar tutuyor, altından gerçek imleç görünüyor. Ok kesmez ve hasar almaz; vurulabilen yer hep kılıçtır.

- Boşta gecikme sıfır. Kılıç duvar boyunca elin izdüşümünü izler, köşede kurtulur.
- Köşeden çıkınca 60 ms'de ele döner, %8 aşar. Bu dönüş de keser.
- Açıklık 160 px'i geçerse pencere başlığı "(Yanıt Vermiyor)" olur. XP'nin gerçek davranışı.
- Kilitlenme önlemi: 1,2 sn ulaşamazsa kılıç kesmeden ele atlar.
- Hızlı fare duvarı atlamasın: kontrol noktayla değil, yolun tamamıyla.
- Pop-up kesiği, el pencere kenarını 8 birim/sn üstünde geçince sayılır. Yavaşsa yalnız bastırır.

### 22: oyuncunun imleci

Bugünkü kenar, resmin 8 kaymış beyaz kopyası (5 px); fırça ucunu yutup çıkartma gibi gösteriyor.
- *a)* Yalnız XP imleç gölgesi. *b)* Düşmanların kuralı: 1. bölümde 3 px koyu çizgi; 2. bölümden sonra dışına 2 px beyaz. İkisinde de 6 px sağ-alta sert gölge. **Oyum b:** 3. ve 4. bölümün koyu zemininde koyu sap kaybolur.
- **Hareket:** eğim 18°'de kilitleniyor ve savuruşta hemen sınıra vuruyor; her kesik aynı poz. Hızlı savuruşta uç yöne 40°'ye kadar dönsün, durunca bir kez aşıp otursun (3,5 Hz, sönüm 0,35). Vuruş noktası kıpırdamaz.

### 8 ve 9: Hansette'yi canlı yapan

İsim etiketi gitsin. Boy 48×68 px. **Oyunculuğu Windows imleç takımı yapsın:**

| Hâl | İmleç |
|---|---|
| İzliyor | Ok |
| Saldırı hazırlıyor | Kum saati (gerçek uyarı) |
| Kutu çiziyor | Artı |
| Pencere taşıyor | Dört yönlü ok |
| Kilitliyor | Yasak işareti |
| Sen ona vurdun | Soru işaretli ok, 0,8 sn |

- **Fare gibi gitsin, yay gibi değil:** hızlı atılış, %6 aşma, küçük düzeltme, 120 ms duraksama, tık. Bugün yayla süzülüyor; yapaylık oradan geliyor.
- **Sıkılınca** boşluğa küçük seçim kutuları çizer. Ada bunu sevdi.
- **Hasar aldığında** yerinde 5 kez hızlı sallanır: gülüyor. Bildirim gerekmez.
- **Her olay onun tıkıyla başlar.** Kendiliğinden beliren hiçbir şey yok.
- **İpucu:** bir iş yaparken 0,5 sn durursa sarı XP kutusu (#FFFFE1, 1 px siyah): "Siliniyor…", "Taşınıyor…". Adı değil, işi yazar.

### 20 ve 23

- **20:** Fırlatılan X, Hansette'nin pop-up'ına çarparsa onu kapatır. Düşmanı kendi penceresine nişanlatırsın.
- **23:** Lanet her tetiklendiğinde simgesi olay yerinde 48 px, 0,5 sn görünür. İkiye bölünen düşmanın üstünde bölünme laneti çıkar; bedel oynarken öğrenilir.

## C. Ada'nın istemediği ama seveceği

1. **Yaylı kesik:** kılıcı duvara dayayıp eli gerersin, köşeden kurtulunca 1,5 kat keser. *Küçük.*
2. **Kendi çizginden kırılma:** pop-up gerçekten son kesiğinden ikiye ayrılır. *Orta.* Yetişmezse hazır iki parça.
3. **Odanın son kesiği** çıkana kadar zeminde yarık olarak kalır, içinden çim görünür. *Küçük.*
4. **Hansette'nin elindekini düşürtmek:** taşırken vurursan pencere düşer, coin saçar. *Küçük.*
5. **Düşmanların bakışı:** hasar alınca bütün kafalar bir an sana döner. *Küçük.*

## D. Silinsin

- "Kalkan darbeyi engelledi" levhası: dövüşün ortasında 510 px. Yerine "0".
- Kesiği körelten gri kılıç hâli ve "Pencereler kesiğini köreltir" bildirimi. Duvar bunu anlatıyor.
- Hasar, az can ve boşa savurma bildirimleri. Tepkiyi imleç oynar.
- Hansette'nin isim etiketi. Sağ kenarda sürekli yarı saydam beklemesi.
- Zemindeki, altından geçilen reklamlar. Ya duvar ya hiç.

## E. Yayını durduracağım tek şey

**Hasar testi.** Can göstergesi kapatılır, oyuncu 10 darbe alır, her birinde "vuruldum" der. 10'da 9'un altı yayınlanmaz. Bir kez sesli, bir kez sessiz denenir. Öbür her şey bunun üstüne kurulur.
