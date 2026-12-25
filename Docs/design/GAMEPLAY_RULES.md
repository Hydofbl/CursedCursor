# GAMEPLAY_RULES — davranış kuralları ve bugünkü sayılar

> Kaynak: [DECISIONS](../production/DECISIONS.md) · [av-ve-kacis](av-ve-kacis.md) (AVK) · [golge](golge.md) (GLG) · kod. Tasarım soru formu doldurulmadı.
> Sıra: `DECISIONS.md` > AVK, GLG > **bu dosya**. **(TARTIŞILIYOR)** yazan madde kesin değildir; uygulamadan önce DECISIONS'a bak.
> **"geçici ayar" yazan her sayı bugünkü koddan okunmuştur (2026-12-25), tasarım kararı değildir.** Playtest'le değişir; asıl değer ayar dosyasındadır (çoğu `VirusTuning.asset`).

## 1. Oyuncu hareketi
- İmleç farenin kendisidir; hareketin ekranda katettiği parça vuruştur (AVK §4).
- Hedefe dışarıdan girilmesi gerekir; duran fare vurmaz, çıkıp yeniden girmeden ikinci vuruş yok (AVK §4).
- Duraklatma, kart seçimi, oda geçişi ve pencereye dönüşte bedava vuruş yok (AVK §4–§5).
- Can 100, hasar 15, darbe sonrası 1 sn dokunulmazlık — geçici ayar.
- Aynı hedefe vuruş aralığı 0,1 sn, patronda 0,22 sn — geçici ayar.

## 2. Etkileşim ve nesneler
- Donmuş pencereden geçen vuruş 0,35 sn körelir — geçici ayar. Klasör engeli hızlı vuruşla kırılır.
- Tehlikeli zemin: kapalı 1,5 sn, uyarı 0,5 sn, açık 1 sn — geçici ayar.
- Kapı: yalnız temiz odada açılır; imleç kapının üstündeyken açılırsa önce çıkıp yeniden girmek gerekir.
- Bekçi kapısı anahtar ister (AVK §6).
- Tıklama yalnız düğme, kart ve masaüstü içindir.

## 3. NPC / düşmanlar / diğer aktörler
- Her saldırı yön kilitler ve uyarır; avcı uyarısı 0,45 sn (AVK §3). Avcı yalnız atılırken tehlikelidir.
- Uyarı beyaz başlar, son bölümünde kırmızıya döner (D013, geçici).

| Harf | Düşman | Ne yapar |
|---|---|---|
| p | Eğitim hedefi | Saldırmaz |
| H | Avcı | Yaklaşır, uyarır, atılır |
| T | Atıcı | Arayı korur, ateş eder |
| S | Saçıcı | Halka hâlinde 12 mermi |
| E | Göz | Üçlü yelpaze, üç kez |
| G | Kapı | Tek boşluklu mermi duvarı (boşluk 2,1) |
| M | Mayıncı | Üç mayın |
| L | Kilit | Yalnız saldırırken yaralanır; iki kollu sarmal |
| B | Patron | 1 Hata penceresi · 2 Gölge · 3 Güvenlik duvarı · 4 Hansette; canın 2/3'ünde ve 1/3'ünde evre değişir |

- Dalgalar bu harflerle `VirusTuning`'de yazılır, `|` sonraki dalgadır (ör. `HH|S`).
- Sayılar mermi tavanı dahil geçici ayar: ekranda en çok 110 mermi.

| Bölüm | Oda | Düşman canı | Hasar | Patron canı |
|---|---|---|---|---|
| 1 | 7 | 30 | 10 | 480 |
| 2 | 9 | 40 | 14 | 700 |
| 3 | 11 | 50 | 16 | 950 |
| 4 | 12 | 75 | 20 | 1400 |

(Tablo geçici ayar.)

- **Virüs olayları (TARTIŞILIYOR, D012, D015):** kısa olaylar seçim kutusu, Solitaire, imleç sürüsü (2. bölümden); oda boyu olaylar kurulum, mavi ekran (2.), kırpma (3.).
  - Başlangıç, kart ve bekçi odasında olay yok. Dalganın ilk 2,5 saniyesinde ve 70 merminin üstünde başlamaz.
  - İlk gösterim daha yavaş ve yarı hasarlıdır. Oda temizlenince sessizlik.
  - Aralık bölüme göre 8 / 7 / 5,5 / 4,5 sn — geçici ayar.

