# Modül: ui-figma

**Ne zaman:** arayüz Figma'da tasarlanıp Unity'de kuruluyor.

**Getirdiği:** `/ui-lane` (art-director'ın UI modu ve UI_RULES çekirdekte).

**PROJECT.md:** §7 UI satırı (UI teknolojisi, UI kiti bileşenleri, prefab yolu, Figma dosyası).

**Form:** B → ui-figma (Figma dosyası, ana çözünürlük, en küçük hedef ekran, mevcut UI kiti).

**Hazırlık:** R6 (yerelleştirmeye hazır UI) · R9 (erişilebilirlik) · R8 (gamepad gezinme, tuş ikonları).

**Başlangıç kararları:** UI teknolojisi (uGUI ya da UI Toolkit; metin için TextMeshPro) · Figma dosya ve sayfa düzeni · ikon seti (cihaz ikonları).

**Kurallar:**
- Her ekran Figma'da üç çerçevede: 16:9 (1920×1080), 16:10 (1280×800), 4:3. Metin kutuları en uzun dile göre.
- Figma'daki Auto Layout ve Constraints, Unity'deki layout grupları ve anchor'larla aynı mantıkta kurulur.
- Yeni UI sıfırdan değil, projenin UI kiti genişletilerek yapılır.
- Her ekrandan önce HUD-less testi: bilgi dünyada anlatılabiliyorsa UI yapılmaz.

**Dikkat:** UI hattı Figma MCP'si olan bilgisayarda çalışır. Figma'daki metin katmanlarına anahtar adını not etmek (`ui.pause.resume`) Unity'de eşlemeyi kolaylaştırır.

**Opossum'da:** açık. uGUI + UiKit, TMP (Noto Sans, D137) ve Localization (D10) kuruldu; uzama testi `TextStretchTests`.
