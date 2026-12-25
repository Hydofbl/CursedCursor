# UI_RULES — arayüz (UI/UX) kuralları

UI 3B asset hattından ayrıdır: **Figma'dan gelir, 2B'dir, Unity'de `UiKit` ile kurulur.** Durağan görünüşü
**art-director (UI modu)**, hareketini **feel-director** + `/polish-pass` denetler. Bugünkü durum: uGUI + TextMeshPro; mevcut bileşenler `Assets/Scripts/Virus/UiKit.cs` (Box, Round, Window, Label, Picture, XpButton, PlateButton), hareket için `Springy` ve `CardHover`. Arayüz prefab değil, kodla kurulur; **Figma hattı bu oyunda kurulu değil**, §1 açılana kadar uygulanmaz. Yeni UI sıfırdan değil, **UiKit genişletilerek** yapılır.

## 0. Felsefe — en iyi UI görünmeyendir (HUD-less)
- **Bu oyunda:** küçük HUD, çünkü arayüz oyunun konusudur: XP dönemi masaüstü hem menü hem dünya. Oyuncu bilgisi HUD'da kalır, tehdit bilgisi dünyada (uyarı çizgisi, kapı rozeti, zemin) anlatılır. HUD can, coin ve patron barında yalan söylemez (D012).
- Okunabilirliği mümkün olduğunca **dünya-içi geri bildirim** taşır (ışık, parıltı, karakter beden dili, partikül). Her yeni UI öğesinden önce sor: *Bu dünyada anlatılabilir mi?*
- UI yalnız dünyanın taşıyamadığı şeyler içindir: can, coin, kartlar, oda haritası, patron barı, virüs göstergesi (oynanışa etkisi OPEN, D027); menü ve ayarlar, etkileşim ipucu, altyazı.
- Mümkünse **diegetic / world-space**: nesnenin yanında yüzen küçük tuş ipucu, ekran köşesinde kutu değil.

## 1. Figma → Unity
- Tasarım Figma'da (Figma MCP bağlı). `/ui-lane` Figma'dan `get_design_context` / `get_screenshot` ile çeker, UiKit ile kurar.
- Figma'da her ekran en az üç çerçevede tasarlanır: **16:9 (1920×1080)**, **16:10 (1280×800, Steam Deck)**, **4:3 (iPad)**. Constraints ve Auto Layout, Unity anchor'larıyla aynı mantıkta kurulur.

