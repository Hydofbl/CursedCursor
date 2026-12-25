# FEEL_RULES — oyun hissi (game feel), juice ve polish

ART_RULES bir şeyin **doğru görünmesini**, FEEL_RULES oyunun **doğru hissettirmesini** denetler.
Temel kural CLAUDE.md §4'teki **animasyon standardıdır**; bu dosya onu oyuna özgü kararlarla genişletir. Juice bir asset özelliği değildir: hareketin, geri bildirimin, kameranın ve VFX'in içindedir.

## 0. Felsefe
- **Felsefe:** vuruş keskin ve kısa, dünya huzursuz. Oyuncunun fiili temizdir, virüsünki taşkındır (D005, D012).
- **Hedef duygu:** bunalmış ve şaşkın, ama elinin ustası.
- **Doz:** vuruşta az ve net; aralarda sürekli küçük hareket. Rapor teşhisi: vuruşlar iyi, vuruşlar arasında resim donuyor (`Docs/design/raporlar/feel_plan.md`; uygulaması sürüyor).
- **Kontrol:** imleç gecikmez, yumuşatılmaz. Ağırlık düşmanda ve odada hissedilir, elde değil.
- **Saat:** ortam hareketi müziğe (126 BPM) oturur.
- **Asla oynatılmaz:** çarpışma alanı, mermi yolu, tehlike kenarı, saldırı uyarısı, okunan metin.

## 1. Karakter hissi
- **Oyuncu bir imleçtir:** bedeni yok; kişiliğini izi, kesik ve değdiği şeylerin tepkisi taşır.
- **Düşman:** sanatçının değişmemiş kafası + tek düz Windows nesnesi (D011, geçici). Kafa esner ve eğilir, nesne ardından gelir. Kol ve bacak yok.
- **Patron:** ağır; atılış öncesi geri çekilir, inişte ezilir (sürüyor).
- **Hansette'nin eli:** sataşkan ve meraklı; oyuncunun imleci üstündeyken bırakır (D012, sürüyor).
- **Öncelik:** vuruş ve ölüm → düşman uyarısı → patron ağırlığı → oda ve kapı → arayüz.

