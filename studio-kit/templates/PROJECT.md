# PROJECT — <Oyun adı> (<Stüdyo>)

> **Proje kimlik kartı.** Oyuna özgü her bilgi burada durur; `CLAUDE.md` bu dosyayı her oturumda yükler.
> Çekirdek dosyalar (`CLAUDE.md`, `.claude/`) oyun, sahne, sınıf ya da kişi adı içermez; bunları buradan okur ("PROJECT.md §4" gibi).
> **Bölüm numaraları sabittir**, çekirdek onlara atıf yapar. Bu dosyayı değiştiren commit'e `Haber: herkes` yazar.
> Kit: Panpoko Studio Kit <sürüm> (`studio-kit/`).
<!-- Şablon notu: <…> yerlerini proje formundan (docs/project/FORM.md) doldur. Bilinmeyen değer için "OPEN (D-no)" yaz ve DECISIONS'a satır aç; tahmin yazma. Bu yorum satırlarını doldurduktan sonra sil. -->

## 1. Kimlik
- **Oyun:** <çalışma adı> (marka araştırması D-no) · **Stüdyo:** <ad>.
- **Unity kimliği:** Company Name `<…>` · Product Name `<…>` · Application Identifier `<com.stüdyo.oyun>`. Kayıt ve log klasörü bu adlardan türer; ilk dış build'den sonra değiştirilmez (D-no).
- **Tür:** <tür + oyuncunun fantezisi, 1–2 cümle; referans oyunlar>.
- **Şimdiki kapsam:** <prototip / vertical slice / demo; süre>.
- **Oyuncu ve ağ:** <tek oyunculu / yerel co-op / çevrimiçi>; çevrimiçi kararı D-no.
- **Platform:** <sıra ile>. Kurallar: `docs/engineering/PLATFORM_RULES.md`.
- **Girdi:** <klavye-fare / gamepad / dokunmatik>, yalnız Input System eylemleriyle.
- **Diller:** <ilk sürüm> · sonra <…> · metinlerin yazıldığı ilk dil <…>. UI baştan yerelleştirmeye hazır (UI_RULES §3).
- **İş modeli:** <premium / F2P / DLC; fiyat ve lansman sırası açıksa D-no>.
- **Yazışma:** ekip ve Claude <Türkçe> yazışır.

## 2. Motor ve paketler
- Unity **<sürüm>** (LTS) · <URP/HDRP sürümü> · Input System <sürüm> · <UI teknolojisi> · <diğer paketler>.
- Herkes aynı editör sürümünü kullanır. Sürüm ya da paket değişikliği ekip kararıdır (D-no); Claude kendiliğinden yükseltmez.