## 4. Bulmaca, görev, hedef
- Bölüm hedefi: anahtarı bul, bekçi odasını geç (AVK §6).
- Anahtar bekçinin arkasında olamaz; isteğe bağlı düşman çıkışı kilitlemez (AVK §6).
- Her bölümde kurtarılacak bir dosya vardır; yan kolda durur, atlanabilir.

## 5. Level design
- Oda rolleri: başlangıç, geçiş, kavşak, anahtar, dosya, bekçi, kart, risk (risk 2. bölümden).
- Kapı rozeti içerideki tehlike ve ödülü önceden gösterir (AVK §6).
- Plan ağaç biçimindedir; 1. bölümün ilk üç odası düz gider.
- Bölüm görünümü hedefi: 1 sağlıklı bahçe ve tek leke, 2 iki dünya, 3 dama yayılır, 4 dosyalar kayıp (`raporlar/palette.md` §2, öneri; uygulaması sürüyor).

## 6. İlerleme ve ödül
- Kart teklifi: kart, anahtar ve risk odalarından sonra; bölümde en çok 3 teklif, teklif başına 3 kart — geçici ayar. Pas geçilebilir (AVK §5).
- Pas geçince virüsün erişimi artmaz (AVK kabul C).
- Ölünce kartlar ve virüs sıfırlanır; kurtarılan dosyalar kalır (D007).
- İlk dosya kalkanlı başlangıcı, ikinci dosya Fork kartını açar (AVK §7).
- **Coin ve mağaza yükseltmeleri kalıcı (TARTIŞILIYOR, D014).** Düşman 25, patron 250 coin, risk odası ×3 — geçici ayar.

| Kart | Oyuncuya | Virüse |
|---|---|---|
| Copy | Kesik 0,18 sn sonra yarı hasarla yankılanır | Gölge avcı bir kez geri atılır; o bölümün dosyası alınırsa durur (GLG) |
| Quarantine | İlk vuruş yavaşlatır, sonraki vuruş ×1,5 | Gezen tehlike alanı |
| Shield | Odada ilk hasarı emer | 8 mermilik halka |
| Fork | Hasarın yarısı yakındaki hedefe | İlk ölen ikiye bölünür |
| Drag | Hızlı fırlatma ×2 | Mermiler 1,15 kat hızlı |
| Clipboard | Sıyıran mermileri toplar, geri atar | Atıcılar çift ateş eder |
| Defrag | İki yörünge parçası | Bir düşman halkalı gelir |
| Autosave | 4 sn'de bir vuruş ×3 | 8 sn'de bir yaylım |
| Track | İmlecin izi keser | 6 sn'de bir mayın |
| Recycle | Toplanan parça 2 can, odada 3 kez | Alınmayan parça 5 mermi atar |
| Zip | Ölüm çevresine 15 hasar | Ölüm 6 mermi atar |

(Sayılar geçici ayar. Night kartı çıkarıldı, D016.)

## 7. Tutorial ve öğrenme
- İlk hedef saldırmaz; ilk değişiklik aynı odada bir avcının gelişidir (AVK §2).
- BeniOku isteğe bağlıdır; oyuna doğrudan girilir (AVK §1).
- Yeni tehdit ilk gösterimde yavaş ve yarı hasarlıdır (virüs olayları).

## 8. Animasyon, ses ve his
- Vuruşta düşman imleç yönünde esneyip döner; ölüm dumanı 40 ms gecikir; kamera, çarpışma alanı ve denge korunur (D005).
- Kart, izin ve masaüstündeki görsel sonuç aynı kaynaktan okunur (AVK kabul C).
- Uyarı yalnız renge dayanmaz; poz ve ses destekler (AVK §3).
- Ayrıntı: `Docs/pipeline/FEEL_RULES.md`.

## 9. Kapsam
- İlk sürümde boşta ilerleme yok (D008).
- Çift yankı, diğer kartların taklitleri ve alternatif rota sonraki denemelerdir (GLG, BOARD).
- Koşu uzunluğu, zorluk ve kesme listesi OPEN (J-261225-gece, insan kararları).
