using Microsoft.AspNetCore.Mvc;
using TaskFlow.Data;

namespace TaskFlow.Controllers
{
    /// <summary>
    /// Kullanıcı controller — Profil sayfaları
    /// </summary>
    public class UserController : Controller
    {
        public IActionResult Profile(int id, int? userId)
        {
            ViewBag.ActiveUserId = userId ?? 1;
            var user = DataStore.Users.FirstOrDefault(u => u.Id == id);
            if (user == null) return NotFound();

            ViewBag.ProfileUser = user;
            ViewBag.UserTasks = DataStore.Tasks.Where(t => t.AssigneeId == id).ToList();
            ViewBag.UserTimeLogs = DataStore.TimeLogs.Where(tl => tl.UserId == id).ToList();
            ViewBag.Projects = DataStore.Projects;
            ViewBag.AllTasks = DataStore.Tasks;
            ViewBag.Users = DataStore.Users;
            return View();
        }
    }
}
