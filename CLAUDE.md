# CLAUDE.md — Proje Yönetim Uygulaması

Bu dosya, Claude Code ajanının bu projeyi nasıl geliştireceğini tanımlar.
Her oturumun başında bu dosyayı oku ve tüm kararlarda bu kurallara uy.

---

## 📌 Proje Özeti

**Ad:** TaskFlow — Web Tabanlı Proje Yönetim Uygulaması  
**Platform:** ASP.NET Core 8 MVC  
**Dil:** C# (backend) + HTML/CSS/JavaScript (frontend)  
**Veritabanı:** YOK — Tüm veriler uygulama içinde sabit (hardcoded) olarak tanımlanır  
**Amaç:** 5 kişilik küçük bir ekip için görev takibi, kanban panosu, zaman takibi ve bildirim sistemi

---

## 👥 Kullanıcılar (Hardcoded — değiştirme)

Uygulamada aşağıdaki 5 kullanıcı sabit olarak tanımlıdır.
Veritabanı bağlantısı yapma. Kullanıcılar `DataStore.cs` içinde statik liste olarak tutulur.

| ID | Ad      | Rol              | Avatar Rengi |
|----|---------|------------------|--------------|
| 1  | Halil   | Proje Yöneticisi | #4F46E5      |
| 2  | Abdullah| Geliştirici      | #0891B2      |
| 3  | Recep   | Geliştirici      | #059669      |
| 4  | Turgut  | Tasarımcı        | #D97706      |
| 5  | Harun   | Test Uzmanı      | #DC2626      |

---

## 📦 Proje Mimarisi

```
TaskFlow/
├── CLAUDE.md                    ← Bu dosya
├── TaskFlow.csproj
├── Program.cs
├── Controllers/
│   ├── HomeController.cs        ← Dashboard
│   ├── ProjectController.cs     ← Proje listesi & detay
│   ├── TaskController.cs        ← Görev CRUD işlemleri
│   ├── KanbanController.cs      ← Kanban panosu
│   └── UserController.cs        ← Kullanıcı profil sayfaları
├── Models/
│   ├── User.cs
│   ├── Project.cs
│   ├── TaskItem.cs
│   ├── TimeLog.cs
│   └── Notification.cs
├── Data/
│   └── DataStore.cs             ← TÜM sabit veriler burada
├── Views/
│   ├── Shared/
│   │   ├── _Layout.cshtml       ← Ana layout (sidebar + navbar)
│   │   └── _Notifications.cshtml
│   ├── Home/
│   │   └── Index.cshtml         ← Dashboard
│   ├── Project/
│   │   ├── Index.cshtml         ← Proje listesi
│   │   └── Detail.cshtml        ← Proje detay
│   ├── Task/
│   │   ├── Index.cshtml
│   │   └── Detail.cshtml
│   ├── Kanban/
│   │   └── Index.cshtml         ← Sürükle-bırak kanban
│   └── User/
│       └── Profile.cshtml
└── wwwroot/
    ├── css/
    │   └── site.css             ← Tüm özel stiller
    └── js/
        ├── kanban.js            ← Sürükle-bırak mantığı
        └── notifications.js     ← Bildirim sistemi
```

---

## 🗃️ Veri Modeli

### DataStore.cs — Tüm veriler burada olacak

```csharp
// Örnek yapı — ajan bunu uygulayacak
public static class DataStore
{
    public static List<User> Users = new() { ... };
    public static List<Project> Projects = new() { ... };
    public static List<TaskItem> Tasks = new() { ... };
    public static List<TimeLog> TimeLogs = new() { ... };
    public static List<Notification> Notifications = new() { ... };
}
```

### Örnek Projeler (en az 3 proje üret)
- **E-Ticaret Yenileme** — Turgut (Tasarım), Abdullah & Recep (Geliştirme), Harun (Test)
- **Mobil Uygulama MVP** — Halil yönetiminde tüm ekip
- **API Entegrasyon Projesi** — Abdullah lider, Recep & Harun dahil

### Görev Durumları (Kanban kolonları)
- `Todo` — Yapılacak
- `InProgress` — Devam Ediyor
- `Review` — İncelemede
- `Done` — Tamamlandı

### Öncelik Seviyeleri
- `Low`, `Medium`, `High`, `Critical`

---

## 🎨 Tasarım Kuralları

