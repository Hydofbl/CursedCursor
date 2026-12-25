# REHBER — bu sistemi nasıl kullanırız

Ekip için günlük kullanım kılavuzu. Takvim yok; **nasıl çalıştığı** ve **ne yazacağın** var.
Tek seferlik kurulum: `docs/production/TEAM.md`.

---

## 1. Büyük resim
```
   Oğuzhan'ın Claude'u     Ada'nın Claude'u        Furkan'ın Claude'u
   tasarım                 sanat                   kod
          │                       │                        │
          └──────────── aynı GitHub reposu ─────────────────┘
             CLAUDE.md · .claude/ (kurallar, agent'lar, komutlar) · docs/
                                   │
         herkes kendi bilgisayarında, kendi SANDBOX sahnesinde dener
                                   │
                 çalışan iş → /promote → ana sahne → commit (insan)
```
- Ekibin bütün Claude'ları **aynı kuralları** okur, çünkü kurallar repodadır. Biri değiştirip push'larsa diğerleri pull'la alır.
- Kişiye özel olan tek şey `CLAUDE.local.md`'dir: kim olduğun, sandbox sahnen, bilgisayarındaki klasör yolları.
- Kurallar iki katmandır: **kit** (`CLAUDE.md`, `.claude/`, `studio-kit/`; her oyunda aynı) ve **proje** (`docs/project/PROJECT.md` ve proje belgeleri; yalnız o oyuna ait). Yeni bir oyunda kit aynen gelir, proje katmanı formla doldurulur (`studio-kit/README.md`).
- Claude **asla commit ya da push atmaz.** O iş GitHub Desktop'ta, insandadır.

## 2. Yardımcılar (agent'lar) — çağırmasan da komutlar onları çağırır
| Grup | Yardımcı | İşi |
|---|---|---|
| Planlama | **producer** | Sıradaki tek işi seçer, işi parçalara böler |
| | **game-designer** | GDD'den mekanik ticket'ı yazar (sen onaylarsın) |
| | **design-ref** | Belgelerde arar, kaynağını gösterir (ucuz, sık kullan) |
| Yapım | **gameplay-programmer** | Onaylı ticket'ı koda döker |
| | **level-designer** | Bulmaca ve bölge tasarlar (yeni mekanik icat etmez) |
| | **technical-artist** | Shader, palet, VFX, import araçları, görüntü performansı |
| | **narrative-writer** | NPC tepki metinleri, görev ve UI metni |
| | **3d-modeler** | Blender'da model yapar ya da düzeltir (Blender MCP gerekir) |
| | **texture-artist** | UV, palet boyama, doku ve vertex rengi (Blender MCP gerekir) |
| Kalite | **gameplay-architect** | Kodun mimarisini korur (aynı şeyin iki kopyası, tek seferlik çözüm, sözleşme ihlali) |
| | **qa-tester** | Testler + **mekanik kesişimleri** + soft-lock avı |
| | **asset-checker** | Asset teknik kontrolü (isim, ölçek, üçgen, collider…) |
| | **mesh-director** | Blender modelinin mesh, topoloji, UV ve skin denetimi (`MESH_STANDARDS.md`); onayı olmadan model geçmez |
| | **art-director** | Görsel kontrol (3B asset ve UI ekranları) |
| | **feel-director** | His kontrolü (12 ilke, juice, revizeler) |

## 3. Komutlar — herkes hepsini kullanır
Rol bir sınır değil: herkes her alanda çalışır, sırayla. Komutların tam kılavuzu ve **komutsuz, düz cümleyle çalışma**: `docs/KOMUTLAR.md`.

- **Her oturum:** `/setup-check` (başta) · `producer'a sor: sırada ne var?` · `/wrap-up` (sonda)
- **Yönetmen:** Claude her isteğin başında işin boyunu ve yolunu söyler (`Yol: S/M/L`). Büyük, çok parçalı iş: `/director <iş>` · kim neyi bitirdi: `/director durum` · sistemin kendisine kural ya da komut eklemek: `/kit-change`
- **Sahne:** `/sandbox-scene` · `/promote` · **Sorun:** `/git-fix`
- **İş:** `/mechanic` · `/puzzle` · `/audit` · `/asset` (tek asset baştan sona; içinde `/brief` → `/blender-lane` → `/unity-lane`) · `/ui-lane` · `/polish-pass` · `/perf-check`

