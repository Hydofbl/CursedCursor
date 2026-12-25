# READINESS — proje başı hazırlık listesi
<!-- Şablon notu: durumlar ⬜ başlar; D-no'ları DECISIONS'taki başlangıç kararlarıyla eşleştir; seçilen modüllerin hazırlık satırlarını ekle (modules/<ad>.md). Kaynaklar 9 Ekim 2026 tarihli; kurulumda Steam ve mevzuat satırlarını yeniden kontrol et. -->

> **Sonradan pahalı olan işler.** Oyun büyüdükçe söküp yeniden yapmak zorlaşan konular burada tek listede durur.
> `producer` "sırada ne var?" sorusunda **Şimdi** sınıfındaki ⬜ maddeleri aday gösterir; `/audit` P bölümünde kodla ilgili satırları kodla karşılaştırır.
> **Durum:** ✅ tamam · 🟡 kısmen · ⬜ yapılmadı · — bu oyunda yok. **Sınıf:** **Şimdi** (ilk haftalar) · **Hazırlık** (mimaride yer aç, asıl iş sonra) · **Yayın öncesi** (kilometre taşı).
> Kararlar `DECISIONS.md`'de (D-no). Kaynaklar 9 Ekim 2026'da kontrol edildi; Steam ve mevzuat kuralları değişir, uygulamadan önce bağlantıdan yeniden bak.
> Bu liste hukuk, vergi ya da mali danışmanlık değildir: sözleşme ve vergi adımları için avukat ve mali müşavirle çalışın.

## Özet
| # | Alan | Sınıf | Durum | Kısaca | Karar |
|---|---|---|---|---|---|
| R1 | Unity kimliği (Company, Product, Application Identifier) | Şimdi | ⬜ | Kayıt ve log yolu bu adlardan türer; ilk dış build'den önce sabitle | D-no |
| R2 | Sürüm kontrolü ve yedek | Şimdi | ⬜ | Push koruması (kitle gelir) · LFS kararı · kaynak dosyalar için 3-2-1 yedek · ayna klon | D-no |
| R3 | Ad ve marka | Şimdi | ⬜ | TÜRKPATENT + WIPO taraması (sınıf 9 ve 41), Steam sayfasından önce | D-no |
| R4 | Fikri mülkiyet devri | Şimdi | ⬜ | Her katkıcıdan şirkete yazılı devir (avukat) | D-no |
| R5 | Lisans kaydı | Şimdi | ⬜ | `docs/production/LICENSES.csv`: her dış asset, font, ses, AI çıktısı | D-no |
| R6 | Yerelleştirme | Şimdi | ⬜ | TMP + Localization, anahtarlı metin, uzama payı, pseudo-locale | D-no |
| R7 | Kültür (Türkçe "I") | Şimdi | ⬜ | Veri yolunda Ordinal / Invariant; tr-TR kayıt testi | — |
| R8 | Girdi | Şimdi | ⬜ | Input System eylemleri · yeniden atama · ikonlar · el cihazı şartları | — |
| R9 | Erişilebilirlik | Şimdi | ⬜ | Taban (UI_RULES §7) + oyunun demo listesi | D-no |
| R10 | Kayıt | Şimdi | ⬜ | JSON + `saveVersion` + göç + atomik yazma; Steam Cloud; demo → tam oyun | D-no |
| R11 | Otomatik testler | Şimdi | ⬜ | asmdef + 4 duman testi (aşağıda) | — |
| R12 | Motor ve paket sürümü | Şimdi | ⬜ | LTS sürüm sabit · yükseltme politikası yazılı | D-no |
| R13 | Performans | Şimdi | ⬜ | Bütçeler yazılı (PERF_RULES) · min-spec ve el cihazında ölçüm | — |
| R14 | Çok oyunculu | Şimdi (karar) | ⬜ | "Çevrimiçi yok" yazılı; yerel co-op ihtimali kararı | D-no |
| R15 | Log ve çökme raporu | Hazırlık | ⬜ | Log başında sürüm + donanım, "log klasörünü aç" butonu, çökme servisi | D-no |
| R16 | Analitik ve gizlilik | Hazırlık | ⬜ | Varsayılan kapalı, açık rıza; KVKK ve GDPR metni | D-no |
| R17 | Build ve sürüm numarası | Hazırlık | ⬜ | Tek komutla build · sürüm numarası · git etiketi · mağaza dalları | — |
| R18 | Pazarlamaya dokunan teknik | Hazırlık | ⬜ | Fotoğraf/debug kamerası, UI gizle, yüksek çözünürlüklü ekran görüntüsü | D-no |
| R19 | Mağaza ve yayın yolu | Yayın öncesi | ⬜ | Steam Direct, vergi görüşmesi, Coming Soon, derecelendirme, AI beyanı, Next Fest | D-no |

