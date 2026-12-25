# Modül: roblox

**Ne zaman:** Roblox'ta bir sürüm ya da yan ürün planlanıyor.

**Önce bil:** Roblox ayrı bir motordur (Luau). C# kodu, Unity sahneleri, prefab ve shader **taşınmaz**, yeniden yazılır. Taşınan: 3B asset (FBX), palet ve dokular, ses, tasarım verisi (JSON'a dışa aktarılırsa), belgeler, seviye düzeni (referans olarak). Eş zamanlı çıkış ikinci bir mühendislik hattı demektir.

**Getirdiği:** asset uygunluk kuralları · sidecar'da `roblox_ok` · veri dışa aktarım kuralı.

**Form:** B → roblox (Roblox'ta ne olacak, Luau'yu kim yazacak).

**Kurallar (Roblox mesh ve doku şartları):** mesh başına ≤ 20.000 üçgen · tek materyal ve tek UV seti · doku pratikte ≤ 1024×1024 · su geçirmez geometri · sıfır kalınlıklı yüzey yok (tek taraflı düzlemlere kalınlık ya da Roblox varyantı).

**Başlangıç kararı:** Roblox stratejisi (aynı oyun mu, yan ürün mü, kim yazacak).

**Kaynak:** create.roblox.com/docs (mesh ve texture specifications).

**Opossum'da:** kapalı (D21). Asset'lerde `roblox_ok` alanı şimdiden tutuluyor.
