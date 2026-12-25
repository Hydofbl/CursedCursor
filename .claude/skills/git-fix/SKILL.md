---
name: git-fix
description: Pull veya merge conflict'i ya da pull sonrası bozulma (derleme hatası, kayıp referans, paket sorunu) için teşhis ve düzeltme. Dosya içeriklerini çözer ve yedekler; commit, merge, pull, checkout gibi git yazma komutlarını ASLA çalıştırmaz. Bitirme adımını (Continue merge, commit, push) insan GitHub Desktop'tan yapar.
model: opus
effort: high
---

# /git-fix — conflict ve pull sonrası sorunlar

Claude'a git yazma komutları kapalıdır. Kullanabileceğin: `git status`, `git diff`, `git log`, `git show`, `git ls-files`, `git blame` (salt okuma) ve dosya düzenleme.
**Kural: kimsenin işini silerek çözme.** Emin değilsen iki tarafı da koru ve sor (karar kapısı, CLAUDE.md §1: hangi tarafın kalacağını seçenekli soru olarak sor).

## 1. Teşhis
- `git status` · `git ls-files -u` · `git diff --name-only --diff-filter=U` · `git log --oneline -8 --all --graph`.
- Durum hangisi? **(a)** merge sürüyor, conflict'li dosyalar var · **(b)** conflict yok ama Unity bozuk (derleme hatası, missing script, pembe materyal) · **(c)** push reddedildi ("behind").
- (c) ise: kullanıcıya "GitHub Desktop → **Fetch origin** → **Pull origin**" de; conflict çıkarsa (a)'ya geç.

## 2. Yedek (silme yok)
Conflict'li her dosyayı `_ConflictBackup/<YYYYMMDD-HHMM>/<aynı yol>` altına kopyala (çalışma kopyası, işaretleriyle birlikte). Bu klasör gitignore'dadır.
Taraflar: `git show :1:<yol>` ortak ata · `:2:` bizim (yerel) · `:3:` onların (gelen).

## 3. Dosya türüne göre çöz
| Tür | Yöntem |
|---|---|
| Kod (`.cs`) | Üç tarafı oku, **iki tarafın niyetini de koruyarak** birleştir, işaretleri temizle. Sonra derle ve console oku. Sözleşme çakışması varsa gameplay-architect'e danış. |
| Takip ve belge (`.md`, `.csv`, `.json`) | Genelde **ikisini de tut** (iki günlük satırı, iki manifest satırı). Aynı satırın iki farklı değeri → yeni olanı tut, eskisini nota yaz. |
| Unity YAML (`.unity`, `.prefab`, `.asset`, `.mat`, `.controller`) | **Satır satır birleştirme yok.** Hangi tarafın kalacağına karar ver (genelde o sahneyi ya da prefab'ı BOARD'da tutan kişinin tarafı). Kullanıcı GitHub Desktop'ta dosyanın yanındaki menüden "**Use the modified file from …**" ile o tarafı seçer. Diğer taraftaki küçük değişikliği listele; merge bittikten sonra Unity içinde yeniden uygula. |
| `.meta` | GUID çakışması: projede referans verilen GUID'i koru (genelde zaten push'lanmış "onların" tarafı). GUID değişirse referans kopar. Emin değilsen sor. |
| Binary (`.png`, `.fbx`, `.pdf`, `.wav`) | Birleştirilemez. Bir tarafı seç (GitHub Desktop menüsü). İkisi de lazımsa diğerini yeni adla kaydet: `git show :3:<yol> > <yol-adı>_theirs.<uzantı>`. |
| `Packages/manifest.json` | İki tarafın paketlerini birleştir. `packages-lock.json` için gelen tarafı al; Unity açılınca yeniden çözer. |

## 4. Bitirme (insan yapar)
Kullanıcıya adım adım yaz:
1. GitHub Desktop'ta conflict listesi "resolved" görünüyorsa **Continue merge** (ya da **Commit merge**).
2. Ardından **Push origin**.
3. İşler kötüye giderse: merge bitmeden **Abort merge** her şeyi pull öncesine döndürür (yedekler `_ConflictBackup/`'ta durur).

## 5. Pull sonrası Unity bozuksa (durum b)
- Console'u oku. Derleme hatası → düzelt (normal kod düzenlemesi).
- "Missing script" ya da kayıp referans → `.meta` GUID'lerine bak (`git log -p -- <yol>.meta`). Kayıp `.meta` var mı?
- Paket hatası → Unity'nin paketleri yeniden çözmesini bekle. `Library/` klasörünü silmek gerekiyorsa **kullanıcıya sor** (silme kuralı).
- Önce **Assets → Reimport** ile dene.

## 6. Kapanış
Günlüğe ne olduğunu ve nedenini yaz. Tekrarlamaması için öneri ver (önce pull, küçük commit, BOARD'da `Üzerinde` ile sıra).