## 3. Kod
- Oyun kodu `Assets/_Project/Scripts/Runtime/` (namespace `<…>`), arayüz `Runtime/UI/`, editör araçları `Assets/_Project/Scripts/Editor/` (namespace `<….EditorTools>`). Editör menü kökü: `<Stüdyo>/`.
- Testler: `Assets/_Project/Tests/` (kendi asmdef'iyle). asmdef planı: ARCHITECTURE §2.
- Büyük sınıflar (yalnız gereken bölgeyi düzenle): <varsa>.
- **Tuning (ayar) dosyaları:** sınıflar `Runtime/Tuning/`, dosyalar `Assets/_Project/Settings/Tuning/`: <sınıf → kullanan bileşen listesi>. <Eksik dosya nasıl oluşur, var olan nasıl güncellenir.>
- Oyuncu ayarları: <ör. GameSettings (PlayerPrefs)>.
- Sistemler arası sözleşmeler: `docs/engineering/CONTRACTS.md` (değişmezler §0).

## 4. Sahneler ve build
- **Ana sahne:** `<yol>`. Üretim yöntemi: <elle kurulur / koddan üretilir (üretici ve menü öğesi)>. <Koddan üretiliyorsa: elle düzenlenmez; üretici açık sahneyi kaydetmeden atar mı?>
- **Sandbox:** `Assets/_Project/Scenes/Sandbox/Sandbox_<Ad>.unity` (Build Settings'e girmez) · kişisel klasör `Assets/_Project/Sandbox/<Ad>/`. **Sandbox tabanı:** <menü ya da kod: zemin + çekirdek prefab'lar / "yok: ana sahnenin kopyası">.
- **Bölge sahneleri:** <yol ya da "henüz yok">.
- **Build:** <menü ya da Build Profile> → `<çıktı>`. Log: `%USERPROFILE%/AppData/LocalLow/<Company>/<Product>/Player.log`. Sürüm: `bundleVersion` <…>.
- **Repo:** `<github.com/…>` (private), ana dal `main`.

## 5. Unity'ye erişim ve test
<Ekipte kullanılan yolları yaz: MCP for Unity (`unityMCP`) ve/veya unity CLI. Genel komutlar ve teknikler `studio-kit/modules/unity.md` "Unity'ye erişim" bölümündedir; buraya o oyunda kullanılanları ve oyuna özgü olanları (sahne üretme komutu, menü öğeleri) yaz.>

Bu oyuna özgü test notları:
- <Açılışta menü var mı, teste nasıl girilir; duraklatma; temizlenecek PlayerPrefs anahtarları.>
- Kontroller: <tuş listesi>.

## 6. His haritası
- **Hedef his:** <tek paragraf: karakter, kamera, görünüm hissi>. Ayrıntı: `docs/pipeline/FEEL_RULES.md`.
- **Araçlar:** görünür poz kanalları <yay sınıfı> ya da `AnimationCurve` ile; juice <efekt sistemi> üzerinden.

| His reçetesi | Nereye |
|---|---|
| Gecikme, aşım, oturma, squash, ikincil hareket | <animasyon tuning'i + prosedürel animatör> |
| Hareket hissi | <hareket tuning'i> |
| Toz, sıçrama, parıltı | <efekt sistemi + VFX> |
| Kamera tepkisi | <kamera sistemi> (kurallar FEEL_RULES §4) |
| UI hareketi | tween + `AnimationCurve`, `unscaledDeltaTime` |
| Ses | <ses sistemi ya da "kaynak kararı açık (D-no)"> |

## 7. Asset ve UI hattı
- <asset-3d-blender modülü açıksa: BLENDER_ROOT, Blender modülünün adı, palet ve ölçü dosyaları, adlandırma biçimi, Incoming/prefab/yer tutucu yolları, stil kaynakları, stil çapası, bileşen eşlemesi.>
- **UI:** <UI teknolojisi + UI kiti bileşenleri>. Prefab `Assets/_Project/Prefabs/UI/UI_<Ad>.prefab`. Test çözünürlükleri UI_RULES §2.

## 8. Kaynak belgeler ve doğruluk sırası
**Sıra:** `docs/production/DECISIONS.md` > <tasarım cevapları> > `docs/engineering/CONTRACTS.md` > <GDD> > <sanat kitabı>. Kod bunlarla çelişirse önce raporla, sonra düzelt.

| Kısaltma | Dosya | Ne |
|---|---|---|
| <ör. DQ#> | `docs/design/<…>` | Tasarım soru formunun cevapları |
| GDD §x | `docs/design/<…>.txt` | <önemli bölümler: mekanik §…, seviye §…> |
| <Bible> | `docs/design/<…>` | Palet, ölçek, asset listesi |
| Anayasa | `docs/design/PILLARS.md` | Sütunlar |

## 9. Oyuna özgü kurallar
- **Oynanış değişmezleri** (oynanış koduna dokunurken her zaman geçerli; ayrıntı CONTRACTS): <5–10 madde: durum kısıtları, etkileşim önceliği, başarısızlık ve kurtarma, görev tamamlama ilkesi; soft-lock yok>.
- **Seviye:** <giriş sayısı, mesafe, kaybolma, kurtarma kuralları>.
- **Bulmaca / karşılaşma:** <aileler ve ilkeler>.
- **Başarısızlık:** <oyuncu başarısız olunca ne olur; ton>.
- **Metin:** <ton, uzunluk, yazısız anlaşılırlık>.
- **Kapsam:** <kesme kuralı, "şu sorun varken demo gösterilmez" listesi>.
- **Erişilebilirlik hedefi:** <taban + demo listesi>.

## 10. Ekip ve haber adresleri
Herkes her alanda çalışır, sırayla; roller uzmanlık ve **haber adresidir**, sınır değil.

| Kişi | Rol | Haber gider, değişen şey… |
|---|---|---|
| <Ad> | <rol> | <alanlar> |
| **herkes** | — | `.claude/`, `CLAUDE.md`, bu dosya, `studio-kit/`, paketler, motor sürümü |

| Alan | Kim çalışır |
|---|---|
| <yol ya da iş> | <herkes, sırayla / araç kısıtı> |
| `Sandbox_<Ad>.unity`, `Assets/_Project/Sandbox/<Ad>/` | **yalnız o kişi** |

## 11. Donanım ve ölçüm
- Minimum hedef: <donanım ve FPS>. Bütçeler: `docs/engineering/PERF_RULES.md`.
- Ekipteki ölçüm makineleri: <hangi bilgisayar minimumu temsil eder, hangisi etmez>.

## 12. Aktif modüller (studio-kit)
- **Motor modülü:** unity (kit v1'de zorunlu).
- **Çekirdekle gelen (modül değil):** his ve juice · yerelleştirmeye hazır UI · erişilebilirlik tabanı · kültür kuralları · karar kapısı.
- **Açık modüller:** <liste + ilgili D-no>.
- **Kapalı:** <liste>.
- Modül ekleme ya da çıkarma: `studio-kit/MODULLER.md`; kararı DECISIONS'a yaz, bu listeyi güncelle (`Haber: herkes`).
