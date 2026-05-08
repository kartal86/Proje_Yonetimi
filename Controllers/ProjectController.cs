using Microsoft.AspNetCore.Mvc;
using TaskFlow.Data;
using TaskFlow.Models;

namespace TaskFlow.Controllers
{
    /// <summary>
    /// Proje controller — Proje listesi ve detay sayfaları
    /// </summary>
    public class ProjectController : Controller
    {
        public IActionResult Index(int? userId)
        {
            ViewBag.ActiveUserId = userId ?? 1;
            ViewBag.Projects = DataStore.Projects;
            ViewBag.Tasks = DataStore.Tasks;
            ViewBag.Users = DataStore.Users;
            return View();
        }

        public IActionResult Detail(int id, int? userId)
        {
            ViewBag.ActiveUserId = userId ?? 1;
            var project = DataStore.Projects.FirstOrDefault(p => p.Id == id);
            if (project == null) return NotFound();

            ViewBag.Project = project;
            ViewBag.ProjectTasks = DataStore.Tasks.Where(t => t.ProjectId == id).ToList();
            ViewBag.TimeLogs = DataStore.TimeLogs.Where(tl =>
                DataStore.Tasks.Any(t => t.ProjectId == id && t.Id == tl.TaskId)).ToList();
            ViewBag.Users = DataStore.Users;
            ViewBag.Manager = DataStore.Users.FirstOrDefault(u => u.Id == project.ManagerId);
            ViewBag.TeamMembers = DataStore.Users.Where(u => project.TeamMemberIds.Contains(u.Id)).ToList();
            return View();
        }
    }
}