Tek kısıt araç: Blender hattı Blender MCP'si olan bilgisayarda, UI hattı Figma MCP'si olan bilgisayarda çalışır.

## 4. Bir günün akışı
1. GitHub Desktop → **Fetch origin** → (varsa) **Pull origin** → Unity'yi aç.
2. Claude: `/setup-check` → `producer'a sor: sırada ne var?`
3. İşi yap. Claude ilk satırda işin boyunu ve yolunu söyler (`Yol: M — hızlı yol …`); ağır gelirse "daha hafif" de. Karar gereken yerde seçenekli sorar; sen karar verirsin.
4. `/wrap-up` → GitHub Desktop'ta metni yapıştır → **Commit to main** → **Push origin**.

## 5. Örnek: mekanik eklemek — küçük (M) ve büyük (L)
**Küçük (M): "Zıplama tuşuna basılı tutunca daha yükseğe zıplasın."** Var olan sistemle yapılır, sözleşme değişmez.
Claude: `Yol: M — hızlı yol · yardımcı: yok · ölçek: tek oturum` → beş satırlık plan (ne, nerede, kabul ölçütü, yeni ayar alanı ve varsayılanı, risk) → GDD'de cevap yoksa seçenekli soru → sandbox'ta kod ve ayar → derleme ve kısa test → **sen oynarsın** → beğenmezsen "biraz daha az" → `/wrap-up`.