## 2. Responsive kurallar (bütün platformlar)
- **Canvas Scaler:** `Scale With Screen Size`, referans **1920×1080**, `Match` = 0.5 (ekran yönüne göre ekip ayarlar). *Bu oyunda `Expand` kullanılıyor; arena 16:9'a kenar bantlarıyla sığdırılır.* Sabit piksel konumu yok; **anchor** + layout grupları.
- **Güvenli alan:** telefon çentikleri ve TV kenarları için safe-area kapsayıcısı. Önemli öğe ekran kenarına yapışmaz (konsolda ~%5 kenar payı).
- **Test çözünürlükleri** (Game view'da her UI işi bunlarda kontrol edilir): 1920×1080 · 2560×1440 · **1280×800 (Deck)** · 3440×1440 (21:9) · 2048×1536 (4:3) · 2532×1170 (telefon, çentik).
- **Okunurluk:** Steam Deck'te 1280×800'de en küçük karakter **≥ 9 px**, hedef **12 px** (Valve şartı). Kullanıcı ayarlı yazı boyutu desteklenir.
- **Dokunmatik (ileride):** dokunma hedefi ≥ ~44 pt (iOS) / 48 dp (Android).

## 3. Metin — yerelleştirmeye hazır UI
Başlangıçta ek dil olmasa bile "X dilini ekle" dendiğinde UI'yı yeniden kurmak zorunda kalmamak için her ekran **şimdiden** böyle yapılır.
1. **Teknoloji:** legacy `Text` yerine **TextMeshPro**, metinler **Unity Localization** String Table'larından: tablo `UI` (klasör ve diller PROJECT.md §1–§2). Kod metni yalnız `Texts.Get(key)` / `Texts.Format(key, …)` ile okur; yer tutuculu metin Smart String'tir. Yeni metin: anahtarı ve her dildeki metni **Window → Asset Management → Localization Tables**'ta `UI` tablosuna ekle. Dil değişince `Texts.Changed` olayı gelir; açık ekran etiketlerini yeniden yazar.
2. **Anahtar:** görünen her metnin bir anahtarı var (`alan.ekran.ne`, ör. `ui.pause.resume`). Koda, prefab'a ya da görsele gömülü metin yok; logo dışında görselde yazı yok, dünyadaki yazılar piktogram ya da ayrı metin katmanı.
3. **Cümleyi parçalama:** "Sende " + sayı + " eşya var" gibi birleştirme yok; dillerde söz dizimi farklıdır. Değişkenli metin tek anahtar + yer tutucu (Smart String, ör. `{count}`); sayı varsa çoğul biçimi (plural) kullanılır.
4. **Uzama payı:** İngilizceden çevirince kısa etiket (≤ 10 karakter) **2–3 kat**, uzun metin (70+ karakter) **~1,3 kat** uzayabilir; CJK dikeyde de yer ister.
   - Buton ve paneller içeriğe göre büyür (Layout Group + Content Size Fitter) ya da metin sarar. Sabit genişlikte tek satır yok.
   - Auto-size yalnız alt-üst sınırla (en küçük boyut §2'deki okunurluk sınırının altına inmez). "…" ile kesmek son çaredir ve yalnız ipucu gibi tamamı başka yerde okunan metinde.
5. **Font:** TMP **dinamik** font asset'i + **yedek zinciri** (fallback): ana font → Latin genişletilmiş (Türkçe ğ ş ı İ ç ö ü) → ileride CJK (ör. OFL lisanslı Noto Sans CJK). **Bugün:** DejaVu Sans Condensed ve Bold (`Assets/Fonts/`), hata ekranı başlıkları için Liberation Serif Bold (D019). Bu maddenin `UiKit.Font` / Regular–Bold kurulumu ve 1. maddedeki Unity Localization bu oyunda yok: metin `Localization.Get` / `Localization.Format` ile `Assets/Resources/TextTable.asset`'ten gelir, dil değişince `Localization.LanguageChanged`; TMP Settings'in varsayılan fontu Regular, Bold kesim kalınlık tablosunda (700). Kod `UiKit.Font` / `UiKit.BoldFont` / `UiKit.Label` kullanır; kalın yazı `FontStyles.Bold` ile değil Bold asset'iyle çizilir (malzeme o atlasın olsun diye). Atlaslar bugünkü metinlerin karakterleriyle önceden dolduruldu; yeni karakter oyunda kendiliğinden eklenir ve asset'i değiştirir (commit'e girebilir). CJK eklenince Regular'ın fallback listesine eklenir. Yalnız ASCII içeren statik font atlası oyuncu metninde kullanılmaz (Türkçe karakterler bile kare çıkar). Font lisansı oyuna gömmeye izin vermeli (OFL uygundur); font `docs/production/LICENSES.csv`'ye yazılır.
6. **Biçim:** sayı, tarih ve saat oyuncunun seçtiği dilin kültürüyle **gösterilir**; kayıt ve veri dosyalarında kültürden bağımsız tutulur (CLAUDE.md §5).
7. **Dil seçimi:** ilk açılışta sistem dili Türkçeyse Türkçe, değilse İngilizce (*bu oyunda seçim PlayerPrefs `Language` anahtarında durur; `settings.json` ve `SettingsLocaleSelector` yok*); oyuncunun seçimi `settings.json`'da (`language`) saklanır, `SettingsLocaleSelector` okur ve sonraki açılışlarda o dil gelir. Ayarlardan oyun içinde değişir (`LocalizationSettings.SelectedLocale`) ve açık ekranlar kendini yeniler.
8. **Test:** her UI işi Pseudo-Locale (uzatılmış + aksanlı metin) ile ve en uzun dil açıkken §2 çözünürlüklerinde kontrol edilir. Taşan, kesilen, üst üste binen metin = `fix`. **Otomatik:** PlayMode `TextStretchTests` pseudo-locale'i kodla kurar (İngilizce; ≤10 karakter 3×, 11–20 2×, 21–30 1,8×, 31–50 1,6×, 51–70 1,7×, 70+ 1,3×; aksanlı, rakamlar olduğu gibi, köşeli parantezli) ve menünün her sayfasında her etiketin kutusuna sığdığını, hiçbirinin `UiKit.MinFontSize`'ın (17, Deck'te ~12 px) altına küçülmediğini sınar. Pseudo-locale asset olarak tutulmaz: editör her locale asset'ini oyunun dillerine ekler. Yeni UI ekranı bu teste eklenir. Sabit kutulu etiket `UiKit.Fit` ile sınırlı auto-size alır.
9. **Kapsam dışı (şimdilik):** sağdan sola diller (Arapça, İbranice). uGUI/TMP harf birleştirme yapmaz; eklenecekse ek araç (ör. RTLTMPro) ve aynalanmış düzen gerekir, büyük iştir: karar kapısından geçer.
10. **Mağaza:** Steam'de her dil için Arayüz / Altyazı / Tam ses ayrı beyan edilir; mağaza sayfası da çevrilir.
Kaynaklar: Unity Localization — Pseudo-Localization (docs.unity3d.com/Packages/com.unity.localization@1.5) · W3C "Text size in translation" · Microsoft .NET "Best practices for comparing strings".

## 4. Girdi ikonları
- Son kullanılan cihaza göre otomatik değişir: klavye-fare · Xbox · PlayStation · Steam Deck. Aktif olmayan cihazın ikonu görünmez (Deck şartı).
- Bugünkü kurulum: yok. Oyun yalnız fare ve Esc kullanır, `Glyphs` sınıfı da yoktur; gamepad ve ikonlar D021'e bağlı (öneri: pad düğmeleri, çubuklar ve fare tuşları ikon, satır içi TMP sprite, yazı rengine boyanır; klavye tuşları yazılı kapak). Kod `Glyphs.For` / `Glyphs.ForBinding`'den okur, ikon adı ya da tuş adı elle yazılmaz.
- Bütün menüler **yalnız gamepad ile** gezilebilir (odak / focus görünür).

## 5. Hiyerarşi ve okunabilirlik
- Ekran başına **tek birincil eylem**. Önem boyut, kontrast ve konumla kodlanır.
- Boşluk ölçeği (örn. 4 / 8 / 16 / 24 px), tip ölçeği en fazla 2–3 kademe.

## 6. Tutarlılık
- Bütün ekranlar **UiKit** bileşenlerini paylaşır. Yeni ihtiyaç kite yeni bileşen olarak eklenir, tek seferlik kopya yapılmaz.
- UI **oyunun paletini** paylaşır (bu oyunda `palette.json` yok; kaynak `Docs/design/raporlar/palette.md`, D013): taban XP mavisi #034CE4 / #1877FA ve kâğıt #F4F4F0, kontur #0A0608; sarı yalnız ödül, mor yalnız virüs, kırmızı yalnız hasar. Odak karakterin rengi ya da saf beyaz gibi ayrılmış tonlar UI'da kullanılmaz (PROJECT.md §7).

## 7. Sağlarlık ve erişilebilirlik
- Basılabilir şey basılabilir görünür; tıklanamayan şey tıklanabilir görünmez.
- **Anlam yalnız renge binmez:** durum ikonları (ör. görme / duyma) renk dışında şekilce de farklıdır.
- **Bu oyunda:** saniyede en çok 3 flaş (D012); metin kontrastı ≥ 4,5:1; uyarı poz ve sesle de anlaşılır (AVK §3); sarsıntı ve parlama aç/kapa. Listenin kalanı OPEN (D026).
- **Taban (her oyunda):** tuş atama · basılı tut yerine aç/kapa seçeneği · ayrı ses kanalları · altyazı (boyut ve arka plan ayarlı, konuşan adıyla) · sesli ipucunun görsel karşılığı · yazı boyutu ayarı · kamera sarsıntısı, flaş ve hareket bulanıklığı için şiddet ayarı (0'da tamamen kapalı). Steam'de Accessibility Feature beyanı.

## 8. Hareket (FEEL_RULES)
- UI lineer snap yapmaz: panel yumuşak kayar, puan ve sayı **overshoot'lu pop** yapar, buton basınca hafif squash olur. Ton: XP penceresi gibi tok ve hızlı; virüs dokununca huzursuz.
- Duraklatmada (`timeScale = 0`) UI animasyonları `unscaledDeltaTime` kullanır.

## 9. İsim ve yer
`UI_<Ad>` prefab'ları `Assets/_Project/Prefabs/UI/` altında. UI işleri `feature_manifest.csv`'de `F-U…` satırlarıyla izlenir.
