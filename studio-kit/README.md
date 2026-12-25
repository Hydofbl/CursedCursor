# Panpoko Studio Kit

Stüdyonun Claude Code sistemi. İki parçadan oluşur: her oyunda **aynı kalan** kurallar, komutlar ve yardımcılar; ve her oyunda **yeniden doldurulan** bir proje katmanı.
Amaç: yeni bir oyunda sistemi sıfırdan kurmamak. Kit kopyalanır, proje formu doldurulur, Claude proje katmanını şablonlardan üretir.

- Sürüm: `VERSION` · değişiklikler: `CHANGELOG.md`
- Kitin evi: **`Panpoko-Game-Template`** reposu. Her oyun kitin bir kopyasını taşır; iyileştirme önce bu repoda yapılır, oyunlara `GUNCELLEME.md` §3 ile dağıtılır. İlk örnek kurulum Opossum'dur; kit belgeleri onu yalnız örnek olarak anar.

## Üç katman
| Katman | Ne | Nerede | Yeni oyunda |
|---|---|---|---|
| **Çekirdek** | Mutlak kurallar, karar kapısı, temeller, komutlar, yardımcılar, git koruması | `CLAUDE.md`, `.claude/`, `.githooks/`, `.gitattributes`, `.gitignore`, `CLAUDE.local.example.md`, `studio-kit/` ve birkaç ortak belge | Aynen kopyalanır |
| **Modül** | İsteğe bağlı yetenek: Blender hattı, Figma UI, yerelleştirme, çok oyunculu, mobil… | `studio-kit/modules/<ad>.md` + ilgili skill, agent, rule ve belgeler | Formdaki cevaplara göre seçilir |
| **Proje** | Oyunun kendisi: kimlik kartı, tasarım, sözleşmeler, kararlar, iş listesi | `docs/project/PROJECT.md` + `docs/design/`, `docs/production/`, `docs/engineering/CONTRACTS.md` … | `templates/`'ten, formla üretilir |

Hangi dosyanın hangi katmanda olduğu tek tabloda: `DOSYALAR.md`.

**Altın kural: çalışan çekirdekte oyun adı yok.** `CLAUDE.md`, `.claude/` ve `.githooks/` oyuna özgü her bilgiyi `docs/project/PROJECT.md`'nin numaralı bölümlerinden okur ("PROJECT.md §4" gibi). Bu yüzden PROJECT.md'nin bölüm numaraları kitin **arayüzüdür**: numara değişirse kitin büyük sürümü değişir. (`studio-kit/` belgeleri Opossum'u yalnız örnek olarak anar.)

## Hangi durumda hangi dosya
| Durum | Oku |
|---|---|
| Bir oyunda günlük çalışma | `docs/KOMUTLAR.md`, `docs/REHBER.md` (kit ayrıca bir şey istemez) |
| Yeni bir oyuna başlıyoruz | `PROJE_FORMU.md` (insanlar doldurur) → `KURULUM.md` (Claude uygular) |
| Hangi modüller? | `MODULLER.md` + `modules/<ad>.md` |
| Sisteme kural, komut ya da yardımcı ekleyeceğiz | `/kit-change` (Claude uygular; kurallar `GUNCELLEME.md` §2) |
| Kitte bir şeyi iyileştirdik, başka oyuna taşıyacağız | `GUNCELLEME.md` |
| Hangi işte hangi model ve effort? | `MODEL_PROFILI.md` |
| Hangi dosya hangi katmanda? | `DOSYALAR.md` |

## Kitin ilkeleri
1. Claude commit ve push yapmaz; insan GitHub Desktop'tan atar.
2. Silme yok; silinecek dosya `_ToDelete/`'e taşınır.
3. Sıra BOARD'daki `Üzerinde:` satırında, haber commit'teki `Haber:` satırında.
4. Tahmin yok, seçenekli soru var (karar kapısı, CLAUDE.md §1).
5. Sonradan pahalı olanlar baştan yapılır (CLAUDE.md §5 temeller + `docs/production/READINESS.md`).
6. Model ve effort işe göre seçilir (dengeli profil).
7. His ve görünümde son söz insanın oyun testidir.
8. Her istek önce boylanır, en hafif yol seçilir (yönetmen, CLAUDE.md §2); çok parçalı iş iş kartıyla takip edilir (`/director`).

## Güvenlik katmanları ve sınırları
- `.claude/settings.json` deny kuralları ve `.githooks/` (STUDIO_CLAUDE, CLAUDECODE değişkenleri) Claude'un commit ve push'unu iki ayrı yerden durdurur. Bunlar **kazaya karşıdır**: komutu bambaşka bir biçimde yazan bir çağrıyı her zaman yakalayamaz. Asıl güvence GitHub'da dal koruması (Pro/Team planı) ve insanın commit disiplinidir.
- Çekirdek dosyalara (`CLAUDE.md`, `.claude/`, `.githooks/`, `studio-kit/`, PROJECT.md) yazmadan önce Claude her seferinde onay ister (`ask` kuralı).
- Yan etki: komut metninde " commit" ya da " push" geçen bazı salt-okuma git komutları da reddedilir (ör. `git log --grep commit`). Claude metin aramak için Grep aracını kullanır; bu bilinçli bir tercih.
- Uzak oturumlar (bilgisayara köprüyle bağlanan bulut oturumları) `.claude/` klasörüne yazamaz; o durumda dosyaları insan kopyalar.

## Neden plugin değil?
Claude Code plugin'leri skill, agent, hook ve MCP taşıyabilir; ama `CLAUDE.md` ve `rules/` taşıyamaz, komutlar `/kit:komut` diye adlanır ve özel repodan kurulum için herkesin git kimlik bilgisi gerekir. Bu yüzden kit **kopyalanarak** kurulur. Kit kendi reposuna taşındığında plugin seçeneği yeniden değerlendirilir (`GUNCELLEME.md` §5).

## Bilinen boşluklar (v1)
- Motor modülü yalnız Unity. Godot ya da Unreal için çekirdeğin Unity'ye dayanan kısımları (sandbox, promote, perf-check, C# kuralları) yeni bir motor modülüyle karşılanmalı.
- Asset hattı 3B (Blender). 2B oyun için ART_RULES ve PIPELINE yeniden yazılır; skill'ler (`/brief`, `/unity-lane`) büyük ölçüde işe yarar.
