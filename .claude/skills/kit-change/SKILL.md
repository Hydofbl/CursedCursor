---
name: kit-change
description: Sistemin kendisinde değişiklik. Kullanıcı Claude sistemine kural, komut (skill), yardımcı (agent), izin ya da ortak çalışma alışkanlığı eklemek, değiştirmek veya kaldırmak istediğinde kullan ("sisteme şu kuralı ekle", "commit metninde şu da yazsın", "şu komut şunu da yapsın"). Önce doğru yeri seçer (yalnız bu oyun mu, her oyun mu, yalnız bu bilgisayar mı), var olan kurallarla tekrar ve çelişki arar, değişikliği önce gösterir, en küçük değişikliği yapar, sürümü ve CHANGELOG'u günceller, herkese haber hazırlar. Oyun içeriği (mekanik, asset, sahne, tasarım kararı) için değil.
argument-hint: "<ne eklenecek ya da değişecek>"
effort: high
---

# /kit-change — sistemi bozmadan değiştir

Amaç: farklı bilgisayarlardaki Claude oturumları aynı kuralları okusun; bir oturumun yaptığı değişiklik ötekileri şaşırtmasın; kitin bölüm numaraları ve atıfları kırılmasın.

## 1. Yerini seç
| İstek | Yeri |
|---|---|
| Yalnız bu oyunu ilgilendiren bilgi ya da kural (sahne, sınıf, araç yolu, ekip, test komutu) | `docs/project/PROJECT.md` ilgili § ya da proje belgesi (CONTRACTS, BLOCKOUT, UI_RULES…) |
| Tasarım kararı ya da oynanış kuralı | Kit değişikliği değildir: karar kapısı → `DECISIONS.md` (+ `GAMEPLAY_RULES.md`) |
| Her oyunda geçerli çalışma kuralı | `CLAUDE.md` ilgili bölüm (kısa tut) ya da dosya türüne bağlıysa `.claude/rules/<tür>.md` |
| Bir komutun adımları | `.claude/skills/<ad>/SKILL.md` |
| Bir yardımcının işi | `.claude/agents/<ad>.md` |
| İzin ya da yasak | `.claude/settings.json` |
| Yalnız bu kişinin tercihi | `CLAUDE.local.md` (git'e gitmez; kit değişikliği değildir) |
| Kitin diğer dosyaları (ortak belgeler, şablonlar, modül araçları) | `studio-kit/DOSYALAR.md`'deki yeri ve katmanı (`çekirdek`, `çekirdek-uyarla`, `modül:<ad>`) |
Yer belirsizse AskUserQuestion: "Yalnız bu oyun (Önerilen) / Her oyun (kit) / Yalnız benim bilgisayarım / Açık bırak". Oyuna özgü cevap seçilirse çekirdek dosyaya yazılmaz.

## 2. Önce ara, sonra yaz
- Aynı ya da benzer kural var mı? Grep ile `CLAUDE.md`, `.claude/`, `docs/` ve `studio-kit/`'te ara. Varsa yenisini ekleme, var olanı düzelt; iki yerde aynı kural tutma.
- Çelişki var mı (mutlak kurallar, DoD, DECISIONS, başka bir komut)? Varsa iki metni alıntıla ve karar kapısıyla sor (CLAUDE.md §1, durum D).
- **Gevşetilmeyenler:** mutlak kurallar (CLAUDE.md §0), `.claude/settings.json` deny listesi ve `.githooks/`. Bu yönde bir istek gelirse yapma; nedenini söyle, `DECISIONS.md`'ye **Açık** satır öner ve ekibin birlikte karar vermesini iste.

## 3. Göster
Değişikliği diff gibi göster: dosya · eski metin · yeni metin · neden · hangi komutların davranışı değişir. Kullanıcı "evet" demeden yazma (çekirdek dosyalar ayrıca izin sorar).

## 4. En küçük değişikliği yap
- Var olan yapıya ekle. `CLAUDE.md` bölüm numaraları (§0–§6) ve PROJECT.md bölüm numaraları (§1–§12) değişmez; yeni PROJECT.md bölümü gerekiyorsa sona yeni numarayla eklenir.
- Çekirdek dosyaya oyun, sahne, sınıf ya da kişi adı yazma (çekirdek hijyeni); oyuna özgü kısım PROJECT.md'ye, çekirdek ona "PROJECT.md §N" diye atıf yapar.
- `CLAUDE.md` her oturumda yüklenir: kısa tut, ayrıntıyı ilgili skill'e ya da belgeye koy.
- Yeni komut ya da yardımcı eklendiyse aynı işte: `CLAUDE.md` §6 tablosu · `docs/KOMUTLAR.md` · `docs/REHBER.md` §2–§3 · `studio-kit/DOSYALAR.md` · `studio-kit/MODEL_PROFILI.md` (model ve effort satırı).
- Bir komutun adı değişirse ya da komut kalkarsa bu BÜYÜK sürümdür: önce ekibe sor.

## 5. Kaydet ve haber ver
- **Çekirdek ya da modül dosyası** değiştiyse: `studio-kit/CHANGELOG.md`'ye satır (tarih · sürüm · kim · ne); davranış değiştiyse `studio-kit/VERSION` KÜÇÜK artar (`studio-kit/GUNCELLEME.md` §1), yalnız yazım düzeltmesiyse YAMA. **Yalnız proje katmanı** (PROJECT.md, proje belgeleri) değiştiyse kit sürümü değişmez.
- Günlüğe bir satır; `/wrap-up` commit'ine `Haber: herkes — <ne değişti>` ve şu not: "pull'dan sonra Claude oturumunu kapatıp yeniden açın".
- Değişiklik başka bir komutun adımlarını etkiliyorsa o komutun dosyasını da aynı işte güncelle; yarım bırakma.
