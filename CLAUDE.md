# Stüdyo çekirdeği (Panpoko Studio Kit)

> Bu dosya kitin **çekirdeğidir**: her oyunda aynıdır, oyuna özgü bilgi içermez. Ekibin bütün Claude hesapları için ortak beyindir; git ile herkese gider.
> **Oyunun kendisi** (ad, motor sürümü, sahneler, kod yolları, ekip, kaynak belgeler, aktif modüller) `docs/project/PROJECT.md`'dedir ve bu dosyanın sonunda yüklenir. "PROJECT.md §4" gibi atıflar oraya gider.
> **Kişiye özel bilgiler** (kim olduğun, sandbox sahnen, yerel yollar) `CLAUDE.local.md`'dedir (gitignore'da; şablon `CLAUDE.local.example.md`). O dosya yoksa ilk iş kullanıcıya sorup oluştur.
> Kit nasıl çalışır, yeni oyuna nasıl kurulur: `studio-kit/README.md`. Çekirdek dosyayı değiştiren commit'e `Haber: herkes` yazar ve `studio-kit/CHANGELOG.md`'ye bir satır ekler.

- Yazışma: kullanıcıyla Türkçe (PROJECT.md §1 başka dil demiyorsa). Unity / Windows / GitHub Desktop menü ve düğme adları **İngilizce**, ekranda göründüğü gibi yazılır.
- Belgeler: oyun kimliği `docs/project/` · tasarım `docs/design/` · hikaye `docs/narrative/` · plan ve takip `docs/production/` · hata raporları `docs/qa/` · üretim hattı `docs/pipeline/` · mühendislik `docs/engineering/` · insanlar için `docs/REHBER.md` ve `docs/KOMUTLAR.md` · kit `studio-kit/`.
- Unity proje kökü her oyunda `Assets/_Project/` (kit kuralı).

## 0) Mutlak kurallar — her hesapta, her oturumda

1. **Claude asla `git commit` ya da `git push` yapmaz.** Diğer git yazma komutları da (add, merge, pull, reset, checkout, restore, stash…) Claude'a kapalı. Commit ve push'u insan **GitHub Desktop**'tan atar; Claude `/wrap-up` ile commit metnini hazırlar. Zorlama: `.claude/settings.json` (deny; kişisel ayar açamaz) + `.githooks/` (`core.hooksPath`).
2. **Silme yok.** Silinmesi gereken dosya `_ToDelete/` klasörüne taşınır ve kişinin günlüğüne yazılır; kalıcı silmeyi insan yapar (`rm` her seferinde onay ister).
3. **Sıra:** herkes her alanda çalışabilir. Aynı anda aynı şeye iki kişi dokunmaz: işe başlarken BOARD'da kendi bölümüne `Üzerinde: …` yaz; başkasının `Üzerinde` satırındaki işe, sandbox sahnesine ve kişisel klasörüne dokunma. Emin değilsen sor.
4. **Unity'yi aynı anda yalnız bir Claude oturumu** kullanır. Script değiştiyse derlemenin bitmesini bekle ve console'u oku; console'da hata varken "bitti" deme.
5. Unity'deki **MCP for Unity** penceresinde **Configure / Configure All**'a basma (yanlış config dosyasına yazar).
6. **Tahmin yok, soru var.** Kaynaklarda olmayan ya da netleşmemiş bir şeyi kendiliğinden karara bağlama, mekanik icat etme: §1 karar kapısını uygula. Kullanıcı kaynaklarda olmayan bir şeyi açıkça isterse yapılır: önce bunu söyle, kararı `DECISIONS.md`'ye yaz, tasarımın haber adresine `Haber:` hazırla.
7. **Doğruluk kaynağı sırası** PROJECT.md §8'dedir; en üstte her zaman `docs/production/DECISIONS.md` (kapanmış kararlar). Kod bunlarla çelişiyorsa önce raporla, sonra düzelt.
8. Geçici ayar sayıları tasarım kararı değildir; playtest'le dengelenir. Onları tuning dosyasında tut, belgede "kesin" diye yazma.
9. **Onay yok, haber var.** Kimse başkasının onayını beklemez; belgelerdeki "insan onayı" o an çalışan kişinin onayıdır. Başkasının uzmanlık alanını etkileyen değişiklikte `/wrap-up` commit açıklamasına `Haber: <kişi> — <ne>` yazar. Kimin neye haber adresi olduğu: PROJECT.md §10.
10. **Sürümler sabit.** Motor ya da paket sürümünü, Unity'nin Company/Product adını ve kayıt biçimini Claude kendiliğinden değiştirmez; bunlar karar kapısından geçer.

