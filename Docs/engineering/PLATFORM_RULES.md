# PLATFORM_RULES — taşınabilir yazmak

Plan: itch.io WebGL + Windows; başka platform kararı yok (D029) (ör. önce masaüstü, sonra mobil / konsol; Roblox gibi ayrı motor gerektiren hedefler ayrı karardır).
Bu oyunda kitten farklar: Input System yok (D021), `Panpoko.Platform` katmanı yok (`#if UNITY_WEBGL` `GameManager` ve `AppQuit` içinde), kayıt PlayerPrefs içinde JSON (D017). WebGL'de sekme kapatılamadığı için "kapat" bilgisayarı yeniden başlatır; pencere boyutu değişince oyun duraklar. §3 ve §4 (Deck, Roblox) bugün hedef değil.
Amaç: bugün Steam için yazarken yarın port maliyetini düşük tutmak. Kurallar "şimdi ucuz, sonra pahalı" olanlardır.

## 1. Gerçeklik: port ile yeniden yazım farkı
| Hedef | Ne olur | Neden |
|---|---|---|
| Steam Deck | **Port.** Aynı Windows build'i Proton ile çalışır | Gamepad, çözünürlük ve metin boyutu şartları |
| Mobil (iOS/Android) | **Port.** Aynı Unity projesi | Dokunmatik kontrol, performans, ekran oranları ve çentik |
| Konsol | **Port.** Aynı Unity projesi | Platform SDK'ları, sertifikasyon, TV güvenli alanı |
| Roblox | **Yeniden yazım.** | Roblox kendi motoru (Luau). C# kodu, Unity sahneleri, prefab ve shader taşınmaz |

Roblox'a **taşınan**: 3B asset'ler (FBX), palet ve doku, ses, tasarım belgeleri, tasarım verisi (JSON'a dışa aktarılırsa), level düzeni (referans olarak).
Taşınmayan: bütün kod ve oyun sistemleri. "Eş zamanlı Roblox çıkışı" ikinci bir mühendislik hattı demektir; kapsam kararı DECISIONS'tadır.

## 2. Unity tarafı kuralları (hepsi bugünden geçerli)
1. **Girdi:** yalnız Input System eylemleri (oyunun girdi sınıfı zaten böyle; adı PROJECT.md §3'te). Doğrudan cihaz okumasını oynanış kodunda yaygınlaştırma; cihaz farkları girdi katmanında kalır. Oynanış eylemleri yeniden atanabilir (`PlayerActions`, Ayarlar → Kontroller); istisna: bakış, ok tuşları ve menü tuşları. Dokunmatik ileride ayrı bir eylem haritasıdır.
2. **Platform kodu izole:** `#if UNITY_…` ya da Steamworks çağrıları yalnız `Panpoko.Platform` katmanında. Oynanış kodu platform bilmez; başarım, bulut kayıt ve overlay arayüz (`IPlatformServices` gibi) arkasından çağrılır.
3. **Kayıt:** PlayerPrefs değil, JSON + şema sürümü + platform depolama soyutlaması (Steam Cloud, konsol depolaması).
4. **Görünüm:** stil tek palet atlası, düz/yumuşak gölge ve az post-process ile kurulur. Stil, yalnız yüksek seviye bir efekte bağlı olmamalı. Toon shader'ın mobil uyumlu basit bir varyantı olmalı.
5. **Çözünürlük ve oran bağımsızlığı:** kamera ve UI 16:9 · 16:10 (Steam Deck) · 21:9 · 4:3 (iPad) · telefon oranları + çentikte doğru görünmeli (UI: `docs/pipeline/UI_RULES.md`).
6. **Metin:** oyun içi metinler bir metin tablosundan gelir (yerelleştirmeye hazır). UI metni TextMeshPro ile (`docs/pipeline/UI_RULES.md` §3).
7. **Kalite kademeleri:** URP ayar setleri (Düşük / Orta / Yüksek); Steam Deck ve mobil için ayrı varsayılan.
8. **Bütçeler en zayıf hedefe göre:** `PERF_RULES.md`.
9. **Build boyutu:** platforma göre doku sıkıştırma (PC: BC, mobil: ASTC), ses sıkıştırma.
10. **Kültür ve dil:** veri, anahtar ve kayıt kültürden bağımsız (CLAUDE.md §5, `.claude/rules/csharp.md`); oyun dili ilk açılışta sistem dili Türkçeyse Türkçe, değilse İngilizce, oyuncunun seçimi `settings.json`'da (bu oyunda PlayerPrefs `Language`), ayarlardan değişir (UI_RULES §3).

## 3. Steam Deck "Verified" şartları (Valve)
- Varsayılan kontrol düzeniyle **bütün içeriğe gamepad ile erişilir**; oyuncunun ayar değiştirmesi gerekmez.
- Ekrandaki tuş ikonları Deck ya da Xbox adlarıyla eşleşir; aktif değilken klavye/fare ikonu görünmez.
- Metin girişi gerekiyorsa ekran klavyesi açılır.
- Desteklenen çözünürlük: **1280×800** (tercih) ya da 1280×720.
- **En küçük yazı karakteri 1280×800'de 9 pikselden küçük olamaz**; Valve 12 px hedefler.
- Varsayılan ayarlarla oynanabilir kare hızı; "desteklenmiyor" uyarısı yok; başlatıcı varsa o da gamepad'le gezilir.
> Not: tasarım belgesi gamepad'i hedef saymıyorsa Deck hedeflenince bu değişir (CONTRACTS ve PROJECT.md §1'e bak).

## 4. Roblox'a uyumlu asset kuralları (Roblox kararı açıkken bile ucuz önlemler)
Roblox resmi şartları: mesh başına **≤ 20.000 üçgen** · bir mesh'te **tek materyal** ve tek UV seti · dokular pratikte **≤ 1024×1024** ·
geometri **su geçirmez** (açık delik ya da görünür arka yüz yok) · **sıfır kalınlıklı yüzey yok** · FBX desteklenir.
- Oyunun asset kuralları (`ART_RULES.md`: tek palet materyali, atlas boyutu, üçgen bütçesi) bu şartların içinde kalıyorsa zaten uyumludur; değilse burada not düş.
- **Tek fark:** tek taraflı düz düzlemler (branda, decal, poster). Roblox'a gidecek asset'te kalınlık verilir ya da Roblox varyantı yapılır. Bunu sidecar'a `roblox_ok: true/false` olarak yaz (`docs/pipeline/TOOLS_SPEC.md`).

## 5. Port öncesi kontrol listesi (yeni platforma geçmeden)
- [ ] Bütün girdiler eylem haritasından · [ ] platform kodu izole · [ ] kayıt soyut · [ ] metin tablosu + pseudo-locale testi · [ ] tr-TR kültüründe kayıt testi · [ ] UI oran testi geçti ·
[ ] bütçeler hedef cihazda ölçüldü · [ ] mağaza ve sertifikasyon şartları okundu.

Kaynaklar: Steamworks — Steam Deck Compatibility Review (partner.steamgames.com/doc/steamdeck/compat) ·
Roblox Creator Docs — Mesh specifications ve Texture specifications (create.roblox.com/docs/art/modeling/…), Ekim 2026'da okundu.
