# Devir: oyun tasarımı → Oğuzhan Hüseyin Kayalı (26 Aralık 2026)

Açan: Ada. Ada, sanat turunda tasarım kararlarını ekibe ve Claude'a bıraktı (D036): dene, koy, sonra sen üstünden geç. Buradaki her şey değişebilir. Sayılar oyuncu testiyle dengelenmedi.

## Oyun şu an ne
Masaüstünde Hansette'nin pencereleriyle uğraşılır, sonra dört bölüm oynanır. Her bölüm: anahtarı bul, kart seç, bekçiyi yen. Her kart bir güçle birlikte bir lanet getirir. Kurallar: [GAMEPLAY_RULES](../../design/GAMEPLAY_RULES.md).

## 1. Önce karar ver
| Karar | Soru | Bugün oyunda |
|---|---|---|
| D014 | Coin ve yükseltmeler koşular arasında kalıcı mı? | Kalıcı. D007 "koşu güçleri sıfırlanır" diyor, ikisi netleşmeli |
| D017 | Oyun kapanınca yarım koşu sürsün mü? | Sürmüyor |
| D027 | Virüs göstergesi oynanışı etkilesin mi? | Yalnız anlatı |
| D034 | Masaüstünde pencere kapatmak coin versin mi? | Tek tek vermiyor. Hepsi bitince beyaz bayrak +30 veriyor |
| PILLARS | [Taslağı](../../design/PILLARS.md) onayla ya da değiştir | Taslak |

D011–D013, D015, D016, D019, D031–D033 ve D035 de geçici duruyor. Liste ve gerekçeler [DECISIONS](../DECISIONS.md)'ta.

## 2. Üstünden geçmen gereken tasarım
- **Kartlar:** 11 güç, 11 lanet. Oyuncu lanetin tikini kaldırabiliyor gibi görünür ama lanet yine gelir. Şaka oyuncuyu kandırmış hissettiriyor mu?
- **Kartı geri çevirme** ve yeniden dağıtma: ödülü ve bedeli.
- **Pencere dozu:** Ada bunu özellikle sevdi, "arttır, abart" dedi. Pencereler tek tek kapanmalı. Kaç pencerede eğlence bitiyor, oyuncuyla bak. İlk girişte oyuna geçiş hiç kapanmıyor.
- **Dövüşteki pencereler:** duvar gibi duruyor, üç kesikte kırılıyor, coin veriyor.
- **Hasar ve can:** bir geri yükleme noktası (30 can), kalkan, dosyadan ve karttan can.
- **Bölüm uzunluğu:** oda sayıları 7, 9, 11, 12.
- **Patronlar:** dört patron, üçer evre. Can 700 / 1050 / 1500 / 2100 (26 Aralık, Ada düşmanların çabuk ölmesini istemedi).
- **Virüs olayları:** seç ve sil, kırpma, mavi oda, imleç sürüsü, Solitaire, %99'da takılan kurulum.

## 3. Oyuncuyla test et
1. [CC-006](J-261223-golge.md): gölge, oyuncunun rota tercihini değiştiriyor mu?
2. [CC-005](J-261222-av-ve-kacis.md): avcı baskısı ve kart dengesi.
3. Yeni gelen biri ilk iki dakikada ne yapacağını anlıyor mu?
4. Kart seçerken laneti okuyor mu?
5. Hangi patronda kaç kez ölüyor?

Hızlı patron denemesi: `Assets/Scenes/Patron/Patron1–4` sahnesini aç, **Play**'e bas. 1, 2, 3 evreyi seçer.

## 4. Yazılacak
- GDD: tek belge yok. Kaynaklar `Docs/design/` altında, ekip raporları `raporlar/` içinde.
- Denge tablosu: sayılar `VirusTuning` asset'inde. Belgeye kesin değer diye yazma.
- Sıraç'ın ve Hansette'nin sözleri `TextTable.asset`'te. Yeni söz serbest (D038).

## Ada'nın değişmesini istemedikleri
Windows XP havası · tek tek kapanan pencereler · zorluk · ikiye bölünen küçük düşmanlar · Hansette'nin ekranda kutu çizmesi · arka plan animasyonları.

## Bitti ölçütü
1. bölümdeki kararlar DECISIONS'ta kapandı, 3. bölümün sonuçları yazıldı, PILLARS onaylandı.
