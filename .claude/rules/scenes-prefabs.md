---
paths:
  - "**/*.unity"
  - "**/*.prefab"
  - "**/*.meta"
  - "**/*.asset"
---

# Sahne, prefab ve meta dosyaları

- **YAML'ı metin olarak elle düzenleme.** Değişiklik Unity üzerinden yapılır (MCP, unity CLI ya da sahne üretici kod). İstisna: tuning `.asset` dosyasında tek değer düzeltmesi.
- Koddan üretilen sahneler (PROJECT.md §4) elle değiştirilmez; değişiklik üretici koda (builder) yapılır.
- **Sıra:** başkasının `Sandbox_<Ad>.unity` sahnesini açıp kaydetme. Paylaşılan bir sahneyi (bölge sahnesi, builder) düzenlemeden önce BOARD'da kendi bölümüne `Üzerinde: <sahne>` yaz; başkası tutuyorsa dur ve sor.
- Prefab silinip yeniden yaratılmaz (GUID değişir, referanslar kopar); mevcut prefab düzenlenir.
- `.meta` asset'iyle birlikte taşınır ve commit'lenir; elle silinmez, yeniden üretilmez. Boş klasör açılmaz.
- Paylaşılan sahnede prefab-önce çalış; sahneye çok sayıda tekil obje dizme.
- Conflict'li sahne ya da prefab'ı satır satır birleştirmeye çalışma → `/git-fix` (bir tarafı seçip küçük değişikliği yeniden uygulama yöntemi).
