using TaskFlow.Models;

namespace TaskFlow.Data
{
    /// <summary>
    /// Tüm uygulama verileri burada sabit olarak tanımlanır.
    /// Veritabanı kullanılmaz — tüm veriler bellek içinde tutulur.
    /// </summary>
    public static class DataStore
    {
        // ═══════════════════════════════════════════
        // KULLANICILAR
        // ═══════════════════════════════════════════
        public static List<User> Users = new()
        {
            new User { Id = 1, Name = "Halil", Role = "Proje Yöneticisi", AvatarColor = "#4F46E5" },
            new User { Id = 2, Name = "Abdullah", Role = "Geliştirici", AvatarColor = "#0891B2" },
            new User { Id = 3, Name = "Recep", Role = "Geliştirici", AvatarColor = "#059669" },
            new User { Id = 4, Name = "Turgut", Role = "Tasarımcı", AvatarColor = "#D97706" },
            new User { Id = 5, Name = "Harun", Role = "Test Uzmanı", AvatarColor = "#DC2626" }
        };

        // ═══════════════════════════════════════════
        // PROJELER
        // ═══════════════════════════════════════════
        public static List<Project> Projects = new()
        {
            new Project
            {
                Id = 1,
                Name = "E-Ticaret Yenileme",
                Description = "Mevcut e-ticaret platformunun modern bir tasarımla yeniden yapılandırılması. Responsive tasarım, ödeme entegrasyonu ve performans iyileştirmeleri hedefleniyor.",
                StartDate = new DateTime(2026, 3, 1),
                EndDate = new DateTime(2026, 6, 30),
                Status = "Active",
                ManagerId = 1,
                TeamMemberIds = new List<int> { 2, 3, 4, 5 },
                Color = "#4F46E5"
            },
            new Project
            {
                Id = 2,
                Name = "Mobil Uygulama MVP",
                Description = "Şirketin ilk mobil uygulaması için minimum uygulanabilir ürün geliştirme. iOS ve Android için cross-platform çözüm araştırılıyor.",
                StartDate = new DateTime(2026, 4, 1),
                EndDate = new DateTime(2026, 8, 15),
                Status = "Active",
                ManagerId = 1,
                TeamMemberIds = new List<int> { 1, 2, 3, 4, 5 },
                Color = "#0891B2"
            },
            new Project
            {
                Id = 3,
                Name = "API Entegrasyon Projesi",
                Description = "Üçüncü parti servislerle (ödeme, kargo, muhasebe) API entegrasyonlarının geliştirilmesi ve dokümantasyonu.",
                StartDate = new DateTime(2026, 3, 15),
                EndDate = new DateTime(2026, 5, 31),
                Status = "Active",
                ManagerId = 2,
                TeamMemberIds = new List<int> { 2, 3, 5 },
                Color = "#059669"
            }
        };

