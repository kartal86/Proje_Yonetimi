using Microsoft.AspNetCore.Mvc;
using TaskFlow.Data;
using TaskFlow.Models;

namespace TaskFlow.Controllers
{
    /// <summary>
    /// Dashboard controller — Ana sayfa istatistiklerini ve özet bilgileri gösterir
    /// </summary>
    public class HomeController : Controller
    {
        public IActionResult Index(int? userId)
        {
            // Aktif kullanıcı
            var activeUserId = userId ?? 1;
            ViewBag.ActiveUserId = activeUserId;

            // Genel istatistikler
            var tasks = DataStore.Tasks;
            ViewBag.TotalTasks = tasks.Count;
            ViewBag.CompletedTasks = tasks.Count(t => t.Status == Models.TaskStatus.Done);
            ViewBag.InProgressTasks = tasks.Count(t => t.Status == Models.TaskStatus.InProgress);
            ViewBag.ActiveProjects = DataStore.Projects.Count(p => p.Status == "Active");

            // Geciken görevler (deadline geçmiş ve tamamlanmamış)
            var today = DateTime.Now;
            ViewBag.OverdueTasks = tasks.Count(t => t.DueDate < today && t.Status != Models.TaskStatus.Done);

            // Yaklaşan deadline'lar (önümüzdeki 14 gün)
            ViewBag.UpcomingDeadlines = tasks
                .Where(t => t.DueDate >= today && t.DueDate <= today.AddDays(14) && t.Status != Models.TaskStatus.Done)
                .OrderBy(t => t.DueDate)
                .ToList();

            // Kullanıcı bazlı görev dağılımı
            ViewBag.UserTaskCounts = DataStore.Users.Select(u => new
            {
                User = u,
                Count = tasks.Count(t => t.AssigneeId == u.Id),
                DoneCount = tasks.Count(t => t.AssigneeId == u.Id && t.Status == Models.TaskStatus.Done)
            }).ToList();

            // Son aktiviteler (en son zaman logları)
            ViewBag.RecentActivities = DataStore.TimeLogs
                .OrderByDescending(t => t.Date)
                .Take(8)
                .Select(tl => new
                {
                    TimeLog = tl,
                    User = DataStore.Users.FirstOrDefault(u => u.Id == tl.UserId),
                    Task = DataStore.Tasks.FirstOrDefault(t => t.Id == tl.TaskId)
                })
                .ToList();

            // Projeler
            ViewBag.Projects = DataStore.Projects;
            ViewBag.Users = DataStore.Users;
            ViewBag.AllTasks = tasks;

            return View();
        }
    }
}
