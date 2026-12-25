---
name: polish-pass
description: Bir mekaniğe, etkileşime ya da UI hareketine oyun hissi (juice) geçişi uygular. Revize istekleri ("yürüyüşü daha dinamik yap", "iniş daha ağır olsun", "menü daha yumuşak açılsın") de buradan işlenir. Önce kayıt alır, feel-director'a teşhis koydurur, reçeteyi projenin his haritasındaki sistemlere (tuning, prosedürel animasyon, efekt, kamera, VFX) uygular, sonra yeniden kaydedip kıyaslar; insan onaylar.
argument-hint: "<etkileşim> — <niyet>"
effort: high
---

# /polish-pass — his ve juice (revizeler dahil)

Kurallar: `docs/pipeline/FEEL_RULES.md` + CLAUDE.md §4 animasyon standardı. Reçetenin hangi sisteme gideceği: `docs/project/PROJECT.md` §6 (his haritası). Tek seferde **bir** etkileşim.

## 0. Hedef ve niyet
- Neyi polish'liyoruz? (alış/bırakış, zıplama/iniş, tırmanma, kişilik anı, yakalanma, ödül pop'u, menü…)
- **Revize ise** insanın niyetini bir cümleyle yaz: "daha dinamik / ağır / sakar / snappy / cozy". Bu, sonucun ölçütüdür. Niyet belirsizse karar kapısıyla iki-üç somut yorum sun (CLAUDE.md §1).

## 1. Önce — kayıt
- Kendi sandbox sahnende etkileşimi tetikle ve kare dizisi al (PROJECT.md §5'teki yol: CLI ile `Temp/Shots/` PNG ya da MCP ekran görüntüleri).
  Dosyalar: `Temp/Shots/<etkileşim>_before_##.png`. Kareler git'e girmez; ekip arasında kanıt **metindir** (§4).
- Kullanılan tuning değerlerini not et (yay frekans/sönüm, eğriler, efekt ayarları).

## 2. Teşhis
**feel-director**'a kareleri + tuning notlarını + niyeti ver. Çıktı: odun riski ve öncelikli reçete.

## 3. Uygula — doğru yere
- Reçeteyi PROJECT.md §6 tablosundaki sisteme uygula (animasyon tuning'i, hareket tuning'i, efekt sistemi, kamera, UI tween'i). Tabloda karşılığı olmayan bir reçete çıkarsa nereye yazılacağını karar kapısıyla sor.
- UI hareketi: tween + `AnimationCurve` (tuning'de), `unscaledDeltaTime`.
- Ses kaynağı kararı açıksa tetik noktasını hazırla, `blocked` notu düş.
- Kod yeniden yazılmaz; önce tuning. Yeni alan gerekiyorsa tuning sınıfına varsayılanıyla ekle (CLAUDE.md §4).
- Oyun modunda tuning dosyasına yazma (oyun modu yazması kalıcıdır). Değeri editörde değiştir.
- Kamera sarsıntısı ve flaş, oyuncunun şiddet ayarıyla ölçeklenir (erişilebilirlik, FEEL_RULES).

## 4. Sonra — kayıt ve kıyas
Aynı açıdan `_after_##` karelerini al (yine `Temp/Shots/`). feel-director önce ve sonra karelerini kıyaslar → GEÇTİ / DÜZELT.
Kanıtı metin olarak yaz (iş kartının kanıt sütunu, ticket ya da günlük): ne görüldü (önce → sonra), değişen tuning alanları ve değerleri, feel-director'ın sonucu. Başka bilgisayardaki kişi bu metinden anlamalı; PNG yollamaya gerek yok.

## 5. İnsan onayı
Kullanıcı oyunda dener. Niyet karşılandı mı? Değilse 2'ye dön (genelde 2–3 tur normaldir).

## 6. Kapat
Değişen tuning değerlerini (eski → yeni) günlüğe yaz. Manifest satırında `feel` = GEÇTİ. `/wrap-up`.
