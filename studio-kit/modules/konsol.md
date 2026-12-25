# Modül: konsol

**Ne zaman:** PlayStation, Xbox ya da Nintendo sürümü.

**Getirdiği:** platform katmanı soyutlaması (`IPlatformServices` gibi: başarım, kayıt, kullanıcı, overlay) · sertifikasyon kontrol listesi · TV güvenli alanı.

**PROJECT.md:** §1 platform · §2 konsol platform modülleri.

**Form:** B → konsol.

**Başlangıç kararları:** hangi konsol, ne zaman · geliştirici programı başvurusu (NDA) · dev kit · derecelendirme (IARC, ESRB, PEGI).

**Kurallar:**
- Oynanış kodu platform bilmez; her platform çağrısı tek katmanda.
- TV güvenli alanı (~%5 kenar payı); kullanıcı ya da hesap değişimi; askıya alma ve devam etme; kayıt platform depolamasıyla.
- Sertifikasyon şartları (TRC / XR / lotcheck) NDA altındadır: belgeleri repoya koyma, yalnız kontrol listesi başlıklarını yaz.

**Opossum'da:** kapalı (belki). Hazırlık çekirdekte zaten var: platform kodu izole, girdi eylemleri, soyut kayıt.