**Büyük (L): "<çok sistemli yeni mekanik>".** Birden çok sistem ve sözleşme değişiyor, tam akış:
1. Kim boştaysa: `/mechanic <F-xxx>` (Claude BOARD'a `Üzerinde: <F-xxx>` yazar)
2. game-designer tasarım belgesinden ve tasarımcının cevaplarından ticket yazar: kuralların hangi durumda ne yaptığı, kenar durumlar, başka mekaniklerle birleşimi…
3. **Sen onaylarsın** (tasarım belgesine uyuyor mu). Belgede olmayan bir şey eklendiyse karar DECISIONS'a, commit'e tasarım haber adresi (PROJECT.md §10) `Haber:` olarak.
4. gameplay-architect bakar: mevcut kod tek duruma göre yazılmışsa nereler değişecek; sözleşme değişiyorsa CONTRACTS güncellenir, commit'e kod haber adresi `Haber:` olarak.
5. Kod, uygulayanın **sandbox sahnesinde** yazılır → derlenir → test edilir.
6. qa-tester kesişimleri dener: <mekanik A> × <mekanik B>, <mekanik A> × <durum C>…
7. `/polish-pass`: his ve juice.
8. **Sen oynarsın.** Eğlenceli değilse reddedersin.
9. `/promote` → `/wrap-up` → commit ve push (insan).

## 6. Örnek: revize vermek — "yürüyüş daha dinamik olsun"
`/polish-pass yürüyüş — daha dinamik olsun` yaz. Claude önce mevcut yürüyüşün karelerini alır. feel-director bunu somut bir teşhise çevirir
(örn. "gövde gecikmesi yok, kuyruk fazı zayıf"). Değişiklik ayar dosyalarında ve prosedürel animatörde yapılır, kod baştan yazılmaz.
Sonra yeni kareler alınır, önce ve sonra yan yana konur. **Sen oynayıp onaylarsın.** Beğenmezsen "biraz daha sakar olsun" deyip bir tur daha.

## 7. Sandbox — birbirinin işini silmemek
- Herkesin bir deneme sahnesi var: `Sandbox_<Ad>` (her kişiye bir tane). **Yalnız kendininkini açıp kaydedersin.**
- Başkasının denemesine bakmak istersen onun prefab'ını kendi sandbox'ına koyarsın.
- Ana sahneyi (PROJECT.md §4'te adı yazılı) kod üretiyorsa ona elle bir şey konmaz. Bölge sahneleri gelince her birinde aynı anda tek kişi çalışır (BOARD'da `Üzerinde`).
- Çalışan iş `/promote` ile taşınır.

## 8. Pull'dan sonra sorun ya da conflict çıkarsa
Claude'a `/git-fix` yaz. Claude dosyaları yedekler, ne olduğunu açıklar, içerikleri çözer. Sahne dosyalarını satır satır birleştirmeye çalışmaz,
hangi tarafın kalacağını söyler. Son adımı sen yaparsın: GitHub Desktop'ta **Continue merge** → **Push origin**.
İşler karışırsa merge bitmeden **Abort merge** her şeyi pull öncesine döndürür.

## 9. Push koruması — neden Claude push atamıyor?
1. Paylaşılan `.claude/settings.json` git yazma komutlarını **yasaklar**. Kimsenin kişisel ayarı bu yasağı açamaz.
2. `.githooks/` git'in kendi kapısıdır: Claude bir yolunu bulsa bile commit ve push "BLOKLANDI" der.
3. GitHub Desktop'ta sen serbestsin. (Code sekmesinin içindeki terminal Claude'la aynı ortamı paylaşır; orada `git commit` denersen seni de durdurabilir. Commit için GitHub Desktop'ı kullan.)
> Her ekip üyesi bir kez `git config core.hooksPath .githooks` çalıştırmalı (TEAM.md). Bu ayar git ile gitmez.

## 10. Altın kurallar
Önce boy: basit iş basit yoldan, büyük iş iş kartıyla · commit ve push insanın · silme yok (`_ToDelete/`) · başkasının sandbox'ı ve `Üzerinde` satırındaki iş yok · Unity'yi aynı anda tek Claude ·
Configure / Configure All'a basma · Claude tahmin etmez, seçenekli soru sorar; kararlar DECISIONS'a · onay yok, haber var · his kötüyse test geçse de reddet ·
P0 önce, kesmeler en son · stil çapası olmadan toplu asset yok.

## 11. Nerede ne var
| Yer | İçerik |
|---|---|
| `CLAUDE.md` | Ortak beyin, kitin çekirdeği (her oturumda okunur) |
| `docs/project/PROJECT.md` | Oyunun kimlik kartı: sahneler, kod yolları, ekip, kaynaklar, modüller (her oturumda okunur) |
| `studio-kit/` | Kitin kendisi: yeni oyunda kurulum, proje formu, modüller, model profili |
| `docs/KOMUTLAR.md` | Komut kılavuzu + komutsuz, düz cümleyle çalışma |
| `docs/design/` | PILLARS (anayasa) · GAMEPLAY_RULES (tasarımcının cevapları) · GDD · Asset Bible · referans panosu · mekanik ticket'ları |
| `docs/production/` | BOARD (sıra, kim ne tutuyor) · `jobs/` (iş kartları: büyük işlerin adım adım planı) · manifest'ler · DECISIONS · READINESS (hazırlık listesi) · LICENSES.csv · TEAM · kişisel günlükler |
| `docs/pipeline/` | Asset, Unity, his ve UI kuralları · blockout rehberi (`BLOCKOUT.md`) |
| `docs/engineering/` | Mimari, sözleşmeler, "bitti" tanımı, platform, performans, denetim soruları |
| `docs/qa/` | Bilinen sorunlar, raporlar |
| `.claude/` | Agent'lar, komutlar, kurallar, izinler |

---
**Özet / key points**
- Ekip, her kişiye bir Claude, **tek kural seti**: kurallar repoda, kişisel bilgi `CLAUDE.local.md`'de.
- Claude her işin başında **boyunu** söyler: küçük iş doğrudan ya da hızlı yoldan, büyük iş `/mechanic` ya da `/director` iş kartıyla. Öbür bilgisayarın durumu: `/director durum`.
- Herkes **kendi sandbox'ında** dener; ana sahneye `/promote` ile geçilir. Herkes her işi yapar; sıra BOARD'daki `Üzerinde` satırıyla tutulur.
- Büyük mekanik (L) `/mechanic` ile gelir: ticket → senin onayın → mimari → sandbox → QA → his → **senin oyun testin**. Küçük mekanik (M) hızlı yoldan: kısa plan → sandbox → test → senin oyun testin. Başkasını etkileyen değişiklik commit'te `Haber:` olur.
- Revize `/polish-pass` ile verilir; kod değil ayar değişir; sonucu sen onaylarsın.
- Conflict'te `/git-fix`; son tık (Continue merge, Push) her zaman insanda.
