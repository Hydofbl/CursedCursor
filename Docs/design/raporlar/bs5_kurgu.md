# bs5 · Kurgu, ses ve doz: "Hareket var, noktalama yok"

`bs4_feel.md`'nin üstüne kurulur; onun şakalarını değiştirmez, zamanını, sesini ve dozunu yazar.
**Ana sorun:** oyunun önemli hareketlerinin çoğu sessiz (dükkân, kart, fotoğraf, coin, patron girişi), buna karşılık ekran yırtılması her odada ve her darbede çalışıyor. Cümle var, nokta ve virgül yok; "kopuk" hissinin payı burada da var.

**Nasıl baktım.** *Ölçtüm:* 19 ses dosyası (librosa + ffmpeg). *Koddan:* süreler, sessiz kalan yerler. *Kareden:* run1'den 11 kare. *Tahmin:* bütün perde, ses düzeyi ve yoğunluk puanları. Sesi duyamam, hareketi görmedim, derlemedim. `olcum.py` ve `doz_denetle.py` video ya da kurgu taslağı ister; elimizde ikisi de yok, çalıştırılmadı.

**Müzik ölçümü (dört bölümde aynı iskelet)**
| Bulgu | Değer |
|---|---|
| Tempo, uzunluk | 126 BPM, 60,95 sn = tam 128 vuruş. `Juice.cs` sabitleri doğru; ızgara başlangıcı 20–30 ms (`FirstBeat` .02) |
| Nefes bölümü | vuruş 64–80 (30,5–38,1 sn): öncesinden 2–4 dB kısık, bası azalmış |
| **Boşluk** | vuruş 79–80 (37,6–38,1 sn): dört parçada −34 / −35 / −34 / −34 dB; hemen sonra −20 ile −22 dB dönüş. Turun en güçlü noktası |
| Ton (kestirim) | 1 ve 2 sol majöre, 3 ve 4 re minöre yakın: 2 → 3 geçişi müzikte de kırılma |
| Düzey | dördü de yaklaşık −19 LUFS; bölümler arası ses ayarı gerekmez |

---
# 1. RİTİM HARİTASI
**v** = vuruş = 476 ms. Yoğunluk = süs + oynanış hareketinin toplamı (0–10, tahmin).

| An | Yoğ. | Kesim noktası | Hold (bilinçli duruş) | Nerede susulur |
|---|---|---|---|---|
| Masaüstü | 3, el gelince 5 | elin tutuşu, demodaki ikinci kesik (1,48 sn) | ağır pencereyi bırakınca .9 sn: yalnız demo oynar | imleç düğmedeyken el ve simge kıpırdamaz |
| Giriş (fotoğraf) | 4 → 9 → 2 | baskının dönüşü (.62 sn), ekranı doldurması (1,04 sn) | zemin dolunca sahne yüklenene kadar tam duruş; ses de yok | beyaz kenar çıkarken yeni ses yok |
| Odaya giriş | 4 | kamera durunca | ilk işarete kadar en az .25 sn | düşman işareti başlayınca eşya şakası bitmiş olmalı |
| Sakin oda (temiz) | 3 | kapı açılışı | son kesikten sonra 1 v | `ClearSilence` 3 sn: Hansette konuşmaz, el dürtmez |
| Savaş | 6, tepe 8 | her öldürme, dalga sonu | dalga arası .7 sn: yalnız kum saati | uyarı varken ya da mermi > 40 iken süs ve süs sesi 0 |
| Kart | 2 | seçilen kartın mora dönmesi | kartlar dağıtıldıktan sonra tam okuma sessizliği | bütün pencere boyunca arka plan kıpırdamaz |
| Olay | 7 | uyarının bitip vuruşun başladığı an | vuruştan sonra .4 sn yeni ses yok | aynı anda ikinci olay sesi yok |
| Patron | 5 → 9, faz arası 3 | giriş, 2 faz, ölüm | faz değişiminde .5 sn (mermiler silinmiş) | çitin dışındaki el, bakış şakaları, titreme dalgası |
| Sonuç | 4 → 1 | sayımın bitişi (.875 sn) | sayım bitince .5 sn, sonra portre şakası | portre kaçarken başka hiçbir şey |
| Oyun bitti | 6 → 1 | son darbe | darbe ile pencere arasındaki .7 sn'nin son .3'ü tam duruş | düğmeler hareket etmez |

