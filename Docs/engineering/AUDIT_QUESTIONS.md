# AUDIT_QUESTIONS — `/audit`'in cevaplayacağı sorular

Kural: Tasarımla zaten cevaplanmış soruyu **yeniden sorma**; kaynağı göster ve kodun buna uyup uymadığını kontrol et.
Cevap yoksa ve kod da söylemiyorsa → **OPEN** (karar kapısı, sonra DECISIONS). Her cevap kanıt gösterir (dosya:satır ya da belge §).
> Kısaltmalar PROJECT.md §8'de (AVK, GLG). Var olan [AUDIT.md](AUDIT.md) 22 Aralık tarihli kısa bir incelemedir, A–P biçiminde değildir; tam `/audit` yapılmadı.

## A — Agent ve iş akışı
Cevaplandı: sıcak dosyalar ARCHITECTURE §1'de; sandbox sahnesi yok (PROJECT.md §4).
Audit: mevcut kod sınırları bu kitin çalışma modeline uyuyor mu? Hangi dosyalar iki kişinin aynı anda dokunacağı sıcak nokta (hotspot)?

## B — Oyuncu durumu
Cevaplandı: seçim, geçiş ve duraklatmada dövüş yok (AVK §4–§5); durum tablosu CONTRACTS §1.
Audit: durumlar nasıl temsil ediliyor (enum, bool yığını, iç içe if)? CONTRACTS §1 matrisiyle çelişen yol var mı? Geçiş sırasında girdi spam'i ne yapıyor? Animasyon oyun durumunun sahibi mi, takipçisi mi?

## C — Etkileşim
Cevaplandı: süpürme parçası, dışarıdan giriş, tek isabet (AVK §4); kapı koşulları CONTRACTS §2.
Audit: hedefleme nasıl seçiyor? İç içe collider, hareketli etkileşim nesnesi, etkileşim sırasında yok edilen obje, çalışma anında sağlarlığı değişen nesne.

## D — Nesne ve fizik
Cevaplandı: oyunda taşınan fizik nesnesi yok; anahtar ve dosya durumdur. Bakılacak: parça ve anahtarın blok içinde kalması.
Audit: taşıma/tutma nasıl yapılıyor; rigidbody ↔ kinematik geçişi; geometriye gömülen, erişilemez yere düşen nesne; sıfırlama neyi sıfırlıyor.

## E — NPC / yapay zekâ
Cevaplandı: uyarı → saldırı → toparlanma (AVK §3). NavMesh yok; düşmanlar blok kenarından kayar.
Audit: algı ve durum makinesi; uyarı önceliği; NavMesh dışına itilme; rutin noktası bloke olursa; deterministik mi.

## F — Olaylar, gürültü, algı
Cevaplandı: virüs olaylarının sınırları D012, D015 ve GAMEPLAY_RULES §3. Gürültü sistemi yok.
Audit: olayın ömrü; aynı karede çok olay; katlar arası; global mi mekânsal sorgu mu; çok aktörde performans.

## G — Emergent oynanış
Cevaplandı: isteğe bağlı kol atlanabilir, iki bitiriş de geçerli (AVK §6, kabul B). Kart × virüs karşılığı GAMEPLAY_RULES §6.
Audit: bulmacaları scriptli diziye çevirecek bir yapı var mı? Çoklu çözüm nasıl test edilecek?

## H — Kamera
Cevaplandı: kamera oturana kadar hasar yok (AVK §2); D005 kamerayı korur. Bakılacak: 4:3, 16:10, 21:9'da yan kapılar.
Audit: bölge sınırında titreme; sinematikten oyun kamerasına devir; örtme (occlusion).

## I — Kayıt
Cevaplandı: dosyalar kalıcı, koşu sıfırlanır (D007). OPEN: D014, D017.
Audit: ne kaydediliyor, ne zaman kaydedilmiyor, şema sürümü (kayıt modülü ve CLAUDE.md §5).

## J — Sahne ve prefab
Cevaplandı: beş sahne, odalar koddan (PROJECT.md §4). Bakılacak: `GameDataManager`, `Glitch`, `Juice` sahne geçişinde tek kopya mı.
Audit: sahne stratejisi seçenekleri (artı/eksi) · DontDestroyOnLoad · referanslar · prefab varyant stratejisi.

## K — Veri
Cevaplandı: tanım dosyaları PROJECT.md §3'te. Bakılacak: kod gövdesindeki patron ve kart sayıları.
Audit: hangi şeyler ScriptableObject tanımı olmalı? Tanım ile çalışma anı durumu ayrı mı? Tasarımcı kod yazmadan içerik ekleyebiliyor mu?

## L — Test
Cevaplandı: veri testleri yazılıyor (`Assets/Editor/GameChecks.cs`, sürüyor); bot zorluk ölçmez (PROJECT.md §5).
Audit önerir: EditMode kapsamı · PlayMode kapsamı · elle oyun testi gerekenler · CONTRACTS §9 kesişimleri · soft-lock arama · eksik referans taraması · sahne yükleme ve kayıt duman testleri · uzun süreli (soak) test.

## M — Hata ve kurtarma
Cevaplandı: harita üretimi başarısızsa düz yerleşim (CONTRACTS §6). Bakılacak: düşman arena dışına çıkarsa dalga biter mi.
Audit: oyuncu ya da aktör dünyadan düşerse · görev nesnesi kaybolursa · animasyon olayı çalışmazsa · sahne yeniden yüklenince dünya durumu geri gelir mi.

