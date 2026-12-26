# Yapım sözleşmesi: oyun testi turu

Kaynaklar: [Ada'nın sözleri](2026-12-25-oyun-testi-ada-sozleri.md) · [iş kartı](2026-12-25-oyun-testi.md) · `Docs/design/raporlar/2026-12-25-ekip/oy/PUSULA.md` (K1-K18 ve sorular) · `SAYIM.md` (sonuç) · `fikir/*.md` (ayrıntı ve ölçüler).
Ada (25 Aralık): tasarım kararlarında tam özgürlük verdi; aklımıza geleni deneyip koyuyoruz, Ada görüp seçiyor, sonra Oğuzhan üstünden geçiyor. Sıraç'a söz yazmak serbest.

## Kararlar (oylama + itirazlar)
1. **Duvar:** Ada'nın çiti, bölümle bozulur. En çok 300 px, düz çubuk; arada ve kenarda en az 110 px; kapı önünde 170 px boş. Kılıcı, mermiyi ve düşmanı durdurur. (Kapalı halka yalnız kırılabilen klasörlerle olabilir; onda da 110 px açıklık.)
2. **Kılıç duvarda durur ve kayar, el serbest.** Fark 24 px'i geçince elin yerinde küçük düz beyaz Windows oku. Yol tamamı sınanır. Dönüş ışınlanma değil, hızlı yürüyüş; **ne keser ne hasar alır** (9'a 2).
3. **Oyundaki pencere:** önce 0,5 sn boş kesikli çerçeve, altındaki düşmanları iter, iner, en önde ve opak. Duvar. Kesik = el pencere kenarını hızlı (≥8 birim/sn) geçer; yavaş bastırmak sayılmaz; iki kesik arası ≥0,15 sn. Üç kesik: başlıktan `_`, `□`, `X` düşer. Ödül baştan pencerede görünür: "+15 coin" ya da can ≤50 ise kalp "+15". Son kesik çizgisinden ikiye ayrılır (N8). Oda bitince duvarlığı biter: çerçevesi kesikliye döner, gölgesi gider, ilk kesikte öder. Kendi gitmez, kopyalanmaz. Oda başına 1/1/2/2. Kapıya 220 px'ten, imlece 270 px'ten yakın açılmaz. İmleç kapalı kalırsa en yakın boşluğa itilir.
4. **Hasar:** aynı karede ses + 0,07 sn duruş + kılıcın üstünde büyük "−10" + can çubuğunun yeşil bloklarından (blok 5 can) dökülenler + vuran şey 0,3 sn kırmızı çizgiyle. Kılıç 1 sn dokunulmazlıkta sabit kırmızı kenarlı; yanıp sönme en çok saniyede 2; beyaz kenar parlamaz. Müzik 0,25 sn kısılır. Kalkan tutunca "0" ve kalkan ikonu, orta yazı yok.
5. **Sayılar:** kesik hasarı beyaz, aynı düşmana 0,35 sn içinde toplanır; ölümde "+25" sarı ve coin çizimi; can yeşil "+15" ve kalp. Ekranda en çok 8 sayı; benim hasarım hep önde.
6. **Can:** kaynağı kalpli pencere (madde 3). Geri Dönüşüm 5 can, odada en çok 2. Alınca kılıcın altında çim açılır, bloklar çubuğa uçar. Kart reddi can vermez (7'ye 4).
7. **Atışlar:** baştaki büyüyen nesnenin kendisi uçar. X (sıradan), kaydırma oku (kapı), parola yıldızı (kilit), ünlemli üçgen (Hata patronu, mayın parçası), yuvarlak hata (büyük). Dost: yeşil onay. Çarpışma yarıçapı aynı. Atılmadan X kesilirse X sahibine düşer ve hasar verir (N5).
8. **Kamyon yok.** Son kesikten çim dalgası ~0,9 sn'de kapılara yürür, değdiği kapı açılır.
9. **Klasörler** odalarda kalır: 3 vuruş, vuruş sayısı görünür (kapak açılır), kırılınca kâğıt + "+5".
10. **Kurulum çubuğu:** solda "Kes: +40", dolunca ne olacağı sağda. Kesersen +40; düşman biterse donar, "Yarıda kaldı: +20"; dolarsa para yok, "Kuruldu." Sonuç yazısı 2,5 sn kalır.
11. **Kart:** güç penceresi; 0,5 sn sonra alttan X'siz mor LANET penceresi açılıp altına yapışır, güç cümlesini hiç örtmez. Her birinde büyük resim + en çok 5 kelime. Lanet resmi odada karşına çıkacak şey. Seçince mor pencere kopar ve alt çubuğa uçar. Tam kural duraklatmada. Metin: metin.md tablosu ("İmlecinin izi de keser"; çift atılış "bir avcı").
12. **Lanet ilk çalıştığı yerde** adını mor yazar (2 sn, kart başına koşuda bir kez).
13. **Alt çubuk 72 px**, her parçanın adı var, adlar ≥20 px referans ama önce 24 denenir. Virüs yüzdesi yok. Hedef başlığı (anahtar/bekçi) kalır; altında yalnız "3 düşman kaldı"; öğretici cümle yalnız ilk odada.
14. **Yazı:** gövde DejaVu Condensed Regular, başlık Bold; Bold font üstüne `<b>` ya da FontStyles.Bold yok; boldSpacing 0. Lacivert gövde yazısı ve yuvarlak lila kutular gider. Ölçek: başlık 32, ana cümle 40, gövde 28, yardımcı 26.
15. **Hansette:** oyuncununkiyle aynı boy (~48x68 px) sıradan ok, içi yeşil karpuz çizgili; işine göre kum saati / artı / dört yönlü ok / yasak. Fare gibi hareket (hızlı atılış, %6 aşma, 120 ms duraksama, tık), yay gibi değil. Etiket yok; sarı XP ipucu (#FFFFE1, 1 px siyah, 22-26 px düz yazı) iş yaparken işi yazar: "Taşınıyor: IMG_0022.jpg". Kutu çizme kalır.
16. **Söz:** davranış önce, sonra en çok bir söz. Dövüşte oda başına en çok 1, ≤28 karakter, iki söz arası ≥25 sn; uzun sözler masaüstünde. `nag.*` yok.
17. **Açılış:** eski Mindows (4 sn, tıkla geçilir, uygulama başına bir kez). Son geçişte üçüncü kutu mor; logo kararır, kutu yerinde kalır; temiz masaüstü; yalnız Sıraç'ın penceresi açılır (fotoğraf onun içinde); kutu üç sıçrayışta fotoğrafa gidip kilit olur. İlk pop-up oyuncu bir şey açıp kapattıktan ya da ilk koşudan sonra.
18. **Masaüstü pencereleri** yalnız düğmeyle kapanır, kendi gitmez, yazısı değişmez. Aynı anda 3/4/5/6, toplam 8/10/12/14. Zincirin sonraki adımı sınıra takılmaz, yığın tek pencere sayılır ve kendi gitmez. Son pencereden sonra 2 sn sessizlik.
19. **Masaüstü bozulması:** ulaşılan en ileri bölüme göre, 108 px karelerle, Ada'nın `ds_` görselleri; dönüşte önce eski hâl, sonra 1,4 sn'de kareler çevrilir. Zaferden sonra temiz, yalnız Hansette'nin simgesi kalır.
20. **Kutu:** son kapatılan 5 pencere, çift tıkla geri açılır. Hiç yoksa metin.md'deki komik dosyalardan ikisi.
21. **Malzeme:** `Wear` shader + maske; gren kafalarla yan yana ölçülüp eşitlenir (ad.md itirazı: ilk deneme 2-4 kat fazlaydı). Kırmızı, coin, imleç, yazı ve beyaz kenar temiz.
22. **Gölge (Ada görmek istiyor):** fotoğrafta omzun arkasında gölge, ayrı katman. 2. bölümden sonra omuz boş, gölge Sıraç'ın avatarının arkasında.
23. **Ölüm penceresi** neyin bitirdiğini yazar (N1), kişi adı değil, düşman türü.
24. **4. bölüm:** Ada'nın `sv4_pixelated_enemy_export` kafaları dövüşte kullanılır.
25. **Patron sahneleri:** Patron1-4; can 500, hasar 45, Geri Al + Birleştir; 1/2/3 evre, R baştan, G normal güç; kayıt yok; yayın sürümüne girmez.

## Dosya sahipliği (başkasının dosyasına yazma; ihtiyacın varsa raporunda iste)
| Hat | Dosyalar |
|---|---|
| **A Duvar, pencere, kılıç** | RoomLayout, ArenaAds, WallAnswer, CursorManager, VirusTuning (yalnız kendi başlığın) |
| **B Atış, olay, his** | Bullets, RangedEnemyManager, MeleeEnemyManager, PatternEnemy, BossEnemy, BossActs, BaseEnemyManager, EnemyVisual, EnemyWear, Fx, GameFeel, VirusDirector, RunPowers, Sfx, SoundBank, CleanTruck, Room, Door, DungeonController, RoomDecay |
| **C Kart, alt çubuk, yazı** | PermissionPanel, RunHud, IngameUIManager, RunWindow, RunProgress, UiKit, ShopWindow, RoomMap |
| **D Masaüstü** | RecoveryDesktop, PopupStorm, DesktopHand, DesktopCritters, DesktopTraces, DesktopSwarm, EndDesktop, EndActs, Portal, İntroController, LauncherDemo |
| **E Çizim** | yeni PNG'ler (`Assets/Sprites/Virus/Yeni/`), `Wear` shader |
| **F Metin** | `scratchpad/ekip/metin.tsv` (tabloya ana oturum alır) |
| **Ana oturum** | Unity (yalnız o), sahne, prefab, font, ScriptableObject, TextTable, testler, patron sahneleri |

## Ortak API (sahibi yazar, öbürleri böyle çağırır)
- B: `internal enum NumberKind { Hit, Coin, Heal, Hurt, Shield, Curse }` · `GameFeel.Instance.Number(Vector2 at, string text, NumberKind kind, object owner = null)`; aynı owner'ın Hit'leri toplanır (text sayı ise).
- B: `GameFeel.Instance.Curse(RunProgress.Permission card, Vector2 at)`; koşuda ilk kez ise adını yazar, sonra yalnız 0,5 sn simge.
- B: `enum Sound` sonuna `Message, Curse, Hurt`.
- A: `CursorManager.TakeDamage(int damage, string by = null, Transform source = null)`; `by` metin anahtarıdır (`by.hunter`, `by.bullet`, `by.mine`, `by.wall`, `by.boss1..4`, `by.floor`). A ölünce `RunProgress.KilledBy = by` yazar.
- C: `internal static string RunProgress.KilledBy`.
- C: `internal static int RunProgress.Deepest` (0-3, ulaşılan en ileri bölüm, kalıcı; zaferden sonra D sıfır gibi gösterir).
- C: `IngameUIManager.Instance.Spill(int amount)` (çubuktan blok düşer) · `IngameUIManager.Instance.Refill(Vector2 world, int amount)` (yeşil bloklar dünyadan çubuğa uçar).
- A: `RoomLayout.SwordPath(Vector2 from, Vector2 to, float radius, out bool blocked)` · `ArenaAds.BlocksBullet(Vector2 at, float radius)`; B'nin Bullets'ı `RoomLayout.Solid` ve bunu sorar.
- B: `DungeonController`/`Room` oda bitince `ArenaAds.RoomDone()` çağırır (A yazar), kapanmasını istemez.
- C: `UiKit.Tip(Transform parent, TMP_FontAsset font, string text)` sarı XP ipucu; D ve B kullanır (B dünyada kendi benzerini kurar).
- Sprite'lar `VirusArt.Get("ad")` ile; yoksa null gelir, kod null'a dayanıklı olmalı.

## Sprite adları (E üretir)
`shot_x, shot_arrow, shot_star, shot_warn, shot_error, shot_ok` (48-64 px ekran, her biri kenarı içinde) · `cursor_rim` (oyuncu imleci için ince çift kenar, cursor ile aynı tuval) · `cursor_plain` (düz beyaz ok) · `hans_arrow, hans_wait, hans_cross, hans_move, hans_no` · `heart` (Ada'nın kalp.png kopyası) · `hp_block` · `ad_frame_dash` · `wall_hedge_h, wall_hedge_v` (Ada'nın çitinden, 9 dilim) · `folder_1, folder_2` (vurulmuş hâller) · `curse_copy, curse_quarantine, curse_shield, curse_fork, curse_drag, curse_clipboard, curse_defrag, curse_autosave, curse_track, curse_recycle, curse_zip` · `photo_shadow_1, photo_shadow_2` (IMG_0022 ile aynı tuval, saydam) · `wear_mask_1..4`.

## Kurallar
C# 9 (Unity 6000.3), mevcut kod tarzı (kısa, yorum az, İngilizce). Metin koda gömülmez: `Localization` anahtarı, yeni anahtarları raporunda ve metin hattına yaz. Update'te bellek ayırma yok. Animasyonlar Spring ya da eğri. Hareket azaltma `Juice.Motion`. Sayılar tuning sınıfında. Git yazma yok, silme yok (dosya kaldırılacaksa ana oturuma söyle). Unity'ye bağlanma.
