# Modül: kayit (kayıt)

**Ne zaman:** oyuncunun ilerlemesi kaydediliyor.

**Getirdiği:** kayıt standardı (aşağıda) · CONTRACTS'a "ne kaydedilir" bölümü · kayıt testleri.

**PROJECT.md:** §1 (Unity kimliği; kayıt yolu buna bağlı) · §3 (kayıt sınıfları ve dosya adları, karar sonrası).

**Form:** B → kayit (otomatik kayıt anları, yuva sayısı, demo → tam oyun, bulut).

**Hazırlık:** R1 · R10 · R11 (test 3).

**Başlangıç kararları:** kayıt kapsamı (ne kaydedilir, ne zaman kaydedilmez) · kayıt standardı · Unity kimliği.

**Standart:**
- JSON + `saveVersion` + sıralı göç fonksiyonları (v1→v2→v3). BinaryFormatter yok.
- Geçici dosyaya yaz → `File.Replace` ile yedekli değiştir; okunamazsa yedeğe dön.
- Konum `Application.persistentDataPath`; Company ve Product adı ilk dış build'den önce sabit.
- Ayarlar ilerlemeden ayrı (PlayerPrefs ya da ayrı dosya). Steam Auto-Cloud yalnız ilerlemeyi taşır.
- Otomatik kayıt güvenli anlarda (kovalamaca, düşüş, fizik hareketi sırasında değil).
- Demo kaydı tam oyuna taşınabilir.

**Testler:** tr-TR kültüründe yaz-oku (round-trip) · eski sürümlü kayıt dosyasıyla göç testi (örnek dosyalar repoda) · bozuk dosyada yedeğe dönüş.

**Dikkat:** `multiplayer` ile birlikte: kayıt kimde (host, sunucu, her oyuncu) önce karara bağlanır.

**Opossum'da:** açık, altyapı kuruldu (J-261010 adım 16). Kapsam D25 (GDD §20.4: dekorasyon listesi + görev ilerlemesi), standart D34, ayrıntılar D143–D149, kurallar CONTRACTS §10; kimlik D29 hâlâ açık (R1). Verinin bağlanması ve Steam hesap klasörü sonra.
