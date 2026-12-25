# bs7 · Metin: zincirler, pencereler, Hansette (25 Aralık 2026)

Tam metin (TR ve EN): `Temp/texts7.tsv`. Kaynak: `bs7_referans_espri.md` ve `gorseller/referans_espri.jpg`. "Pano" aşağıda bu görsel demektir. Oyunda henüz denenmedi.

## Kaynak kısaltmaları
| Kısaltma | Gerçek örnek | Alınan yapı |
|---|---|---|
| SUÇLU | Pano: You look guilty > Who have you told > No one > Liar yığını | Pencere önceki cevabı sorgular, sonu tek kelimelik yığın |
| İLGİ | Pano: I need a lot of Attention + ok | Düz söylenen ihtiyaç, küçük düğme |
| SİLİNME | Pano: Your existence will now be erased + tek düğme | Resmi uyarı, kişisel cevap |
| KONTROL | Pano: were in control of anything? + soluk Yes / No | Soru var, cevap hakkı yok |
| VİRÜS | Rapor: YOU ARE THE VIRUS + OK / idc / i know | Düğmede kabullenme |
| FIX | Rapor: Click Fix to fix error, Fix soluk | Tarif edilen düğme basılmaz |
| VURMA | Rapor: needs to be hit several times + OK | Pencere tekrar ister |
| TERS | Pano: Are you feeling OK?, Yes baş aşağı | Cevap biçimle bozulur |
| EVET3 | Pano: Do you love me? + yes yes yes | Seçim gibi duran tek seçenek |
| AAA | Pano: AAAA penceresi, düğmesi AAA | Metin pencereyi taşırır |
| NO | Pano: her ikon No, saat No AM | Tek kelime her yere bulaşır |
| DOS | Rapor: hata: işlem başarıyla tamamlandı | Başlık ile metin çelişir |
| ARF | Rapor: Abort, Retry, Fail? | Üç seçenek, hiçbiri kurtarmaz |
| WELCHIA | Rapor: fark ettirmeden iyilik yapan virüs | İzinsiz iyilik |
| BONZI | Rapor: kapatsan da reklam açan Bonzi | Kapatmak kurtarmaz |
| CASINO | Rapor: Q Casino, dosyalarına kumar | Senin malın masada |
| SALYANGOZ | Rapor: hata penceresinde yaşayan salyangoz + help | Nesnenin içinde biri yaşar |

## A) Zincirler
Hangi düğmeye basılırsa basılsın sıradaki pencere açılır. 4. pencereden sonra `pile` başlığı 9 kez üst üste gelir. Eski karşılığı yok.

| Zincir | Başlık / metin [düğmeler] | Yığın | Kaynak |
|---|---|---|---|
| 1 Suçlayan | Neredeydin / Saat kaç? [Hiçbir yerde] > Hiçbir yerde kiminle / İsim ver. [Kimseyle] > Yine kimseyle / Faren sıcak. [Güneş vurdu] > Hava karanlık / Bana bak. [Bakıyorum] | Yemin et | SUÇLU |
| 2 İlgi isteyen | Merhaba / Beni gördün mü? [Gördüm] > Görüldü / Cevap yok. [Şimdi gördüm, Meşgulüm] > Bekledim / 4 saniye. [Özür dilerim, 4 saniye mi] > Bir daha söyle / Yavaş. [Özür dilerim] | Bir daha | İLGİ + SUÇLU |
| 3 Silinen | Siliniyor / Sen. [Ne] > Az kaldı / Adın gitti. [Adım neydi] > Sorma / Yüzün bende kalsın. [Geri ver] > Kim istiyor / Burada kimse yok. [Ben] | Kim | SİLİNME + SUÇLU |
| 4 Sen seç | Sen seç / Fotoğraf mı, ben mi? [Fotoğraf, Sen] > Bir daha düşün / Yanlış. [Öbürü] > O da yanlış / Üçüncüyü seç. [Üçüncü yok] > Ben seçtim / Senin yerine. [Neyi] | Çok geç | KONTROL + ARF |

## B) Tek pencereler
`popup.1` ile `popup.12` tamamen kalkar. "Eski" sütunu yerini aldığı satırdır; birebir karşılık değildir.