## Ayrıntılar
### R1 — Unity kimliği
- `Application.persistentDataPath` ve Player.log yolu Company Name + Product Name'den türer (Windows: `AppData\LocalLow\<Şirket>\<Ürün>`). İlk dış build'den sonra değişirse oyuncunun kaydı "kaybolur". Product Name mağazadaki ad olmak zorunda değil: sabit, sade bir iç ad seçin.
- Application Identifier mobil ve konsol build'inden önce `com.<stüdyo>.<oyun>` biçiminde sabitlenir (yeni projede Unity şablonunun değeri durur).
- Kaynak: docs.unity3d.com/6000.3/Documentation/ScriptReference/Application-persistentDataPath.html

### R2 — Sürüm kontrolü ve yedek
- **LFS kararı asset akışından önce:** sonradan `git lfs migrate import` geçmişi yeniden yazar (yeni SHA, force-push, herkes yeniden klonlar). GitHub Free: 10 GiB LFS depolama + 10 GiB/ay bant; bütçe 0 $ ise aşımda LFS ay sonuna kadar kilitlenir. 100 MiB üstü dosya reddedilir.
- Sahne ve prefab metin olarak kalır (Force Text); `.blend` kaynakları için sürüm geçmişli ikinci konum + haftalık dış yedek (3-2-1: 3 kopya, 2 ortam, 1 dışarıda).
- Özel repoda dal koruması GitHub Pro/Team ister; yoksa periyodik `git clone --mirror` yedeği (insan yapar).
- Kaynak: docs.github.com/en/billing/concepts/product-billing/git-lfs · github.com/git-lfs/git-lfs (git-lfs-migrate)

### R3–R5 — Ad, mülkiyet, lisans
- **Marka:** Steam sayfası ve Product Name kesinleşmeden TÜRKPATENT ve WIPO Global Brand Database'de 9. ve 41. sınıf taraması. Wishlist toplandıktan sonra ad değişmesi pahalıdır.
- **IP devri:** Steam hesabını açacak tüzel kişiye kurucular ve her katkıcıdan yazılı devir. FSEK m.52'ye göre mali hak sözleşmesi yazılı olmalı ve haklar (işleme, çoğaltma, yayma, temsil, umuma iletim) tek tek sayılmalı; "tüm haklarımı devrettim" geçersiz sayılabilir. Avukata yazdırın.
- **Lisans kaydı** (`LICENSES.csv`): asset, kaynak URL, lisans, ticari kullanım, atıf, koltuk, AI aracı + plan + tarih, ekleyen. OFL fontlar oyuna gömülebilir; ticari fontlar çoğu zaman ayrı gömme lisansı ister. Müzik ve SFX lisansı yayın/YouTube kullanımını açıkça kapsamalı. Asset Store içeriği yalnız oyuna gömülü dağıtılır. AI aracının planı ticari hak veriyor mu bakın (bazı ücretsiz planların çıktısı atıf ister).
- **Steam AI beyanı (Ocak 2026):** oyunla gelen ve oyuncunun tükettiği AI içerik (görsel, ses, metin, yerelleştirme) İçerik Anketi'nde beyan edilir; Claude Code gibi verimlilik araçları kapsam dışıdır.
- Kaynak: mevzuat.gov.tr (5846 sayılı FSEK) · partner.steamgames.com/doc/gettingstarted/contentsurvey · assetstore.unity.com/browse/eula-faq · openfontlicense.org/ofl-faq