### Genel Stil
- **Tema:** Koyu kenar çubuğu (#1E293B), beyaz içerik alanı
- **Vurgu rengi:** #4F46E5 (indigo)
- **Font:** Sistem fontu veya Google Fonts'tan seçim yap
- **Kanban kartları:** Sürükle-bırak destekli, renkli öncelik etiketleri
- **Kullanıcı avatarları:** Baş harften oluşan renkli daireler

### Sayfa Yapısı
```
┌─────────────────────────────────────────┐
│  [Logo]  Üst Navbar  [Bildirimler] [👤] │
├──────────┬──────────────────────────────┤
│          │                              │
│ Sidebar  │   Ana İçerik Alanı           │
│ - Dash   │                              │
│ - Proj.  │                              │
│ - Kanban │                              │
│ - Ekip   │                              │
│          │                              │
└──────────┴──────────────────────────────┘
```

### Dashboard Widgetları
1. Özet kartlar (toplam görev, tamamlanan, geciken, aktif proje sayısı)
2. Son aktiviteler listesi
3. Kullanıcı bazlı görev dağılımı (mini bar chart — JS ile)
4. Yaklaşan deadline'lar

---

## ⚙️ Teknik Kurallar

### ASP.NET Core Kuralları
- .NET 8 kullan
- MVC pattern'i uygula (Controller → View → Model)
- Tag Helpers kullan (`asp-controller`, `asp-action` vb.)
- `IActionResult` döndür
- Partial view'lar küçük bileşenler için kullanılabilir

### JavaScript Kuralları
- Vanilla JS yeterli — jQuery veya React KULLANMA
- Kanban için HTML5 Drag & Drop API kullan
- Fetch API ile AJAX çağrıları yap (gerekirse)
- `document.querySelector` tercih et

### CSS Kuralları
- CSS custom properties (variables) kullan
- Flexbox ve Grid kullan
- Responsive tasarım: mobil için hamburger menü
- Bootstrap KULLANMA — sıfırdan yaz

### Güvenlik / Oturum
- Oturum yönetimi YOK — uygulamayı açan kişi istediği kullanıcı gibi görüntüleyebilir
- "Aktif kullanıcı" dropdown'dan seçilebilir (üst navbar'da)

---

## 🔔 Bildirim Sistemi

- Bildirimler `DataStore.Notifications` listesinde hardcoded
- Navbar'da zil ikonu ve badge sayısı gösterilir
- Dropdown ile son 5 bildirimi göster
- Bildirim tipleri: `TaskAssigned`, `DeadlineApproaching`, `TaskCompleted`, `Comment`

---

## ⏱️ Zaman Takibi

- Her görev için zaman girişi yapılabilir (saat cinsinden)
- `TimeLog` modeli: `{UserId, TaskId, Date, Hours, Description}`
- Kullanıcı profilinde toplam saat gösterilir
- Proje detay sayfasında proje bazlı toplam süre gösterilir

---

## 🚀 Geliştirme Sırası

Ajan aşağıdaki sırayla geliştirsin:

1. **Proje iskeletini oluştur** — `dotnet new mvc -n TaskFlow`
2. **Model sınıflarını yaz** — User, Project, TaskItem, TimeLog, Notification
3. **DataStore.cs oluştur** — Tüm sabit verileri doldur (gerçekçi veriler)
4. **_Layout.cshtml yaz** — Sidebar + Navbar + Bildirim alanı
5. **site.css yaz** — Tüm stiller
6. **Dashboard (HomeController + Index.cshtml)**
7. **Proje listesi ve detay sayfaları**
8. **Kanban panosu** — sürükle-bırak
9. **Kullanıcı profil sayfaları**
10. **Zaman takibi görünümü**
11. **Bildirim dropdown'ı**

---

## ❌ Yasaklar (Ajan Uymak Zorunda)

- Veritabanı bağlantısı KURMA (Entity Framework, SQL Server, SQLite vs.)
- Bootstrap veya diğer CSS framework'leri KULLANMA
- jQuery KULLANMA
- React/Vue/Angular KULLANMA
- `appsettings.json`'a veritabanı connection string YAZMA
- Kullanıcı kaydı / login sayfası YAPMA
- `[Authorize]` attribute KULLANMA

---

## ✅ Her Dosyayı Yazarken Kontrol Listesi

- [ ] Kod Türkçe yorum içeriyor mu?
- [ ] DataStore'dan veri çekiyor mu (DB değil)?
- [ ] Tasarım kurallarına uyuyor mu?
- [ ] Sayfa responsive mu?
- [ ] Navigation çalışıyor mu?

---

## 💬 Ajana Notlar

- Gerçekçi örnek veriler üret (tarihler, açıklamalar, süreler gerçekçi olsun)
- Her projede en az 5-6 görev olsun
- Görevler farklı durumlarda olsun (Todo, InProgress, Review, Done karışık)
- Zaman logları geçmiş tarihli olsun (örn. son 30 gün)
- Bildirimler çeşitli tipte olsun
- Tasarım modern ve profesyonel görünsün