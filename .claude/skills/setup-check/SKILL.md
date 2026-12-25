---
name: setup-check
description: Oturum ve kurulum sağlık kontrolü. Kim olduğunu (CLAUDE.local.md), push korumasını, Unity bağlantısını (unity CLI veya MCP for Unity), Blender ve Figma MCP'yi, sandbox sahnesini, repo durumunu, proje kimlik kartını, BOARD'daki sırayı, açık iş kartlarını ve sana gelen haberleri kontrol eder; tek tablo basar. Her oturumun başında ya da "bir şey bozuk mu?" şüphesinde çalıştır. Hiçbir şeyi değiştirmez.
model: sonnet
effort: low
---

# /setup-check — kurulum kontrolü (salt okuma)

Sırayla kontrol et, sonunda **tek tablo** bas. Hiçbir ayarı kendin değiştirme; eksik varsa kullanıcıya tek adım söyle.
Oyuna özgü yollar ve adlar `docs/project/PROJECT.md`'den okunur (sahne ve sandbox §4, Unity erişimi §5, motor sürümü §2, aktif modüller §12).

1. **Kimlik:** `CLAUDE.local.md` var mı? Ad, rol, sandbox sahnesi, (Blender hattı açıksa) `BLENDER_ROOT` dolu mu? Yoksa: `CLAUDE.local.example.md`'yi kopyalayıp doldurmayı öner, birlikte doldur.
2. **Push koruması:**
   - `.git/config` dosyasını **Read ile oku** (`git config` komutu Claude'a kapalıdır, bilinçli olarak): `[core]` altında `hooksPath = .githooks` olmalı. Yoksa kullanıcıya söyle: GitHub Desktop → **Repository** → **Open in Command Prompt** → `git config core.hooksPath .githooks`.
   - `.githooks/pre-commit` ve `pre-push` var mı · `.claude/settings.json` deny listesi ve `env.STUDIO_CLAUDE` var mı.
3. **Repo durumu:** `git status -sb` (salt okuma). Commit'lenmemiş değişiklik ya da `behind` var mı? Behind ise: "GitHub Desktop'ta **Pull origin** yap". Son fetch eskiyse **Fetch origin** öner.
4. **Proje kimliği:** `docs/project/PROJECT.md` okunuyor mu, §1–§12 başlıkları yerinde mi? `studio-kit/VERSION` kaç? Eksikse ❌ ve "kit kurulumu yarım" de (`studio-kit/KURULUM.md`).
5. **Unity:** editör açık mı? Hafif bir okuma dene: unity CLI (`unity command console --tail 5 --format json`) ya da MCP (`read_console`). Bağlı değilse: Unity açık mı, MCP for Unity penceresi **Connected** mı? (Configure / Configure All'a **basma**.)
   - Editör sürümü `ProjectSettings/ProjectVersion.txt` ve PROJECT.md §2 ile aynı mı? Çalışan editörden okunamıyorsa ProjectVersion.txt yeterli.
   - MCP'de `execute_code` (eval) hata veriyorsa satırı ❌ değil **⚠️** yap ve PROJECT.md §5'teki yedek yolları söyle (menü öğesi, `run_tests`, ekran görüntüsü, `manage_asset duplicate`). Eval'in ön koşulu eksikse (ör. pull edilmemiş bir klasör) "GitHub Desktop'ta **Pull origin**".
6. **Blender MCP** (yalnız `CLAUDE.local.md`'de "var" ise; yoksa —): `get_objects_summary` ya da `print(bpy.app.version_string)`.
7. **Figma MCP** (yalnız `CLAUDE.local.md`'de "var" ise; yoksa —): `whoami` ya da benzeri hafif çağrı.
8. **Sandbox:** PROJECT.md §4'teki sandbox yolunda kullanıcının sahnesi var mı? Yoksa `/sandbox-scene` öner (`/sandbox` değil; o Claude Code'un ayar komutu).
9. **Belgeler:** `docs/design/PILLARS.md`, `GAMEPLAY_RULES.md`, `docs/production/BOARD.md`, `READINESS.md`, manifest'ler okunuyor mu? Manifest özetini çıkar (asset: todo/…/final; feature: proto/todo/…/done).
10. **BOARD ve iş kartları:** kullanıcının bölümünde yarım kalmış iş var mı? (Önceki oturum limitle kesildiyse buradan devam edilir.) Kullanıcıya bırakılmış **AÇIK SORULAR** var mı? Diğerlerinin `Üzerinde` satırlarını da listele: sıra kimde, neye dokunulmaz. `docs/production/jobs/` altında `Durum: bitti` olmayan kartlar: sıradaki ⬜ adım ne, devralınabilir adım var mı, bu bilgisayarın aracını (Blender MCP, Figma MCP) bekleyen adım var mı?
11. **Haberler:** `git log -15 --format="%h %an %ad%n%s%n%b" --date=short --name-only` (salt okuma; değişen dosya adlarıyla). Açıklamalarda `Haber: <bu kişinin adı>` ya da `Haber: herkes` geçen satırları göster. CONTRACTS, ARCHITECTURE, PROJECT.md, builder ya da `.claude/` değiştiyse ayrıca söyle. `CLAUDE.md`, `.claude/` ya da `studio-kit/` değiştiyse şunu da ekle: "Pull'ı bu oturum açıkken yaptıysan oturumu kapatıp yeniden aç; yeni kurallar oturum başında yüklenir."

## Çıktı
```
KURULUM KONTROLÜ — <Ad> (<rol>)
| Alan | Durum | Not |
|---|---|---|
| Kimlik (CLAUDE.local.md) | ✅/❌ | |
| Push koruması | ✅/❌ | hooksPath = ? |
| Repo | ✅/⚠️ | temiz / değişiklik var / behind N |
| Proje kimliği | ✅/❌ | PROJECT.md · kit <sürüm> |
| Unity | ✅/❌ | CLI / MCP · sürüm |
| Blender MCP | ✅/❌/— | |
| Figma MCP | ✅/❌/— | |
| Sandbox | ✅/❌ | |
| Manifest | ✅ | asset: … · feature: … |
| Yarım iş / açık soru | — / <iş> | |
| İş kartları | — / N | <J-… adım N bekliyor · kimde> |
| Sıra (BOARD) | — | <kim neyi tutuyor> |
| Haberler | — / N | <kimden, ne> |
```
❌ varsa **tek** düzeltme adımı söyle. Hepsi tamamsa: "producer'a sor: sırada ne var?"
