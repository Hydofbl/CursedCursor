# AUDIT_QUESTIONS — `/audit`'in cevaplayacağı sorular

Kural: Tasarımla zaten cevaplanmış soruyu **yeniden sorma**; kaynağı göster ve kodun buna uyup uymadığını kontrol et.
Cevap yoksa ve kod da söylemiyorsa → **OPEN** (karar kapısı, sonra DECISIONS). Her cevap kanıt gösterir (dosya:satır ya da belge §).
<!-- Şablon notu: her başlığın altına "Cevaplandı:" satırıyla tasarım belgelerinin zaten cevapladığı kısmı yaz (kaynak numarasıyla); "Audit:" satırında kodda bakılacakları bırak. O bölümüne bu oyuna özgü riskleri ekle. -->

## A — Agent ve iş akışı
Audit: mevcut kod sınırları bu kitin çalışma modeline uyuyor mu? Hangi dosyalar iki kişinin aynı anda dokunacağı sıcak nokta (hotspot)?

## B — Oyuncu durumu
Audit: durumlar nasıl temsil ediliyor (enum, bool yığını, iç içe if)? CONTRACTS §1 matrisiyle çelişen yol var mı? Geçiş sırasında girdi spam'i ne yapıyor? Animasyon oyun durumunun sahibi mi, takipçisi mi?

## C — Etkileşim
Audit: hedefleme nasıl seçiyor? İç içe collider, hareketli etkileşim nesnesi, etkileşim sırasında yok edilen obje, çalışma anında sağlarlığı değişen nesne.

## D — Nesne ve fizik
Audit: taşıma/tutma nasıl yapılıyor; rigidbody ↔ kinematik geçişi; geometriye gömülen, erişilemez yere düşen nesne; sıfırlama neyi sıfırlıyor.

## E — NPC / yapay zekâ
Audit: algı ve durum makinesi; uyarı önceliği; NavMesh dışına itilme; rutin noktası bloke olursa; deterministik mi.

## F — Olaylar, gürültü, algı
Audit: olayın ömrü; aynı karede çok olay; katlar arası; global mi mekânsal sorgu mu; çok aktörde performans.

## G — Emergent oynanış
Audit: bulmacaları scriptli diziye çevirecek bir yapı var mı? Çoklu çözüm nasıl test edilecek?

## H — Kamera
Audit: bölge sınırında titreme; sinematikten oyun kamerasına devir; örtme (occlusion).

## I — Kayıt
Audit: ne kaydediliyor, ne zaman kaydedilmiyor, şema sürümü (kayıt modülü ve CLAUDE.md §5).

## J — Sahne ve prefab
Audit: sahne stratejisi seçenekleri (artı/eksi) · DontDestroyOnLoad · referanslar · prefab varyant stratejisi.

## K — Veri
Audit: hangi şeyler ScriptableObject tanımı olmalı? Tanım ile çalışma anı durumu ayrı mı? Tasarımcı kod yazmadan içerik ekleyebiliyor mu?

## L — Test
Audit önerir: EditMode kapsamı · PlayMode kapsamı · elle oyun testi gerekenler · CONTRACTS §9 kesişimleri · soft-lock arama · eksik referans taraması · sahne yükleme ve kayıt duman testleri · uzun süreli (soak) test.

## M — Hata ve kurtarma
Audit: oyuncu ya da aktör dünyadan düşerse · görev nesnesi kaybolursa · animasyon olayı çalışmazsa · sahne yeniden yüklenince dünya durumu geri gelir mi.

## N — Agent'ların kendilerini bozması
Cevaplandı (kit): sözleşme ve API değişikliği onay ister (DoD) · sahne YAML'ı elle düzenlenmez · `.meta` korunur · silme yok · derleme ≠ bitti · his kötüyse insan reddeder · doğruluk sırası (CLAUDE.md 0.7) · aynı iş iki oturumda olmaz (BOARD).
Audit: prefab yanlışlıkla yeniden yaratılıp GUID değişirse nasıl fark edilir · insan arada kod değiştirirse Claude nasıl fark eder.

## O — Bu oyuna özgü riskler
<Prototipten önce kritik / Vertical slice'tan önce / Sonraki üretim başlıklarıyla.>

## P — Hazırlık: kodda bugün ne var? (`docs/production/READINESS.md`)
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

## Çıktı biçimi (`/audit` → `docs/engineering/AUDIT.md`)
1. Envanter · 2. Tasarım kapsama haritası (feature_manifest `proto` satırlarının gerçek durumu) · 3. Mimari değerlendirme ·
4. A–P cevapları (kanıtlı ya da OPEN; P = hazırlık satırlarının kodda durumu) · 5. Riskler: **Prototipten önce kritik / Vertical slice'tan önce / Sonra** ·
6. **KEEP / MODIFY / ADD / REMOVE** tablosu (kod yapısı ve gerekiyorsa agent sistemi) · 7. ARCHITECTURE ve CONTRACTS için önerilen değişiklikler (onaya sunulur) · 8. Durma noktası: insan onayı.
