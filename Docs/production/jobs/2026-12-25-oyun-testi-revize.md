# Revize sözleşmesi: oyun içi inceleme turu (25 Aralık 2026)
Kaynak: ekibin oyun içi görüntü yanıtları (11 rol). Bu dosya tek kaynaktır; çelişkiler burada karara bağlandı. Yanıtlarda olup burada olmayan şey bu tur yapılmaz.
Ortak kural: ayar sayıları tuning dosyasında; oyuncu metni yalnız TextTable'da (yeni metin gerekiyorsa `Docs` değil, bana anahtar+TR+EN dönün); hareket azaltma ayarı (Juice.Motion) korunur; Update'te bellek ayırma yok; Unity'ye dokunma, sahne/prefab/meta düzenleme yok, git yazma yok. Yalnız kendi dosyalarına yaz.

## A · Pencereler ve duvarlar (ArenaAds.cs, RoomLayout, CursorManager, LevelAudio)
1. Kesilen pencerenin iki yarısı da pencerenin son görüntüsünü taşır: başlık çubuğu, resim, zemin, yazı. Beyaz kâğıt kalmaz. Yarıların dış kenarında siyah mürekkep çizgi.
2. Üç kesik üç ayrı an: 1) 6 px yarık, 3° yatma; 2) 14 px yarık, üst yarı 12 px kayar, 7°; 3) 0,07 sn duruş, sonra ayrılma. Kesik çizgisi elin gerçek geçiş yönünde. Düşen düğmeler 1,5 kat büyür, 160 px sıçrar.
3. Pencere çitten ya en az 260 px (dünya biriminde karşılığı) uzakta ya da bitişik açılır; arada dar koridor kalmaz.
4. Ödül sayısı parçaların 90 px üstünde doğar.
5. Reklam yazıları: küçük üst yazı kalkar, "Önce/Sonra" etiketleri en az 22 px. Yuvarlak pencerenin alt köşelerinde taşan beyaz uçlar ve köşeli gölge düzelir.
6. Kılıç, düşmanın ve pencerenin üstünde çizilir.

## B · Dövüş (FightNumbers, Bullets, BossEnemy, BossActs, PatternEnemy, EnemyVisual, EnemyWear, GameFeel, VirusDirector, BaseEnemyManager, MeleeEnemyManager, FightNumbers.Tuning, VirusTuning.cs/.asset)
1. Alınan hasar: beyaz rakam, 6 px #C4122F kontur, dışında 2 px siyah; kılıcın 70 px üstünde çıkar, 0,6 sn kılıcı izler, en önde çizilir. 120 px çevresine başka sayı girmez.
2. Aynı türden ödül (coin, can) 0,35 sn ve 200 px içinde tek sayıda toplanır. Sayılar arasında en az 40 px. Can sayısı coinin 60 px üstünde.
3. Darbe dozu: `PlayCursorHit` bozulması (.6, .26) → (.16, .12). Kırmızı kenar opaklığı 1 → 0,5, süre 0,4 → 0,25.
4. Vuran yakın dövüş düşmanı 0,12 sn'de geri seker, 0,6 sn bekler (köşede üst üste vurma biter).
5. Katman sırası: zemin < ganimet < düşman < efekt < düşman mermisi < kılıç < hasar sayısı. Kırmızı X dönmez, en çok ±8° sallanır.
6. Patron halkası ve sarmalı gövde merkezinden değil 150 px yarıçaptan başlar; mermiler önce küçük ve soluk dizilir, 0,5 sn'de büyür. Dönen uyarı karesi KALIR (video yönetmeni: göz oraya gidiyor) ama patronun arkasına alınır.
7. Gölge'nin ve başka atılışların uyarısı düz kırmızı dikdörtgen olmaz: patronun altında, gövde eninde, 4 px siyah konturlu kesikli kırmızı yol; ucunda patronun kırmızı çizgili boş silueti; en az 0,5 sn.
8. Hata'nın ikinci biçimi birinciden ayrılsın: pencere aralığı 1,6 kat, üçgen 1,35 kat ve 18° yatık, kafa pencerelerin arasına yarı gömülü. Gölge'nin beyaz dış çizgisi 8 px, gövde zeminden koyu.
9. 4. seviye: mavi ekran açıkken yanan zemin kapanır; sıradan odada ekranda en çok 12 düşman mermisi (patron hariç); sınırda ölen 6 yerine 3 saçar. Kanat ve kilit, 2D sanatçının vereceği `<ad>_px` çizimlerini kullanır (yoksa eskisi), greni 0.
10. Hansette ipucu: mermiye 60 px'ten, sayıya ve imlece 80 px'ten yakınken açılmaz.
11. Geri yükleme noktası: düşmanlar 350 px itilir, 2 sn hasar yok, kılıcın üstünde yeşil "+25".
12. Hansette kart izi `CardCopyLife` 1,6 → 0,8.
13. Lanet çalışınca `RunHud`'a haber (C'nin `RunHud.CurseHit(permission)` yöntemi; yoksa ekleyeceği imza budur).

