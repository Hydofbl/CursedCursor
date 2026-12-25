---
name: sandbox-scene
description: Kişisel deneme sahnesi. Kendi sandbox sahneni (Sandbox_<Ad>.unity) yoksa projenin sandbox tabanından (yoksa ana sahnenin kopyasından) kurar, varsa açar; ana sahnenin eski kopyasıysa tabandan yenilemeyi sorar. Başkasının sandbox'ına asla dokunmaz. Sandbox'ta çalışan işi ana ya da bölge sahnesine taşımak için /promote kullanılır.
model: sonnet
effort: low
---

# /sandbox-scene — kişisel deneme sahnesi

> Adı neden `/sandbox` değil: `/sandbox` Claude Code'un kendi komutudur (ayarları açar) ve aynı adlı skill'i gölgeler.

Adını `CLAUDE.local.md`'den al. Yoksa sor ve `/setup-check` öner. Yollar: `docs/project/PROJECT.md` §4 (ana sahne, sandbox yolu, kişisel klasör). Sahiplik: PROJECT.md §10.

1. Unity'de açık sahnede kaydedilmemiş değişiklik var mı? Kendi sandbox'ınsa kaydet. Başka bir sahneyse **kullanıcıya sor** (kaydet / vazgeç); sorusuz o sahneyi kapatma.
2. Sandbox sahnen (`…/Scenes/Sandbox/Sandbox_<Ad>.unity`) var mı?
   - **Yoksa, PROJECT.md §4 bir sandbox tabanı veriyorsa** (menü ya da kod: zemin + çekirdek prefab'lar): ana sahneyi kopyalama; tabandan yeni sahne kur, sandbox yoluna kaydet, istenen deneme istasyonlarını **prefab örneği** olarak ekle. Prefab güncellenince sandbox da güncellenir.
   - **Yoksa, taban verilmemişse:** ana sahnenin kopyasını oluştur (oyuncu karakteri, kamera, UI ve test ortamı hazır gelir). Kopyalamayı **Unity** yapsın ki `.meta` ve referanslar doğru olsun. Sırayla dene:
     a. **MCP for Unity:** `manage_asset` → `create_folder` (`Sandbox` klasörü yoksa) → `duplicate` (`path`: ana sahne, `destination`: sandbox yolu).
     b. **Kodla:** MCP `execute_code` ya da unity CLI `eval` → `AssetDatabase.CreateFolder(<Scenes klasörü>, "Sandbox")` (yoksa) + `AssetDatabase.CopyAsset(<ana sahne>, <sandbox yolu>)`.
     c. **Araçlar çalışmazsa elle (kullanıcıya adım adım söyle):** Project penceresinde Scenes klasörüne sağ tık → **Create → Folder** → adı `Sandbox` · ana sahneyi seç → **Edit → Duplicate** (Ctrl+D) → kopyayı **F2** ile `Sandbox_<Ad>` olarak adlandır → `Sandbox` klasörüne sürükle.
   - **Varsa:** aç (MCP `manage_scene` ya da Project penceresinde çift tık). PROJECT.md §4 taban veriyor ve sahne hâlâ ana sahnenin kopyasıysa (çekirdek prefab örneği yok) **sahibine sor** (AskUserQuestion): **Tabandan yenile (Önerilen)** / Şimdilik kalsın / Açık bırak.
3. Sandbox sahnesini **Build Settings'e ekleme.**
4. Kişisel deneme dosyaları (prefab, materyal) PROJECT.md §4'teki kişisel klasöre (klasörü ilk dosyayla birlikte aç; boş klasör yok).
5. BOARD'daki kendi bölümünde "Sahne sahipliği: Sandbox_<Ad>" yazdığını kontrol et.

Kurallar: yalnız **kendi** sandbox'ını aç ve kaydet. Başkasının denemesini görmek için onun **prefab**'ını kendi sandbox'ına koy.
Ana sahne koddan üretiliyorsa (PROJECT.md §4), üretimi çalıştırmadan önce sandbox'ı kaydet: üretim yeni sahne açar, kaydedilmemiş değişiklikler sorulmadan gidebilir.
Sandbox'ı yenileme (eski kopya ya da ana sahne çok değişti): yalnız sahibi ister; saklanacak denemeleri önce prefab yap, eski sahneyi Unity içinden `_ToDelete/`'e taşı (silme yok), tabandan (taban yoksa kopyayla) yeniden kur.
Çalışan işi ana ya da bölge sahnesine taşımak: `/promote`.
