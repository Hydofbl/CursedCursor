# TEAM — 3 kişi, tek repo

## Kim kim (rol uzmanlıktır, sınır değil)
| Kişi | Rol | Uzmanlığı (haber adresi) |
|---|---|---|
| **Oğuzhan Hüseyin Kayalı** | Tasarım | Oynanış kuralı, denge, bölüm, kart, ilerleme |
| **Yaren "Ada" Çetinkaya** | Sanat | Çizim, stil, palet, UI görünüşü, animasyon |
| **Hidayet Furkan Birel** | Kod | API, sözleşme, mimari, kayıt, build |

Kaç Claude hesabı kullanıldığı OPEN. Repoda Codex oturumlarının da günlüğü var (`log/Codex.md`).
**Herkes her alanda çalışır, sırayla.** Alan tablosu ve haber adresleri: `Docs/project/PROJECT.md` §10.

## Ne herkese gider, ne kişiye özel kalır
**Git ile herkese gider:** `CLAUDE.md` · `.claude/` · `.mcp.json` · `.githooks/` · `Docs/` (kimlik kartı `Docs/project/PROJECT.md` dahil) · `studio-kit/`.
**Kişiye özel kalır:** `CLAUDE.local.md` · `.claude/settings.local.json` · `git config core.hooksPath .githooks` (herkes bir kez) · MCP kurulumları · Claude'un kişisel hafızası (repo kuralları hafızayla çelişirse repo kazanır) · repo dışındaki kaynak dosyalar (ör. PSD; ayrıca yedeklenir).

## Her ekip üyesinin tek seferlik kurulumu
1. Unity kapalıyken GitHub Desktop → **Fetch origin** → **Pull origin**.
2. GitHub Desktop → **Repository** → **Open in Command Prompt** → `git config core.hooksPath .githooks`. **Gece işinin yürüdüğü bilgisayarda henüz yapılmadı** (2026-12-25'te bakıldı, ayar boş).
3. Claude Desktop → **Code** → proje klasörü olarak repo kökü.
4. Unity 6000.3.27f2 ve MCP for Unity (PROJECT.md §5). WebGL paketi için Unity Hub'dan Web modülü.
5. İlk komut: `/setup-check` (`CLAUDE.local.md`'yi birlikte doldurur; bu dosya henüz yok). Sandbox sahnesi isteğe bağlı: `/sandbox-scene`.

## Çalışma modeli: herkes her yerde, sırayla
- **Sıra:** işe başlarken BOARD'da kendi bölümüne `Üzerinde: <iş>` (Claude yazar); bu satır kilittir. İş bitince `/wrap-up` boşaltır.
- **Onay yok, haber var:** başkasının alanını etkileyen değişiklik commit açıklamasına `Haber: <kişi> — <ne>`. **İstisna:** görseller sanat skill'leri onaylamadan "tamam" sayılmaz (D010).
- **Tek kısıt araç:** Unity'yi aynı anda tek oturum kullanır.

## Günlük git ritmi
1. Başlarken: **Fetch origin** → (varsa) **Pull origin** → Unity → `/setup-check`.
2. Küçük parçalar, gün içinde birkaç commit + **Push origin**.
3. Bitirirken: `/wrap-up` → metni GitHub Desktop'a yapıştır → **Commit to main** → **Push origin**. Commit metni yalnız `/wrap-up` ile hazırlanır (D004).
4. Pull sonrası sorun ya da conflict: `/git-fix`. Code ekranındaki **Create PR** düğmesini kullanma.
