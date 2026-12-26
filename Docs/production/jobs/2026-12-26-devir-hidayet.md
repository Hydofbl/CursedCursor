# Devir: teknik işler → Hidayet Furkan Birel (26 Aralık 2026)

Açan: Ada. Sanat turu bitti. Aşağıdakiler kod, test ve derleme işleri. Sıra öneridir.
Başlarken [BOARD](../BOARD.md)'da kendi bölümüne `Üzerinde: …` yaz.

## Şu anki durum
- Unity 6000.3.27f2'de derleniyor, console'da hata yok, EditMode testleri 9/9 geçti (26 Aralık).
- Testler ve görüntüler bilgisayarın sürdüğü oyunla alındı. Gerçek bir oyuncu baştan sona oynamadı.

## 1. Önce bunlar
| # | İş | Neden | Nereden başla |
|---|---|---|---|
| T1 | 64-bit Windows sürümünü derle | Ada'nın bilgisayarında Unity kurulumu eksik ([sorun 10](../../qa/KNOWN_ISSUES.md)) | **Cursed Cursor > Build for Windows** |
| T2 | WebGL sürümünü derle ve itch.io'da aç | Hiç denenmedi, Ada'nın bilgisayarında Web modülü yok ([sorun 17](../../qa/KNOWN_ISSUES.md)); gömme boyu 1280×720 | `ReleaseBuild.cs` |
| T3 | Projeyi başka bilgisayarda temiz aç | Çok yeni dosya ve klasör var (`Sprites/Virus/Yeni`, `Scenes/Patron`) | GitHub Desktop → **Pull origin** |
| T4 | Oyunu fareyle baştan sona bir kez oyna | Bütün ekranlar bot ya da test komutuyla görüldü | Quick Test kapalı olsun |

## 2. Test edilmeyenler
- Performans: kare hızı ölçülmedi. En şüpheli yerler, geniş ekranda odanın yanlarını çizen ikinci kamera, masaüstünde 24 pencere ve patron ölümündeki kopyalar. Hedef donanım da belli değil (D025).
- Ekran oranları: 21:9 görüldü. Kart, duraklat, yenilgi ve açılış ekranları 16:9 ve 4:3'te yeniden bakılmadı.
- Kart ekranı: "Yeniden dağıt" ve lanet kutusunun tikini fareyle kaldırma. Klavye 1–4 yolu test komutuyla denendi.
- Masaüstü: pencere sayacının 45'e ulaşması, beyaz bayrak ve bilgisayarı kapatma pencereleri bu turda yeniden çekilmedi.
- Final masaüstü ve İngilizce final.
- Ses: hiçbir ses kulakla dinlenmedi. Denge ve üst üste binme bakılmalı.
- "Hareketi azalt" açıkken açılış ekranı, kart ekranı ve yenilgi.
- Pencere odağı kaybolunca oyun duruyor (`GameManager.OnApplicationFocus`). WebGL'de tarayıcı sekmesiyle dene.

## 3. Karar bekleyen teknik konular ([DECISIONS](../DECISIONS.md))
- D017: Kayıt PlayerPrefs içinde. `saveVersion` yazılıyor ama okunmuyor. Kit ayrı JSON dosyası, sıralı göç ve yedek istiyor.
- D020: Application Identifier hâlâ `com.DefaultCompany.MagaraJam2023Project`. Adı değiştirmek eski kaydı bulunamaz yapar.
- D021: Kod eski `Input` sınıfını kullanıyor (14 dosya). Tuş atama ve gamepad buna bağlı.
- D022: `Assets/_Project/` kökü yok, belge klasörünün adı `Docs`.
- D026: Tuş atama ve yazı boyutu ayarı yok. Sarsıntı ayarı yalnız aç/kapa.
- D030: Git LFS ve paket yükseltme kuralı.

## 4. Bilmen gerekenler
- `Assets/Editor/PlayFromStart.cs`: **Play** her zaman açılış sahnesinden başlar. **Cursed Cursor > Quick Test** açıkken açık olan sahne doğrudan oynar.
- Patronları denemek için `Assets/Scenes/Patron/Patron1–4`. Oyunda 1, 2, 3 evre seçer, R baştan başlatır, G gücü değiştirir. Bu sahneler derlemeye girmiyor.
- `Assets/Editor/Tour.cs`, `Screens.cs`, `DesktopPlayer.cs`: komutla oynatma ve ekran görüntüsü araçları. Yalnız editörde.
- Ayar sayıları `VirusTuning` asset'inde. Asset'teki değer koddaki varsayılanı ezer.
- Oyuncunun gördüğü yazılar `TextTable.asset`'te, TR ve EN.
- Yeni bir çizim ekleyince `VirusAssetBuilder.Rebuild` çalışmalı, yoksa resim oyunda beyaz kare çıkar.
- `_ToDelete/` klasöründekiler kullanılmıyor. Kalıcı silmeyi insan yapar.
- Font asset'leri de değişmiş görünüyor: TextMesh Pro oynarken yeni harf ekledi.

## Bitti ölçütü
T1–T4 tamam, 2. bölümde her satıra "baktım" ya da sorun numarası yazıldı, yeni sorunlar KNOWN_ISSUES'ta.
