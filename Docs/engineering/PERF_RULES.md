# PERF_RULES — ağır olmayan bir oyun

**Performans sorunu varken demo gösterilmez.** Performans sonradan "cilalanan" bir şey değil, baştan korunan bir bütçedir.

## 1. Hedefler
Platformlar: itch.io WebGL ve Windows. Donanım ve kare hızı hedefi kararlaştırılmadı.
| Seviye | Hedef | Örnek donanım |
|---|---|---|
| Minimum | OPEN (D025) | OPEN (D025) |
| Önerilen | OPEN (D025) | OPEN (D025) |
| İsteğe bağlı | OPEN (D025) | OPEN (D025) |
| Taşınabilir / el konsolu | hedef değil | — |
| Mobil (varsa) | hedef değil | — |

> Geliştirme makinesi üst sınıfsa minimumu temsil etmez (PROJECT.md §11). Bütçe kontrolü minimuma yakın bir makinede ya da
> hedef cihazda yapılır; o yoksa profiler sayıları aşağıdaki bütçelerle kıyaslanır.

## 2. Bütçeler
**Henüz ölçüm yok**; sayılar ilk `/perf-check`'ten sonra yazılır (D025). 2D oyun olduğu için üçgen ve gölge satırları uygulanmaz.
| Kalem | Bütçe (en kalabalık kare) | İlk ölçüm |
|---|---|---|
| Kare süresi (minimum donanım) | OPEN (D025) | ölçülmedi |
| Batch | Sprite'lar az atlasta toplanır. Sayı: OPEN (D025) | ölçülmedi |
| SetPass | OPEN (D025) | ölçülmedi |
| Draw call | bilgi (bütçe değil) | ölçülmedi |
| Aktif SpriteRenderer (3B'deki MeshRenderer satırı) | OPEN (D025) | ölçülmedi |
| Görünen üçgen | uygulanmaz (2D) | ölçülmedi |
| Gerçek zamanlı ışık | OPEN (D025) (URP 2D ışıkları) | ölçülmedi |
| Gölge | uygulanmaz; gölgeler çizimdir | ölçülmedi |
| Fizik | Aktif rigidbody az tutulur (uyku açık), katman çarpışma matrisi düzenli, yalnız Box/Capsule collider | — |
| Yapay zekâ ajanları | OPEN (D025); mermi tavanı bugün 110 (geçici ayar); algı sorguları her kare değil, aralıklı | ölçülmedi |
| Partikül | Havuzlanır (pool); sistem başına yaşayan partikül sınırı | — |
| Bellek ayırma (GC) | Oynanış sırasında kare başına **0 B** hedef | ölçülmedi |

**Bilinen adaylar (ölçülmedi):** `RunPowers` izindeki liste temizliği, coroutine'lerdeki yeni liste ve bekleme nesneleri, havuzlanmayan efektler.

## 3. Kod kuralları (gameplay-architect bunlara bakar)
- `Update` içinde `Find*`, `GetComponent`, LINQ, string birleştirme, kutulama (boxing), closure yok. Referanslar önbelleğe alınır.
- Fizik sorguları `NonAlloc` ya da statik tampon kullanır (CLAUDE.md §4).
- Yoklama (polling) yerine olay: gürültü olayı yayılır, NPC'ler her kare taramaz.
- Çok sayıda kısa ömürlü obje (VFX, gürültü halkası) havuzlanır.
- Pahalı işler (algı, yol bulma) birkaç kareye yayılır ya da aralıklı çalışır.
- `Time.timeScale = 0` duraklatmasında UI animasyonları `unscaledDeltaTime` kullanır.
- Kare hızından bağımsızlık: `Spring` yay denkleminin tam çözümüyle adımlanır; her kare hızında kararlı ve aynı hareket (`SpringTests`). Oyuncunun CharacterController hareketi `Update`'te sabit alt adımlı entegrasyonla (ARCH §2.3); rigidbody fiziği `FixedUpdate`'te; görsel `LateUpdate`'te.

## 4. Asset kuralları
Üçgen bütçesi `class`'a göre (ART_RULES §3) · tek materyal + 256 atlas · doku boyutu küçük · ortam objeleri static batching ·
tekrar eden prop'larda GPU instancing · hero objelerde gerekirse LOD.

## 5. Ne zaman ölçülür
- Her **L seviyesi** mekanikten sonra kısa kontrol; her yeni bölge sahnesinden sonra ve **her demo build'inden önce** tam `/perf-check`.
- Sonuçlar: `docs/qa/reports/perf_<tarih>.md`. Bütçe aşımı → BOARD'da engel (blocker).
