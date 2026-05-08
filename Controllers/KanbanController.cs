using Microsoft.AspNetCore.Mvc;
using TaskFlow.Data;
using TaskFlow.Models;

namespace TaskFlow.Controllers
{
    /// <summary>
    /// Kanban controller — Sürükle-bırak kanban panosu
    /// </summary>
    public class KanbanController : Controller
    {
        public IActionResult Index(int? projectId, int? userId)
        {
            ViewBag.ActiveUserId = userId ?? 1;
            ViewBag.Projects = DataStore.Projects;
            ViewBag.SelectedProjectId = projectId;
            ViewBag.Users = DataStore.Users;

            // Proje filtresi uygula
            var tasks = projectId.HasValue
                ? DataStore.Tasks.Where(t => t.ProjectId == projectId.Value).ToList()
                : DataStore.Tasks;

            ViewBag.TodoTasks = tasks.Where(t => t.Status == Models.TaskStatus.Todo).ToList();
            ViewBag.InProgressTasks = tasks.Where(t => t.Status == Models.TaskStatus.InProgress).ToList();
            ViewBag.ReviewTasks = tasks.Where(t => t.Status == Models.TaskStatus.Review).ToList();
            ViewBag.DoneTasks = tasks.Where(t => t.Status == Models.TaskStatus.Done).ToList();

            return View();
        }

        /// <summary>
        /// AJAX ile görev durumu güncelleme
        /// </summary>
        [HttpPost]
        public IActionResult UpdateStatus(int taskId, string status)
        {
            var task = DataStore.Tasks.FirstOrDefault(t => t.Id == taskId);
            if (task == null) return NotFound();

            // String'den enum'a çevir
            if (Enum.TryParse<Models.TaskStatus>(status, out var newStatus))
            {
                task.Status = newStatus;
                return Json(new { success = true });
            }
            return BadRequest();
        }
    }
}