## C · Arayüz (PermissionPanel, RunHud, RunWindow, IngameUIManager, UiKit, RunProgress, ShopWindow)
1. Kart penceresi: kartlar 16 px aşağı, seçili kart yukarı kaymaz (turuncu kenar yeter), güç cümlelerinin ilk satırı üç kartta aynı yükseklikte ve en çok iki satır, lanet resmi 150 px, mor pencerenin iç kenarındaki yeşil/beyaz çizgi temiz.
2. Ölüm penceresi: kart yoksa "0 kart" satırı yok, "2. seviyedeki yerin" başlığın 24 px altında. Kart varsa 56 px resimler 0,15 sn arayla mor kutuya düşer, 4'ten fazlası "+N".
3. "Yeniden dene": ekrandaki donmuş kılıç kopyaları alttan üste 0,045 sn arayla silinir, en çok 0,3 sn.
4. `RunHud.CurseHit(permission)`: alt çubuktaki kart simgesi 10 px zıplar, altındaki mor şerit 0,3 sn beyaz.
5. Son seviyenin sonuç başlığı fotoğraf çerçeveye düşünce değişir (metin anahtarı yazardan gelir: `result.photoBack`).

## D · Masaüstü ve final (RecoveryDesktop, EndActs, EndDesktop, PopupStorm, DesktopHand, DesktopSwarm, DesktopTraces, Portal, DesktopCritters)
1. Sonuç: Hansette resmini SOLA, pencerenin dışına çeker, sayıların üstünden geçmez; sayılar bittikten 1,5 sn sonra.
2. Final sırayla açılır: 0 sn temiz masaüstü, ortada düz fotoğraf (560 px), gölge hâlâ omuzda (`photo_shadow_2`) · 1,2 sn gölge 6 sert adımda yürür ve fotoğrafın kenarından çıkar (0,7 sn), omuz artık boş · 2 sn fotoğraf soldaki yerine · 2,6 sn geçit 0,4 sn'de açılır (%75 boy) · 3,2 sn Hansette geçidin dibinden 40 px'ten 320 px'e 4 sert adımda çıkar · 4,5 sn mesaj penceresi (geçide binmez) · 6 sn "Yeniden başlat" · 6,5 sn Sıraç'tan tek satır: `sirac.end`. Tıklama hepsini tamamlar. Geçidin ortasındaki eğik beyaz şerit kalkar.
3. Final yaşar: bulutlar 12 px/sn akar; Ettesnah penceresi 9 sn'de bir 40 px sürüklenip 5 kopya izi bırakır (3 sn'de silinir); üç kılıç 15 sn'de bir fotoğrafın altına girip eğik pencereyi düzeltir, gidince yine kayar. Simge taşıma ilk üçten sonra 12 sn'de bir.
4. Omzun arkasındaki fotoğraf boşluğu finalde KORUNUR.
5. Gölge, Sıraç penceresi her kapanıp açıldığında 6 px omza yaklaşır, en çok 5 kez; göz önünde kıpırdamaz. Karar 22 geçerli: 2. seviye geçilince omuz boş.
6. Yenilgi duvar kâğıdı: Ada'nın `ds_` resmi ekrana bir kez, temiz duvar kâğıdıyla aynı ölçekte; tepe ve gökyüzü tanınır, simge yazıları okunur. "Duvarkağıdı.PNG BULUNAMADI!" karosu x 895–1355, y 770–1010 arasına, hiçbir pencerenin altında kalmadan, en son açılır (0,3 sn geç).
7. Sıraç penceresi: sohbet kutusunun sol kenarı 25 px sağa; iki cevap düğmesi 24 px yazı, 150 ve 230 px geniş, ara 8; onay satırının bej şeridi kalkar; gövde yazısı #111111. "Messenger" simge yazısı ötekilerle aynı biçimde.