**Dalga kuralı.** 8 yoğunluğunun üstü en çok 4 sn sürer, ardından en az 1 sn ≤ 3 gelir. Baştan sona 6'da duran oyun da statik hissedilir.
**Büyük cümle:** B1 seyrek ve komik, B2 kaypak, B3 en kalabalık, B4 en boş ve en ağır. B4'te süs hareketi azalsın, kalanlar yavaşlasın; "her yer çöktü" kalabalıkla değil eksikle anlatılır.
**Müzikle kilit:** yalnız süs vuruşa oturur (qb = 119 ms adım). Düşman uyarısı, mermi ve oyuncunun kesiği hiçbir zaman vuruşu beklemez.

---
# 2. EFEKT DOZU
**Fazla olan**
| Bulgu | Kaynak | Değişiklik |
|---|---|---|
| Darbe yırtılması canlı mermiyi ikiye bölüyor (auto_011: sağdaki mermi ve Solitaire kartları kayık) | kare + kod: `Glitch.Kick(.6, .26)`, satır kayması en çok ±92 px; mermi çapı yaklaşık 27 px | mermi varken güç ≤ .16 (kayma ≤ ±25 px, yani bir mermi çapından az) |
| Her oda geçişinde yırtılma (.35–.65, .22 sn) | kod: koşuda 7 / 9 / 11 / 12 oda | yalnız bölümün ilk savaş odası, bekçi odası ve 3 odada bir |
| Darbede üst üste üç büyük katman: donma .07 + sarsıntı .14 + yırtılma .6 | prefab + kod | donma ve sarsıntı kalsın, yırtılma küçülsün |
| Aynı "Enemy Dash" sesi 6 işte: avcı atılışı, Seç ve sil, sürü, mavi şerit, kırpma, patron | kod | olaylarda perde ayrılsın (§3) |
| Beyaz/mor kareler her olayda | kod, kare | bs4 §9 zaten çözüyor; ses eklenmesin |

**Eksik olan**
- **Sıradan odanın son düşmanı** ötekilerle aynı ölüyor: `isLast` yalnız bekçide doğru. Oda bitişinin vurgusu yok.
- **Hareketin ortak duruşu.** Her şey ayrı ayrı salınıyor, hiçbir an hep birlikte durmuyor.
- **Kapının sesi.** Anahtar ve riskli odada kapılar karttan sonra sessiz açılıyor, sesi 0,7 sn'den erken çalmış oluyor.
- **Uyarı sesi.** Mavi şerit, kırpma ve patron hazırlığı yalnız gözle anlaşılıyor.

**Eşikler (denetlenebilir; sayılar başlangıç değeri)**
| Ölçü | Sınır |
|---|---|
| Büyük olay (sarsıntı ≥ .1, yırtılma ya da tam ekran hareket) | 1 sn'de en çok 2, aynı karede en çok 2 katman |
| Donma (hit stop) | küçükler .5 sn'de en çok .1 sn (bugünkü kural doğru, kalsın); tek donma ≤ .12, ölüm .15 |
| Yırtılma | mermi varken ≤ .16; yokken ≤ .8; toplam koşu süresinin %2'sinden az |
| Parlama | 3/sn. Mavi şeritte bir turda 2 nabız + kırmızı = 3: **sınırda, oraya parlama eklenemez** |
| Aynı anda hareket eden süs grubu | sakin odada 1–3, uyarıda 0, mermi > 40 iken 0 |
| Kıpırtısız ekran | 3 sn'yi geçmez; istisna kart okuma ve duraklatma |
| Süs sesi | .25 sn'de en çok 3; aynı ses 60 ms içinde bir kez |
| Aynı şaka sesi | ilk 3 seferde tam, sonra şaka oynasa da yarı ses |

