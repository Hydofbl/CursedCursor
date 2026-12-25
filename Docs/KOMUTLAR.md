# KOMUTLAR — Claude'la nasıl çalışırız

> **Kısa cevap: komut şart değil.** Claude'a düz cümleyle yazabilirsin: "karakter biraz daha yükseğe zıplasın".
> `CLAUDE.md` ve kurallar her oturumda kendiliğinden okunur; düz cümleyle istenen iş de aynı kurallarla yapılır
> (push yok, silme yok, önce sandbox, sıra ve haber). **Komutlar**, çok adımlı işlerde hiçbir adımın atlanmamasını
> garanti eden kısayollardır. Herkes her komutu kullanabilir. Oyuna özgü bilgiler (sahne, kod yolu, ekip) `docs/project/PROJECT.md`'dedir.

## 1. Düz cümle mi, komut mu? — önce işin boyu
Düz cümleyle istediğin her işte Claude önce işin **boyunu** seçer ve ilk satırda söyler (CLAUDE.md §2, "yönetmen"); komut yazdıysan yol o komuttur:
> `Yol: M — hızlı yol · yardımcı: yok · ölçek: tek oturum`

| Boy | İstek örneği | Ne olur |
|---|---|---|
| **XS** soru | "Taşıma kuralı neydi?" · "<kişi>'nin blockout'u push'landı mı?" | Claude kaynağıyla cevaplar; dosya değişmez. Durum için `/director durum` |
| **S** küçük ayar | "Karakter biraz daha yükseğe zıplasın." · "Bu metni düzelt." | Claude yapar, derler, sonucu söyler. Yardımcı çağrılmaz |
| **M** küçük özellik | "Zıplama tuşuna basılı tutunca daha yükseğe zıplasın." · "Incoming'deki <asset>'i prefab yap." | **Hızlı yol:** sohbette 5 satırlık plan (mini ticket) → sandbox → test → sen oynarsın |
| **L** büyük iş | "<çok sistemli yeni mekanik>." · "<birden çok sisteme dokunan iş>." | `/mechanic` (tek mekanik) ya da `/director` (çok parça): ticket, onay, mimari, QA, his, oyun testi. Birkaç oturum |
| Sistem | "Sisteme şu kuralı ekle: …" | `/kit-change`: yerini seçer, önce sana gösterir, herkese haber |

- Yol sana fazla ağır görünürse **"daha hafif"**, her adımın yapılmasını istiyorsan **"tam akış"** yaz.
- İş yolda büyürse (ör. sözleşme değişmesi gerekiyor) Claude durur ve seçenekli sorar: küçült / tam akışa geç / açık bırak.
- Düz cümle bir komutun işine denk geliyorsa Claude o komutun adımlarını kendisi uygular. Emin olmak istersen komutu yaz; iki yolda da aynı kurallar geçerli.

**İyi bir istek:** ne istiyorsun + nerede (sandbox, sahne, obje) + nasıl anlayacağız.
> "Sandbox'ımda karakterin iniş tozunu iki katına çıkar, önce ve sonra birer ekran görüntüsü al."

Bir oturumda tek iş. İlerleme dosyaya yazılır; limit oturumu keserse yeni oturumda "kaldığın yerden devam et" yeter.
İki iş birbiriyle ilgisizse ikincisine yeni oturumla başla: uzun oturumda her yeni mesaj öncekilerle birlikte işlenir, kullanım limiti daha hızlı dolar.

## 2. Düz cümle örnekleri (alan fark etmez, herkes yazabilir)
| Alan | Örnek |
|---|---|
| Kod ve his | "Koşarken <karakter parçası> daha çok sallansın." · "Zıplama tuşuna basılı tutunca daha yükseğe çıksın; tasarım belgesinde var mı, önce bak." |
| Tasarım | "<bulmaca tipi> tasarım belgesinde nasıl tanımlı? Kısaca anlat." · "<mekanik> kuralını özetle, kaynağını göster." |
| Level | "Sandbox'ımda 1 m yüksekliğinde tırmanılabilir bir duvar koy." · "Bu blockout'ta yuvaya en uzak noktadan kaç saniye?" |
| Asset | "Sıradaki asset'e geçelim." · "<asset ID> için brief çıkar." · "Incoming'deki <asset>'i prefab yap." |
| UI | "Figma'daki ana menüyü Unity'ye aktar." · "Duraklatma menüsü Steam Deck'te okunuyor mu, kontrol et." |
| Sorun | "Pull'dan sonra Unity'de kırmızı hata var, bak." |
| Plan ve durum | "Sırada ne var?" · "<büyük işi> parçalara böl, ilk adım ne?" · "<kişi>'nin işi bitti mi?" |