## 2. Araçlar — hangisi ne zaman
| Araç | Ne zaman | Neden |
|---|---|---|
| **`Panpoko.Spring`** (varsayılan) | Girdiye ya da duruma tepki veren her poz kanalı: gövde, kafa, uzuvlar, ikincil parçalar, taşınan eşya | Sönümlü yay, denklemin tam çözümüyle adımlanır: her kare hızında kararlı ve **aynı** (30/60/144 FPS'te aynı aşma ve oturma). Sönüm < 1 olunca eski pozdan yumuşak çıkar, yeniyi aşar ve oturur. Parçalara farklı frekans verince parçalar sırayla gelir (overlap) |
| `AnimationCurve` | Tek seferlik, tasarlanmış hareket: UI pop, kamera punch, ödül animasyonu | Şekli elle çizilir, tuning'de durur |
| Efekt sınıfı (PROJECT.md §6) | Toz, sıçrama, sarsıntı, duman | Juice tek yerden tetiklenir |
| Kamera (PROJECT.md §6'daki kamera sınıfları) | Olay tepkileri | Aşağıdaki kurallarla |
Çıplak `Lerp` / `MoveTowards` görünür pozda **yasak** (lineer = "odun gibi"). Bütün frekans, sönüm ve eğriler `*Tuning` dosyalarında.

## 3. 12 ilke — oyunda somut karşılık
| İlke | Bu oyunda |
|---|---|
| Squash & stretch (hacim korunur) | Vurulan düşman imleç yönünde esner, yerine döner (D005); inişte ezilir |
| Anticipation | Her saldırının uyarısı; avcı 0,45 sn geri yaslanır (geçici ayar) |
| Staging | Aynı anda tek büyük virüs olayı; oda temizlenince sessizlik |
| Straight-ahead / pose-to-pose | Tek çizimler yayla sürülür (kare kare animasyon yok); alev ve toz kare kare |
| Follow-through & overlapping | Giyilen nesne kafadan sonra gelir ve sallanır; imleç geçince çalı ve düşman dalgalanır |
| Slow in / slow out | Spring sönümü ya da eğri; asla lineer |
| Arcs | Sıçrayan yürüyüş, saçılan kâğıt ve parçalar, yerine uçan anahtar |
| Secondary action | Nefes, bakış, göz kırpma, müziğe uyan salınım |
| Timing | Vuruş dondurma 0,025 sn, ölüm dumanı 40 ms sonra, son düşmanda 0,12 sn (geçici ayar) |
| Exaggeration | Virüs ve patronda yüksek, oyuncunun imlecinde yok |
| Solid drawing | 2D: siyah kontur, en çok 4 düz ton, gölgeleme yok; koyu zeminde beyaz kenar (D011, D013) |
| Appeal | Sanatçının kafaları ve XP dönemi masaüstü; tanıdık ve biraz rahatsız |

## 4. Kamera tepkileri
- **Sarsılır:** vuruş (çok hafif), düşman ölümü, darbe alma, dalganın son düşmanı, ölüm. Şiddet bu sırayla artar; darbe alma ile son düşman arasındaki denge geçici ayardır.
- **Kayar:** yalnız oda geçişinde; kamera oturana kadar hasar yok (AVK §2).
- **Hiçbir şey yapmaz:** hedefsiz hareket, coin, kart ve menü. Dövüşte yakınlaşma ve odak kayması yok (D005 kamerayı korur).
- **Bugünkü fark:** aşağıdaki 0–100 % şiddet ayarı yok; sarsıntı ve parlama ayrı aç/kapa. "Ekran sarsıntısı" kapanınca ortam hareketi de durur (`Juice.Motion`). Kapsam OPEN (D026).
- **Şiddet ayarı (erişilebilirlik):** bütün kamera sarsıntısı, flaş ve hareket bulanıklığı tek bir oyuncu ayarıyla ölçeklenir (0–100 %); 0'da tamamen kapanır. Efekt kodu sarsıntıyı doğrudan değil bu çarpanın üzerinden uygular.

## 5. Komik / karakteristik başarısızlık
- Başarısızlık virüsün şakasıdır: oyuncu masaüstüne döner, Hansette laf atar, masaüstünde iz kalır. Ton alaycı, oyuncuyu küçük düşürmez.
- Öğretir: seni öldüren kafa ve alınan kartların bedeli masaüstünde görünür.
- Yeniden deneme hızlı olmalı. Her koşu sonrası gözle görülür fark ve küçülen arena geçişi **sürüyor**.
- Hedef sıklık OPEN (koşu uzunluğu ve zorluk; J-261225-gece insan kararları).

## 6. Juice kontrol listesi
- [ ] Girdi → görünür tepki ~2 kare içinde; **çok kanallı** (görsel + hareket + ses; ses kaynağı kararı PROJECT.md'dedir)
- [ ] Görünür pozda lineer hareket yok (Spring / eğri)
- [ ] Anticipation + follow-through var
- [ ] Partikül: inişte ve bırakışta toz, toplamada vurgu, suda sıçrama, ortama uygun diğer efektler
- [ ] Kamera kuralları (§4) uygulanmış, başka sarsıntı yok; sarsıntı ve flaş şiddet ayarına bağlı
- [ ] Her şeye tepki gerekmez: sık ama seçici
- [ ] Ses kapalıyken de okunur (VFX + beden dili + ikon)
- [ ] Nesneler anında donmaz, hafif aşıp oturur
- [ ] Uzuvlar yüzeye girip çıkmaz

## 7. "Odun" anti-desenleri
Lineer Lerp · anında durum değişimi · anticipation yok · tek kanallı geri bildirim · ikincil hareket yok · sabit kamera ·
sessiz etkileşim · her şey aynı hızda · partikülsüz çarpışma.

## 8. Revize akışı ("yürüyüş daha dinamik olsun")
1. İnsan **niyeti** söyler: daha dinamik / ağır / snappy / sakar / yumuşak.
2. `/polish-pass` mevcut hâlin **önce** kaydını alır (kare dizisi ya da `Temp/Shots/` PNG'leri).
3. **feel-director** niyeti somut teşhise çevirir (örn. "bacak fazları eşit, gövde gecikmesi yok, ikincil parça follow-through zayıf").
4. Değişiklik **tuning ve prosedürel animatör** üzerinden yapılır: Spring frekans ve sönümü, faz farkları, eğriler. Kod yeniden yazılmaz.
5. **Sonra** kaydı alınır, yan yana kıyaslanır, insan oyun testiyle onaylar.
