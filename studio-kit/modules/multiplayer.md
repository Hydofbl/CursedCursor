# Modül: multiplayer (çok oyunculu)

**Ne zaman:** birden fazla oyuncu: yerel co-op, çevrimiçi co-op ya da rekabetçi.

**Her oyunda (bu modül kapalı olsa da):** "çevrimiçi yok" kararı yazılır. Yerel co-op ihtimali varsa oyuncu başı girdi (`PlayerInput`), kamera ve UI şimdiden tekil (static/singleton) yazılmaz.

**Getirdiği:** ağ modeli kararı · CONTRACTS'a otorite tablosu (kim neyin sahibi: oyuncu, NPC, fizik, eşya, kayıt) · DoD'ye ağ testi.

**PROJECT.md:** §1 oyuncu ve ağ · §3 ağ kodu yolu.

**Form:** B → multiplayer (oyuncu sayısı, ağ modeli, eşleştirme, sohbet ve moderasyon, çapraz platform).

**Hazırlık:** R14.

**Başlangıç kararları:** ağ modeli (host / sunucu / dağıtık otorite) ve kütüphane · eşleştirme · kayıt kimde · hile koruması (rekabetçiyse) · sohbet ve moderasyon · çapraz platform.

**Kurallar:**
- Otorite her sistem için yazılı; istemci yalnız girdi gönderir ya da öngörüyle (prediction) oynar, kararı otorite verir.
- His: gecikmede juice ve öngörü; his kayıtları gecikme simülasyonuyla da alınır.
- Test: iki istemci + gecikme ve paket kaybı simülasyonu her L seviyesi işte.

**Dikkat:** çevrimiçi sonradan eklenirse otorite modeli NPC, fizik ve eşyaların hepsine yayılır: pratikte yeniden yazım. Yerel co-op için önce Steam Remote Play Together'ı değerlendirin.

**Opossum'da:** kapalı. Çevrimiçi yok; yerel co-op açık soru (D33).