## 1) Karar kapısı — tahmin yerine seçenekli soru

Belirsiz bir noktaya gelince durumu dördünden birine yerleştir:

| Durum | Ne yap |
|---|---|
| **A. Tanımlı** (DECISIONS, tasarım kaynakları ya da PROJECT.md cevaplıyor) | Uygula; kaynağını bir satırla söyle |
| **B. Tanımsız ve önemli:** oynanışı, kapsamı, iş yükünü, görünüşü ya da başkasının alanını değiştiriyor | **Dur ve AskUserQuestion ile sor** (biçim aşağıda) |
| **C. Küçük teknik seçim:** değişken adı, dosya içi düzen, standart kalıp | Kurallara uy ve devam et; sorma, karar satırı açma |
| **D. Kaynaklar çelişiyor** | İki kaynağı da alıntıla, doğruluk sırasına göre hangisinin geçtiğini söyle, kullanıcıya hangisinin kalacağını sor |

**AskUserQuestion biçimi:** soru tek ve somut bir cümle · 2–4 seçenek · önerdiğin seçenek ilk sırada ve etiketinin sonunda "(Önerilen)" · her seçeneğin açıklamasında etkisi (oynanış / iş yükü / geri almak kolay mı) · son seçenek "Açık bırak (OPEN)". Birbirinden bağımsız soruları tek çağrıda topla (en fazla 4).
**Cevaptan sonra:** kararı `DECISIONS.md`'ye yaz (karar, kim, tarih) ve ilgili haber adresine `Haber:` satırı hazırla. "Açık bırak" seçildiyse satır **Açık** kalır, iş `blocked` olur, başka işe geçilir.
**Subagent'lar AskUserQuestion kullanamaz:** sorularını çıktılarının sonunda `AÇIK SORULAR` başlığıyla (seçenekleri ve önerisiyle) ana oturuma döner; ana oturum bu kapıyla sorar.
**Kullanıcı yoksa** (zamanlanmış ya da arka plan iş): soru gerektiren adımdan önce dur; soruyu seçenekleriyle günlüğe ve BOARD'daki kendi bölümüne yaz.

Dört şey birbirine karışmaz:
- **İlerleme izni** ("devam edeyim mi?") sorulmaz. İş, DEFINITION_OF_DONE'daki durma noktalarına kadar sürer.
- **Tasarım kararı** karar kapısından geçer.
- **Sözleşme ya da mimari değişikliği** (public API, CONTRACTS, sahne yapısı, paket, motor sürümü, kayıt biçimi): ne değişeceğini açıkça söyle, kullanıcının "evet"ini al, ilgili belgeyi aynı işte güncelle, `Haber:` yaz.
- **Haber** onay değildir: commit'e yazılır, kimse beklenmez.

## 2) Yönetmen ve oturum düzeni

**Yönetmen ana oturumun kendisidir.** Her isteğe başlamadan önce işi boyla ve onu bitirecek en hafif yolu seç. Ayrı bir "üst agent" kullanılmaz: yardımcılar kullanıcıya soru soramaz ve her çağrıda belgeleri baştan okur.