        // ═══════════════════════════════════════════
        // GÖREVLER
        // ═══════════════════════════════════════════
        public static List<TaskItem> Tasks = new()
        {
            // ─── Proje 1: E-Ticaret Yenileme ───
            new TaskItem
            {
                Id = 1, ProjectId = 1,
                Title = "Ana sayfa tasarımı",
                Description = "Yeni e-ticaret sitesinin ana sayfası için modern ve kullanıcı dostu bir tasarım oluşturulacak. Hero section, ürün vitrinleri ve kampanya alanları dahil.",
                Status = Models.TaskStatus.Done,
                Priority = TaskPriority.High,
                AssigneeId = 4,
                CreatedDate = new DateTime(2026, 3, 1),
                DueDate = new DateTime(2026, 3, 20),
                EstimatedHours = 24,
                Tags = new List<string> { "tasarım", "UI", "ana-sayfa" }
            },
            new TaskItem
            {
                Id = 2, ProjectId = 1,
                Title = "Ürün listeleme sayfası",
                Description = "Filtreleme, sıralama ve sayfalama özellikleri ile ürün listeleme sayfası geliştirme. Grid ve liste görünümü desteklenecek.",
                Status = Models.TaskStatus.Done,
                Priority = TaskPriority.High,
                AssigneeId = 2,
                CreatedDate = new DateTime(2026, 3, 5),
                DueDate = new DateTime(2026, 3, 25),
                EstimatedHours = 32,
                Tags = new List<string> { "frontend", "backend", "ürün" }
            },
            new TaskItem
            {
                Id = 3, ProjectId = 1,
                Title = "Ödeme sistemi entegrasyonu",
                Description = "Kredi kartı ve havale ile ödeme altyapısının kurulması. 3D Secure desteği ve ödeme onay sayfası dahil.",
                Status = Models.TaskStatus.InProgress,
                Priority = TaskPriority.Critical,
                AssigneeId = 3,
                CreatedDate = new DateTime(2026, 3, 10),
                DueDate = new DateTime(2026, 4, 15),
                EstimatedHours = 40,
                Tags = new List<string> { "backend", "ödeme", "güvenlik" }
            },
            new TaskItem
            {
                Id = 4, ProjectId = 1,
                Title = "Sepet ve sipariş akışı",
                Description = "Alışveriş sepeti, adres bilgileri, kargo seçimi ve sipariş özeti adımlarının geliştirilmesi.",
                Status = Models.TaskStatus.InProgress,
                Priority = TaskPriority.High,
                AssigneeId = 2,
                CreatedDate = new DateTime(2026, 3, 15),
                DueDate = new DateTime(2026, 4, 20),
                EstimatedHours = 36,
                Tags = new List<string> { "frontend", "backend", "sipariş" }
            },
            new TaskItem
            {
                Id = 5, ProjectId = 1,
                Title = "Responsive test ve düzeltmeler",
                Description = "Tüm sayfaların mobil, tablet ve masaüstü cihazlarda test edilmesi. Kırılan layout'ların düzeltilmesi.",
                Status = Models.TaskStatus.Todo,
                Priority = TaskPriority.Medium,
                AssigneeId = 5,
                CreatedDate = new DateTime(2026, 3, 20),
                DueDate = new DateTime(2026, 5, 1),
                EstimatedHours = 16,
                Tags = new List<string> { "test", "responsive", "QA" }
            },
            new TaskItem
            {
                Id = 6, ProjectId = 1,
                Title = "SEO optimizasyonu",
                Description = "Meta etiketleri, Open Graph, yapısal veri (schema.org) ve site haritası oluşturma.",
                Status = Models.TaskStatus.Todo,
                Priority = TaskPriority.Low,
                AssigneeId = 4,
                CreatedDate = new DateTime(2026, 3, 22),
                DueDate = new DateTime(2026, 5, 15),
                EstimatedHours = 12,
                Tags = new List<string> { "SEO", "meta", "optimizasyon" }
            },

            // ─── Proje 2: Mobil Uygulama MVP ───
            new TaskItem
            {
                Id = 7, ProjectId = 2,
                Title = "Teknoloji araştırması",
                Description = "React Native, Flutter ve MAUI karşılaştırması. Performans, topluluk desteği ve öğrenme eğrisi analizi.",
                Status = Models.TaskStatus.Done,
                Priority = TaskPriority.High,
                AssigneeId = 1,
                CreatedDate = new DateTime(2026, 4, 1),
                DueDate = new DateTime(2026, 4, 10),
                EstimatedHours = 16,
                Tags = new List<string> { "araştırma", "mobil", "karar" }
            },
            new TaskItem
            {
                Id = 8, ProjectId = 2,
                Title = "UI/UX wireframe tasarımı",
                Description = "Mobil uygulamanın tüm ekranları için wireframe ve kullanıcı akışı tasarımı. Figma ile hazırlanacak.",
                Status = Models.TaskStatus.Review,
                Priority = TaskPriority.High,
                AssigneeId = 4,
                CreatedDate = new DateTime(2026, 4, 5),
                DueDate = new DateTime(2026, 4, 25),
                EstimatedHours = 28,
                Tags = new List<string> { "tasarım", "UX", "wireframe" }
            },
            new TaskItem
            {
                Id = 9, ProjectId = 2,
                Title = "Kullanıcı giriş modülü",
                Description = "E-posta/şifre ile giriş, sosyal medya girişi (Google, Apple) ve şifremi unuttum akışı.",
                Status = Models.TaskStatus.InProgress,
                Priority = TaskPriority.Critical,
                AssigneeId = 2,
                CreatedDate = new DateTime(2026, 4, 10),
                DueDate = new DateTime(2026, 5, 5),
                EstimatedHours = 24,
                Tags = new List<string> { "auth", "mobil", "güvenlik" }
            },
            new TaskItem
            {
                Id = 10, ProjectId = 2,
                Title = "Push notification altyapısı",
                Description = "Firebase Cloud Messaging ile push bildirim gönderme altyapısının kurulması.",
                Status = Models.TaskStatus.Todo,
                Priority = TaskPriority.Medium,
                AssigneeId = 3,
                CreatedDate = new DateTime(2026, 4, 12),
                DueDate = new DateTime(2026, 5, 20),
                EstimatedHours = 20,
                Tags = new List<string> { "backend", "bildirim", "firebase" }
            },
            new TaskItem
            {
                Id = 11, ProjectId = 2,
                Title = "Offline veri senkronizasyonu",
                Description = "İnternet bağlantısı olmadığında verilerin yerel olarak saklanması ve bağlantı geldiğinde senkronizasyonu.",
                Status = Models.TaskStatus.Todo,
                Priority = TaskPriority.Medium,
                AssigneeId = 3,
                CreatedDate = new DateTime(2026, 4, 15),
                DueDate = new DateTime(2026, 6, 1),
                EstimatedHours = 32,
                Tags = new List<string> { "mobil", "sync", "offline" }
            },
            new TaskItem
            {
                Id = 12, ProjectId = 2,
                Title = "Beta test planı",
                Description = "Internal ve external beta test süreçlerinin planlanması. TestFlight ve Google Play Internal Testing kurulumu.",
                Status = Models.TaskStatus.Todo,
                Priority = TaskPriority.Low,
                AssigneeId = 5,
                CreatedDate = new DateTime(2026, 4, 18),
                DueDate = new DateTime(2026, 7, 1),
                EstimatedHours = 10,
                Tags = new List<string> { "test", "beta", "planlama" }
            },

            // ─── Proje 3: API Entegrasyon ───
            new TaskItem
            {
                Id = 13, ProjectId = 3,
                Title = "Ödeme API'si (iyzico)",
                Description = "iyzico ödeme API'si entegrasyonu. Sandbox test ortamı kurulumu ve ödeme akışı implementasyonu.",
                Status = Models.TaskStatus.Done,
                Priority = TaskPriority.Critical,
                AssigneeId = 2,
                CreatedDate = new DateTime(2026, 3, 15),
                DueDate = new DateTime(2026, 4, 5),
                EstimatedHours = 28,
                Tags = new List<string> { "API", "ödeme", "iyzico" }
            },
            new TaskItem
            {
                Id = 14, ProjectId = 3,
                Title = "Kargo API'si (Yurtiçi Kargo)",
                Description = "Yurtiçi Kargo API entegrasyonu. Gönderi oluşturma, takip numarası sorgulama ve webhook'lar.",
                Status = Models.TaskStatus.InProgress,
                Priority = TaskPriority.High,
                AssigneeId = 3,
                CreatedDate = new DateTime(2026, 3, 20),
                DueDate = new DateTime(2026, 4, 25),
                EstimatedHours = 20,
                Tags = new List<string> { "API", "kargo", "entegrasyon" }
            },
            new TaskItem
            {
                Id = 15, ProjectId = 3,
                Title = "Muhasebe API'si (Parasut)",
                Description = "Paraşüt e-fatura ve muhasebe API entegrasyonu. Otomatik fatura oluşturma ve stok takibi.",
                Status = Models.TaskStatus.Review,
                Priority = TaskPriority.High,
                AssigneeId = 2,
                CreatedDate = new DateTime(2026, 3, 25),
                DueDate = new DateTime(2026, 4, 30),
                EstimatedHours = 24,
                Tags = new List<string> { "API", "muhasebe", "fatura" }
            },
            new TaskItem
            {
                Id = 16, ProjectId = 3,
                Title = "API dokümantasyonu",
                Description = "Tüm entegre edilen API'ler için Swagger/OpenAPI dokümantasyonu hazırlanması.",
                Status = Models.TaskStatus.Todo,
                Priority = TaskPriority.Medium,
                AssigneeId = 2,
                CreatedDate = new DateTime(2026, 4, 1),
                DueDate = new DateTime(2026, 5, 10),
                EstimatedHours = 12,
                Tags = new List<string> { "dokümantasyon", "swagger", "API" }
            },
            new TaskItem
            {
                Id = 17, ProjectId = 3,
                Title = "Entegrasyon testleri",
                Description = "Tüm API entegrasyonlarının uçtan uca test edilmesi. Mock servisler ve test senaryoları oluşturulması.",
                Status = Models.TaskStatus.Todo,
                Priority = TaskPriority.High,
                AssigneeId = 5,
                CreatedDate = new DateTime(2026, 4, 5),
                DueDate = new DateTime(2026, 5, 15),
                EstimatedHours = 18,
                Tags = new List<string> { "test", "entegrasyon", "QA" }
            },
            new TaskItem
            {
                Id = 18, ProjectId = 3,
                Title = "Rate limiting ve hata yönetimi",
                Description = "API çağrılarında rate limiting, retry mekanizması ve merkezi hata yönetimi implementasyonu.",
                Status = Models.TaskStatus.Todo,
                Priority = TaskPriority.Medium,
                AssigneeId = 3,
                CreatedDate = new DateTime(2026, 4, 8),
                DueDate = new DateTime(2026, 5, 20),
                EstimatedHours = 14,
                Tags = new List<string> { "backend", "hata-yönetimi", "API" }
            }
        };

