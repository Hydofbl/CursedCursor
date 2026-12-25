---
name: audit
description: Mevcut oyunun salt-okuma denetimi (kit kurulduktan sonraki ilk büyük iş). Repo, kod, tasarım belgeleri, tasarımcı cevapları ve mevcut Claude sistemini birlikte inceler; docs/engineering/AUDIT_QUESTIONS.md'deki soruları kanıtla cevaplar ya da OPEN işaretler; hazırlık listesini (READINESS) kodla karşılaştırır; riskleri sınıflar; KEEP/MODIFY/ADD/REMOVE tablosu ve ARCHITECTURE/CONTRACTS önerileri çıkarır; kararlar için durur. Hiçbir kod, sahne ya da ayar dosyasını değiştirmez. Ekipten herkes yapabilir; birkaç oturum sürebilir ve başka bir bilgisayardan, push'lanan AUDIT.md'deki işaretlerden kaldığı yerden devam eder.
model: opus
effort: high
---

# /audit — mevcut oyunun denetimi

**Altın kural:** bu komut yalnız `docs/engineering/AUDIT.md` yazar (ve kullanıcının günlüğüne bir satır, BOARD'daki kendi bölümüne sıra satırı; sonda, kullanıcının verdiği kararları DECISIONS'a ve BOARD'daki A0 satırına). Kod, sahne, prefab,
tuning, CONTRACTS, ARCHITECTURE ve READINESS'a **dokunmaz**; önerileri AUDIT.md'ye yazar, kararı kullanıcı verir.

## Kim, hangi bilgisayardan (sıra)
- Denetimi **herkes** yapabilir; yalnız repo gerekir (Unity açık olmak zorunda değil). Bölümler farklı oturumlara, kişilere ve bilgisayarlara bölünebilir.
- Önce, kullanıcı az önce pull yapmadıysa: GitHub Desktop'ta **Fetch origin** / **Pull origin** (önceki oturumun AUDIT.md'si gelsin) ve ekibe "audit'e başlıyorum" mesajı iste; "tamam" yazmasını bekle.
- BOARD'da başka birinin `Üzerinde: A0 audit` satırı varsa **dur**; aynı anda iki denetim olmaz (AUDIT.md çakışır). AskUserQuestion: **Bekle (Önerilen)** · **Devral** — kilit sahibi bıraktığını söyledi ya da satırın yanında "devralınabilir" notu var · **Açık bırak**. Devralınırsa onun satırına dokunma; kendi bölümüne `Üzerinde: A0 audit (<ad>'dan devralındı)` yaz. Kilit yoksa kendi bölümüne `Üzerinde: A0 audit` yaz.

## Devam edebilir yapı (kullanım limiti ve bilgisayar değişimi için)
- `docs/engineering/AUDIT.md` varsa önce oku. Başlıklardaki `[x]` / `[ ]` işaretlerine göre **kaldığın bölümden devam et**; başlıktaki "denetleyenler" satırına kendi adını ve bu oturumda yaptığın bölümleri ekle.
- Her bölümü bitirdiğinde dosyaya yaz ve işaretle. Oturum limitle kesilirse hiçbir şey kaybolmaz.
- Denetim 2–4 oturum sürebilir; bu normal. Her oturum sonunda `/wrap-up` ve **push** (insan): başka bir bilgisayar ancak push'lanan AUDIT.md'den devam edebilir. Denetim yarım kaldıysa ve devam edecek kişi belli değilse `/wrap-up` sırayı bırakır: `Üzerinde: —` ve `Not: A0 audit, AUDIT.md bölüm N'den devralınabilir`. Kullanım limiti dolmak üzereyken `/wrap-up` yap: limit dolduktan sonra Claude çalışmaz (o durumda insan AUDIT.md ve BOARD'u GitHub Desktop'tan commit + push eder, ekibe haber verir).
- Bu komutun model ve effort ayarı yalnız ilk turda geçerlidir; uzun denetim oturumunda kullanıcıya bir kez `/effort high` önermek yeterli.

## Adımlar
1. **Hazırlık:** CLAUDE.md, `docs/project/PROJECT.md`, `docs/design/PILLARS.md`, `GAMEPLAY_RULES.md`, `docs/engineering/AUDIT_QUESTIONS.md`, `CONTRACTS.md`, `ARCHITECTURE.md` (TASLAK), `docs/production/READINESS.md`, `feature_manifest.csv`.
2. **Envanter** (ağır okuma → Explore subagent'larına paralel ver): her script için sorumluluk, boyut, bağımlı olduğu sınıflar, statik durum, Update maliyeti; sahne, prefab ve tuning dosyaları; paketler; `git log`.
3. **Kapsama haritası:** feature_manifest'teki her `proto` satırı için kod GAMEPLAY_RULES ve CONTRACTS'a uyuyor mu? (uyuyor / kısmen / uymuyor + kanıt). Örnek soru biçimi: "taşıma sistemi tasarımdaki slot sayısını destekliyor mu, tırmanırken taşınan eşya kurala göre düşüyor mu, etkileşim önceliği tasarımcı cevabına uyuyor mu?"
4. **Mimari değerlendirme:** büyük sınıflar ve sıcak noktalar · durum temsili · etkileşim hedefleme · olay ve veri yapısı · sahne stratejisi · kayıt · test edilebilirlik · platform ve performans riskleri (Update, allocation, Find).
5. **Soruları cevapla:** AUDIT_QUESTIONS A–N, O (projeye özgü) ve **P (hazırlık)**. Tasarımla cevaplanmış olanlara yalnız "kod uyuyor mu" diye bak. Kanıt: `dosya:satır` ya da belge §. Kanıt yoksa **OPEN** (tahmin yok). Ayrıca sorulmamış en az 10 yeni risk ya da soru ekle.
6. **Riskleri sınıfla:** Prototipten önce kritik / Vertical slice'tan önce / Sonraki üretim.
7. **KEEP / MODIFY / ADD / REMOVE** tablosu: kod yapısı (gerekirse agent sistemi de). REMOVE önerisi silme demek değildir; kararı insan verir.
8. **Öneriler:** ARCHITECTURE ve CONTRACTS için önerilen değişiklikleri diff gibi yaz; asmdef geçiş planını adım adım ver (her adım derlenebilir); READINESS satırları için "kodda durum" sütununu öner.
9. **Dur ve sor:** AUDIT'i kullanıcıyla gözden geçir. Kararları karar kapısıyla (CLAUDE.md §1, AskUserQuestion) iste: KEEP/MODIFY/ADD/REMOVE grupları, sahne stratejisi, kayıt kapsamı ve AUDIT'in açtığı diğer kararlar. Ekipçe okumak isterse "Açık bırak" seçeneği her zaman var. Verilen kararları DECISIONS'a yaz, `/wrap-up` commit'ine `Haber: herkes — AUDIT hazır` ekle. BOARD'da A0 satırını güncelle (yalnız kendi bölümün ve A0 satırı).

## AUDIT.md iskeleti
```
# AUDIT — <başlangıç tarihi> — denetleyenler: <Ad> (bölüm 1–3, <tarih>) · <Ad> (bölüm 4–8, <tarih>)
[ ] 1 Envanter  [ ] 2 Kapsama  [ ] 3 Mimari  [ ] 4 A–P cevapları  [ ] 5 Riskler  [ ] 6 KEEP/MODIFY/ADD/REMOVE  [ ] 7 Öneriler  [ ] 8 Kararlar
## 1 Envanter …
```
