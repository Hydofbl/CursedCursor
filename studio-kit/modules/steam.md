# Modül: steam

**Ne zaman:** oyun Steam'de yayımlanacak (Steam Deck dahil).

**Getirdiği:** platform katmanı kuralı (Steamworks çağrıları yalnız orada) · Steam Deck şartları (PLATFORM_RULES §3) · Steam Input · Auto-Cloud · mağaza yolu kontrol listesi.

**PROJECT.md:** §1 platform satırı · §11 Deck ölçümü.

**Form:** B → steam (Deck hedefi, Steam Input, başarımlar, bulut, demo ayrı uygulama mı).

**Hazırlık:** R13 · R17 · R18 · R19.

**Başlangıç kararları:** Deck hedefi (Verified?) · yayın yolu ve takvim hedefi · demo ayrı App ID · AI beyanı (`ai-assets` ile).

**Kurallar ve kontrol listesi:**
- **Deck Verified** (varsayılan ayarla): bütün içerik kontrolcüyle; ikonlar Deck ya da Xbox adlarıyla, kontrolcü aktifken klavye ikonu yok; metin girişinde ekran klavyesi; 1280×800'de en küçük yazı ≥ 9 px (hedef 12); 800p'de 30 FPS.
- **Mağaza yolu:** Steam Direct (ürün başı 100 $, 1.000 $ gelirde iade) · kimlik + vergi görüşmesi · ödemeden sonra ~30 gün bekleme · Coming Soon sayfası ≥ 2 hafta · İçerik Anketi (derecelendirme; Almanya'da derecelendirmesiz oyun gizlenir) · AI beyanı · dil beyanları · erişilebilirlik beyanı.
- **Build ve dağıtım:** `default` + şifreli `beta`/`qa` dalları · demo ayrı App ID · her build'e git etiketi ve saklı semboller · paketleri kendiniz sıkıştırıp şifrelemeyin.
- **Next Fest:** bir oyun bir kez girer; kayıt ve basın önizlemesi tarihleri fest'ten haftalar önce. Ham demoyla harcamayın.

**Kaynaklar:** partner.steamgames.com/doc/steamhardware/compat · /doc/gettingstarted/onboarding · /doc/store/coming_soon · /doc/sdk/uploading · /doc/features/cloud

**Opossum'da:** açık. Windows + Deck birlikte (D22); yayın yolu D39; AI beyanı D5.