        // ═══════════════════════════════════════════
        // ZAMAN KAYITLARI
        // ═══════════════════════════════════════════
        public static List<TimeLog> TimeLogs = new()
        {
            // Görev 1 — Ana sayfa tasarımı (Turgut)
            new TimeLog { Id = 1, UserId = 4, TaskId = 1, Date = new DateTime(2026, 3, 2), Hours = 6, Description = "Ana sayfa wireframe çalışması" },
            new TimeLog { Id = 2, UserId = 4, TaskId = 1, Date = new DateTime(2026, 3, 4), Hours = 8, Description = "Hero section ve ürün grid tasarımı" },
            new TimeLog { Id = 3, UserId = 4, TaskId = 1, Date = new DateTime(2026, 3, 6), Hours = 5, Description = "Kampanya banner ve footer tasarımı" },
            new TimeLog { Id = 4, UserId = 4, TaskId = 1, Date = new DateTime(2026, 3, 10), Hours = 4, Description = "Tasarım revizyonları ve son düzenlemeler" },

            // Görev 2 — Ürün listeleme (Abdullah)
            new TimeLog { Id = 5, UserId = 2, TaskId = 2, Date = new DateTime(2026, 3, 6), Hours = 7, Description = "Ürün listesi API ve backend geliştirme" },
            new TimeLog { Id = 6, UserId = 2, TaskId = 2, Date = new DateTime(2026, 3, 8), Hours = 8, Description = "Filtreleme ve sıralama mekanizması" },
            new TimeLog { Id = 7, UserId = 2, TaskId = 2, Date = new DateTime(2026, 3, 11), Hours = 6, Description = "Sayfalama ve grid/liste görünümü" },
            new TimeLog { Id = 8, UserId = 2, TaskId = 2, Date = new DateTime(2026, 3, 13), Hours = 5, Description = "Responsive düzenlemeler ve bug fix" },

            // Görev 3 — Ödeme sistemi (Recep)
            new TimeLog { Id = 9, UserId = 3, TaskId = 3, Date = new DateTime(2026, 3, 12), Hours = 6, Description = "Ödeme altyapısı araştırma ve kurulum" },
            new TimeLog { Id = 10, UserId = 3, TaskId = 3, Date = new DateTime(2026, 3, 15), Hours = 8, Description = "Kredi kartı ödeme akışı geliştirme" },
            new TimeLog { Id = 11, UserId = 3, TaskId = 3, Date = new DateTime(2026, 3, 18), Hours = 7, Description = "3D Secure entegrasyonu" },

            // Görev 4 — Sepet akışı (Abdullah)
            new TimeLog { Id = 12, UserId = 2, TaskId = 4, Date = new DateTime(2026, 3, 17), Hours = 6, Description = "Sepet sayfası ve ürün yönetimi" },
            new TimeLog { Id = 13, UserId = 2, TaskId = 4, Date = new DateTime(2026, 3, 20), Hours = 7, Description = "Adres formu ve kargo seçimi" },

            // Görev 7 — Teknoloji araştırması (Halil)
            new TimeLog { Id = 14, UserId = 1, TaskId = 7, Date = new DateTime(2026, 4, 2), Hours = 4, Description = "React Native araştırması" },
            new TimeLog { Id = 15, UserId = 1, TaskId = 7, Date = new DateTime(2026, 4, 4), Hours = 5, Description = "Flutter ve MAUI karşılaştırması" },
            new TimeLog { Id = 16, UserId = 1, TaskId = 7, Date = new DateTime(2026, 4, 7), Hours = 3, Description = "Karar raporu hazırlama" },

            // Görev 8 — Wireframe (Turgut)
            new TimeLog { Id = 17, UserId = 4, TaskId = 8, Date = new DateTime(2026, 4, 6), Hours = 6, Description = "Giriş ve ana ekran wireframe" },
            new TimeLog { Id = 18, UserId = 4, TaskId = 8, Date = new DateTime(2026, 4, 9), Hours = 7, Description = "Ürün detay ve sepet ekranları" },
            new TimeLog { Id = 19, UserId = 4, TaskId = 8, Date = new DateTime(2026, 4, 12), Hours = 5, Description = "Profil ve ayarlar ekranları" },

            // Görev 9 — Giriş modülü (Abdullah)
            new TimeLog { Id = 20, UserId = 2, TaskId = 9, Date = new DateTime(2026, 4, 11), Hours = 6, Description = "E-posta/şifre giriş implementasyonu" },
            new TimeLog { Id = 21, UserId = 2, TaskId = 9, Date = new DateTime(2026, 4, 14), Hours = 5, Description = "Google OAuth entegrasyonu" },

            // Görev 13 — iyzico (Abdullah)
            new TimeLog { Id = 22, UserId = 2, TaskId = 13, Date = new DateTime(2026, 3, 16), Hours = 8, Description = "iyzico sandbox kurulumu ve test" },
            new TimeLog { Id = 23, UserId = 2, TaskId = 13, Date = new DateTime(2026, 3, 19), Hours = 7, Description = "Ödeme akışı implementasyonu" },
            new TimeLog { Id = 24, UserId = 2, TaskId = 13, Date = new DateTime(2026, 3, 22), Hours = 6, Description = "Callback ve webhook işleme" },

            // Görev 14 — Kargo API (Recep)
            new TimeLog { Id = 25, UserId = 3, TaskId = 14, Date = new DateTime(2026, 3, 22), Hours = 5, Description = "Yurtiçi Kargo API dökümantasyonu inceleme" },
            new TimeLog { Id = 26, UserId = 3, TaskId = 14, Date = new DateTime(2026, 3, 25), Hours = 7, Description = "Gönderi oluşturma endpoint geliştirme" },

            // Görev 15 — Paraşüt (Abdullah)
            new TimeLog { Id = 27, UserId = 2, TaskId = 15, Date = new DateTime(2026, 3, 28), Hours = 6, Description = "Paraşüt API bağlantı ve auth kurulumu" },
            new TimeLog { Id = 28, UserId = 2, TaskId = 15, Date = new DateTime(2026, 4, 1), Hours = 7, Description = "Fatura oluşturma ve listeleme" },

            // Görev 17 — Testler (Harun)
            new TimeLog { Id = 29, UserId = 5, TaskId = 17, Date = new DateTime(2026, 4, 8), Hours = 4, Description = "Test planı ve senaryo hazırlama" }
        };

