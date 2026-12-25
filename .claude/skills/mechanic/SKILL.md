---
name: mechanic
description: Tasarım belgelerinden (GDD, tasarımcı cevapları) bir mekaniği uçtan uca ekler ya da var olanı tasarıma hizalar; büyük (L) mekanikler için tam akış. Argüman olarak mekanik adı ya da feature_manifest ID'si alır (örn. /mechanic F-xxx). Akış ticket, kullanıcı onayı, mimari inceleme, sandbox'ta uygulama, test, QA kesişimleri, his geçişi, insan oyun testi ve ana sahneye taşıma adımlarından oluşur. İş küçükse (M) önce hızlı yolu önerir. Açık noktaları tahmin etmez, seçenekli soru sorar. Her adım sonunda durumu dosyaya yazar.
argument-hint: "<mekanik adı | F-xxx>"
effort: high
---

# /mechanic <ad | F-xxx> — tasarımdan mekanik

Ayrıntılı kurallar: `docs/engineering/DEFINITION_OF_DONE.md` (L seviyesi). Durum `docs/production/feature_manifest.csv`'de tutulur.
Haber adresleri (tasarım, kod): `docs/project/PROJECT.md` §10. Kapsam kuralı: PROJECT.md §9.
**Her adım sonunda durumu manifest'e ve kullanıcının günlüğüne yaz**; oturum kesilirse sonraki oturum buradan devam eder.

## 0. Hazırlık
- **İş kartı adımıysa** (`/director` "J-… adım N" dediyse): boy sorusunu sorma, `/director` önerme (kapsam onaylı); kartın gösterdiği bölümlerden başla; BOARD satırı `Üzerinde: J-… adım N (F-xxx)`.
- **Boy kontrolü (önce):** iş DoD'ye göre M ise (var olan sistemlerle, public API ve sözleşme değişmeden, tek oturumda) tam akış gereksiz olabilir. Kullanıcı açıkça "tam akış" demediyse bir kez sor (AskUserQuestion): **Hızlı yol (Önerilen)** — mini ticket, sandbox, test, kullanıcının oyun testi (DoD "Hızlı yol") · **Tam akış** — ticket dosyası, mimari, QA ve his incelemesi · **Açık bırak** — iş başlamaz, satır `blocked`. Hızlı yol seçilirse bu dosyanın geri kalanı yerine DoD'deki hızlı yolu uygula. İş birden çok hat ya da oturum istiyorsa `/director` öner.
- Manifest satırını bul (yoksa producer'la birlikte ekle). `depends_on` satırları `done` değilse **dur**, önce onları öner.
- Satır `blocked` ya da `demo=open` ise ilgili DECISIONS satırını göster ve kararı **karar kapısıyla** (CLAUDE.md §1, AskUserQuestion) iste; kararı DECISIONS'a yaz, commit'e tasarımın haber adresine `Haber:`.
- BOARD'da başka birinin `Üzerinde` satırı bu sistemi tutuyor mu? Tutuyorsa **dur** ve kullanıcıya söyle. Tutmuyorsa kendi bölümüne `Üzerinde: F-xxx` yaz.

## 1. Ticket (status → `spec`)
- **game-designer** subagent'ı: `TICKET_TEMPLATE.md` ile `docs/design/<mekanik>.md`. Kaynak: PROJECT.md §8'deki tasarım belgeleri + GAMEPLAY_RULES.
- Mekanik prototipte varsa (`proto`) ticket "hizalama" ticket'ıdır: mevcut davranış ↔ kural farkını listeler.
- game-designer'ın döndüğü `AÇIK SORULAR`'ı kullanıcıya AskUserQuestion ile sor (en fazla 4'er); cevapları ticket'a ve DECISIONS'a işle. "Açık bırak" seçilen madde OPEN kalır; mekaniğin çekirdeğini etkiliyorsa iş `blocked`.

## 2. Onay — kullanıcı (status → `approved`)
- Ticket'ı kullanıcıya özetle; kullanıcı onaylamadan koda geçme. Onay ticket'a ad ve tarihle yazılır. Kaynaklarda olmayan ya da onları değiştiren nokta varsa DECISIONS'a yaz ve `/wrap-up` commit'ine tasarımın haber adresine `Haber:` ekle.

## 3. Mimari plan
- **gameplay-architect:** mevcut sistemle yapılabilir mi, hangi dosyalar, sözleşme etkisi, test planı.
- Public API / CONTRACTS / sahne yapısı değişiyorsa kullanıcıya açıkça söyle, "evet"ini al; CONTRACTS'ı aynı işte güncelle, commit'e kodun haber adresine `Haber:`.

## 4. Uygulama (status → `impl`) — kendi sandbox sahnende
- **gameplay-programmer** (ya da ana oturum) ticket'ı uygular: tuning alanları, yay/eğri, NonAlloc, hedefli düzenleme, temel kurallar (CLAUDE.md §5).
- Derle → console temiz. Saf mantık için EditMode testi.

## 5. Test (status → `tested`)
- Oynanış dizisi (PROJECT.md §5'teki yol ya da PlayMode testi) + **qa-tester** (kabul kriterleri + CONTRACTS §9 kesişimleri + soft-lock).
- Kritik/Yüksek hata varsa `fix` → 4'e dön.

## 6. His (status → `feel`)
- **`/polish-pass`** → feel-director GEÇTİ. Kişilik anlarında abartı, gündelikte hafiflik (FEEL_RULES).

## 7. İnsan onayı — oyun testi
- Kullanıcı sandbox'ta oynar (isterse ekipten birine de oynatır). Test geçse de his kötüyse **reddedebilir** (PROJECT.md §9 kapsam kuralı).
- Performans: büyük sistemse `/perf-check` kısa ölçüm.

## 8. Bitiş (status → `done`)
- `/promote` (gerekiyorsa) · BOARD "Biten işler" · günlük · `/wrap-up` (commit metni; commit ve push'u insan atar).