GDD'de olmayan bir şey istersen Claude yapar ama önce bunu söyler; kararı `DECISIONS.md`'ye yazar ve commit'e tasarım haber adresini (PROJECT.md §10) `Haber:` olarak ekler.

### Claude sana seçenekli soru sorarsa (karar kapısı)
Belgelerde cevabı olmayan ve oyunu etkileyen bir noktaya gelince Claude tahmin etmez; ekranda **seçenekli bir soru** çıkar:
- Seçenekler 2–4 tane; Claude'un önerdiği ilk sıradadır ve "(Önerilen)" yazar. Her seçeneğin altında etkisi yazar.
- Karar veremiyorsan **"Açık bırak (OPEN)"**: iş `blocked` olur, satır `DECISIONS.md`'de açık kalır, ekip sonra karar verir.
- Seçeneklerden hiçbiri uymuyorsa **Other**'a kendi cevabını yaz.
- Verdiğin karar `DECISIONS.md`'ye adınla yazılır ve ilgili kişiye commit'te `Haber:` gider.
Küçük teknik seçimlerde (değişken adı, dosya içi düzen) soru gelmez; "devam edeyim mi?" diye de sormaz.

## 3. Komutlar
Her komut için: **ne yapar · ne zaman · örnek · sana nerede sorar.**

### Her oturum
**`/setup-check`**: kurulumu, Unity/Blender/Figma bağlantısını ve repo durumunu kontrol eder; BOARD'da kimin neyi tuttuğunu, açık iş kartlarını (bekleyen ya da devralınabilir adım) ve sana gelen `Haber:` satırlarını gösterir. Hiçbir şeyi değiştirmez.
Ne zaman: her oturumun başında, pull'dan sonra.

**`/wrap-up`**: günlüğüne yazar, iş bittiyse BOARD'daki `Üzerinde` satırını boşaltır (yarım iş başkasına kalacaksa "devralınabilir" notu düşer), iş kartındaki kendi adımını ve manifest'leri günceller, GitHub Desktop için Summary + Description verir (`Haber:` satırlarıyla).
Ne zaman: her oturumun sonunda. Commit ve push'u **sen** atarsın.

**`producer'a sor: sırada ne var?`** (komut değil, yardımcı): faz, öncelik ve bağımlılığa göre tek iş seçer. Alan söylersen oradan seçer: "level tarafında sırada ne var?"

### Yönetmen ve sistem
**`/director <büyük iş>`**: işi parçalara böler (hangi adım, hangi komut, hangi bilgisayar), **iş kartına** yazar (`docs/production/jobs/`), adım adım yürütür. Kart repoda durduğu için başka bilgisayardaki Claude pull'dan sonra kaldığı yerden devam eder.
Örnek: `/director <birden çok sisteme dokunan iş>` · Sorar: planı bir kez (kapsam), tasarım soruları.

**`/director durum`**: kim neyi bitirdi, ne kaldı, sıra kimde. Önce GitHub Desktop'ta **Fetch origin** yapmanı ister (dosyalarına dokunmaz). Yalnız push'lanmış işi görür; push'lanmamış iş "görünmüyor" diye yazılır, o kişiye sorulur.

**`/kit-change <ne>`**: sistemin kendisinde değişiklik (kural, komut, yardımcı, izin). Önce yerini seçer (yalnız bu oyun mu, her oyun mu, yalnız senin bilgisayarın mı), var olan kurallarla çakışıyor mu bakar, değişikliği sana gösterir, sonra yazar; CHANGELOG ve `Haber: herkes`. Push korumasını gevşetmez.
Örnek: "Sisteme şu kuralı ekle: her UI ekranında geri tuşu olsun." · Sorar: yer, değişiklik onayı.

### Sahne
**`/sandbox-scene`**: kendi deneme sahneni (`Sandbox_<Ad>.unity`) yoksa projenin tabanından kurar (ana sahneyi kopyalamaz), varsa açar; eski kopyaysa yenilemeyi sorar.
Sorar: açık sahnede kaydedilmemiş değişiklik varsa.

**`/promote <şey>`**: sandbox'ta çalışan işi ana ya da bölge sahnesine taşır (önce prefab). Hedef ana sahneyse değişikliği builder koduna yapar.
Örnek: `/promote <asset ID>` · Sorar: iş hazır değilse (test ya da his eksik), hedef sahneyi başkası tutuyorsa.

