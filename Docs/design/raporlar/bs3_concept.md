# bs3 · Konsept: fotoğrafın içine, Hansette'nin eli, ölüm izleri

Bunu kim kullanacak: koordinatör uygular, sanat skilleri oyundaki hâlini onaylar.
Ölçüler 1920x1080, sol üst köşe (0,0). Süreler ölçeklenmemiş zaman (unscaled).
Ortak fikir: **masaüstü bir fotoğraf albümü.** Oyuna bir baskıdan girersin, ölünce kendin bir baskı olursun, baskılar birikir.

| Görsel | İçerik |
|---|---|
| bs3_concept_1_giris.png | masaüstünden arenaya, 6 kare |
| bs3_concept_2_donus.png | ölümden masaüstüne, 6 kare |
| bs3_concept_3_el.png | Hansette'nin eli, 5 kare + kural |
| bs3_concept_4_izler.png | ölüm 0, 1, 4, 7, aynı kafa 3 kez, 10 |
| bs3_concept_5_tamboy.png | ölüm 7, tam boy 1920x1080 |

## Elenen fikirler
- Bar fotoğrafına zum yapıp çimene karartmayla geçmek: fotoğraf bar, arena çimen; kesinti görünür (taslaktaki sorun).
- Demo resmine zum yapmak: "Fotoğrafın bende" vaadini boşa çıkarır.
- Öldüren kafanın mağaza ya da başlatıcı penceresine oturması: düğmelerle yarışır.
- Duvar kâğıdı köşesinin yırtılıp zemini göstermesi: yeni maske ister; çit aynı şeyi zaten söylüyor.
- Sayıyla ölüm sayacı: okunur ama iz değil, istatistik olur.
- Elin başlatıcıyı sağa çekmesi (taslak +150 px): mağaza 34 px ötede, üstüne biner.
- Son odanın ekran görüntüsünü saklamak: kayıt şişer; baskı zemin + kafa çiziminden kurulur.
- Her ölümde kafa izi (şimdiki hâl): sürpriz eskir ve baskıların önünü kapatır; ender kutlamaya çekildi.

## 1A · Giriş
| Süre (sn) | Ne olur | Ölçü |
|---|---|---|
| 0,00–0,16 | Baskı pencereden kalkar, düğme basılı kalır | merkez (505,325), 314 → 352 px, −18 px, 4° |
| 0,16–0,60 | Pencereler baskıya çekilir, yakın olan önce | ölçek 1 → 0,1; ara 0,05 sn; simge, iz ve görev çubuğu kalır |
| 0,60–0,74 | Baskı büyürken yana döner | 352 → 560 px, genişlik 1 → 0, hızlanarak |
| 0,74–0,88 | Arka yüz: gidilecek bölümün zemini | 560 → 860 px, genişlik 0 → 1, yavaşlayarak |
| 0,88–1,00 | Zemin ekranı doldurur, sahne burada beklenir | 1920x1080, beyaz kenar 76 px |
| 1,00–1,30 | Çitler kenardan girer, beyaz kenar dışarı çıkar | çit 0,2 sn; kenar 76 → 0 px |

- Fotoğrafa dokunulmaz: yalnız konum, ölçek ve yatay ölçek (dönüş) değişir.
- Zemin dokusu arenayla aynı ölçekte olmalı; değilse 5 → 6 arasında sıçrama görünür. En kritik teknik nokta.
- Tek tıklama 0,15 sn'den sonra atlar. Oturumdaki ikinci giriş yalnız 3–6: 0,45 sn. Sakin mod: 0,2 sn solma.

## 1B · Ölümden dönüş
Tetik: oyun bitti ekranındaki Masaüstü düğmesi. "Tekrar gir" bu yolu kullanmaz, hemen başlar.

| Süre (sn) | Ne olur | Ölçü |
|---|---|---|
| 0,00–0,14 | Beyaz kenar dört yandan kapanır | 0 → 76 px |
| 0,14–0,36 | Baskı küçülür; öldüren kafa ayrı katman, daha yavaş küçülür | 1080 → 330 px kare, −6° → 9° |
| 0,36–0,55 | Pencereler yayla açılır, baskı önlerinden düşer | ölçek 0,85 → 1; düğmenin üstünden geçmez |
| 0,55–0,75 | Sıradaki yuvaya düşer: ezil, sek, otur | 150x176 px, ez 0,92, sekme 5 px |
| 0,75–1,20 | Görev çubuğundan o kafa yükselir, Hansette konuşur | aşağıdaki İz 2 |

- Düğme 0,55'te, yani pencere yerine oturduğunda basılabilir. Tıklama kalanını son hâline atlatır.
- Son kare yalnız uçuşta kullanılır, saklanmaz. Yakalanamazsa zemin dokusu yeter.

## 2 · El
| Süre (sn) | Ne olur | Ölçü |
|---|---|---|
| 4,0 | El sağdan gelir | 240x240 px (taslakta 150) |
| 4,8 | Başlığı tutar, 0,25 sn bekler | tutuş (980,106): × düğmesinin 163 px solu, oyna düğmesinin 440 px üstü |
| 5,1–5,9 | İki çekiş, arada nefes | aşağı 34, sonra 80 px; sağa en çok 18 px; eğim en çok 2° |
| 5,9–6,3 | Titrer: "Ağırmış bu." | en uzak an +18, +80 |
| 6,3–6,6 | Bırakır; pencere yayla ilk yerine döner | taşma 3 px, net yer değişimi 0 |