---
# 3. SES–HAREKET EŞLEMESİ
**Yöntem.** Sesin tepesi harekete oturur: `ses başlangıcı = temas anı − tepe / perde`. Ölçülen tepeler: kesik 2 ms · Cursor Hit 2 · Projectile 14 · Dash 70 · Death 188 · Door 204 · Bought 278 · Level End 562.
Projenin ses tamponu 1024 örnek (48 kHz'de 21 ms); gerçek toplam gecikme ölçülmedi. Oyuncunun kendi eylemi hiç geciktirilmez.
Windows ve MSN sesleri yeni işlere **bağlanmaz** (D023 açık). Aşağıdaki "Tık" = `Cursor Attack 4`, yüksek perde.
**Bugün:** S = sessiz, V = var. Perde 1 = özgün. Düzey, yeni `Sfx` kaynağındaki değerdir. Gecikme, "başlangıç" anından itibaren.

| Hareket | Bugün | Ses · perde · düzey | Başlangıç ve gecikme |
|---|---|---|---|
| Dükkân: alındı | **S** (eski `UpgradeShop`'ta vardı, `ShopWindow`'a taşınmamış) | Tık 1.6 · .3, sonra Upgrade Bought 1 · .7 | tıklama 0 ms; 120 ms (para 400'de iner) |
| Dükkân: ret | **S** | Projectile 1.4 · .25, sonra Tık .7 · .25 | 0 ms; 540 ms (coin yerine döner) |
| Coin görev çubuğuna varır | **S** | Tık 1.6, 1 sn içinde her coinde +2 yarım ton, en çok 5 kez · .2 | varışta 0 ms; tutarı 0 olan çalmaz |
| Fotoğraf: nesne yutulur | **S** | Tık 1.2 → 1.8, sırayla · .2 | yutulunca 0 ms |
| Fotoğraf: kutu "pop" | **S** | Projectile .6 · .45 | kutu girince 0 ms |
| Fotoğraf döner | **S** | Enemy Dash .7 · .4 | dönüşten (.62 sn) 30 ms önce |
| Zemin ekrana oturur | **S** | Door Open .8 · .5 | bitişten 255 ms önce |
| Masaüstüne dönüş, kenar kapanır | **S** | Tık 1 · .4 | kenar kapandığı an (.14 sn) |
| Oda geçişi, kamera kayar | **S** | Enemy Dash .7 · .2 | 0 ms |
| Kapı açılır | V, geç: yaprak donma dahil 159–339 ms'de çekiliyor, ses tepesi 404'te. Anahtar ve Riskli odada **yanlış anda**: ses ölümde, kapı karttan sonra sessiz | Door Open 1 · bugünkü | kapı açılınca 200 → **50 ms** (ölçekli zaman): yeni donmayla tepe 324, çekilme 189–369 ms |
| Odanın son düşmanı | V ama sıradan | Enemy Death .8 · 1 + müzik kısılması | 0 ms |
| Dalga doğar (el şaklar) | **S** | Projectile .7 · .3, dalga başına bir | ilk doğuşta 0 ms |
| Kart dağıtılır | **S** | Projectile 1.5 / 1.6 / 1.7 · .25 | her kartın yola çıkışı: 0, 84, 168 ms |
| Kart seçilir, mor olur | **S** | Enemy Dash .6 · .5 | 0 ms |
| Kart yuvasına varır | **S** | Upgrade Bought 1.26 · .4 | `CardTaken`'dan 230 ms sonra (varış 450) |
| Mavi şerit ve kırpma uyarısı | **S** | Enemy Dash **.55** · .45 ("nefes alır") | uyarı başlarken 0 ms |
| Aynılarının vuruşu | V | Enemy Dash 1 ("nefes verir") | vuruştan 60 ms önce |
| Seç ve sil silme anı | V | Enemy Dash 1.2 | silmeden 55 ms önce |
| Sürü uçuşu | V | Enemy Dash 1.35 | uçuştan 50 ms önce |
| Patron girişi | **S** | Cursor Hit .5 · .6 | patronun yerine oturduğu an 0 ms |
| Patron hazırlığı (.7 sn) | **S** | Enemy Dash .55 · .4 | işaretle 0 ms |
| Patron ölümü | V, sıradan | Enemy Death .6 · 1; sonra .7 sn yalnız sessizlik | 0 ms |
| Sonuç sayımı | V, **iyi oturuyor** | Level End, dokunma | son vuruşu 824 ms, sayım 875 ms'de biter |
| Başlık çubuğu uçuşu (bs4 §1) | henüz yok | Enemy Dash 1.3 · .15 | 0 ms |

**Bilerek sessiz kalsın:** bakış trafiği, çim şeritleri, yapboz duvarı, gizli klasör, el gezintisi, çubuktaki bloklar, düşman işareti. Hepsi ses çıkarırsa hiçbiri duyulmaz.

---
# 4. BU GECE: 6 MADDE, ETKİ SIRASIYLA
**1 · `Sfx` ve sessiz anlar.** Yeni `Assets/Scripts/Managers/Sfx.cs`, `DontDestroyOnLoad`, 6 `AudioSource` (2B, `playOnAwake` kapalı). `LevelAudio` yalnız bölüm sahnelerinde var; dükkân ve Portal ona ulaşamaz. Klipler için `Virus/Resources/SoundBank.asset` (ScriptableObject; `VirusAssetBuilder` doldurur).
`Sfx.Play(Sound s, float volume, float pitch = 1, float delay = 0, bool decor = false)`; gecikme unscaled; perde .5–3 arasına kırpılır; meşgul kaynağın perdesi değiştirilmez, boş kaynak seçilir. `decor` olan §2 sınırlarına uyar. Kancalar:
- `ShopWindow.Click` / `Refuse` · `IngameUIManager.CoinLanded` (yalnız `amount > 0`)
- `Portal.In`: `thing.Gone = true` satırı, `g` −.03'ü geçince, `g` .165'i geçince · `Portal.Out`: kenar döngüsünün sonu
- `PermissionPanel.Deal`: `t` 0'ı geçince; `Take` başı · `RunHud.CardTaken` · `BossEnemy.Start`

Tıklamayla atlanınca kalan Portal sesleri çalmaz. Sakin modda (`Juice.Motion == 0`) hareketi olmayan geçiş sesi çalmaz, dükkân ve uyarı sesleri çalar.

**2 · Oda bitişi bir cümle olsun.** `BaseEnemyManager.Die`: bekçi dışındaki odada `SpawnedEnemyCount <= 0 && Status == cleared` ise yeni ara kademe: donma .07, sarsıntı .08 / .2 sn, `Juice.Ring` gücü .14 (`GameFeel.PlayEnemyDeath`'e ikinci bayrak; bekçi değerleri aynı).
`LevelAudio.Duck(.14f, .48f)`: müzik saniyede 4 hızla .14'e iner, 1 v kalır, saniyede 1 hızla döner. Kapı sesini `Die`'dan al, `Room.OpenDoors`'a koy: en az bir kapı kapalıyken açıldıysa bir kez çalar (temiz odaya dönüşte yarı ses). Bugün anahtar ve riskli odada ses kapıdan önce, kart penceresinden de önce çalıyor. `LevelAudio.prefab`'da `doorOpenDelay` .2 → .05 (prefab değeri geçerli); kapı için `WaitForSeconds` kullan, yaprak da ölçekli zamanda.
Sıra: kesik → donma → kapı açılır (kartlı odada karttan sonra) → 1 v sessizlik → eşya küçülür (bs4 §4). Eşya şakası ölümden en erken .5 sn sonra başlar.

**3 · Yırtılmayı ayarla.** `Glitch.Kick` içinde tek kapı: bölüm sahnesinde `Bullets.I.Count > 0` ise `amount = Mathf.Min(amount, .16f)`. Aynı sınır `Update`'te de uygulanır, çünkü mermi yırtılma sürerken doğabilir.
`DungeonController.CurrentRoom`: yalnız ilk savaş odası, `Guardian` ve her 3. yeni odada. Faz geçişi (1, .55) kalır: orada mermiler silinmiş oluyor, vurguyu hak ediyor.

**4 · Müzik takılınca dünya da takılır.** Turun boşluğunda (vuruş 79–80) bütün boşta hareket "Yanıt vermiyor" gibi donar, müzik dönünce hepsi birden irkilir. Şaka müziğin kendisinden gelir, 61 sn'de bir olur, yeni çizim istemez.
`Juice.Update`: `bool stuck = Motion > 0 && audio && audio.MusicTime > 0 && Beat >= 79f && Beat < 80f && Bullets.I.Count <= 40;`
`step` hesabında `Beat` yerine `stuck ? 79f : Beat`; `Beat` 80'i geçince bir kez bütün `Items` için `Punch(2f)`. `_BeatStep` aynı `step`'i kullandığı için ona bağlı çit de durur. Düşman, mermi, imleç durmaz; `Bullets.I` yalnız bölümde okunur.
Vuruş 64–80 arası `wave` genliği ×.6: müzik kısılınca hareket de kısılır.

**5 · Uyarı nefes alır, vuruş nefes verir.** `VirusDirector.BlueRoom`: `LaneWarn` döngüsünün başında perde .55; bugünkü `PlayEnemyDash` döngünün sonundan .06 sn öncesine alınır. `Crop`: `clock` `CropEvery − 1.5`'i geçince uyarı, `CropEvery − .06`'da vuruş sesi. `SelectBox` ve `SwarmRing`: §3'teki perde ve öne alma. `BossEnemy.StartPreAttack`: perde .55. Her ses tur başına bir kez (bayrakla). **Vuruş anı, uyarı süresi ve çarpışma değişmez.**

**6 · Ortak susma kapısı.** `Juice.Quiet`: `Bullets.I.Count > 40` ya da odada `CurrentState == PreAttack` olan düşman ya da olay uyarısı var. Saniyede 10 kez bir kez hesaplanır, herkes okur. bs4'ün `EnemyGossip`, `ArenaLife`, `RoomLayout` şakaları ve `Sfx` süs sesleri yeni hareket başlatmadan önce buna bakar; başlamış olan .15 sn'de duruşa iner. bs4'teki dağınık eşiklerin yerine geçer.

Zaman yetmezse 6 → 5 sırasıyla kesilir. 1 ve 2 kesilmez. WebGL'de Unity ses filtreleri desteklenmediği için hiçbir madde filtre kullanmaz (genel bilgi, bu projede denenmedi).

---
# 5. ONAY İÇİN İSTEDİĞİM
**Kayıt:** oyun sesi açık mp4, 60 fps; 7 parça: masaüstü + bir alış + bir ret · fotoğraf girişi · bir odanın girişten kapıya tamamı · kart seçimi · mavi oda · patron girişi–faz–ölüm–sonuç · müziğin 30–45. saniyesini içeren sakin oda. Sakin modda oda ve geçiş ayrıca. Aynı parçaların bugünkü hâli de olsun; önce/sonra ölçerim.
**Geçme ölçütü (ölçerim):**
- temas karesi ile ses tepesi arası ≤ 50 ms: kapıda tepe çekilme aralığının içinde; coin, kart, zemin ve dükkânda varışta
- mermili karelerde satır kayması ≤ 27 px; hiçbir 1 sn'de 3'ten çok parlama yok
- karttan başka yerde 3 sn'den uzun kıpırtısız görüntü yok; her odada son ölümden sonra 1 v duruş var

**Kulak ister (ben karar veremem):** Tık'ın yüksek perdesi oyuncak gibi mi, coin merdiveni bıktırıyor mu, .55 perdeli Dash "uyarı" gibi mi, oda sonu kısılması nefes mi kesinti mi, müzik boşluğunda donma şaka mı takılma mı sanılıyor.

# AÇIK SORULAR
1. **Masaüstünde müzik yok** (yalnız açılış ve arayüz sesleri; saat orada serbest akıyor). (a) Şimdilik sessiz bırak, §3 sesleri yetiyor mu bak **(Önerilen)**. (b) Son oynanan bölümün müziği .1 düzeyinde. (c) Açık bırak.
2. **Müzik boşluğundaki donma** oyuncuya hata gibi gelebilir. (a) Dene, kayıtta karar ver **(Önerilen)**. (b) Yalnız temiz odada çalışsın. (c) Açık bırak.