## N — Agent'ların kendilerini bozması
Cevaplandı (kit): sözleşme ve API değişikliği onay ister (DoD) · sahne YAML'ı elle düzenlenmez · `.meta` korunur · silme yok · derleme ≠ bitti · his kötüyse insan reddeder · doğruluk sırası (CLAUDE.md 0.7) · aynı iş iki oturumda olmaz (BOARD).
Audit: prefab yanlışlıkla yeniden yaratılıp GUID değişirse nasıl fark edilir · insan arada kod değiştirirse Claude nasıl fark eder.

## O — Bu oyuna özgü riskler
### Prototipten önce kritik
- Bir düşman, bölünen kopya ya da olay nesnesi sayaçta kalırsa oda hiç açılmaz.
- Kırpma ya da kurulum olayı kapıyı, anahtarı ya da kartı erişilmez bırakabilir.
- Dört bölümün yeni çizimlerle baştan sona bitmesi ve WebGL derlemesi (J-261225-gece, sürüyor).
### Vertical slice'tan önce
- Tarayıcıda fare örnekleme sıklığı süpürmeyi masaüstünden farklı hissettirebilir.
- 3.–4. bölümde koyu zeminde düşman ve mermi okunurluğu; saniyede en çok 3 flaş sınırı.
- Kalıcı yükseltmeler dengeyi bozuyor mu (D014).
- Oyuncunun gerçek kaydının test sırasında silinmesi (PROJECT.md §5).
### Sonraki üretim
- Kayıt göçü yok; biçim değişirse eski kayıt kaybolur (D017).
- Gerçek marka ve kaynağı kayıtsız sesler (D023), sanatçı izni (D024), yapay zekâ ifşası (D018).
- Tekil (singleton) bağlar yeni olay ve düşman eklemeyi zorlaştırır.

## P — Hazırlık: kodda bugün ne var? (`Docs/production/READINESS.md`)
Kural: her READINESS satırı için kanıtlı durum (✅ / 🟡 / ⬜) **önerir**; READINESS'i kendisi değiştirmez. Kanıt `dosya:satır` ya da ayar dosyası.
1. **R1 Unity kimliği:** `ProjectSettings.asset`'te `companyName`, `productName`, `applicationIdentifier`; `persistentDataPath` ve PlayerPrefs anahtarlarını kullanan kod.
2. **R7 Kültür:** Invariant olmayan `ToUpper()`/`ToLower()`; kültür vermeden `float.Parse`/`int.Parse`/`ToString("…")` (veri yolunda); `StringComparison` vermeden `string.Compare`, `StartsWith`, `EndsWith`, `IndexOf(string)`. Liste dosya:satır.
3. **R6 Metin:** koda gömülü oyuncu metni (`.text = "…"`), sahne ve prefab'lardaki sabit metinler, metin birleştirme; legacy `Text` sayısı; font asset'leri ve kapsadığı karakterler (ğ ş ı İ).
4. **R8 Girdi:** Input System dışından okuma (`Input.GetKey`, oynanış kodunda `Keyboard.current`); eylem haritasının yeri; yeniden atama var mı; tuş adı ve ikonu nasıl gösteriliyor.
5. **R10 Kayıt:** PlayerPrefs kullanımı ve anahtarları; BinaryFormatter; dosya yazımı atomik mi.
6. **R9 Erişilebilirlik:** oyunun demo erişilebilirlik listesinden kodda olanlar; kamera sarsıntısı ve flaş tek bir çarpandan mı geçiyor.
7. **R11 Test:** asmdef'ler, test klasörü, Test Framework; build listesindeki sahneler.
8. **R12 Sürüm:** `ProjectVersion.txt`, `manifest.json`, `packages-lock.json` tutarlı mı; preview/experimental paket var mı.
9. **R5 Lisans:** repodaki dış kaynaklı dosyalar (font, ses, doku, DLL, paket) ve lisans dosyaları → `LICENSES.csv` için önerilen satırlar.
10. **R13 Performans:** Update'teki pahalı çağrılar; ışık, gölge ve URP kalite kademeleri.
11. **R14 Çok oyunculu:** oyuncu ve kamera tekil (static / singleton) varsayımları: yerel co-op'a engel olanlar.
12. **R15 Log:** `Debug.Log` yoğunluğu; sürüm bilgisi log'a yazılıyor mu.
13. **R2 Repo:** `.gitattributes` binary ayarları; repodaki en büyük 20 dosya; 100 MiB'a yaklaşan dosya.

## Çıktı biçimi (`/audit` → `Docs/engineering/AUDIT.md`)
1. Envanter · 2. Tasarım kapsama haritası (feature_manifest `proto` satırlarının gerçek durumu) · 3. Mimari değerlendirme ·
4. A–P cevapları (kanıtlı ya da OPEN; P = hazırlık satırlarının kodda durumu) · 5. Riskler: **Prototipten önce kritik / Vertical slice'tan önce / Sonra** ·
6. **KEEP / MODIFY / ADD / REMOVE** tablosu (kod yapısı ve gerekiyorsa agent sistemi) · 7. ARCHITECTURE ve CONTRACTS için önerilen değişiklikler (onaya sunulur) · 8. Durma noktası: insan onayı.