Kurallar:
1. İmleç pencerenin 120 px yakınındaysa hiç tutmaz; yaklaşırsa bırakır ve pencere **o anki yerinde donar**. İmleç uzaklaşınca döner. Düğme imlecin altından hiç kaymaz.
2. Klavye ya da gamepad odağı düğmedeyse çekmez. Seçim her zaman çalışır.
3. El düğmenin üstünden geçmez; tıklamayı tutmaz (raycast kapalı). Dolaşma noktaları mağaza düğmelerinden de uzak olmalı.
4. Hızlı imleç darbesi (taslaktaki tokat) kalır: "Elime vurdun!".
5. Ziyarette bir kez. Ölüm dönüşünde başlatıcı yerine **yeni baskıyı düzeltir**: 9° → yuva açısı, 0,4 sn, "Bunu çerçeveletirim." Sakin modda el gelmez.

## 3 · İzler (birikir, silinmez)
| İz | Ne söyler | Eşik | Yer ve ölçü |
|---|---|---|---|
| 1 Baskı | kim, hangi bölüm | her ölüm, son 10 | merkez x 410, 585, 760, 935, 1110; y 790–805; 150x176 px; açı −7, 4, −3, 7, −5°; kafa 112 px, çerçeveden 22 px taşar; 6. ölümden sonra ikinci kat +18, −14 px |
| 2 Kafalar | kim kaç kez öldürdü | 1 / 2 / 3+ | görev çubuğunun arkası, x 470, 670, 870, 1070; görünen boy 48 / 76 / 104 px; 5 px beyaz kenar |
| 3 Çit | en uzak bölüm | bölüm 2 / 3 / 4 | hedge_2, 3, 4; y 695, duvar kâğıdının önü, her şeyin arkası |
| 4 Kırık imleç | kaç kez öldün | 1 / 3 / 6 / 10 | çöp kutusunun arkası, uçlar yukarı; 10'da biri yere düşer |
| 5 Okumadın.txt | alay | ölüm 4 | BeniOku.txt etiketi değişir, aynı dosya açılır |
| 6 Başlat = Hansette | ele geçirme | ölüm 7 | Başlat düğmesinin yazısı, 30 px |
| 7 Kafa izi | takıntı | aynı kafa üst üste 3 kez | DesktopSwarm hareketi, bir kez oynar, 2 sn sonra silinir |

- Dönüşte yalnız **yeni** olan canlanır; eskiler zaten yerindedir. Toplam en çok 1,6 sn.
- 10. ölümde "Albüm doldu. Eskiler çöpe.": baskılar çöpe uçar, sıra baştan başlar; diğer izler kalır.
- Oyun bitince (kazanma): kafalar iner, çit çekilir, baskılar albüm olarak kalır.
- Baskılar tıklanmaz ve sürüklenmez; pencerelerin arkasındadır.
- Kafaların beyaz kenarı gerekli: siyah saç, damalı çitte kenarsız kayboluyordu (ilk turda görüldü).

## Kullanılan mevcut çizimler
Windows/: barBEn.jpg, recycle bin, notepad icon, red notebook, hans icon, görev çubuğu parçaları. ingame/: dört kafa, cursor.png, dört bölümün zemini ve çitleri. Virus/: hansette_hand, hansette_hand_grab, Interface/hedge_2, 3, 4 ve hansette_face.

## Eksik çizimler
1. Kırık imleç, iki parça: taslağı hazır (art/bs3/cursor_broken_top.png, cursor_broken_bottom.png). Sanatçının cursor.png'si kopyada ikiye kesildi, kesik kenara siyah çizgi eklendi; orijinal değişmedi.
2. Baskı kartı: beyaz kutu + 2 px #7F9DB9 kenar; kodla çizilir, dosya gerekmez.
3. Kafaların 5 px beyaz kenarlı hâli: kodla üretilebilir ya da dört dosya.

## Yeni metinler
| Anahtar (öneri) | TR | EN |
|---|---|---|
| hans.heavy | Ağırmış bu. | This is heavy. |
| hans.frame | Bunu çerçeveletirim. | I'm framing this one. |
| hans.album | Albüm doldu. Eskiler çöpe. | Album's full. Old ones go in the bin. |
| desktop.readme.late | Okumadın.txt | YouDidnt.txt |

Başlat yazısı için var olan hans.name kullanılır.

## AÇIK SORULAR
1. **Sayaçlar kaydedilsin mi?** Şu an `RunProgress.Deaths` kayda yazılmıyor ve 2. bölüme geçince sıfırlanıyor; izler bu hâliyle birikmez. (a) Kayda ekle: toplam ölüm, en uzak bölüm, kafa başına sayı, son 10 (bölüm, kafa) **(Önerilen)**; kayıt biçimi değişir, karar kapısından geçmeli. (b) Yalnız oturum boyunca tut: kayıt değişmez, oyun kapanınca izler gider. (c) Açık bırak.
2. **4. bölüm çiti** ("Wall.PNG NOT FOUND") beyaz olduğu için baskıların beyaz kenarı içinde eriyor. (a) Baskının mavi-gri kenarını 4 px yap **(Önerilen)**. (b) Çiti y 760'a indir. (c) Açık bırak.

## Denetim sınırı
- Projede Temp/shots yoktu; tasarım güncel oyun görüntüsüyle karşılaştırılmadı. Masaüstü, önceki tur parçalarından kuruldu; gerçek yerleşim farklıysa sayılar kayar.
- Kareler durağan. Süreler ve his denenmedi; Unity'de ve oynayarak ayarlanmalı.
