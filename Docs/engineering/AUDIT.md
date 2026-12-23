# Cursed Cursor · 22 Aralık 2026 incelemesi

## Oyuncu neden boşluk hissediyor?

İlk odada saldırılacak hedef yok. İkinci odada tek pasif hedef var. Sonraki iki odada da birer düşman var. İlk iki darbeyi çabuk vuran oyuncu düşmanın saldırısını görmeden odadan çıkabiliyor. CC-004 ile kesik ve ölüm dumanı ayrıştı, oyuncu hâlâ kendisini tehdit altında hissetmedi.

Unity 6000.3.27f2 üzerinde Quick Test kapalıyken normal sahneleri çalıştırdım. Deneme, mevcut açık kapıların komşularını ziyaret etti ve GetHit çağrılarına başlangıç hasarını verdi. Ölüm, ödül, açılan kapı, masaüstüne dönüş ve final oyun kodundan geçti. Fiziksel fare becerisini, alışverişi veya zorluğu ölçmedi. Uzmanlar kod ve kayıt inceledi. Her uzman ayrı bir canlı tur oynamadı.

| Bölüm | Oda | Düşman | Biriken para | Bu rotada geri dönüş |
| --- | ---: | ---: | ---: | ---: |
| 1 | 7 | 12 | 600 | 0 |
| 2 | 8 | 23 | 1750 | 2 |
| 3 | 9 | 32 | 3350 | 2 |
| 4 | 9 | 40 | 5350 | 0 |

Dört bölüm de LevelEnd durumuna ulaştı. Son masaüstünde Ettesnah ekranı görüldü. Tek Console uyarısı MCP'nin yinelenen bağlantı komutunu bastırmasıydı. Test sonunda önceki 2. bölüm ve 600 para geri yüklendi.

## Alanlara göre karar önerileri

| Alan | Bulgu | Öneri ve ölçüt |
| --- | --- | --- |
| His ve dövüş | MeleeEnemyManager yalnız atılırken hareket ediyor. Temas hasarı takip eklenince sabit imleci otomatik silaha çevirir. | İmleci takip et, uyarı ver, yönü kilitle. Ekrandaki gerçek süpürmeyi ölç. On saniye sabit farede ücretsiz vuruş olmasın. |
| Seviye | DungeonController keşif sırasına göre sıradaki kadroyu çekiyor. Kapı seçimi karşılaşmayı değiştirmiyor. | Anahtar, yan dosya ve bekçi rollerini üretimde ata. Geri dönüş bir kilit açsın. Yan kol atlanabilsin. |
| Ekonomi | 400 para harcayıp hasarı 15'ten 20'ye çıkarmak 30 canlı hedefte yine iki vuruş istiyor. 300 paralık gelir artışı ikinci bölümde 230 getiriyor. | Sonraki odada hemen denenebilen üç davranış sun. Bedelini seçmeden önce göster. |
| Sanat | Bölüm içinde zemin ve çerçeve aynı. Son bölümlerin paraziti düşman yüzlerini örtüyor. | Çiçekli çerçeve ve yüzleri koru. Rolü hareket ve silüetle anlat. Paraziti kenarlarda tut. |
| Ses | Kesik çeşitliliği var. Tehlike çoğunlukla renk ve hareket ile anlaşılıyor. | Hazırlık ve atılmayı farklı ritimle belirt. Kalabalıkta ses yığılmasını ve sessiz oynanışı sına. Canlı miks ölçülmedi. |
| Masaüstü ve hikâye | Oyuncunun virüsü kendisinin serbest bıraktığı bilgi uzun metinlerde kalıyor. | Fotoğrafı geri getirirken Hansette'ye de izin ver. Sıraç'ın mesajı kararın sonucunu göstersin. BeniOku isteğe bağlı olsun. |
| Arayüz | Sayaç ekran genelini anlatıyor, yakındaki kapının amacını göstermiyor. | Kapıya işaret, karta güç ve sonuç, masaüstüne kalıcı dosya bilgisi ekle. Türkçe ve İngilizceyi dene. |
| QA ve mimari | On doğma noktası dolunca rastgele yeniden deneme kilitlenebilir. Eski ResetProgress başlangıçta tüm yükseltmeleri siliyor. | Sonlu yerleştirme, gerçek doğan sayısı ve ayrı kalıcı kayıt kullan. Kart seçerken kapı ve hasarı durdur. |

## İzlenecek riskler

Hızlı fareyle tek karede geçilen hedef, arka arkaya iki oda değişimi, ekran dışına çıkıp dönme, son düşman kapı üstündeyken seçim, oyunu yeniden açma ve finalden tekrar başlama ayrı sınanmalı. Karanlık finalin alternatifleri, ilave düşman aileleri ve çevrimdışı üretim ilk sürüm kapsamında değil.
