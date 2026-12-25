# DEFINITION OF DONE — "bitti" ne demek

İnceleme **riskle orantılıdır**. Her değişikliğe dört yardımcı çağırmak kullanım limitini bitirir;
küçük işe küçük kontrol, büyük işe tam kontrol uygulanır. "Derlendi" **asla tek başına "bitti" değildir.**
Boyu yönetmen seçer (CLAUDE.md §2); bu dosya her boyda neyin "bitti" sayıldığını söyler.
Haber adresleri ve projeye özgü kapsam kuralı: `docs/project/PROJECT.md` §9–§10.

## Seviyeler
| Seviye | Örnek | Gerekenler |
|---|---|---|
| **S — küçük** | Tuning değeri, metin, tek prefab ayarı, belge düzeltmesi, nedeni belli hata | Derleme ve console temiz · kısa oyun kontrolü (gerekiyorsa) · günlüğe bir satır |
| **M — orta** | Var olan sistemlerle kurulan küçük mekanik ya da var olana ek (public API ve sözleşme değişmeden, tek oturumda), nedeni belirsiz hata, yeni asset prefab'ı, UI ekranı | Aşağıdaki **hızlı yol** + ilgili kural dosyasına uygunluk (asset → asset-checker; UI → art-director UI modu + çözünürlük ve uzun-dil/pseudo-locale testi; his değiştiyse `/polish-pass`) + temel kurallar (CLAUDE.md §5) ihlali yok + qa-tester **yalnız dokunulan kesişimler** için |
| **L — büyük** | Yeni sistem; public API ya da CONTRACTS değişikliği; sahne yapısı; kayıt biçimi; birden çok hat, kişi ya da oturum gerektiren iş | Aşağıdaki tam akış (`/mechanic`; çok parçalıysa `/director` iş kartıyla) |

