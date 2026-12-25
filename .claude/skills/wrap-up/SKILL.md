---
name: wrap-up
description: Oturumu kapatır. Kişinin kendi günlüğüne yazar, BOARD'daki kendi bölümünü, iş kartındaki kendi adımını ve manifest durumlarını günceller, açık kalan soruları kaydeder, değişen dosyaları özetler ve insan ekibin GitHub Desktop'tan atacağı commit metnini (Summary + Description, Haber satırlarıyla) hazırlar. Claude ASLA commit veya push atmaz. Her oturumun sonunda çalıştır.
model: sonnet
effort: low
---

# /wrap-up — oturum kapanışı (commit ve push yok)

## 1. Durumu yaz
- Manifest'ler: bu oturumda ilerleyen satırların `status`, `owner`, `unity_path`, `feel` alanları güncel olsun.
- `docs/production/BOARD.md`: **yalnız kendi bölümün**. İş bittiyse `Üzerinde: —` yaz (sırayı bırak); yarım kaldıysa ne kaldığını yaz (sıra sende kalır). Yarım iş başka bilgisayarda devam edecekse ya da kimin devam edeceği belli değilse sırayı bırak ve `Not: <iş> <adım/bölüm>'den devralınabilir` yaz. Kendi bölümündeki eski bir "devralınabilir" notunu, iş başkası tarafından devralındıysa ya da bittiyse sil. Biten iş → "Biten işler".
- İş kartı (`docs/production/jobs/J-….md`) bu oturumda ilerlediyse: **yalnız kendi adımının satırı** (✅ / ⏳ / ⛔ · kim · tarih · kanıt) ve `Notlar`'a bir satır. Kartın `Durum` satırı da güncel olsun (sürüyor / bekliyor — adım N devralınabilir / bitti).
- Açık kalan karar → `DECISIONS.md` (tablo sonuna, **Açık**). Kullanıcıya sorulamamış soru varsa seçenekleriyle BOARD'daki kendi bölümüne `AÇIK SORU:` satırı.
- Sorun → `docs/qa/KNOWN_ISSUES.md`.
- Çekirdek dosya (`CLAUDE.md`, `.claude/`, `.githooks/`, `studio-kit/`) değiştiyse `studio-kit/CHANGELOG.md`'ye bir satır.

## 2. Günlük — `docs/production/log/<Ad>.md` (yalnız kendi dosyan)
Şablon yorumunu kapatan `-->` satırının altına, ilk tarihli kaydın üstüne ekle (yorumun içine yazılan kayıt görünmez):
```
## YYYY-AA-GG — <hat>
- Yapıldı: …
- Durum değişimi: <ID: eski→yeni>
- Takıldı / karar bekleyen: …
- Sıradaki: …
```

## 3. Değişen dosyalar
`git status` ve `git diff --stat` (salt okuma). Unity'nin kendiliğinden değiştirdiği dosyaları (örn. ayar ya da paket kilidi) ayrıca belirt.
Commit'e girmemesi gereken bir şey varsa (kişisel dosya, derlenmeyen kod, başkasının sandbox'ı) **uyar**.

## 4. GitHub Desktop için metin
Kullanıcıya **aynen** şu bloğu ver:
```
Summary (≤ 72 karakter):
<alan>: <ne oldu>   (örn. "Asset: 3 prop checked, 1 placed", "Zıplama: ticket onaylandı" ya da "J-261012-gizlenme: adım 2 bitti")

Description:
- <ID/F-xxx> — <ne yapıldı>
- Sahne: <değişen sahne ya da yok>
- Not: <ekip arkadaşlarının bilmesi gereken şey>
- Haber: <kişi> — <ne değişti>   (başkasının alanını etkileyen her değişiklik için bir satır; yoksa yazma)
```
**Haber kuralı:** kimin neye haber adresi olduğu `docs/project/PROJECT.md` §10'daki tablodadır. `.claude/`, `CLAUDE.md`, PROJECT.md, `studio-kit/` ve paket değişikliği her zaman `Haber: herkes`. Onay beklenmez; haber yeter.
Hatırlatma: GitHub Desktop → (gerekirse önce **Fetch origin** / **Pull origin**) → değişiklikleri kontrol et → **Commit to main** → **Push origin**. Code ekranındaki **Create PR** düğmesini kullanma.

Son olarak tek cümle özet ver; ek öneri ekleme.
