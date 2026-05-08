namespace TaskFlow.Models
{
    /// <summary>
    /// Kullanıcı modeli — Ekip üyelerini temsil eder
    /// </summary>
    public class User
    {
        public int Id { get; set; }

        /// <summary>Kullanıcının adı</summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>Kullanıcının rolü (Proje Yöneticisi, Geliştirici, Tasarımcı, Test Uzmanı)</summary>
        public string Role { get; set; } = string.Empty;

        /// <summary>Avatar arka plan rengi (hex kodu)</summary>
        public string AvatarColor { get; set; } = "#4F46E5";

        /// <summary>Kullanıcının baş harfini döndürür (avatar için)</summary>
        public string Initials => !string.IsNullOrEmpty(Name) ? Name[0].ToString().ToUpper() : "?";
    }
}
