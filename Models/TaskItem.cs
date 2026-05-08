namespace TaskFlow.Models
{
    /// <summary>
    /// Görev durumları — Kanban kolonlarını temsil eder
    /// </summary>
    public enum TaskStatus
    {
        Todo,        // Yapılacak
        InProgress,  // Devam Ediyor
        Review,      // İncelemede
        Done         // Tamamlandı
    }

    /// <summary>
    /// Görev öncelik seviyeleri
    /// </summary>
    public enum TaskPriority
    {
        Low,       // Düşük
        Medium,    // Orta
        High,      // Yüksek
        Critical   // Kritik
    }

    /// <summary>
    /// Görev modeli — Bir projedeki tekil görevi temsil eder
    /// </summary>
    public class TaskItem
    {
        public int Id { get; set; }

        /// <summary>Görevin ait olduğu proje ID'si</summary>
        public int ProjectId { get; set; }

        /// <summary>Görev başlığı</summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>Görev açıklaması</summary>
        public string Description { get; set; } = string.Empty;

        /// <summary>Görev durumu (Kanban kolonu)</summary>
        public TaskStatus Status { get; set; } = TaskStatus.Todo;

        /// <summary>Görev önceliği</summary>
        public TaskPriority Priority { get; set; } = TaskPriority.Medium;

        /// <summary>Göreve atanan kullanıcının ID'si</summary>
        public int AssigneeId { get; set; }

        /// <summary>Görevin oluşturulma tarihi</summary>
        public DateTime CreatedDate { get; set; }

        /// <summary>Görevin bitiş tarihi (deadline)</summary>
        public DateTime DueDate { get; set; }

        /// <summary>Tahmini süre (saat)</summary>
        public double EstimatedHours { get; set; }

        /// <summary>Görev etiketleri</summary>
        public List<string> Tags { get; set; } = new();
    }
}