| No | Eski | Yeni | Davranış | Kaynak |
|---|---|---|---|---|
| win.1 | popup.8 Virüs engellendi. Şaka şaka. | Virüs / İkimizden biri. [Sen, Ben, Biliyorum] | normal | VİRÜS |
| win.2 | popup.1 Bu hata bir sorunla karşılaştı. | Hata / Her şey yolunda. [Eyvah] | normal | DOS |
| win.3 | popup.7 Hansette yanıt vermiyor. Bilerek. | Hazır değilim / Bakma. [Bakmıyorum, Baktım] | normal | VİRÜS (itiraf eden düğme) |
| win.4 | popup.2 Eşyalarımı koydum. | Ortalığı topladım / Teşekkür etme. [Ne eksik] | normal | WELCHIA |
| win.5 | popup.9 Değişiklikler kaydedilsin mi? | Fotoğrafın / Almak için Al düğmesine bas. [Al] | grey, yalnız X | FIX |
| win.6 | popup.5 Fare bulunamadı. | Fare kimin / Senin mi? [Benim] | grey, yalnız X | KONTROL |
| win.7 | popup.12 Gitmek istemiyor. | Bir şey mi oldu / Hissetmedim. [Vur] | hits, 5 | VURMA |
| win.8 | popup.6 İçinde biri oturuyor. | Kapı / Kim o? [Tık] | hits, 4 | VURMA |
| win.9 | popup.4 Güncelleme kuruluyor: 1 / 9999 | Say / Ben söyleyince dur. [1] | hits, 10 | VURMA |
| win.10 | yok | Doğru söyle / Beni özledin mi? [Hayır, Evet] | flip, b1 ters | TERS |
| win.11 | yok | Yön / Yukarısı neresi? [Burası, Orası] | flip, b1 ters | TERS |
| win.12 | popup.10 Hepsini okudunuz mu? | Kim kazanır / Sen seç. [Hansette x3] | same | EVET3 |
| win.13 | popup.11 Bağlantı koptu. | Kaydet / Seni. Tam böyle. [Sakla x3] | same | EVET3 |
| win.14 | popup.3 Yazıcınız yok. | BAKBAKBAK... [BAK] | long | AAA |

**Tür listesi**
- win.1 = normal
- win.2 = normal
- win.3 = normal
- win.4 = normal
- win.5 = grey(b1)
- win.6 = grey(b1)
- win.7 = hits(5)
- win.8 = hits(4)
- win.9 = hits(10)
- win.10 = flip(b1)
- win.11 = flip(b1)
- win.12 = same(3)
- win.13 = same(3)
- win.14 = long

**Uygulama notu**
- hits: win.7 ve win.8 düğmesinde sayıyı kod ekler (Vur 1, Vur 2). win.9 düğmesi yalnız sayıdır: 1, 2, 3 ... 10. Pencere hiçbir şey söylemeden kapanır; "Ben söyleyince dur" boşta kalır, vuruş budur.
- long: metin sarılmaz, küçültülmez, pencereden taşar. Kesilirse şaka kaybolur.
- grey: X her zaman çalışır.
- Vuruş sayıları başlangıç değeridir, playtest'le ayarlanır.

## C) Bulaşma
6 saniye boyunca bütün ikonlar, düğmeler ve saat. Kaynak: NO.

| Anahtar | TR | EN | Not |
|---|---|---|---|
| spread.1 | Benim | Mine | Önerilen. Her ikonun altında sahiplenme olarak okunur |
| spread.2 | Kal | Stay | Çıkış düğmesinde en güçlü; final öncesine uygun |
| spread.3 | Bak | Look | win.14 ile art arda gelebilir |

## D) Hansette (nag.*)
Hepsi en çok 4 kelime. Eski 74 satırın hiçbiri aynen kalmadı; üçünün özü kısalarak kaldı (close.3, card.1, win.2).
**Eski fazla numaralar TextTable'dan silinmeli:** kod 1'den başlayıp boşluğa kadar sayıyor, kalan eski satır yine çıkar.