        // ═══════════════════════════════════════════
        // BİLDİRİMLER
        // ═══════════════════════════════════════════
        public static List<Notification> Notifications = new()
        {
            new Notification
            {
                Id = 1, UserId = 3,
                Message = "\"Ödeme sistemi entegrasyonu\" görevi size atandı",
                Type = NotificationType.TaskAssigned,
                Date = new DateTime(2026, 4, 28, 9, 30, 0),
                IsRead = false,
                RelatedTaskId = 3, RelatedProjectId = 1
            },
            new Notification
            {
                Id = 2, UserId = 2,
                Message = "\"Sepet ve sipariş akışı\" görevinin deadline'ı yaklaşıyor (20 Nisan)",
                Type = NotificationType.DeadlineApproaching,
                Date = new DateTime(2026, 4, 28, 10, 0, 0),
                IsRead = false,
                RelatedTaskId = 4, RelatedProjectId = 1
            },
            new Notification
            {
                Id = 3, UserId = 1,
                Message = "Turgut \"Ana sayfa tasarımı\" görevini tamamladı",
                Type = NotificationType.TaskCompleted,
                Date = new DateTime(2026, 4, 27, 15, 45, 0),
                IsRead = true,
                RelatedTaskId = 1, RelatedProjectId = 1
            },
            new Notification
            {
                Id = 4, UserId = 4,
                Message = "Halil, wireframe tasarımına yorum bıraktı: \"Renk paleti harika olmuş!\"",
                Type = NotificationType.Comment,
                Date = new DateTime(2026, 4, 27, 11, 20, 0),
                IsRead = false,
                RelatedTaskId = 8, RelatedProjectId = 2
            },
            new Notification
            {
                Id = 5, UserId = 5,
                Message = "\"Responsive test ve düzeltmeler\" görevi size atandı",
                Type = NotificationType.TaskAssigned,
                Date = new DateTime(2026, 4, 26, 14, 0, 0),
                IsRead = true,
                RelatedTaskId = 5, RelatedProjectId = 1
            },
            new Notification
            {
                Id = 6, UserId = 2,
                Message = "Abdullah, \"Muhasebe API'si\" görevini incelemeye gönderdi",
                Type = NotificationType.TaskCompleted,
                Date = new DateTime(2026, 4, 26, 16, 30, 0),
                IsRead = false,
                RelatedTaskId = 15, RelatedProjectId = 3
            },
            new Notification
            {
                Id = 7, UserId = 1,
                Message = "\"Mobil Uygulama MVP\" projesinde 3 görev deadline'a yaklaşıyor",
                Type = NotificationType.DeadlineApproaching,
                Date = new DateTime(2026, 4, 25, 9, 0, 0),
                IsRead = true,
                RelatedProjectId = 2
            },
            new Notification
            {
                Id = 8, UserId = 3,
                Message = "\"Kargo API'si\" görevinin deadline'ı yaklaşıyor (25 Nisan)",
                Type = NotificationType.DeadlineApproaching,
                Date = new DateTime(2026, 4, 24, 10, 15, 0),
                IsRead = false,
                RelatedTaskId = 14, RelatedProjectId = 3
            },
            new Notification
            {
                Id = 9, UserId = 5,
                Message = "\"Beta test planı\" görevi size atandı",
                Type = NotificationType.TaskAssigned,
                Date = new DateTime(2026, 4, 23, 11, 0, 0),
                IsRead = true,
                RelatedTaskId = 12, RelatedProjectId = 2
            },
            new Notification
            {
                Id = 10, UserId = 1,
                Message = "Recep, \"Ödeme API'si (iyzico)\" görevini tamamladı",
                Type = NotificationType.TaskCompleted,
                Date = new DateTime(2026, 4, 22, 17, 0, 0),
                IsRead = true,
                RelatedTaskId = 13, RelatedProjectId = 3
            }
        };
    }
}
