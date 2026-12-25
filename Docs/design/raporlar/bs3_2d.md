# Tur 3: kafa kenarları ve bölüm 2-3 incelemesi (2d-digital-art)

Bakılan görüntüler: `a3.jpg` (bölüm 2), `a4.jpg` (bölüm 3) ve eski bir çekim, `ui_mocks/work/auto_020`. Projedeki `Temp/shots` klasörü şu an yok, en yeni auto_ görüntülerine bakılamadı.

## Kenar çizimleri: `heads/<kaynak>_rim.png`, 12 dosya
- Tuval 2000x2000, kafayla aynı hiza. Kaynaklar yalnız okundu.
- Saf beyaz. Kalınlık 16,1 px = ekranda 1,74 px. Aynı yöntemle ölçülen giyilen nesneler 3,6-4 px (256 px/birim) = 1,5-1,7 px.
- **Dolu siluet değil, halka.** Kafanın kenarının 8 px altına girer, sonra biter. Kafaların yüzünde yarı saydam pikseller var (6-47 bin). Dolu beyaz onları açardı; yani kafa değişmiş gibi olurdu.
- Küpenin ortası açık. sv3'teki 33-118 px'lik toz lekelerine kenar verilmedi.
- Bölüm 1 ile sv2'nin silueti aynı. Bölüm 1 dosyası, can düşmeden önceki çizim gerekirse diye var.

| Dış kenar kontrastı >= 3:1 olan zemin payı | Koyu mor | Çimen | Dama |
|---|---|---|---|
| Kafa tek başına | %2-14 | %100 | %50 |
| Kafa + kenar | %100 | %100 | %100 |

### Unity'ye bağlarken
1. Import: kafayla aynı PPU (1250), pivot orta, aynı Max Size (sv2/sv3 kafaları 512).
2. Sıra: kafa - 10, nesnelerin `_r` katmanlarıyla aynı. Yoksa beyaz çizgi kanat ile saç arasına girer.
3. `EnemyVisual.ShowHealth` kafayı değiştirince kenar da değişmeli (`Clean/Two/Three`). Sprite ve kenar aynı karede.
4. Nesnesiz avcı ve atıcıda da gerekli; onlarda `EnemyWear` yok.
5. Bölüm 1'de kapalı kalsın (nesneler gibi).
6. Kalınlık kafanın ölçeğiyle değişir: giyimli kafa 1,74 px, kapı kafası (0,75) 1,3 px, nesnesiz kafa çekimde ölçülen boya göre yaklaşık 2,1 px. Gözle rahatsız etmiyor.

## Yama + nesne tek stil mi?
**Koşullu geçer.** Çizgi, düz dolgu ve renk doygunluğu artık aynı elden. İki fark kalıyor:
- **Yüzey:** sv2 kafalarında gren var (oyun boyunda 4,4-5,6 / 255), sv3'te 2,7-3,1, nesnelerde 0. Nesne temiz, kafa bozuk duruyor.
- **Hasar:** dama yalnız kafada. Virüs insana bulaşmış, kanada bulaşmamış.

Düzeltme (küçük): bölüm 2-3'te her nesneye tek bir sert kesimli dama yaması; bölüm 2'de ayrıca aynı gren. Yama nesnenin en çok %15'i, namlu/mercek/anahtar deliği gibi saldırı işaretinden uzak.

**sv3 Tunca ayrı sorun:** yüz yok, yalnız gözlük ve dört yama. Kenar okunur yapıyor ama beş ayrı parça olarak. Kameranın altında bir kafa gibi değil, kırık parça gibi duruyor. Öneri: Göz düşmanı en fazla sv2 haline insin, sv3 hali ölüm anına kalsın.

## Bölüm 2-3: geçer / geçmez (yalnız 2D)
| Görüntü | Karar | Neden | Ne yapılmalı |
|---|---|---|---|
| B2 mavi oda, Göz düşmanı | Geçmez | Siyah gözlük ve lacivert zemin birleşiyor, kesik dumanı ve yazı üstünde | Kenar; düşmanın altındaki yazı satırı sönük |
| B2 mavi oda, Ataberk ve Batuhan | Geçmez, kenarla geçer | Saç ve sakal lacivertte kayıp | Kenar |
| B2 klasörlü oda, Dora | Geçmez, kenarla geçer | Kanatlar net, saç kayıp: önce kanat okunuyor | Kenar |
| B2 kum saatli oda | Geçer | Mermi, nesne, zemin ayrı | - |
| B2 klasör halkası, Batuhan | Geçer | Yarısı çimende; morda kalan sakal zayıf | Kenar |
| B3 kırpma, mayıncı | Geçer | Bayrak ve kutular net, yüz açık renk | Kenar |
| B3 kırpma, ateş çerçevesi | Geçer | Koyu kırmızı dama ile mor ayrı | - |
| B3 ateş haçı | Geçer | Bölümün en net tehlikesi | - |
| B3 patlama (oda 4) | Geçmez | Kırmızı mermi, coin, kıymık ve beyaz duman aynı yerde; hangi mermi canlı belli değil | Mermi en üstte; dumanın içindeki kıymık yarıya; coin 0,3 sn geç çıksın |
| B3 sv3 Tunca + kamera | Geçmez | Kenarla bile kafa değil | Yukarıdaki öneri |
| B3 yükleme çubuğu | Geçmez | Beyaz yazı "Wall.PNG" yazısının üstünde | Yazıyı çubuğun içine ya da koyu şeride al |
| Hansette'nin eli (hepsi) | Geçmez | Mor el, mor duvar; kenarsız çizim kullanılıyor | `hansette_hand_r` zaten var, onu kullan |

**Genel:** duvarlar (dama, siyah beyaz yazı) oyun alanından daha parlak ve daha kontrastlı; göz önce kenara gidiyor. Kenarlı kafalar bunu azaltır. Hâlâ sürerse duvar sanatına dokunmadan yalnız bölüm 3'te duvarı hafif karartmak denenebilir; bu bir his ve tasarım kararıdır.

## Sınırlar
- Oyunda ve hareket halinde görülmedi; karşılaştırma sayfası giyimli kafaları `layout.json` yerleşimiyle kuruyor.
- Sayfadaki mor zemin, sanatçının sv3 zemininin çekimdeki parlaklığa getirilmiş kopyası.
- Yeniden üretim: `art3/rims.py`, `art3/sheet.py`.