### R6–R7 — Yerelleştirme ve kültür
- Kurallar `docs/pipeline/UI_RULES.md` §3'te: anahtarlı metin, Smart String + çoğul, uzama payı (kısa etiket 2–3 kat, uzun metin ~1,3 kat), dinamik font + yedek zinciri, pseudo-locale testi, dil seçimi.
- Türkçe "I" tuzağı: tr-TR'de `"i".ToUpper()` = `"İ"`, `"I".ToLower()` = `"ı"`; virgüllü kültürde `float.Parse("0.5")` yanlış okur. Anahtar ve yol karşılaştırması Ordinal; kayıt ve parse InvariantCulture (`.claude/rules/csharp.md`).
- Steam'de her dil için Arayüz / Altyazı / Tam ses beyanı. Basitleştirilmiş Çince Steam kullanıcılarının büyük payıdır (Eylül 2026 anketinde %31,4; güncel anketi kontrol edin).
- Kaynak: docs.unity3d.com/Packages/com.unity.localization@1.5/manual/Pseudo-Localization.html · learn.microsoft.com/en-us/dotnet/standard/base-types/best-practices-strings · w3.org/International/articles/article-text-size.en

### R8–R9 — Girdi ve erişilebilirlik
- Oyun kodu yalnız Input Actions okur. Yeniden atama `PerformInteractiveRebinding` + `SaveBindingOverridesAsJson`; ekrandaki tuş adı `GetBindingDisplayString`; ikonlar son kullanılan cihaza göre.
- Deck Verified: varsayılan kontrolcü düzeniyle bütün içeriğe erişim; ikonlar Deck ya da Xbox adlarıyla; kontrolcü aktifken klavye ikonu yok; metin girişinde ekran klavyesi.
- Erişilebilirlik tabanı: tuş atama, aç/kapa seçeneği, renk + şekil, sesli ipucuna görsel karşılık, sarsıntı/flaş/hareket bulanıklığı ayarı, ölçeklenebilir metin, altyazı, ayrı ses kanalları; Steam'de Accessibility Feature beyanı.
- Kaynak: docs.unity3d.com/Packages/com.unity.inputsystem@1.14/manual/ActionBindings.html · partner.steamgames.com/doc/steamhardware/compat · gameaccessibilityguidelines.com/basic · partner.steamgames.com/doc/accessibility_features

### R10 — Kayıt
- `saveVersion` alanı + sıralı göç fonksiyonları; JSON; BinaryFormatter asla (güvensiz). Geçici dosyaya yaz → `File.Replace` ile yedekli değiştir; okunamazsa yedeğe dön.
- Grafik ayarları ayrı dosyada; Steam Cloud yalnız ilerlemeyi taşır (Auto-Cloud, `WinAppDataLocalLow` + Steam kimliği alt klasörü). Demo kaydı tam oyuna geçsin. Otomatik kayıt güvenli anlarda (tehlike, kovalamaca ya da fizik hareketi sırasında değil).
- Kaynak: partner.steamgames.com/doc/features/cloud

### R11 — Otomatik testler (asmdef + 4 test)
Oyun kodu bir asmdef'e, testler kendi EditMode/PlayMode asmdef'lerine (asmdef'li test derlemesi Assembly-CSharp'a referans veremez). İlk dört test:
1. Build'deki her sahne yüklenir, yüklerken hata loglanmaz (PlayMode).
2. Prefab ve sahnelerde eksik script ve kopuk referans taraması (EditMode).
3. tr-TR kültüründe kayıt yaz-oku (round-trip).
4. Her metin anahtarı bütün dillerde dolu.
- Kaynak: docs.unity3d.com/6000.3/Documentation/Manual/assembly-definitions-referencing.html

### R12 — Motor ve paket sürümü
- Herkes aynı editör yamasında; `manifest.json` + `packages-lock.json` commit'li. LTS sürüm seçin (ör. 6.3 LTS Aralık 2027'ye kadar destekli; güncel destek takvimine bakın). Yükseltme kilometre taşı başına bir kez, ayrı bir denemeyle, sürüm notları okunarak. Claude sürüm değiştirmez. İstisna: Unity'nin güvenlik yaması duyurusu.
- Kaynak: unity.com/releases/unity-6/support

