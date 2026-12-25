# DECISIONS — kararlar (açık / kapalı)

Belgelerde net olmayan bir şeyle karşılaşan Claude **tahmin yürütmez**: karar kapısıyla (CLAUDE.md §1) seçenekli soru sorar. Kararı o an çalışan kişi verir
ve buraya yazar; ilgili kişiye commit'te `Haber:` gider (haber adresleri `docs/project/PROJECT.md` §10).
Kullanıcı karar veremiyorsa satır **Açık** kalır, iş `blocked` olur. Kapanan karar "**Kapandı:** özet (kim, tarih)" olarak
yazılır; sonradan herkes değiştirebilir, değişiklik de buraya yazılır. Yeni satırı tablonun sonuna ekle.
<!-- Şablon notu: aşağıdaki başlangıç kararları her oyunda sorulur (READINESS'taki satırlarla eşleşir). Formda "Açık bırak" denen maddeleri sona ekle. Seçilmeyen modüllere ait satırları sil. -->

| No | Konu | Durum |
|----|------|-------|
| D1 | Çalışma modeli | **Kapandı (kit varsayılanı):** herkes her alanda sırayla çalışır; sıra BOARD'daki `Üzerinde:` satırı; onay yok, haber var (`Haber:` satırı). |
| D2 | Unity kimliği: Company Name, Product Name, Application Identifier | **Açık — ilk dış build'den önce.** Kayıt ve log yolu bu adlardan türer. (READINESS R1) |
| D3 | Motor ve paket sürüm politikası | **Açık.** Öneri: LTS'te kal; yükseltme kilometre taşı başına bir kez, ekip kararıyla. (R12) |
| D4 | Git LFS | **Açık — asset akışından önce.** Hangi uzantılar, kota, herkesin kurulumu. (R2) |
| D5 | Oyunun adı ve marka araştırması | **Açık.** TÜRKPATENT + WIPO (sınıf 9 ve 41). (R3) |
| D6 | Fikri mülkiyet (IP) devri | **Açık.** Yazılı devir, avukatla. (R4) |
| D7 | Lisans kaydı kuralı | **Öneri:** her dış kaynak `LICENSES.csv`'ye eklendiği gün yazılır. (R5) |
| D8 | Çok oyunculu kapsamı | **Açık.** Çevrimiçi var mı; yerel co-op ihtimali var mı. (R14) |
| D9 | Yerelleştirme altyapısı ve diller | **Açık.** Öneri: TMP + Unity Localization; ilk diller <…>. (R6) |
| D10 | Kayıt kapsamı ve standardı | **Açık.** Standart önerisi CLAUDE.md §5; kapsam tasarımla. (R10) |
| D11 | Erişilebilirlik tabanı | **Öneri:** CLAUDE.md §5 tabanı + <demo listesi>. (R9) |
| D12 | Log ve çökme raporu | **Açık — ilk dış playtest'ten önce.** (R15) |
| D13 | Analitik ve gizlilik | **Açık.** Varsayılan kapalı + açık rıza; KVKK/GDPR. (R16) |
| D14 | Sahne stratejisi | **Açık.** Sahneler elle mi kurulur, koddan mı üretilir; bölge sahneleri. |
| D15 | UI teknolojisi | **Açık.** uGUI ya da UI Toolkit; metin TMP. |
| D16 | Ses ve müzik kaynağı | **Açık.** |
| D17 | AI araçları, lisans ve mağaza beyanı | **Açık** (ai-assets modülü). |
| D18 | Yayın yolu ve takvim hedefi | **Açık.** Mağaza, sayfa, derecelendirme, festival. (R17–R19) |
