using Microsoft.AspNetCore.Mvc;
using TaskFlow.Data;

namespace TaskFlow.Controllers
{
    [Route("api/taskflow")]
    public class ApiController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return Json(new
            {
                users = DataStore.Users,
                projects = DataStore.Projects,
                tasks = DataStore.Tasks,
                timeLogs = DataStore.TimeLogs,
                notifications = DataStore.Notifications
            });
        }
    }
}