8. İlk açılış (temiz kayıt): Sıraç'ın sorusu cevaplanana ya da bir pencere açılıp kapanana kadar pop-up, bildirim, salyangoz ve solucan çıkmaz.
9. Hansette patronken yeşil oku gizli (DesktopHand değil, dövüşteki ok B'nindir: B hattı patron 4'te oku gizler ve girişte siluetten dönüşümü yapar; 0,8 sn, `photo_shadow_2`).

## E · Çizim (2D sanatçı)
Çit konturları (1. ve 4. seviye), gölgeler, `curse_copy`, 4. seviye `_px` kanat ve kilitler.

## Metin (yazar; tabloya ben alırım, hatlar yalnız anahtarı kullanır)
Yeni anahtarlar: `gameover.noCards` (C2: kart yoksa sayı yerine bu cümle), `result.photoBack` (C5), `sirac.end` (D2). `gameover.earned` 0 ise satır gizli. Resminde yazı olan reklamda alttaki `pop.*` satırı gizli; `pop.6` yalnız ad resmi "Önce/Sonra" olan reklamda çıkar (A5).
C6: Ölüm penceresinde "Seni bitiren: Avcı" yanında o düşmanın resmi, 64 px (B, `RunProgress.KilledBy` değerini zaten veriyor; resim C'nin işi).

## Durum (25 Aralık 2026, kullanım limiti doldu)
- ✅ Yazıldı, Unity'de DERLENMEDİ ve OYNANMADI: A (ArenaAds, RoomLayout, Slice.shader), C (PermissionPanel, RunWindow, RunHud, RunProgress), D (masaüstü ve final).
- ⏳ Rapor gelmedi: B (dövüş), E gölge (photo_shadow_1/2 ikinci deneme, photo_shadow_walk). E'nin çitleri, curse_copy ve _px parçaları hazır.
- Sıradaki: 1) B ve E raporu. 2) Unity'de `refresh`, derleme, virüs çizimlerini yeniden kur (Tour `rebuild`). 3) `2026-12-25-revize-metin.tsv` dosyasını TextImport.Run ile al (16 metin). 4) VirusTuning.asset: `CardCopyLife` 0.8 ve B'nin listesi. 5) B'nin FightNumbers'ı A'nın ödül sayısını 0,4 birim fazladan kaldırıyor, silinecek. 6) Yeniden çek, art director + concept + UI + feel onayı al. 7) İş kartı, log, BOARD, KNOWN_ISSUES.
- Test: önce Tour `call SaveKeeper.Keep`, sonunda `call SaveKeeper.Restore`.
- ✅ E bitti: photo_shadow_1/2 yeniden (kenar #6B4A2E, 2'de gözler), photo_shadow_walk.png (700x700, saydam). Oyunda denenmedi. Kod notu: yürüyen siluet 260 px sağa, 170 px aşağı kaydırılır; gölge 2 boyu için 1,17 kat; fotoğraf alanı kırpılmalı; Sıraç'ın kolunun arkasında kalması için gerekirse 2D sanatçıdan photo_shadow_mask.png istenir. Pano: scratchpad/geri/cizim3.png.
- ✅ B yazıldı (derlenmedi, oynanmadı). Artık bütün hatlar bitti, sıradaki adım derleme.
  - Asset: `Fight.ShotRock=8`, `Events.CardCopyLife=0.8`.
  - Bağlanacak: IngameUIManager:348 kırmızı kenar `left*left*.5f`, `damageTime` .25 (dört sahnede .4 kayıtlı, Unity üzerinden) · RunPowers:115 geri dönüşüm simgesi `sortingLayerName="MidgroundUp"; sortingOrder=-14` · katil yüzü: CursorManager'da `RunProgress.KilledBy = by;` yanına `KilledFace = BaseEnemyManager.Striker?.Face; KilledHead = BaseEnemyManager.Striker?.Head ?? -1;` (iki alan RunProgress'e eklenir, RunWindow.Lose bunları okur).
  - Farklı yapılan: 4. seviyede yanan zemin varsa mavi ekran yerine Kırpma açılır · geri yükleme sayısı gerçek değeri yazar (+30).
  - Gözle bakılacak: patron silueti ve Gölge konturu (SpriteMask), Hata'nın ikinci biçimi, Hansette girişindeki siluet dönüşümü, `_px` parçaları.
