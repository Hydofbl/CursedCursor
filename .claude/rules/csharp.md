---
paths:
  - "Assets/**/*.cs"
---

# C# kuralları

CLAUDE.md §4 (tuning, animasyon standardı, NonAlloc) ve §5 (temeller) esastır. Namespace, kod yolları, büyük sınıflar ve tuning sınıfları: `docs/project/PROJECT.md` §3.

- Namespace PROJECT.md §3'teki gibi (editör kodu kendi alt namespace'inde). Dosya adı = ana tipin adı (MonoBehaviour ve ScriptableObject için Unity bunu şart koşar). Yalnız o tiple birlikte kullanılan küçük enum, struct, arayüz ve sabit tablolar ayrı dosya açmaz, sahibinin dosyasında durur (ör. bir durum tablosunun olay ve durum enum'ları kural sınıfının dosyasında). Yeni dosya, kendi başına anlamı ve birden çok kullanıcısı olan tip içindir.
- Statik kayıt (`Xxx.All` gibi) kullanan sınıfa `[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]` ile sıfırlama yaz (domain reload kapalıyken liste kirlenmesin).
- **Public API ya da `docs/engineering/CONTRACTS.md`'deki bir kural değişiyorsa durup gameplay-architect'e danış**; insan onayı olmadan değiştirme.
- Var olan dosyayı **hedefli düzenle**, baştan yeniden yazma (araç çıktısı kırpılmış olabilir). Büyük sınıflarda yalnız gereken bölgeye dokun.
- Script değişince derlemeyi bekle ve console'u oku. Oyun modunda derleme yok.

## Kültür (Türkçe Windows tuzağı)
- Anahtar, ID, dosya yolu, etiket karşılaştırması: `string.Equals(a, b, StringComparison.Ordinal)` ya da `OrdinalIgnoreCase`; `StartsWith`/`EndsWith`/`IndexOf`/`Contains` için de `StringComparison.Ordinal`.
- Büyük/küçük harf dönüşümü veri için `ToUpperInvariant()` / `ToLowerInvariant()`. Çıplak `ToUpper()` / `ToLower()` yok: tr-TR'de `"i".ToUpper()` = `"İ"`, `"I".ToLower()` = `"ı"`.
- Sayı ve tarih okuma/yazma (kayıt, JSON, CSV, config): `CultureInfo.InvariantCulture` (`float.Parse(s, CultureInfo.InvariantCulture)`, `x.ToString(CultureInfo.InvariantCulture)`). Virgüllü kültürde `float.Parse("0.5")` yanlış okur.
- Oyuncuya gösterilen sayı ve tarih seçili dilin kültürüyle biçimlenir (yerelleştirme sistemi üzerinden).

## Metin, girdi, kayıt
- Oyuncuya görünen metin koda yazılmaz: anahtar + metin tablosu (UI_RULES §3). Debug ve log metni istisna.
- Girdi yalnız Input System eylemlerinden; oynanış kodunda `Keyboard.current`/`Gamepad.current` okuması yok (yalnız girdi katmanında). Ekrandaki tuş adı bağlamadan okunur (`GetBindingDisplayString`).
- Kayıt: JSON + `saveVersion` + sıralı göç fonksiyonları · BinaryFormatter yok · geçici dosyaya yaz, `File.Replace` ile yedekli değiştir · okunamazsa yedeğe dön · konum `Application.persistentDataPath` · PlayerPrefs yalnız ayarlar için.

## Diğer
- Platform: `#if UNITY_…` ve mağaza SDK'ları yalnız platform katmanında (`docs/engineering/PLATFORM_RULES.md`).
- Performans: `Update` içinde `Find*` / `GetComponent` / LINQ / string birleştirme yok; yoklama yerine olay; havuzlama (`docs/engineering/PERF_RULES.md`).
- Testler `Assets/_Project/Tests/` altında, kendi asmdef'iyle. Saf mantığı test edilebilir tut.
- Sandbox kodu da herkesin projesinde derlenir: **derlenmeyen kodu commit'e bırakma.**
- Başkasının üzerinde çalıştığı dosyayı değiştirmeden önce `docs/production/BOARD.md`'ye bak.
