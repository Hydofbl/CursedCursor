# Modül: live-ops

**Ne zaman:** yayından sonra düzenli güncelleme, etkinlik, sezon, uzaktan ayar ya da analitik.

**Getirdiği:** telemetri ve rıza ilkeleri · uzaktan ayar ve sürüm uyumu kuralları · gizlilik belgeleri listesi.

**PROJECT.md:** §1 iş modeli · §12.

**Form:** B → live-ops.

**Hazırlık:** R15 (çökme) · R16 (analitik ve gizlilik).

**Başlangıç kararları:** analitik aracı · ölçülecek metrikler · rıza akışı · uzaktan ayar aracı · etkinlik takvimi.

**Kurallar:**
- Analitik varsayılan kapalı, açık rıza ekranıyla; rıza gelmeden SDK veri toplamaz. Az veri: oturum süresi, bırakma noktası, FPS + donanım, çökme oranı. Rastgele kurulum kimliği (mağaza kimliği değil).
- Gizlilik politikası + KVKK aydınlatma metni; yurt dışı sunucu → KVKK m.9 (standart sözleşme imzadan sonra 5 iş günü içinde Kurum'a bildirilir); AB oyuncusu → GDPR.
- Uzaktan ayar ve sunucu verisi istemci sürümüyle uyumlu; geri alma yolu.

**Kaynaklar:** docs.unity.com (analytics privacy and consent) · kvkk.gov.tr · eur-lex.europa.eu (GDPR)

**Opossum'da:** kapalı. GDD §28 lansman sonrası metrikleri sayıyor; karar D36.
