# ARCHITECTURE — kod mimarisi

> **Durum: TASLAK.** §1 bugünkü gerçek durumdur. §2 önerilerdir; ilk büyük inceleme doğrular ya da değiştirir, karar veren DECISIONS'a yazar ve herkese haber verir.
> **Karardan önce bu önerilere göre kod taşınmaz, bölünmez, yeniden yazılmaz.**

## 1. Bugünkü durum (<tarih>)
- Sahneler ve üretim yöntemi: <…>
- Kod yerleşimi ve asmdef: <…>
- Büyük sınıflar ve sıcak noktalar: <…>
- İyi temeller (korunacak): <…>
- Yok olanlar: <…>

## 2. Önerilen hedef (TASLAK)
### 2.1 Sistem haritası ve bağımlılık yönü
<Core → World → (Interaction, Player, NPC) → Progression → UI / Platform; alt katman üst katmanı tanımaz, döngü yasak.>
### 2.2 Assembly definition planı (aşamalı, her adım derlenebilir)
### 2.3 Durum modeli
### 2.4 Etkileşim sözlüğü
### 2.5 Olaylar ve dünya durumu
### 2.6 Veri (tanım SO) ve çalışma anı durumu
### 2.7 Sahneler
### 2.8 Kayıt (JSON + saveVersion + göç; CLAUDE.md §5)
### 2.9 Testler (asmdef + 4 duman testi: READINESS R11)