| Anahtar | Eski (grubun tipik satırı) | Yeni | Davranış | Kaynak |
|---|---|---|---|---|
| close.1-4 | Sağ üstteki çarpıyı bulmuşsun. Bravo. | Onu okuyordum. / Adın yazıyordu. / Not aldım. / Daha var. | Pencere kapanınca | SUÇLU; sonuncu BONZI |
| rage.1-3 | BÜYÜK HARFLE YAZDIRTMA BANA. | Bırak onu. / Ellerini göreyim. / Hepsini saydım. | Çok pencere kapanınca | SUÇLU |
| clear.1-3 | Ağlamıyorum. Ekranı siliyorum. | Bir tane bile mi? / Soğuk oldu. / Bir tane sakladım. | Hepsi temizlenince | İLGİ; sonuncu BONZI |
| idle.1-4 | Ekran koruyucu senden daha hareketli. | Orada mısın? / Elin nerede? / Nefesini duyuyorum. / Böyle kal. | Fare durunca | İLGİ |
| buy.1-2 | Yetenek satmıyorlardı, değil mi? | Bana mı? / Fişini buldum. | Satın alınca | İLGİ; SUÇLU |
| poor.1-2 | Sert tıklayınca ucuzlamıyor. | Ceplerine baktım. / Kime harcadın? | Para yetmeyince | Pano: Where did all your money go? |
| wait.1-2 | Kapıda ayakkabı mı çıkarıyorsun? | Kapı açık. / İçerideyim. | Masaüstünde oyalanınca | İLGİ |
| hurt.1-3 | Dur tahmin edeyim. Altlık kaydı. | Acıdı mı? / Bir daha yap. / Ben dokunmadım. | Hasar alınca | TERS (iyi misin sorusu); SUÇLU |
| low.1-3 | Pilin azaldı. Şarj aleti bende. | Azaldın. / Şşt. / Fotoğrafın bende kalsın. | Can azalınca | SİLİNME |
| miss.1-2 | Toz mu alıyorsun? Köşeler kaldı. | Buradayım. / O kimeydi? | Boşa sallayınca | İLGİ; SUÇLU |
| fast.1-2 | Acelen ne? Başka virüsün mü var? | Yavaş. / Kim bekliyor seni? | Oda hızlı bitince | SUÇLU |
| same.1-2 | Onu ayın elemanı seçtim. Sayende. | Yine o. / Ona alıştın. | Aynı kafaya ölünce | SUÇLU |
| pause.1-3 | Evden biri telefonu mu kullanacak? | Nereye? / Kıpırdayamıyorum. / Bensiz mi? | Duraklatınca | SUÇLU; İLGİ |
| card.1-3 | Bana sorsan çoktan seçmiştik. | Öbürü. / Elin titriyor. / Oku. Hepsini. | Kartta oyalanınca | KONTROL |
| boss.1-2 | Buraya kadarı deneme sürümüydü. | Kapıyı kilitledim. / Geç kaldın. | Patron öncesi | KONTROL; SUÇLU |
| half.1-2 | Çok komik. Şimdi o yarıyı geri ver. | Geri ver. / Öbür yarısı benim. | Patronun yarı canında | SİLİNME (gidenin peşinden) |
| win.1-3 | Tebrikler. Gülücük koymadım, fark et. | Görmedim. / Kilidi değiştirdim. / Gitme. | Bölüm kazanılınca | SUÇLU; İLGİ |

## E) Reklamlar
Görseller ve yazı alanları aynı.

| Anahtar | Eski | Yeni | Davranış | Kaynak |
|---|---|---|---|---|
| ad.1.a | 10 pencere kapat, 11. pencere bedava! | Pencere kapat, pencere kazan! | 10 damgada yeni pencere | BONZI; Pano: You WON |
| ad.2.a | Satılık kapatma düğmesi. Az basılmış. | Satılık X. Çalışmıyor. | Resimdeki X kapatmaz | FIX |
| ad.2.b | 2 X | 2 X | Etiket | Değişmedi |
| ad.3.a | Acil satılık klasör | Satılık klasör | | SALYANGOZ |
| ad.3.b | 2 alt klasör, çit manzaralı | İçinde biri var | İkinci karede kafa çıkar, tabela haklı çıkar | SALYANGOZ |
| ad.4.a | 7 günde damalı cilt! | 7 günde bana benze | | VİRÜS |
| ad.4.b, ad.4.c | Önce, Maalesef | Önce, Maalesef | | Değişmedi |
| ad.5.a | Coini yakala, coin senin! | Senin coinin. Benim. | Coin ele kaçar | CASINO |
| ad.6.a | Beklemekten sıkıldın mı? Daha iyi bekle. | Bekler misin? | | ARF |
| ad.6.b, c, d | Bekle, Bekle Plus, Aile boyu bekle | Bekle, Daha bekle, Hâlâ bekle | | EVET3 + ARF |
| ad.7.a | Uzaktan destek | Uzaktan destek | | Değişmedi |
| ad.7.b | Bağlanmanıza gerek yok. İçerideyiz. | Zaten içerideyim. | Ekrandan el çıkar | WELCHIA |
| ad.8.a | Reklamlardan bıktın mı? Bu reklama tıkla! | Reklam engellendi. | Tıklayınca 2 reklam daha | DOS |

