---
name: promote
description: Sandbox'ta çalışan bir asset'i, prefab'ı, mekaniği ya da bulmaca kurgusunu ana sahneye veya bir bölge sahnesine güvenle taşır. Önce hazır mı diye bakar, hedef sahneyi BOARD'da başkası tutuyor mu kontrol eder, prefab-önce yerleştirir. Ana sahne koddan (builder) üretiliyorsa oraya elle koymaz, değişikliği builder koduna yapar. Argüman olarak taşınacak şeyi alır (örn. /promote <asset ID>).
argument-hint: "<asset ID | F-xxx | bulmaca id>"
effort: medium
---

# /promote <şey> — sandbox'tan ana ya da bölge sahnesine

Ön koşul: iş kendi sandbox sahnende (`/sandbox-scene`) çalışıyor. Sahneler ve üretim yöntemi: `docs/project/PROJECT.md` §4. Sıra ve haber: PROJECT.md §10.

1. **Hazır mı?** Asset ise manifest'te `checked`. Mekanik ya da bulmaca ise boyuna göre (`docs/engineering/DEFINITION_OF_DONE.md`): L → qa-tester geçmiş ve `/polish-pass` GEÇTİ; M (hızlı yol) → derleme temiz, test geçti, dokunulan kesişim varsa qa-tester geçti. Her durumda insan sandbox'ta denemiş. Değilse dur, eksik adımı söyle.
2. **Hedef ve sıra:** hedef sahne hangisi, BOARD'da başkası tutuyor mu (`Üzerinde`)?
   - Hedef **koddan üretilen** bir sahneyse (PROJECT.md §4) → elle yerleştirme **yok** (yeniden üretimde kaybolur). Değişiklik üretici koda (builder) girer: BOARD'da `Üzerinde: builder` yaz (başkası tutuyorsa dur), builder'a ekle, açık sahneyi kaydedip sahneyi yeniden üret, commit'e builder'ın haber adresine `Haber:` yaz.
   - Hedef elle kurulan bir sahneyse (bölge sahnesi): başkası tutuyorsa → dur, kullanıcıya söyle (o bitirince sıra sende). Kimse tutmuyorsa kendi bölümüne `Üzerinde: <sahne>` yaz.
3. **Prefab-önce:** sandbox'taki kurguyu önce prefab yap (tekil objeleri tek tek kopyalama). Hedef sahneye prefab'ı yerleştir.
4. Sahne YAML'ını kopyala-yapıştır ile taşıma **yok**; işlem Unity içinde yapılır.
5. Kaydet → derleme ve console temiz → hedef sahnede kısa oyun kontrolü.
6. Manifest durumu (`placed` / `done`), BOARD "Biten işler", günlük → `/wrap-up`.