### Oyun
**`/mechanic <ad | F-xxx>`**: tasarım belgesinden mekanik, tam akış (L). Ticket → **senin onayın** → mimari inceleme → sandbox'ta kod → test → QA → `/polish-pass` → **senin oyun testin** → `/promote`. Her adım dosyaya yazılır; yarıda kalırsa devam eder. İş küçükse (M) önce "hızlı yol mu, tam akış mı?" diye sorar.
Örnek: `/mechanic <F-xxx>` ya da `/mechanic <mekanik adı>` · Sorar: ticket onayı, API/sözleşme değişiyorsa, oyun testi.

**`/puzzle <id>`**: mevcut sistemlerle bulmaca kurar, yeni kod yazmaz. Eksik parça varsa `/mechanic` önerir.
Örnek: `/puzzle <bulmaca id>` · Sorar: tasarım onayı, oyun testi.

**`/audit`**: mevcut oyunu salt okuma ile inceler, `docs/engineering/AUDIT.md` yazar; kodu değiştirmez. 2–4 oturum sürebilir. **Herkes yapabilir**; bölümler farklı kişilere ve bilgisayarlara bölünebilir: başlayan BOARD'a `Üzerinde: A0 audit` yazar, her oturumdan sonra push, sonraki kişi pull edip `/audit` der ve kaldığı bölümden devam eder.
Sorar: sonda KEEP/MODIFY/ADD/REMOVE kararları.

### Asset ve UI
**`/asset [ID]`**: bir asset'i baştan sona üretir. Sırası: brief ve taşıma kartı → ✋ sen onaylarsın, referansını `Art/assets/<ID_Ad>/ref/`'e koyarsın → Blender'da ilk tasarım → ✋ revizelerin, "tamam" diyene kadar → temizlik, retopoloji, palet (mesh-director GEÇTİ diyene kadar döner) → art-director (GEÇTİ diyene kadar döner) → ✋ son hal → Unity'de hazır prefab (raf, collider, ağırlık, taşıma, gerçek karakterle deneme) → ✋ "bitti". Sana yalnız ✋ noktalarında gelir; kaldığı yer asset listesindeki durumdan okunur. Örnek: `/asset <asset ID>` · "sıradaki asset". **Modeli sen yapacaksan** "ben modelleyeceğim" de (Kip B): Claude brief'i özetler, sen modelleme sahnesinde geçici renklerle modellersin; mesh düzeltmeleri sana sorulur, Claude ölçüye çeker, renkleri palete çevirir, Unity'ye taşır. **Blender adımları Blender MCP gerektirir.**
**`/brief <ID>`**: asset için biçim, ölçü, palet, soket, taşıma kartı ve oyundaki rolü. Örnek: `/brief <asset ID>`
**`/blender-lane`**: Blender'da üretim ve export. **Blender MCP gerekir** (hangi bilgisayarda olduğu PROJECT.md §10 ve CLAUDE.local.md'de).
**`/unity-lane`**: gelen FBX'i prefab yapar, denetler, sandbox'ta dener, yerleştirir.
**`/ui-lane`**: Figma'dan ekranı alır, Unity'de responsive kurar. **Figma MCP gerekir.**

### His, performans, sorun
**`/polish-pass <ne> — <revize>`**: his (juice) geçişi ve revizeler. Örnek: `/polish-pass yürüyüş — daha dinamik olsun`. Önce/sonra kaydını yan yana koyar; onay senin.
**`/perf-check`**: kare hızı, bellek ve bütçe ölçümü.
**`/git-fix`**: pull/merge conflict'ini ya da pull sonrası bozulmayı çözer; git'e yazmaz. Son tık (**Continue merge**, **Push origin**) senin.

## 4. Yardımcılar (agent'lar): adıyla da çağırabilirsin
"design-ref'e sor: <mekanik> başka bir mekanikle birleşince ne oluyor?" · "qa-tester bu değişikliği test etsin" · "feel-director yürüyüşe baksın" ·
"level-designer blockout'umu kurallara göre kontrol etsin" · "art-director bu ekranı değerlendirsin" · "mesh-director <karakter> modelinin topolojisine baksın" · "3d-modeler <parçayı> sivriltsin". Tam liste: `docs/REHBER.md` §2.

## 5. Sıra ve haber
- **Sıra:** işe başlarken Claude BOARD'da kendi bölümüne `Üzerinde: <iş>` yazar. Bu satır kilittir; başkası o işe ya da sahneye dokunmaz. İş bitince `/wrap-up` boşaltır.
- **Haber:** başkasının uzmanlığını etkileyen değişiklik commit açıklamasına `Haber: <kişi> — <ne>` olarak yazılır. Onay beklenmez.

Kaynak tablo `docs/project/PROJECT.md` §10'dadır; aşağıdaki tablo yeni oyunda o bölüme göre doldurulur.