## Yazıp attıklarım
| Atılan | Neden |
|---|---|
| Yalancı (yığın) | Kaynağın birebir çevirisi |
| Sonunda özgürüm (silinme düğmesi) | Birebir kopya, ayrıca kendine zarar iması taşıyor |
| Vurunca geçiyor. | Şakayı açıklıyor, win.7 ile aynı |
| Beni kıskandırıyorsun. | Duyguyu adıyla söylüyor |
| Ben demiştim. | Kalıp söz |
| Bakmıyordum. Tekrar. | nag.win.1 ile aynı espri |
| Hangisi sensin? | hans.swarm zaten kullanıyor |

## Dikkat
- nag.low.3 fotoğraf kurtarıldıktan sonra çıkmamalı; nag.win.2 ve nag.win.3 finalden sonra çıkmamalı.
- nag.idle.3 mikrofon dinleniyor gibi algılanabilir. İstenirse silinip idle.4, idle.3 yapılır.
- nag.clear.3 oyuncuyu gizli pencere aramaya itebilir. Birkaç saniye sonra gerçekten bir pencere açılırsa vuruş olur.
- chain.3 oyunun kendi pencere çiziminde kalmalı, gerçek silme uyarısına benzememeli.

## F) Eski Hansette satırları (hans.*)
TR ve EN: `Temp/texts8.tsv`. Kısaltmalar yukarıdaki kaynak tablosundan.

| Anahtar | Eski | Yeni | Kaynak |
|---|---|---|---|
| hans.first | Fotoğrafın bende. Gel de al. | Korundu: açılış kancası, 5 kelime | |
| hans.level2 | Tamam, o kilit zaten bozuktu. | Açık bırakmıştım. | KONTROL |
| hans.level3 | Al, senin olsun. Kopyası bende. | Kopyasını aldım. | SİLİNME (geride bir şey tutar) |
| hans.level4 | Çöpünü karıştırdım. Çok şey öğrendim. | Çöpünü okudum. | SUÇLU |
| hans.level5 | Kazandın. Fişi çekme, konuşuruz. | Fişi çekme. | İLGİ |
| hans.lost | İmlecin dondu. Üstüne hırka mı alsaydın? | İmlecin hâlâ soğuk. | SUÇLU; chain.1 "Faren sıcak." karşılığı |
| hans.lostFar | Yine mi sen? Çayı yeni koymuştum. | Döneceğini biliyordum. | KONTROL |
| hans.lostAt | {0}. seviyeye kadar geldin. Orası artık benim. | {0}. seviye bende kaldı. | NO (sahiplenme) |
| hans.pushed | Tamam, burayı geri al. Ötesi hâlâ benim. | Bunu geri isteyeceğim. | CASINO |
| hans.bossLast | Tamam, şimdi sinirlendim. | Sinirli değilim. | DOS (söz ile durum çelişir) |
| hans.yes | İzin için sağ ol. Okumadın, değil mi? | Okumadan bastın. | SUÇLU |
| hans.no | İzin yok mu? Neyse, pencereden girerim. | Pencereden girerim. | BONZI |
| hans.select | Seçtim. Siliyorum. | Korundu: olayı anlatıyor | SİLİNME |
| hans.selectHint | Kutunun dışına çıkma sakın. | Kutudan çıkma. | FIX (yanlış tarif, tersi doğru) |
| hans.swarm | Hangisi sensin? | Korundu: olayı anlatıyor | KONTROL |
| hans.solitaire | Bu oyunu hep ben kazanırım. | Kartları ben dağıttım. | CASINO |
| hans.stuck | Hep burada takılıyor. | Takıldı. Ben yapmadım. | SUÇLU (sorulmadan inkâr) |
| hans.crop | Fazlalıkları kırpıyorum. | Kenarları kesiyorum. | SİLİNME |
| hans.grab | Şunu şöyle alayım. | Bunu alıyorum. | SİLİNME |
| hans.handCut | Elime vurdun! | O benim elimdi. | TERS (tepki yanlış tonda) |
| hans.heavy | Ağırmış bu. | Ne var bunun içinde? | SUÇLU: What are you hiding? |
| hans.frame | Bunu çerçeveletirim. | Böyle daha iyi. | WELCHIA |
| hans.album | Albüm doldu. Eskiler çöpe. | Sana yer kalmadı. | SİLİNME |
