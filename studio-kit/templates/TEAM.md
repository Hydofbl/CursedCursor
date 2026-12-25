# TEAM — <N> kişi, <N> Claude hesabı, tek repo

## Kim kim (rol uzmanlıktır, sınır değil)
| Kişi | Rol | Uzmanlığı (haber adresi) |
|---|---|---|
| **<Ad>** | <rol> | <alanlar> |

**Herkes her alanda çalışır, sırayla.** Alan tablosu ve haber adresleri: `docs/project/PROJECT.md` §10.

## Ne herkese gider, ne kişiye özel kalır
**Git ile herkese gider:** `CLAUDE.md` · `.claude/` · `.mcp.json` · `.githooks/` · `docs/` (kimlik kartı `docs/project/PROJECT.md` dahil) · `studio-kit/` · `Pipeline/` · `Art/`.
**Kişiye özel kalır:** `CLAUDE.local.md` · `.claude/settings.local.json` · `git config core.hooksPath .githooks` (herkes bir kez) · MCP kurulumları · Claude'un kişisel hafızası (repo kuralları hafızayla çelişirse repo kazanır) · repo dışındaki kaynak dosyalar (ör. `.blend`; ayrıca yedeklenir).

## Her ekip üyesinin tek seferlik kurulumu
1. Unity kapalıyken GitHub Desktop → **Fetch origin** → **Pull origin**.
2. GitHub Desktop → **Repository** → **Open in Command Prompt** → `git config core.hooksPath .githooks`.
3. Claude Desktop → **Code** → proje klasörü olarak repo kökü.
4. Unity bağlantısı (PROJECT.md §5): MCP for Unity ya da unity CLI. Modüle göre Blender MCP, Figma MCP.
5. İlk komutlar: `/setup-check` (CLAUDE.local.md'yi birlikte doldurur), `/sandbox-scene`.

## Çalışma modeli: herkes her yerde, sırayla
- **Sıra:** işe başlarken BOARD'da kendi bölümüne `Üzerinde: <iş>` (Claude yazar); bu satır kilittir. İş bitince `/wrap-up` boşaltır.
- **Onay yok, haber var:** başkasının alanını etkileyen değişiklik commit açıklamasına `Haber: <kişi> — <ne>`.
- **Tek kısıt araç:** <ör. Blender hattı Blender MCP'si olan bilgisayarda>.

## Günlük git ritmi
1. Başlarken: **Fetch origin** → (varsa) **Pull origin** → Unity → `/setup-check`.
2. Küçük parçalar, gün içinde birkaç commit + **Push origin**.
3. Bitirirken: `/wrap-up` → metni GitHub Desktop'a yapıştır → **Commit to main** → **Push origin**.
4. Pull sonrası sorun ya da conflict: `/git-fix`. Code ekranındaki **Create PR** düğmesini kullanma.