| Değişen şey | Haber |
|---|---|
| Sözleşme (CONTRACTS), public API, builder, ARCHITECTURE | Hidayet Furkan Birel |
| Tasarım kuralı, tasarım belgesi dışı ekleme, yeni ticket ya da bulmaca | Oğuzhan Hüseyin Kayalı |
| Palet, stil, UI görünüşü, asset kuralları | Ada |
| `.claude/`, `CLAUDE.md`, `docs/project/PROJECT.md`, `studio-kit/`, paketler | herkes |

## 6. Yapma
- `/sandbox` yazma: Claude Code'un kendi ayar menüsünü açar. Bizim komut `/sandbox-scene`.
- Code ekranındaki **Create PR** düğmesine basma. Commit ve push GitHub Desktop'tan.
- Unity'yi aynı anda iki Claude oturumuyla kullanma.
- MCP for Unity penceresinde **Configure / Configure All**'a basma.

## 7. Model ve effort — dengeli profil
Hangi işte hangi model ve ne kadar "düşünme" (effort) kullanılacağı **komutların içine yazılı**: komutu çalıştırınca Claude o ayara kendisi geçer. Senin yapman gereken çoğu zaman hiçbir şey.

| İş | Model | Effort | Kim ayarlar |
|---|---|---|---|
| Günlük iş: düz cümleyle küçük ve orta işler | Opus 5.5 (varsayılan) | medium (varsayılan) | hiçbir şey yapma |
| `/setup-check` · `/wrap-up` · `/sandbox-scene` | Sonnet 5.5 | low | komut |
| `/director` | oturumdaki model | medium | komut |
| `/brief` · `/unity-lane` · `/perf-check` | Sonnet 5.5 | medium | komut |
| `/promote` · `/puzzle` · `/asset` · `/blender-lane` · `/ui-lane` | oturumdaki model | medium | komut |
| `/mechanic` · `/polish-pass` · `/kit-change` | oturumdaki model | high | komut |
| `/audit` · `/git-fix` | Opus 5.5 | high | komut |
| Mimari karar, inatçı hata | Opus 5.5 | high (gerekirse xhigh) | sen: `/effort high` |
| Çok zor, belirsiz kök neden (nadiren) | Fable 5.1 | high | sen: `/model fable` |

Yardımcılar da kendi ayarıyla çalışır: design-ref Haiku/low · asset-checker Sonnet/low · producer, qa-tester, level-designer, art-director Sonnet/medium · game-designer, gameplay-architect, feel-director Opus/high · narrative-writer Opus/medium · mesh-director Opus/high · texture-artist Sonnet/medium · gameplay-programmer, technical-artist, 3d-modeler oturumdaki model.

Bilmen gerekenler:
- Komutun ayarı **o mesajın cevabı** boyunca geçerlidir; sonraki mesajında oturum ayarına dönülür. Bütün oturum ağır bir iş olacaksa (audit, büyük conflict) başta `/effort high` yaz, iş bitince `/effort auto`.
- `/model` ile seçtiğin model sonraki oturumlarda da kalır. Varsayılana dönmek: `/model default`.
- **Fable** ve **fast mode** (`/fast`) planına göre "usage credits" (ek ücret) olarak faturalanabilir; Fable önce onay sorar. Günlük işte kullanma.
- Kullanım limitin daralıyorsa günlük iş için `/model sonnet` yeterlidir; ağır komutlar yine kendi modeline geçer.
- Profilin ayrıntısı ve "tasarruflu / kalite" alternatifleri: `studio-kit/MODEL_PROFILI.md`.

---
**Key points**
- Komut şart değil; düz cümle de aynı kurallarla çalışır. Komut, adımların atlanmamasını garanti eder.
- Claude'un ilk satırı yoldur (`Yol: S/M/L`): küçük iş küçük yoldan, büyük iş iş kartıyla. Ağır gelirse "daha hafif" yaz.
- "Öbür bilgisayar bitirdi mi?" → `/director durum` (önce Fetch origin). Sisteme kural eklemek → `/kit-change`.
- Herkes her komutu kullanır. Tek kısıt araç: Blender hattı Blender MCP'si, UI hattı Figma MCP'si olan bilgisayarda.
- Oturum `/setup-check` ile başlar, `/wrap-up` ile biter.
- Sıra BOARD'daki `Üzerinde` satırıyla, haber commit'teki `Haber:` satırıyla tutulur.
- Belgede cevabı olmayan önemli bir noktada Claude seçenekli soru sorar; karar veremezsen "Açık bırak".
- Model ve effort komutlara yazılı; günlük işte varsayılan (Opus 5.5, medium) yeter.
