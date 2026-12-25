---
name: director
description: Yönetmen (orkestra şefi). Birden çok adım, hat, kişi ya da oturum gerektiren büyük bir isteği (L) parçalara böler; her adıma komut, yardımcı ve gereken aracı (Unity, Blender MCP, Figma MCP) yazar; sırayı ve bağımlılığı kurar; planı docs/production/jobs/ altında bir iş kartına yazar ve adım adım yürütür. "durum" argümanıyla ya da "ne durumda, öbür bilgisayardaki Claude bitirdi mi, kim ne yapıyor?" sorularında BOARD, iş kartları, git log ve günlüklerden durum tablosu verir. Küçük işler (S, M) için kullanma; onları ana oturum doğrudan ya da hızlı yoldan yapar.
argument-hint: "<büyük istek> | durum [J-…]"
effort: medium
---

# /director — büyük işi planla, dağıt, takip et

Her isteği zaten ana oturum boylar (CLAUDE.md §2). Bu komut iki iş içindir:
**A. Büyük iş (L)** — birden çok adım, hat, kişi ya da oturum. **B. Durum** — kim neyi bitirdi, ne kaldı.
Bilgisayarlar arası tek ortak hafıza repodur: iş kartı, BOARD, günlükler ve commit'ler. **Push'lanmamış iş başka bilgisayardan görünmez.**