### R13 — Performans
- Verified ölçütü (varsayılan ayarla): Deck'te 800p / 30 FPS. Profiler güçlü geliştirme bilgisayarında değil, min-spec'te ya da Deck'te koşulur. AI asset'lerine üçgen, doku ve materyal sınırı import'ta zorlanır. Bütçeler: `docs/engineering/PERF_RULES.md`.
- Kaynak: partner.steamgames.com/doc/steamhardware/compat

### R14 — Çok oyunculu
- "Çevrimiçi yok" kararı yazılır. Yerel co-op ihtimali varsa oyuncu başı girdi (`PlayerInput`) ve kamera şimdiden tekil (singleton) yazılmaz. Steam Remote Play Together yerel co-op'u ağ kodu olmadan çevrimiçi oynatır. Çevrimiçi sonradan eklenirse otorite modeli NPC, fizik ve eşyaların hepsine yayılır: pratikte yeniden yazım.
- Kaynak: docs-multiplayer.unity3d.com (network topologies) · partner.steamgames.com/doc/features/remoteplay

### R15–R16 — Log, çökme, analitik
- Log başına sürüm + donanım; oyunda "log klasörünü aç" butonu. Çökme servisi seçenekleri: Unity Diagnostics (6.2+), Sentry, Backtrace. IL2CPP'de sembol yükleyin; kullanıcı adı ve dosya yolu gibi kişisel veri göndermeyin.
- Analitik varsayılan kapalı, açık rıza ekranıyla; rastgele kurulum kimliği; az ölçüm (oturum süresi, bırakma noktası, FPS + donanım, çökme oranı). Yurt dışı sunucu → KVKK m.9 (standart sözleşme imzadan sonra 5 iş günü içinde Kurum'a bildirilir); AB oyuncusu → GDPR.
- Kaynak: docs.unity3d.com/6000.3/Documentation/Manual/log-files.html · docs.unity.com (analytics privacy and consent) · kvkk.gov.tr (standart sözleşme bildirimi)

### R17–R19 — Build, pazarlama, mağaza
- Tek komutla build; sürüm `0.MINOR.PATCH` + build no menüde ve log'da görünür; her Steam build'ine git etiketi ve saklı debug sembolleri. Demo yaklaşınca CI (ör. GameCI). Steam'de `default` + şifreli `beta`/`qa` dalları; demo ayrı App ID.
- Fotoğraf/debug kamerası: UI gizle, serbest kamera, zamanı dondur/yavaşlat, yüksek çözünürlüklü ekran görüntüsü (Steam ≥ 1920×1080).
- Steam Direct: ürün başı 100 $ (1.000 $ gelirde iade); kimlik + vergi görüşmesi; ödemeden sonra yaklaşık 30 gün bekleme (Valve sayfaları 21 ile 30 arasında değişiyor; 30 planlayın); "Coming Soon" sayfası en az 2 hafta.
- Yaş derecelendirmesi: Steam kendi İçerik Anketi'ni kullanır; Almanya'da derecelendirmesiz oyunlar 15.11.2024'ten beri gizli. Diğer mağazalar IARC ya da kendi anketleri.
- Next Fest Şubat 2027: kayıt 10 Ocak, basın önizlemesi için demo + sayfa 25 Ocak, fest 22 Şubat–1 Mart (tarihleri kayıt öncesi yeniden doğrulayın). Bir oyun Next Fest'e bir kez girer.
- Kaynak: partner.steamgames.com/doc/gettingstarted/onboarding · partner.steamgames.com/doc/store/coming_soon · partner.steamgames.com/doc/marketing/upcoming_events/nextfest/feb_2027 · partner.steamgames.com/doc/sdk/uploading · game.ci/docs

## İlk iki hafta önerilen sıra
R2 LFS kararı + `.blend` yedeği → R1 Unity kimliği → R3 ad ve marka → R4 IP devri → R5 lisans kaydı → R6 TMP + Localization (A0 kararlarından sonra) → R8 girdi → R11 asmdef + testler → R12 sürüm politikası.
Kod gerektirenler (R6–R11) `/audit` ve A0 kararlarından sonra A1 temizlik planına girer; diğerleri hemen yürür (BOARD K1).
