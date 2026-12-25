# Modül: mobil

**Ne zaman:** iOS ya da Android sürümü.

**Getirdiği:** dokunmatik eylem haritası (ayrı) · güvenli alan ve çentik kuralları · mobil bütçeler · mağaza kimlikleri ve gizlilik beyanları.

**PROJECT.md:** §1 platform ve Application Identifier · §11 hedef cihaz.

**Form:** B → mobil (mağazalar, kontrol şeması, hedef cihaz, uygulama içi satın alma).

**Hazırlık:** R1 (Application Identifier şart) · R13 · R6.

**Başlangıç kararları:** platform sırası · kontrol şeması · hedef cihaz sınıfı · iş modeli.

**Kurallar:**
- Dokunma hedefi ≥ 44 pt (iOS) / 48 dp (Android); dikey/yatay kararı; çentik ve yuvarlak köşelerde güvenli alan.
- Bütçeler en zayıf hedef cihaza göre; doku sıkıştırma ASTC; ısınma ve pil testi; indirme boyutu (gerekirse Addressables).
- Mağaza: App Store gizlilik etiketleri, Google Play Data safety formu; derecelendirme (IARC / App Store anketi).

**Opossum'da:** kapalı (sonra). Hazırlık: Application Identifier (D29), mobil uyumlu shader varyantı (D9).
