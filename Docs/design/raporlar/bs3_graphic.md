# Masaüstü izleri ve arena etiketleri (grafik tasarım)

Klasör: `art3/desk/`. Pano: `bs3_graphic.png`. Dosyalar 2x (1080p boyunun iki katı), saydam PNG, içlerinde yazı yok.
Koordinatlar 1920 x 1080 masaüstünde, sol üstten.

## Yön
- **A, mor pencereler:** elendi. Masaüstünde zaten çok pencere var; iz değil arayüz sanılıyor.
- **B, kâğıt ve bant:** elendi. Oyunda başka kâğıt yok, kopuk duruyor.
- **C, yeniden adlandırma ve çıkartma:** seçildi. Ortak işaret: solda mor blok (#A24AF4), yanında açık alan. Hansette'nin dokunduğu her yazıda aynı.

## Dosyalar

| Dosya | Dosya px | Oyunda px | Dilim payı (L, B, R, T; dosya px) | Yeri |
|---|---|---|---|---|
| sticker_melon | 144x144 | 50 | yok | Simgenin sağ altı, simge merkezinden +26, +16 |
| sticker_melon_ds | 144x144 | 50 | yok | Aynı yer, bölüm 3 ve 4 |
| sticker_anchor | 144x150 | 48 | yok | Simge merkezinden +30, +14 |
| ghost_file | 160x160 | 76 | yok | Silinen simgenin yerine, aynı merkez; dosya adı altında kalır |
| rename_box | 192x80 | yazı + 36, en az 120 x 32 | 36, 20, 20, 20 | Simge etiketinin üstünü örter |
| rename_caret | 28x64 | 11x25 | yok | Yazının 8 px sağı; 0,5 sn yanıp sönebilir |
| taskbar_under | 392x152 | 196x76 | yok | Sol üst 1726, 1004; saatin altında, Hansette bildiriminin arkasında |
| taskbar_screw | 48x48 | 20 | yok | Merkez 1737, 1036; saatin üstünde |
| taskbar_patch | 232x84 | 84 geniş, 3 derece | yok | Merkez 1722, 1054 |
| wanted_card | 472x672 | 236x336, 2 derece | dilimleme yok | Merkez 153, 712 |
| wanted_marks | 384x356 | 192x178 | yok | Kartın içinde, merkez 118, 151; kafanın üstünde |
| label_name | 256x94 | yazı + 46, 42-46 yüksek | 60, 28, 28, 28 | Arena; elin üstünde sol üst köşesi elin dosyasında 84, 172 |
| label_event | 480x176 | yazı + 132, 74-90 yüksek | 128, 56, 104, 56 | Odanın üst ortası |

UiKit.Sliced için ölçek 0,5. `Vector4` sırası sol, alt, sağ, üst.

## Görev çubuğu
Çubuğun tamamını döndürme: Başlat ve açık sekmeler kayar. Yalnız saat parçasını (1730-1920) sol üst vidasından, 1736, 1034 noktasından döndür.
1. **Kayıptan sonra:** saat 5 derece saat yönünde düşer, altından `taskbar_under` görünür. 7 derecede saatin rakamları ekranın altından kesiliyordu.
2. **Sonraki dönüş:** saat 2 dereceye kalkar, `taskbar_patch` birleşim yerine çakılır, `taskbar_under` gizlenir.
Hareket yayla: 9'a kadar aş, 3'e dön, 5'te dur. Sarsıntı kapalıysa doğrudan 5.

## Son görülen kartı
Sıra: `wanted_card`, kafa (olduğu gibi, en çok 172 x 166, merkez 118, 151), `wanted_marks`.
Yazı alanları (kart içi): başlık 16, 4, 172 x 28, 24 px kalın beyaz · bölüm 14, 254, 208 x 32, 26 px kalın · alt satır 14, 288, 208 x 30, 24 px.
"Aranıyor" yerine "Son görülen": suçlu afişi değil, son yenilgi kaydı. Kafa `RunProgress.KillerHead` ile gelir. Arkadaşın adı yazılmaz.

## Metin tablosu (öneri; anahtarlar yeni)

| Anahtar | TR | EN |
|---|---|---|
| desk.lastSeen | Son görülen | Last seen |
| desk.lastSeenLevel | Bölüm {0} | Level {0} |
| desk.lastSeenCount | Seni {0} kez yendi | Beat you {0} times |
| desk.renamed | hansette.txt | hansette.txt |

EN'de 1 için ayrı satır gerekir: "Beat you once". Kafa başına yenilgi sayısı kodda yok, yalnız toplam `Deaths` var. Sayaç eklenmezse alt satırı yazma.
Ölçülen en uzun: "Beat you 12 times" 197 px, alan 208 px. Panodaki olay adları (Seç ve sil, Mavi oda...) örnektir.

## Kurallar
- Koşu başına en çok bir yeni iz, ekranda en çok üç. Panoda hepsi aynı anda duruyor, oyunda öyle olmasın.
- `ghost_file` ve `rename_box` tıklamayı kapatmaz; dosya yine açılır. Fare üstüne gelince eski ad görünsün.
- Oyunu başlatan simgenin adı değişmez, simgesi silinmez.
- `taskbar_under` telleri bildirim penceresinin arkasında kalır.

## Ölçüm (render üstünde, eşik 4,5)
Yeni ad 20,1 · silinmiş dosya adı 15,9 · kart başlığı 13,8 · kart yazıları 18,8 ve 18,6 · saat 7,2 · olay plakası 17,7 · isim etiketi 19,7. Yazı hep plakanın üstünde, o yüzden dört zeminde ve damada aynı.

## İnceleme
game-art-director ve ui-ux-artist skill'leri çağrıldı, ölçütlerini bu oturumda ben uyguladım; bağımsız bir göz değil.
- **Tur 1, geçmez:** silinmiş dosya çokgen gibi duruyordu; saat alttan kesiliyordu; karttaki kafa kuyruktaki kafayla aynı değildi; masaüstü parçalarında siyah kontur vardı; olay yazısı mor bloğa değiyordu.
- **Tur 2, geçer:** hepsi düzeltildi. Oyun içinde henüz görülmedi.
- Kesilen parça: yırtılmış çıkartma kalıntısı. Açık simgelerde kayboluyordu.

`Temp/shots` klasörü yoktu. Masaüstü zemini `art/desktop/L1_dead.png` ve `L1.png`, arena zeminleri oyunun kendi dosyaları (2-4 yarı parlaklıkta), dama çizim.
Yeniden üretim: `parts.py "<Assets/Sprites/>"`, `mock.py "<Assets/>"`, `check.py`.
