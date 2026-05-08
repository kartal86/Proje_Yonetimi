namespace TaskFlow.Models
{
    /// <summary>
    /// Proje modeli — Bir projeyi ve ilişkili bilgilerini temsil eder
    /// </summary>
    public class Project
    {
        public int Id { get; set; }

        /// <summary>Proje adı</summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>Proje açıklaması</summary>
        public string Description { get; set; } = string.Empty;

        /// <summary>Proje başlangıç tarihi</summary>
        public DateTime StartDate { get; set; }

        /// <summary>Proje bitiş tarihi (deadline)</summary>
        public DateTime EndDate { get; set; }

        /// <summary>Projenin durumu (Active, Completed, OnHold)</summary>
        public string Status { get; set; } = "Active";

        /// <summary>Proje yöneticisinin kullanıcı ID'si</summary>
        public int ManagerId { get; set; }

        /// <summary>Projeye atanan ekip üyelerinin ID listesi</summary>
        public List<int> TeamMemberIds { get; set; } = new();

        /// <summary>Proje rengi (kartlar ve etiketler için)</summary>
        public string Color { get; set; } = "#4F46E5";
    }
}
