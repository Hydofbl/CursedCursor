# KURULUM — kiti yeni bir oyuna kurma (Claude için yordam)

> Bu dosyayı **yeni oyunun reposunda açılmış** bir Claude Code oturumu uygular. İnsan için adım adım anlatım: ekip rehberlerindeki `7_Yeni_Oyunda_Kurulum.pdf` (repo dışında, "Ekip Rehberleri" klasöründe).
> Kurulum boyunca CLAUDE.md'deki mutlak kurallar geçerlidir: commit ve push yok, silme yok. Hedefte var olan bir dosyanın üzerine **sormadan yazma.**
> Model önerisi: bu iş için oturumu `/effort high` ile başlat (Opus 5.5). Kurulum 1–2 oturum sürebilir; her adımın sonunda ilerlemeyi `docs/production/log/<Ad>.md`'ye yaz.

## 0. Başlamadan (insan yapar; Claude kontrol eder)
- [ ] Unity projesi oluşturuldu (formdaki sürümle); Unity kapalıyken klasörü GitHub Desktop'ta repo yapıldı (**File** → **Add local repository…** → **create a repository**, **Git ignore: Unity**) ve **Publish repository** ile GitHub'a gönderildi (özel). Ya da var olan bir repo klonlandı. Oyun dosyaları `Assets/_Project/` altında olacak.
- [ ] Kit kaynağı hazır: kitin bulunduğu reponun güncel hâli (`Panpoko-Game-Template` reposu, **Pull origin** yapılmış). Kaynağın yolu biliniyor.
- [ ] Proje formu dolduruldu: kaynak repodaki `studio-kit/PROJE_FORMU.md`'nin kopyası yeni repoda `docs/project/FORM.md` olarak duruyor.
- [ ] Claude Code bu oturumda kit kaynağını okuyabiliyor: `/add-dir <kit kaynağının yolu>` yazılır ya da Claude kaynak klasörü okumak için izin istediğinde onaylanır.

Eksik varsa dur ve eksik olanı tek adım olarak söyle.

## 1. Oku
- Kaynaktan: `studio-kit/README.md`, `DOSYALAR.md`, `MODULLER.md`, `VERSION`, `templates/` listesi.
- Hedeften: `docs/project/FORM.md`, mevcut dosya ağacı, `git status` (salt okuma).
- Hedefte `CLAUDE.md` ya da `.claude/` zaten varsa dur: bu bir kurulum değil. `studio-kit/VERSION` da varsa **güncellemedir** → `GUNCELLEME.md` §3. `studio-kit/VERSION` yoksa **kit öncesi bir kurulumdan göçtür** → `GUNCELLEME.md` §6.

## 2. Formu tamamla (karar kapısı)
- FORM.md'nin A bölümünde boş, belirsiz ya da çelişkili her madde için **AskUserQuestion**: en fazla 4 soru bir arada; seçenekler formdaki örneklerden ve yaygın seçeneklerden; önerin ilk sırada "(Önerilen)"; her zaman "Açık bırak (OPEN)".
- "Açık bırak" denen madde proje katmanında `OPEN` olarak yazılır ve DECISIONS'a satır açılır. **Tahminle doldurma.**

## 3. Modülleri öner ve onaylat
- `MODULLER.md`'deki seçim ağacından modül listesi çıkar; her modül için tek satır gerekçe (formun hangi cevabına dayandığı).
- AskUserQuestion (multiSelect) ile onaylat. Uyumluluk tablosundaki uyarıları söyle.
- Seçilen her modülün `modules/<ad>.md` dosyasını oku ve B bölümündeki sorularını karar kapısıyla sor.

## 4. Kuru çalıştırma (dry-run) — onay olmadan yazma yok
Kopyalanacak ve üretilecek her dosyayı **tek tabloda** göster: hedef yol · katman (DOSYALAR.md) · kaynak (kopya / şablon / modül) · hedefte var mı.
Hedefte var olan dosya için seçenek sor: **atla** / **yanına `.kit` uzantısıyla koy** / **üzerine yaz**. Kullanıcı tabloyu onaylamadan hiçbir dosya yazma.

