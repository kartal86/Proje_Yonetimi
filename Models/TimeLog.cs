namespace TaskFlow.Models
{
    /// <summary>
    /// Zaman kaydı modeli — Bir görev için harcanan süreyi temsil eder
    /// </summary>
    public class TimeLog
    {
        public int Id { get; set; }

        /// <summary>Zaman kaydını giren kullanıcının ID'si</summary>
        public int UserId { get; set; }

        /// <summary>Zaman kaydının ait olduğu görev ID'si</summary>
        public int TaskId { get; set; }

        /// <summary>Çalışma tarihi</summary>
        public DateTime Date { get; set; }

        /// <summary>Harcanan süre (saat cinsinden)</summary>
        public double Hours { get; set; }

        /// <summary>Yapılan iş açıklaması</summary>
        public string Description { get; set; } = string.Empty;
    }
}
