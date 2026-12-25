# BOARD — sıra ve sahiplenme (takvim yok, bağımlılık sırası var)

Ayrıntılı listeler: mekanikler `docs/production/feature_manifest.csv` · asset'ler `asset_manifest.csv` (asset modülüyle) · çok parçalı büyük işlerin adım adım planı `docs/production/jobs/` (iş kartları, `/director`).
`producer` sıradaki işi bu dosyaya, manifest'lere ve açık iş kartlarına göre seçer. Bir faz kapısı (⛔) açılmadan sonraki fazın işine başlanmaz.
<!-- Şablon notu: seçilmeyen modüllerin fazlarını sil; mevcut kod yoksa A0 ve A1'i sil. -->

## Şu an kim neyi tutuyor
> Her kişi **yalnızca kendi bölümünü** düzenler. `Üzerinde:` satırı **kilittir**: yazan kişi bitirip boşaltana kadar o iş, sistem ya da sahne başkasına verilmez.

### <Ad>
- Üzerinde: —
- Sahne sahipliği: Sandbox_<Ad>

---

## Fazlar

**K0 — Kurulum** (her kişi, bir kez) ⛔ `/setup-check` yeşil olmadan iş alınmaz
- [ ] <Ad> · [ ] <Ad> — `core.hooksPath`, `CLAUDE.local.md`, Unity bağlantısı, sandbox sahnesi.

**K1 — Temeller: sonradan pahalı olanlar** — liste ve durum `docs/production/READINESS.md`
- [ ] İnsan kararları: Unity kimliği · LFS · ad ve marka · IP devri · lisans kaydı · çok oyunculu · sürüm politikası
- [ ] Kaynak dosyalar için 3-2-1 yedek · periyodik ayna klon
- [ ] Kod temelleri: yerelleştirme altyapısı · girdi yeniden atama ve ikonlar · kayıt standardı · asmdef + 4 duman testi · kültür kuralları

**A0 — Mevcut kodun denetimi** (yalnız mevcut kod varsa) ⛔ AUDIT okunup ARCHITECTURE ve CONTRACTS "TASLAK"tan çıkmadan gameplay kodu değişmez
- [ ] `/audit` → `docs/engineering/AUDIT.md` (kim müsaitse; başlayan `Üzerinde: A0 audit` yazar, her oturumdan sonra push, başka bilgisayar kaldığı yerden devam eder) · [ ] KEEP/MODIFY/ADD/REMOVE kararları · [ ] sahne stratejisi kararı

**A1 — Temizlik** (yalnız mevcut kod varsa) ⛔ A0 kararlarından sonra
- [ ] producer AUDIT'ten ve K1'in kod temellerinden sıralı plan çıkarır → iş kartı `docs/production/jobs/J-<tarih>-temizlik.md` (`/director` biçimi; her madde tek oturumluk, temeller başta).

**A — Asset hattı altyapısı** (asset modülü) ⛔ ilk asset uçtan uca çalışmadan B'ye geçme
- [ ] Ölçüler (`metrics.json`) gerçek ölçümle · [ ] palet atlası + tek materyal · [ ] Blender modülü · [ ] Unity import hattı · [ ] ilk asset uçtan uca

**B — Stil çapası** (asset modülü) ⛔ bitmeden toplu asset üretimi yok
- [ ] <5 altın asset> + stil kartı — art-director GEÇTİ.

**G — Gameplay çekirdeği** (feature_manifest sırasıyla; boyu DoD'ye göre: L `/mechanic`, M hızlı yol)
- ⛔ L mekanik: ticket onayı → sandbox → test → qa-tester → `/polish-pass` → insan oyun testi. M mekanik: mini ticket → sandbox → test (dokunduğu kesişim varsa qa-tester, his değiştiyse `/polish-pass`) → insan oyun testi.

**C — Seviye** (blockout modülü) ⛔ sahne stratejisi kapanmadan bölge sahnesi kurulmaz; blockout taslağı sandbox'ta yapılabilir
- [ ] Sahne yapısı · [ ] graybox · [ ] bulmacalar `/puzzle`

**P — Polish** (G ve C ile iç içe, sürekli)
- [ ] Çekirdek etkileşimler `/polish-pass` · [ ] kamera tepkileri · [ ] komik başarısızlık anları

**UI** (paralel)
- [ ] Menü ve ipuçları UI_RULES'a göre (yerelleştirmeye hazır) · [ ] <ekranlar>

**E — Asset üretim partileri** (asset modülü) ⛔ B açık olmalı

**R — Yayın hazırlığı**
- [ ] `/perf-check` bütçeleri yeşil · [ ] platform kontrol listeleri · [ ] lisans ve AI beyanı · [ ] build + oyun testi

---

## Biten işler (kısa; ayrıntı kişisel günlüklerde)
- (buraya "✓ <ID> <durum>" satırları eklenir)