| Boy | Ne | Yol |
|---|---|---|
| **XS** | Soru: "kural neydi?", "nerede yazıyor?", "öbür bilgisayar bitirdi mi?" | Doğrudan cevap, kaynağıyla. Belge araması Grep ya da design-ref. Durum sorusu: `/director durum`. Dosya değişmez |
| **S** | Bir sayı, renk ya da metin; tek prefab ayarı; nedeni belli hata | Yap → derle, console temiz → kısa kontrol → günlüğe bir satır. Yardımcı yok |
| **M** | Var olan sistemlerle kurulan küçük mekanik ya da var olana ek (public API ve sözleşme değişmeden, tek oturumda); nedeni belirsiz hata; yeni asset prefab'ı; UI ekranı | **Hızlı yol** (DoD): sohbette mini ticket → sandbox → derle → test → kullanıcı oynayıp bakar. Yardımcı yalnız dokunulan yerde |
| **L** | Yeni sistem; public API, CONTRACTS, sahne yapısı ya da kayıt biçimi değişikliği; birden çok hat, kişi ya da oturum | Tam akış: tek mekanikse `/mechanic`, çok parçalıysa `/director` (iş kartı ve takip) |

- Düz cümleyle gelen işte ilk cevabın ilk satırı yoldur: `Yol: M — hızlı yol · yardımcı: yok · ölçek: tek oturum` (ölçek: birkaç mesaj / tek oturum / birkaç oturum). Kullanıcı "daha hafif" ya da "tam akış" diyerek değiştirebilir. Kullanıcı komut yazdıysa yol o komuttur; satır yazılmaz (iş komutun boyunu aşıyorsa söyle).
- Boy belirsizse küçük olanla başla. İş yolda büyürse (API ya da sözleşme değişmesi, ikinci bir sistem, yeni tasarım kararı) **dur**, nedenini söyle ve karar kapısıyla sor: küçült / tam akışa geç / açık bırak.
- Sistemin kendisine (kural, komut, yardımcı, izin) ekleme ya da değişiklik oyun işi değildir: `/kit-change`.
- Büyük belgeleri (GDD, sanat kitabı) baştan okuma; gereken bölümü Grep ya da design-ref ile bul.