## Hızlı yol (M)
1. **Mini ticket, sohbette** (dosya açılmaz), beş satır: ne · nerede (sistem, dosya, sahne) · kabul ölçütü (oyuncu ne görecek) · ayar değerleri (tuning'de, varsayılanıyla) · risk (hangi kesişime dokunuyor). Tasarım kaynağı varsa atfını yaz; yoksa karar kapısı (CLAUDE.md §1). Kaynaklarda olmayan ekleme DECISIONS'a, commit'e tasarımın haber adresine `Haber:`.
2. Mini ticket'ı göster ve devam et (ilerleme izni sorulmaz). BOARD'da `Üzerinde:`; uygulama **kendi sandbox sahnende**; değerler tuning dosyasında; temel kurallar uygulanmış.
3. Derle, console temiz. Kısa oynanış dizisi; saf mantıksa EditMode testi. Testler kapsamla koşar (aşağıda **Test kapsamı**).
4. Dokunduğu kesişim varsa (CONTRACTS §9) qa-tester yalnız onlar için. His değiştiyse `/polish-pass`.
5. Kullanıcı sandbox'ta oynar; beğenmezse bir tur daha. Sonra `/promote` (gerekiyorsa) · günlük · `/wrap-up`.
6. **Manifest:** mekanikse feature_manifest satırı (yoksa açılır): `todo`/`proto` → `impl` → `tested` (3–4. adım geçti) → `done` (oyun testi geçti). `spec` ve `approved` atlanır: mini ticket sohbettedir.

Yolda public API, CONTRACTS, sahne yapısı ya da kayıt biçimi değişmesi gerekirse iş L olur: dur, nedenini söyle, karar kapısıyla sor (küçült / tam akış / açık bırak).

## L akışı (`/mechanic` bunu uygular)
1. **Ticket** (`docs/engineering/TICKET_TEMPLATE.md`) — game-designer yazar; kaynak PROJECT.md §8'deki tasarım belgeleri + GAMEPLAY_RULES; açık noktalar karar kapısıyla sorulur (CLAUDE.md §1), cevaplanmayan DECISIONS'a OPEN.
2. **İnsan onayı #1:** işi yapan kişi ticket'ı onaylar (tasarım kaynaklara uyuyor mu). Kaynaklarda olmayan ekleme varsa karar DECISIONS'a, commit'e tasarımın haber adresine `Haber:`.
3. **gameplay-architect** planı inceler: mevcut sistemle yapılabilir mi, sözleşme değişiyor mu, nereye yazılacak.
4. **İnsan onayı #2** (yalnız public API / CONTRACTS / sahne yapısı / kayıt biçimi değişiyorsa): işi yapan kişi; CONTRACTS aynı işte güncellenir, commit'e kodun haber adresine `Haber:`.
5. Uygulama **kendi sandbox sahnende**. Derleme ve console temiz. Temel kurallar (kültür, metin anahtarı, girdi eylemleri, kayıt sürümü) uygulanmış.
6. Testler: saf mantık için EditMode testi (mümkünse) + oynanış dizisi ya da PlayMode testi; kapsam aşağıdaki **Test kapsamı**na göre.
7. **qa-tester:** ticket'taki kabul kriterleri + CONTRACTS §9'daki ilgili kesişimler + soft-lock kontrolü.
8. **`/polish-pass`** → feel-director GEÇTİ (his).
9. Performans: değişen kod için perf kuralları (Update'te bellek ayırma yok vb.); büyük sistemde `/perf-check`.
10. **İnsan onayı #3:** oyun testi. Test geçti ama his kötüyse **insan reddeder** (kapsam kuralı PROJECT.md §9).
11. `/promote` → ana sahne · feature_manifest `done` · günlük · `/wrap-up`.

## Test kapsamı
Her değişiklikten sonra yalnız kapsamdaki testler koşar: **dokunulan sistemin test sınıfları** (filtreyle) + **bütün EditMode testleri** (hızlı) + sahne duman testi.
Değişiklik bir sisteme dokunmuyorsa o sistemin testleri koşmaz (ör. bir menü değişikliği animasyon testlerini çalıştırmaz).
**Bütün PlayMode koşusu** yalnız şu durumlarda: L iş (birden çok sistem) · paylaşılan altyapıya dokunan değişiklik · dış build'den önce.
Sistem → test sınıfı listesi, paylaşılan altyapı ve süreler: PROJECT.md §5.

## UI için "bitti"
art-director (UI modu) GEÇTİ + UI_RULES §2 çözünürlüklerinde taşma yok + **pseudo-locale ve en uzun dilde** taşma, kesilme, üst üste binme yok + görünen her metin anahtardan + gamepad ile gezilebilir + `/polish-pass` (hareket varsa).

## Asset için "bitti"
`final` = asset-checker 8 kontrol ✅ + art-director oyun içinde GEÇTİ (+ hareketliyse feel-director) + dış kaynaklıysa lisans kaydında satırı var. Bkz. `docs/pipeline/PIPELINE.md`.

## İnsan onayı gereken anlar (Claude kendi başına geçemez; onaylayan o an çalışan kişidir)
Ticket onayı (L) · L işin kapsam planı (`/director`) · public API / CONTRACTS / sahne yapısı / kayıt biçimi değişikliği · kapsamdan çıkarma ya da kesme · paylaşılan sahneye taşıma ·
her türlü silme · Unity sürümü, paket ya da Company/Product adı değişikliği · demo build'i · DECISIONS'ta bir kararı kapatmak · çekirdek dosya değişikliği (`/kit-change`).

## Claude kendi başına ilerleyebilir (ilerleme izni sorulmaz)
Onaylı ticket ya da mini ticket içinde uygulama · kendi sandbox'ında deneme · test yazma ve koşma · belge, manifest ve iş kartı güncelleme ·
S seviyesi işler · rapor ve öneri yazma · karar kapısının C durumu (küçük teknik seçimler).

## Kendi işini kendisi onaylayamaz
L'de kodu yazan oturum o kodun **QA ve his** kararını kendi vermez: qa-tester ve feel-director ayrı bağlamda bakar. Her boyda son söz insanın oyun testidir.