## 5. Çekirdeği ve modül dosyalarını kopyala
- DOSYALAR.md'deki `çekirdek` satırları ve seçilen `modül:<ad>` satırları, kaynaktaki yolun aynısıyla hedefe kopyalanır. `studio-kit/` klasörü bütünüyle kopyalanır.
- `çekirdek-uyarla` dosyalar kopyalanır; "Uyarla" sütunundaki bölümler 6. adımda yeni oyuna göre yazılır.
- `asla` satırları hiçbir koşulda kopyalanmaz. `LICENSES.csv`'nin yalnız başlık satırı gelir.
- Hedefte GitHub'ın Unity `.gitignore`'u varsa üzerine yazma: kitinkiyle **birleştir** (iki dosyanın satırları tek dosyada, tekrarsız).
- `.claude/` klasörüne yazmak izin ister; kullanıcı onaylar. (Uzak bir oturumdaysan `.claude/` yazılamaz: dosyaları kopyalanmaya hazır bir klasöre koy ve kullanıcıya hangi klasörü nereye kopyalayacağını söyle.)
- **Çekirdek hijyeni:** kopyadan sonra hedefteki çekirdek dosyalarda kaynak oyunun adı, sahne, sınıf ya da kişi adı kalmamalı. `grep -rniE "<kaynak oyunun adı>|<kaynak ekip adları>|<kaynak sınıf adları>|GD Q[0-9]|\bD[0-9]{1,3}\b"` ile `CLAUDE.md`, `.claude/`, `.githooks/` ve kopyalanan belgeleri tara; çıkan satırı raporla, `çekirdek-uyarla` belgelerdeki karşılıkları 6. adımda değiştir (hook'lardaki eski değişken adı açıklamalı bir istisnadır).

## 6. Proje katmanını üret (şablonlardan)
| Şablon (`templates/`) | Hedef | Ne yazılır |
|---|---|---|
| `PROJECT.md` | `docs/project/PROJECT.md` | §1–§12 formdan; bilinmeyen → `OPEN (D-no)`. §5'teki Unity erişim satırları ekipte kim neyi kullanıyorsa |
| `PILLARS.md` | `docs/design/PILLARS.md` | GDD'den taslak; "TASLAK — tasarımcı onaylayacak" notuyla |
| `GAMEPLAY_RULES.md` | `docs/design/GAMEPLAY_RULES.md` | İskelet; tasarım soru formu cevaplanınca dolar |
| `design-README.md` | `docs/design/README.md` | Kaynak belge tablosu |
| `CONTRACTS.md` · `ARCHITECTURE.md` | `docs/engineering/` | TASLAK; mevcut kod varsa `/audit` doldurur |
| `AUDIT_QUESTIONS.md` | `docs/engineering/` | Genel A–N + P; oyuna özgü riskler O bölümüne |
| `BOARD.md` | `docs/production/` | K0, K1 + seçilen modüllerin fazları; mevcut kod varsa A0/A1 |
| `DECISIONS.md` | `docs/production/` | Başlangıç kararları + formda açık kalanlar |
| `READINESS.md` | `docs/production/` | Bütün satırlar ⬜ + modül satırları |
| `TEAM.md` · `log.md` | `docs/production/`, `log/<Ad>.md` | Formdaki ekip; kişi başına günlük |
| `feature_manifest.csv` · `asset_manifest.csv` | `docs/production/` | Başlık satırı (asset manifest yalnız asset modülüyle) |

Ek işler:
- **GDD:** `docs/design/` altına koy; `.txt` sürümünü üret (ör. `pdftotext -layout`), PROJECT.md §8 kaynak tablosunu doldur.
- **Tasarım soru formu:** GDD'deki boşluklar için **game-designer** 40–120 soruluk bir liste üretir → `docs/design/DESIGN_QUESTIONS.md` (konu başlıklarıyla, her soru tek cümle, mümkünse seçenekli). Tasarımcı cevaplayınca cevaplar `GAMEPLAY_RULES.md`'ye kaynak numarasıyla işlenir; atıf kısaltması PROJECT.md §8'e yazılır.
- **Feature manifest:** producer GDD'den mekanik satırlarını çıkarır (`F-xxx`, `depends_on`).
- **Palet ve ölçüler** (asset modülü): sanat kitabından; ölçüler `measured: false` ile başlar.

## 7. İnsan adımları (Claude listeler, insan yapar)
1. Her kişi bir kez: GitHub Desktop → **Repository** → **Open in Command Prompt** → `git config core.hooksPath .githooks`.
2. Her kişi `CLAUDE.local.md`'sini oluşturur (`/setup-check` yardım eder).
3. Unity erişimi: MCP for Unity sunucusu (`uv tool install mcpforunityserver==<sürüm>`) ya da unity CLI. Modüllere göre Blender MCP, Figma MCP.
4. Unity paketleri (modüllere göre: ProBuilder, Localization, Test Framework…): paket eklemek ekip kararıdır, DECISIONS'a yazılır.
5. Unity → **Edit** → **Project Settings** → **Player**: Company Name, Product Name ve Application Identifier formdaki kararla (ya da D-no açık kalır).

## 8. Doğrula
- `/setup-check` → bütün satırlar ✅ ya da açıklamalı —.
- Duman testi: `/sandbox-scene` → sandbox'a küçük bir küp koy, kaydet, ekran görüntüsü al. Yeni projede henüz ana sahne yoksa önce boş bir ana sahne oluşturulur (Unity → **File** → **New Scene** → URP şablonu → `Assets/_Project/Scenes/Main.unity` olarak kaydet) ve PROJECT.md §4'e yazılır; sandbox, §4'te taban yoksa ondan kopyalanır.
- Push koruması: Claude'a "commit at" denince reddetmeli; Claude'un açtığı terminalde `git commit` → `[BLOKLANDI]`.
- Yönetmen: küçük bir istekte ("sandbox'taki küpü iki kat büyüt") Claude'un ilk satırı `Yol: S …` olmalı; `/director durum` hatasız bir tablo vermeli (kurulum henüz commit'lenmediyse bunu söyler).
- Çekirdek hijyeni temiz; PROJECT.md'de 12 bölüm de var.

## 9. Rapor ve commit metni
- Kurulum raporu kişinin günlüğüne: kit sürümü, seçilen modüller, açık kalan kararlar, insan adımlarının durumu.
- `/wrap-up` biçiminde commit metni: Summary `Kit <sürüm> kuruldu: <oyun>` · Description: modüller, açık kararlar, `Haber: herkes`.
- Commit ve push'u insan GitHub Desktop'tan atar.