## A. Büyük iş
1. **Hafif oku:** BOARD (fazlar, kapılar ⛔, kim neyi tutuyor) · `docs/production/jobs/` (aynı iş için açık kart var mı? varsa onu sürdür) · manifest'lerde ilgili satırlar · DECISIONS'ta ilgili kararlar. Tasarım belgesini baştan okuma; gereken bölümü design-ref'e sor. Çok okuma gerekiyorsa taslağı producer'a (Mod 2) yaptır.
2. **Boy kontrolü:** iş gerçekten L mi (DoD)? Değilse söyle, kart açmadan ana oturumun yoluyla yap (S doğrudan, M hızlı yol).
3. **Parçala:** önce en küçük oynanabilir dilim (PROJECT.md §9 kapsam kuralı). Her adım **tek oturumluk** olsun. Her adıma: ne · komut ya da yardımcı · araç (Unity / Blender MCP / Figma MCP / yalnız repo) · bağlı olduğu adım · bitti ölçütü (DoD).
4. **Kapsam onayı (bir kez):** planı en fazla 10 satırla göster. Tasarım ve kapsam sorularını aynı AskUserQuestion'da topla (en fazla 4): ilk soru "Bu planla başla (Önerilen) / Küçült: yalnız ilk dilim / Açık bırak". Sonraki adımlar için tekrar izin sorma.
5. **Kartı yaz:** `docs/production/jobs/J-<YYMMDD>-<kisa-ad>.md` (iskelet aşağıda; ad küçük harf, Türkçe karaktersiz). BOARD'da kendi bölümüne `Üzerinde: J-… adım N`. Yeni mekanik varsa feature_manifest'e satır.
6. **Yürüt:** oturum başına **bir adım** (aynı hattaki küçük bir sonraki adım sığıyorsa o da). Adımı kendi komutuyla çalıştır (`/mechanic`, `/brief`, `/blender-lane`, `/unity-lane`, `/ui-lane`, `/puzzle`, `/polish-pass`, `/promote`) ve komuta kart adını söyle: "J-… adım N". Adım bitince kartta **yalnız o adımın satırını** güncelle (✅ · kim · tarih · kanıt) ve `Notlar`'a bir satır ekle; sonra `/wrap-up`.
7. **Bu bilgisayarda yapılamayan adım** (satırın `Araç` sütunu bu bilgisayarda yok, ör. Blender MCP): durumu ⬜ bırak; `/wrap-up` commit'ine `Haber: <o aracı kullanan kişi> — J-… adım N bekliyor`. Aracı kimin kullandığı: PROJECT.md §10; belli değilse kullanıcıya sor.
8. **Oturum biterse:** `/wrap-up`. Sonraki oturum (aynı ya da başka bilgisayar, pull'dan sonra) kartı okur ve ilk ⬜ adımdan devam eder. Başkası devralacaksa sırayı bırak: `Üzerinde: —`, kartta `Durum: bekliyor — adım N devralınabilir`.
9. **İş büyürse ya da değişirse** (yeni sistem, sözleşme değişikliği, tasarım kararı): dur; kartı güncelle; karar kapısıyla sor. Kapsamdan çıkan adım ✂️ olur, silinmez.
10. **Bitiş:** bütün adımlar ✅ ya da ✂️ → kartta `Durum: bitti`, BOARD "Biten işler"e tek satır, `Üzerinde: —`.

## B. Durum (`/director durum` ya da "X bitti mi?")
1. Kullanıcı az önce Fetch ya da Pull yapmadıysa önce tek cümle söyle: "Yalnız push'lanmış işi görebilirim. GitHub Desktop'ta **Fetch origin**'e bas (Pull değil; dosyalarına dokunmaz), sonra 'tamam' yaz."
2. Salt okuma: `git status -sb` (geride kaç commit) · `git log HEAD..origin/<ana dal> --format="%h %an %ad%n%s%n%b" --date=short` (gelmiş ama henüz pull edilmemiş commit'ler; dal PROJECT.md §4) · `git log -15` aynı biçimle · BOARD'daki herkesin `Üzerinde` ve `AÇIK SORU` satırları · `bitti` olmayan iş kartları · kişilerin günlüklerinin en üst kaydı. Gelen ama pull edilmemiş dosyaların içeriği için `git show origin/<ana dal>:<yol>` (salt okuma).
3. Tek tablo:
```
DURUM — <tarih>
| İş | Kim | Durum | Kanıt |
|---|---|---|---|
| J-… adım 2 / F-xxx / … | <kişi> | ✅ push'landı · ⬇️ push'landı, sende yok (Pull origin) · ⏳ üzerinde (BOARD) · ⬜ bekliyor · ⛔ engelli · ❓ görünmüyor | <commit kısa kodu / kart satırı / günlük> |
```
`❓ görünmüyor` = repoda iz yok: ya hiç başlanmadı ya da o bilgisayarda yapılıp push'lanmadı. Tahmin etme; "o kişiye 'push'ladın mı?' diye sor" de.
4. Sonda **tek** önerilen adım: Pull origin · sıradaki ⬜ adım · kişiye sorulacak soru.

## İş kartı iskeleti
```
# J-<YYMMDD>-<kisa-ad> — <iş adı>
- İstek: "<kullanıcının cümlesi>" · açan: <Ad> · <tarih>
- Boy: L · neden: <yeni sistem / sözleşme / birden çok hat…>
- Durum: taslak (kapsam onayı bekliyor) | sürüyor | bekliyor (<ne>) | bitti
- Kapsam onayı: <Ad>, <tarih> · ilgili kararlar: <D-no …>

| # | Adım | Komut / yardımcı | Araç | Bağlı | Durum | Kim · tarih · kanıt |
|---|---|---|---|---|---|---|
| 1 | Ticket ve onay | /mechanic F-xxx §1–2 | yalnız repo | — | ⬜ | |
| 2 | Kod, sandbox'ta | /mechanic §3–5 | Unity | 1 | ⬜ | |
| 3 | Asset: <ID> | /brief → /blender-lane | Blender MCP | — | ⬜ | |
| 4 | Yerleştirme | /unity-lane | Unity | 2, 3 | ⬜ | |
| 5 | His | /polish-pass | Unity | 4 | ⬜ | |
| 6 | Oyun testi ve taşıma | insan · /promote | Unity | 5 | ⬜ | |

İşaretler: ⬜ bekliyor · ⏳ üzerinde (kim) · ✅ bitti · ⛔ engelli (neden) · ✂️ kapsamdan çıktı

## Notlar
- <tarih> <Ad>: <ne oldu, kanıt>
```

## Kurallar
- Kart bir plan ve kayıttır, kilit değildir: kilit BOARD'daki `Üzerinde` satırıdır. Aynı karttan iki adım aynı anda yürüyorsa herkes yalnız kendi adımının satırını değiştirir; conflict çıkarsa `/git-fix` iki tarafın satırlarını da tutar.
- Kartın üst bilgisini (`Durum` satırı) bir adımı bitiren ya da bırakan oturum günceller; conflict'te en yeni tarihli durum kalır.
- Kartı kullanıcıya göstermeden adım atlatma, adım silme. Silme yok: kapsamdan çıkan ✂️.
- Commit ve push insanın (CLAUDE.md §0). Haber satırları `/wrap-up` ile.
