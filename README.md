# ⚖️ Hukuk Sistemi - Avukat & Müvekkil Yönetim Portalı

Modern, güvenli ve kullanıcı dostu bir hukuk bürosu yönetim ve müvekkil portalı projesi. Bu proje, avukatların ve müvekkillerin iletişimini, dosya paylaşımlarını ve yönetim süreçlerini dijitalleştirmek amacıyla geliştirilmiştir.

## 🚀 Özellikler

*   **Kullanıcı Yetkilendirme (Auth):** SHA-256 şifreleme ve Cookie bazlı güvenli giriş/çıkış mekanizması.
*   **Rol Bazlı Erişim (RBAC):** Admin ve Müvekkil olmak üzere ayrıştırılmış yetkilendirme altyapısı.
*   **Profil & Dosya Yönetimi:** Kullanıcı profil güncelleme ve 300 MB'a kadar desteklenen büyük boyutlu dosya/profil resmi yükleme özelliği (`IFormFile` & Multipart yapı).
*   **Modern Arayüz:** Koyu/Aydınlık (Dark/Light) tema desteği ve "Glassmorphism" (cam efekti) tabanlı şık, duyarlı (responsive) tasarım.
*   **Şifre Sıfırlama:** SMTP entegrasyonu ile e-posta üzerinden güvenli şifre yenileme sistemi.

## 🛠️ Kullanılan Teknolojiler

**Backend:**
*   C# & .NET (ASP.NET Core MVC & Web API)
*   Entity Framework Core (Code-First Yaklaşımı)
*   MS SQL Server
*   Katmanlı Mimari (N-Tier Architecture)

**Frontend:**
*   HTML5, CSS3, JavaScript
*   Bootstrap 5
*   jQuery

## 🏗️ Mimari Yapı

Proje, sürdürülebilirlik ve genişletilebilirlik prensiplerine uygun olarak ayrılmış katmanlardan oluşmaktadır:
*   **API Projesi:** Veritabanı işlemleri, güvenlik politikaları ve dışarıya açılan servislerin (Endpoint) yönetildiği merkez.
*   **Web (MVC) Projesi:** Kullanıcı arayüzü (Views) ve API ile haberleşen Controller'ların bulunduğu sunum katmanı.

## ⚙️ Kurulum ve Çalıştırma

Projeyi kendi bilgisayarınızda çalıştırmak için aşağıdaki adımları izleyin:

1. **Projeyi Klonlayın:**
   ```bash
   git clone [https://github.com/kullaniciadiniz/hukuk-sistemi.git](https://github.com/kullaniciadiniz/hukuk-sistemi.git)
Veritabanı Bağlantısını Ayarlayın:
API projesinin içindeki appsettings.json dosyasında bulunan ConnectionStrings bölümünü kendi yerel SQL Server bilgilerinize göre güncelleyin.

Migration İşlemleri (Veritabanını Oluşturma):
Visual Studio'da Package Manager Console (PMC) üzerinden API veya Data projesini seçerek aşağıdaki komutu çalıştırın:

Bash
Update-Database
Projeyi Başlatın:
Aynı anda hem API hem de Web projesinin çalışması gerekmektedir. Visual Studio'da çözüme (Solution) sağ tıklayıp "Set Startup Projects" menüsünden "Multiple startup projects" seçeneğini işaretleyin. Hem API hem de Web projesini "Start" konumuna getirip projeyi çalıştırın.
<img width="1685" height="898" alt="Ekran görüntüsü 2026-07-21 110914" src="https://github.com/user-attachments/assets/220f27c2-de65-4dcf-8687-45573bee3779" />
<img width="1668" height="900" alt="Ekran görüntüsü 2026-07-21 110856" src="https://github.com/user-attachments/assets/e0bc9514-163e-49b7-acc6-5cfa670668ea" />
<img width="1878" height="887" alt="Ekran görüntüsü 2026-07-21 110837" src="https://github.com/user-attachments/assets/860eb734-3360-4a4e-8fd4-cd5984a770c5" />
<img width="1640" height="896" alt="Ekran görüntüsü 2026-07-21 110808" src="https://github.com/user-attachments/assets/edafd2e5-4146-4a45-817c-dabf54c91e9e" />

