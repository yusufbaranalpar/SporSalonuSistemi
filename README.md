# 🏋️ Spor Salonu Üyelik ve Antrenman Takip Sistemi

C# ve **.NET** kullanılarak **Nesne Yönelimli Programlama (OOP)** prensipleriyle geliştirilmiş, konsol tabanlı spor salonu üye kayıt, aidat ve Vücut Kitle İndeksi (BMI) hesaplama uygulamasıdır.

## 🚀 Özellikler

* **Üye Kayıt Yönetimi:** Standart ve VIP üyelik türlerinde yeni üye ekleme.
* **Otomatik BMI Analizi:** Boy (cm) ve kilo (kg) değerlerine göre Vücut Kitle İndeksi hesaplama ve sağlık durumu sınıflandırması (*Zayıf, Normal, Fazla Kilolu, Obezite Sınıfı*).
* **Dinamik Aidat Hesaplama:** Üyelik tipine göre temel aylık ücret ve özel antrenör ek ücretlerinin otomatik hesaplanması.
* **Anlık Üye Sayacı:** Sisteme kayıtlı toplam üye sayısının canlı takibi.

## 🛠️ Kullanılan C# ve OOP Yapıları

Proje, temel C# dil özelliklerini ve nesne yönelimli tasarım desenlerini gerçek bir senaryo üzerinde uygulamak amacıyla iki katmanlı (`SporSalonuModelleri.cs` ve `Program.cs`) olarak yapılandırılmıştır:

* **Kalıtım (Inheritance):** `Uye` ana sınıfından türetilen `StandartUye` ve `VipUye` alt sınıfları (`: base(...)`).
* **Çok Biçimlilik (Polymorphism):** `virtual` ve `override` metotlar ile üyelik tipine göre özelleşen `AylikAidatHesapla()` davranışı ve `is` pattern matching ile çalışma zamanı tip kontrolü.
* **Kapsülleme (Encapsulation):** `TemelAylikUcret` özelliğinde negatif veya sıfır değer girişini engelleyen `get/set` doğrulama blokları.
* **Struct (`VucutOlcusu`):** Boy ve kilo ölçülerini hafif değer tipi olarak tutan yapı.
* **Enum (`UyelikDurumu`):** Üyelik durumlarını (`Aktif`, `Dondurulmus`, `SuresiDolmus`) tip güvenli şekilde yöneten numaralandırma.
* **Static Sınıf (`FitnessHesaplayici`):** Nesne örneği oluşturmadan çağrılabilen BMI hesaplama metotları ve ortak `ToplamUyeSayisi` sayacı.

## 📂 Proje Yapısı

```text
SporSalonuSistemi/
├── SporSalonuModelleri.cs  # Enum, Struct, Static yardımcı sınıf ve Üye sınıf hiyerarşisi
└── Program.cs              # İnteraktif konsol menüsü ve uygulama akışı
```
