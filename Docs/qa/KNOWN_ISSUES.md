# KNOWN_ISSUES — bilinen sorunlar

qa-tester ve diğer yardımcıların bulduğu, henüz düzeltilmemiş sorunlar. Düzelen satır silinmez, **Çözüldü** olarak işaretlenir.
Ayrıntılı raporlar: `docs/qa/reports/` (qa, asset, perf).

| No | Önem | Sorun (tek cümle) | Yeniden üretme | İlgili | Durum |
|----|------|-------------------|----------------|--------|-------|
| 1 | Yüksek | L4 patron girişinden sonra ekran gri kalabiliyordu. | Yavaş kare hızında L4 bekçi odasına gir | `BossActs.cs` Drag | Çözüldü (2026-12-25) |
| 2 | Yüksek | Bölümden masaüstüne dönünce Hansette'nin eli görünmüyordu. | Kaybet, masaüstüne dön | `DesktopHand.cs` Update | Çözüldü (2026-12-25) |
| 3 | Düşük | Yara almamış bir düşman öldürünce kayıp fotoğrafında kafa çıkmıyordu. | Düşmana vurmadan öl | `EnemyVisual.cs` Head | Çözüldü (2026-12-25) |
| 4 | Düşük | L2 gölgesi, oyuncu durmadan keserken hareketi taklit etmiyordu. | L2 patronunu durmadan kes | `BossEnemy.cs` | Çözüldü (2026-12-25) |
| 5 | Orta | WebGL derlemesi ve performansı denenmedi; bu bilgisayarda Unity Web modülü yok. | — | `ReleaseBuild.cs` | Açık |
| 6 | Orta | Zorluk, tempo ve ses dengesi gerçek bir oyuncuyla denenmedi; testleri bot oynadı. | — | — | Açık |
| 7 | Düşük | L4'te bir düşman kafası piksel kenarlı duruyor. Sanatçının kendi dosyası olduğu için dokunulmadı. | L4'e gir | `sv4_pixelated_enemy_export.png` | Açık, Ada'nın kararı |
| 8 | Orta | 16:9 dışındaki ekranlarda odanın yanında eski karelerden kırmızı şeritler kalıyordu. | 21:9 ekranda L2 oyna | `GameFeel.cs` | Çözüldü (2026-12-25); 21:9'da görüldü, 4:3 yeniden çekilmedi |
| 9 | Düşük | 21:9 ekranda masaüstü çalısı solda dik kesiliyordu. | 21:9 ekranda 2. seviye masaüstü | `DesktopSwarm.cs` | Çözüldü (2026-12-25) |
| 10 | Yüksek | Bu bilgisayarda yayınlanacak 64-bit Windows sürümü derlenemiyor: Unity 6000.3.27f2 kurulumunda 64-bit oynatıcı dosyaları eksik. | **Cursed Cursor > Build for Windows** | `win64_player_nondevelopment_mono` | Açık; Unity Hub'dan 6000.3.27f2 yeniden kurulmalı |
| 11 | Yüksek | Görüntü alma aracı projenin vSync ayarını kapalı bırakıyordu; oyun öyle derlenecekti. | Eski `Filmstrip.Record` | `Filmstrip.cs` | Çözüldü (2026-12-26) |
| 12 | Orta | Can çubuğunun boş kısmı beyazdı, az önce kaybedilen can görünmüyordu. | Hasar al | `IngameUIManager.cs` | Çözüldü (2026-12-26) |
| 13 | Düşük | İlk kart Geri Al olunca altta "Henüz kartın yok" kalıyordu. | Tek kart olarak Geri Al'ı seç | `RunHud.cs` | Çözüldü (2026-12-26); koddan bakıldı, oyunda yeniden çekilmedi |
| 14 | Orta | Kare hızı hiç ölçülmedi. Geniş ekranda odanın yanlarını ikinci bir kamera çiziyor. | 21:9 ekranda oyna | [devir listesi](../production/jobs/2026-12-26-devir-hidayet.md) | Açık, Hidayet |
| 15 | Düşük | Uyarı çizgisi doğduğu ilk karede beyaz kare olarak görünüyordu. | Uyarı çizgisi çeken herhangi bir düşman ya da olay | `Fx.cs`, `Line` | Çözüldü (2026-12-26) |
| 16 | Orta | 2–4. bölümde mermi, efekt ve Hansette'in pencereleri kafalardaki noise'u ve solukluğu taşımıyordu; iki ayrı sahneden gibi duruyordu. | 2. bölümde dövüş | `Grain.cs`, `Wear.shader` | Çözüldü (2026-12-26); 2D sanat ölçtü, onayladı |
| 17 | Yüksek | Ada'nın bilgisayarında Unity'nin **Web Build Support** modülü yok; itch.io için WebGL sürümü derlenemiyor ve tarayıcıda denenmedi. | **Cursed Cursor > Build for Web** | `ReleaseBuild.cs` | Açık; Unity Hub → **Installs** → 6000.3.27f2 → **Add modules** → **Web Build Support** |
| 18 | Düşük | Görev çubuğundaki saat mavi zeminde koyu kalıyordu; saat betiği rengi geri alıyordu. | Final masaüstü | `TimeController.cs`, `RecoveryDesktop.cs` | Çözüldü (2026-12-26) |
| 19 | Düşük | Hasar anındaki bozulma düz kareler çiziyor, bazen bir yüzün üstüne biniyordu. | 4. bölümde hasar al | `ScreenRot.shader` | Çözüldü (2026-12-26) |
