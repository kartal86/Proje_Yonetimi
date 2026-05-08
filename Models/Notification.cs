namespace TaskFlow.Models
{
    /// <summary>
    /// Bildirim tipleri
    /// </summary>
    public enum NotificationType
    {
        TaskAssigned,         // Görev atandı
        DeadlineApproaching,  // Deadline yaklaşıyor
        TaskCompleted,        // Görev tamamlandı
        Comment              // Yorum yapıldı
    }

    /// <summary>
    /// Bildirim modeli — Kullanıcıya gönderilen bildirimleri temsil eder
    /// </summary>
    public class Notification
    {
        public int Id { get; set; }

        /// <summary>Bildirimin gönderildiği kullanıcının ID'si</summary>
        public int UserId { get; set; }

        /// <summary>Bildirim mesajı</summary>
        public string Message { get; set; } = string.Empty;

        /// <summary>Bildirim tipi</summary>
        public NotificationType Type { get; set; }

        /// <summary>Bildirim tarihi</summary>
        public DateTime Date { get; set; }

        /// <summary>Okundu mu?</summary>
        public bool IsRead { get; set; } = false;

        /// <summary>İlgili görevin ID'si (varsa)</summary>
        public int? RelatedTaskId { get; set; }

        /// <summary>İlgili projenin ID'si (varsa)</summary>
        public int? RelatedProjectId { get; set; }
    }
}