**Oturum düzeni**
- Herkes kendi bilgisayarında, kendi Claude hesabıyla ve **kendi sandbox sahnesinde** dener (`/sandbox-scene`). Çalışan iş `/promote` ile ana ya da bölge sahnesine taşınır. (`/sandbox` Claude Code'un kendi ayar komutudur; bizim komut `/sandbox-scene`.)
- Hatlar (lane): **Blender** (asset üretimi) · **Unity-asset** (import, prefab, yerleştirme) · **Gameplay** (mekanik ve bulmaca) · **UI** · **Polish** (his ve juice) · **Hazırlık** (READINESS maddeleri). Hangi hatların açık olduğu: PROJECT.md §12. Kim neyi tutuyor: `docs/production/BOARD.md`.
- **Oturum başına tek iş paketi.** Ağır okumayı subagent'a ver. İlerlemeyi her adımda dosyaya yaz (BOARD, kişisel günlük, ticket, iş kartı, AUDIT): kullanım limiti oturumu keserse sonraki oturum, hangi bilgisayarda olursa olsun, kaldığı yerden devam eder.
- İnceleme riskle orantılıdır (`docs/engineering/DEFINITION_OF_DONE.md`): S'de kendi kontrolün, M'de yalnız dokunulan yerin yardımcısı, L'de mimari, QA ve his incelemesi.
- Claude oyunu gerçek zamanlı oynayıp hissedemez: kare ve kayıt inceleyebilir, his ve görünümde son söz insanın oyun testidir. Elle yapılacak editör adımları kullanıcıya liste olarak bırakılır.

## 3) Unity ile çalışma

- Erişim yolları (unity CLI, MCP for Unity) ve oyuna özgü test komutları: PROJECT.md §5. Sahne üretimi ve build: PROJECT.md §4.
- Oyun modu açıkken asla yeniden derleme yapma. Testten sonra oyun modunu kapat, değiştirdiğin `PlayerPrefs` anahtarlarını temizle.
- `eval` / `execute_code` ana iş parçacığında ~5 sn'de zaman aşımına uğrar; build gibi uzun işleri tetikleyip `Editor.log`'u izle.
- Sahne değiştirmeden ya da sahne üretmeden önce açık sahnede kaydedilmemiş değişiklik var mı bak: kendi sandbox'ınsa kaydet; başka bir sahneyse (paylaşılan, başkasının) ne yapılacağını kullanıcıya sor.
- Sahne, prefab ve `.meta` YAML'ı metin olarak elle düzenlenmez; değişiklik Unity üzerinden yapılır (`.claude/rules/scenes-prefabs.md`).

## 4) Kod ve his

- **Tuning:** ayarlanabilir oyun değerleri (hız, süre, kuvvet, mesafe, eğri) metod gövdesine gömülmez; ScriptableObject ayar dosyalarında tutulur. Sınıf adları ve kuralları: PROJECT.md §3. Yeni alan `[Header]`/`[Tooltip]` ve varsayılan değerle eklenir. Çalışma anında ayar dosyasına asla yazma (oyun modundaki yazma kalıcıdır); hesaplanan değerler bileşende özel alan olarak tutulur.
- **Animasyon standardı** (her animasyonda): doğrusal zamanlama yok; anticipation, overshoot ve settle, follow-through ve overlapping action, hacmi koruyan squash & stretch, yumuşak parçalarda jiggle. Görünür poz kanalları çıplak `Lerp`/`MoveTowards` ile değil yay (spring) ya da `AnimationCurve` ile sürülür; her eyleme juice eklenir. Uzuvlar yüzeylerin içine girip çıkmaz. Hangi reçete hangi sisteme: PROJECT.md §6 · kurallar `docs/pipeline/FEEL_RULES.md`.
- Her karede (Update) bellek ayırma yok; fizik sorgularında `NonAlloc` ve statik tampon. Bütçeler: `docs/engineering/PERF_RULES.md`.
- Sistemler arası sözleşmeler `docs/engineering/CONTRACTS.md`'dedir. Public API ya da sözleşme değişikliği **gameplay-architect** incelemesinden geçer; CONTRACTS aynı işte güncellenir; `Haber:` yazılır.
- Kaynak kontrolü git; uzak depo ve dal PROJECT.md §4. Son değişiklikler için `git diff` / `git log`. `Library/`, `Temp/`, `Logs/`, `UserSettings/`, `Builds/` ve IDE dosyaları depoda tutulmaz (`.gitignore`). Pull sonrası sorun ya da conflict: `/git-fix`.

## 5) Temeller — her oyunda baştan, çünkü sonradan pahalı

- **Metin:** oyuncunun gördüğü hiçbir metin koda ya da görsele gömülmez; anahtar + metin tablosundan gelir. UI kutuları uzamaya dayanır (kısa etiket 2–3 kat, uzun metin ~1,3 kat): sabit genişlikte tek satır yok, sarma ya da sınırlı auto-size. Font yedek zinciri Türkçe karakterleri (ğ ş ı İ) baştan kapsar. Ayrıntı: `docs/pipeline/UI_RULES.md` §3.
- **Kültür:** veri, anahtar ve kayıt kültürden bağımsızdır: karşılaştırmada `StringComparison.Ordinal`/`OrdinalIgnoreCase`, dönüşümde `ToUpperInvariant`/`ToLowerInvariant`, sayı ve tarih okuma-yazmada `CultureInfo.InvariantCulture`. (Türkçe Windows'ta `"i".ToUpper()` = `"İ"` olur, anahtar eşleşmesi bozulur.) Oyuncuya gösterilen sayı ve tarih oyuncunun diline göre biçimlenir.
- **Girdi:** oyun kodu yalnız Input System eylemlerini okur; her eylem yeniden atanabilir; ekrandaki tuş adı ve ikonu bağlamadan (binding) okunur, elle yazılmaz.
- **Kayıt:** JSON + `saveVersion` + sıralı göç (migration); BinaryFormatter yok; önce geçici dosyaya yaz, sonra yedekli değiştir (`File.Replace`). PlayerPrefs yalnız ayarlar içindir.
- **Erişilebilirlik tabanı:** tuş atama, basılı tut / aç-kapa seçeneği, altyazı, anlam yalnız renge binmez, yazı boyutu ayarı, kamera sarsıntısı ve flaş için şiddet ayarı.
- **Platform:** platform kodu ve `#if UNITY_…` yalnız platform katmanında (`docs/engineering/PLATFORM_RULES.md`).
- Proje başı hazırlık listesi ve durumu: `docs/production/READINESS.md`.

## 6) Komutlar ve yardımcılar

| Komut | Ne yapar |
|---|---|
| `/setup-check` | Kurulum ve bağlantı kontrolü, sana gelen haberler (her oturum başında) |
| `/director <iş>` · `/director durum` | Çok parçalı işi böler, iş kartına yazar, adım adım yürütür · kim neyi bitirdi, ne kaldı (push'lanmış işe göre) |
| `/kit-change` | Sistemin kendisinde değişiklik (kural, komut, yardımcı, izin): yerini seçer, çakışma arar, sürüm ve haber |
| `/audit` | Mevcut oyunu salt-okuma ile inceler, `docs/engineering/AUDIT.md` yazar; herkes yapabilir, oturumlara ve bilgisayarlara bölünebilir |
| `/mechanic <ad>` | Tasarımdan mekanik (L): ticket → onay → sandbox'ta uygulama → test → his → taşıma. M boyunda hızlı yolu önerir |
| `/puzzle <id>` | Mevcut sistemlerle bulmaca ya da senaryo kurar (yeni kod yazmadan) |
| `/asset [ID]` | Bir asset'i baştan sona: brief → onay ve referans → ilk tasarım ve revizeler → mesh ve sanat döngüleri → hazır prefab; insana yalnız onay noktalarında gelir (modül: asset-3d-blender) |
| `/brief <ID>` · `/blender-lane` · `/unity-lane` | Asset hattının tek tek adımları: brief → Blender → Unity (modül: asset-3d-blender) |
| `/ui-lane` | UI: Figma → Unity (responsive, yerelleştirmeye hazır; modül: ui-figma) |
| `/polish-pass` | His ve juice geçişi; revizeler ("yürüyüş daha dinamik olsun") de buradan |
| `/perf-check` | Performans ölçümü ve bütçe kontrolü |
| `/sandbox-scene` | Kendi deneme sahnen: yoksa kurar, varsa açar |
| `/promote <şey>` | Sandbox'ta çalışan işi ana ya da bölge sahnesine güvenle taşır |
| `/git-fix` | Pull/merge conflict ve pull sonrası bozulma (commit/push yapmadan) |
| `/wrap-up` | Oturum kapanışı: günlük + GitHub Desktop için commit metni |

Komut şart değil: kullanıcı düz cümleyle iş isteyebilir. Boy ve yol §2'deki tabloyla seçilir; iş bir komutun kapsamındaysa (revize → `/polish-pass`, yeni asset → `/asset`, gelen FBX → `/unity-lane`, büyük mekanik → `/mechanic` …) o komutun adımlarını uygula. Her komut kendi model ve effort ayarıyla gelir (dengeli profil: `studio-kit/MODEL_PROFILI.md`). İnsanlar için kılavuz: `docs/KOMUTLAR.md`.

Yardımcılar (subagent): **planlama** producer · game-designer · design-ref — **yapım** gameplay-programmer · level-designer · technical-artist · narrative-writer · 3d-modeler · texture-artist (modül: asset-3d-blender) — **kalite** gameplay-architect · qa-tester · asset-checker · mesh-director (modül: asset-3d-blender) · art-director · feel-director.

@docs/project/PROJECT.md
@docs/design/PILLARS.md
@docs/production/BOARD.md
