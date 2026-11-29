
// App #1 - Atlas TaskFlow
// Dashboard Controller - Shared Admin / Member Access
// Sprint 7 - Personalized Welcome Name

using System;
using System.Linq;
using Atlas_TaskFlow_App.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Atlas_TaskFlow_App.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly TaskFlowDbContext _db;
        private readonly TeamDataContext _teamDb;
        private readonly ApplicationDbContext _identityDb;
        private readonly UserSettingsDataContext _settingsDb;

        public DashboardController(
            TaskFlowDbContext db,
            TeamDataContext teamDb,
            ApplicationDbContext identityDb,
            UserSettingsDataContext settingsDb)
        {
            _db = db;
            _teamDb = teamDb;
            _identityDb = identityDb;
            _settingsDb = settingsDb;
        }

        [HttpGet]
        public IActionResult Index()
        {
            // 1. Get the current user's ID.

            string userId = TaskAccess.CurrentUserId(User);


            // 2. Retrieve the user's full name.

            string? fullName = _settingsDb.UserSettings
                .AsNoTracking()
                .Where(s => s.UserId == userId)
                .Select(s => s.FullName)
                .FirstOrDefault();


            // 3. Send the name to the Dashboard View.

            ViewBag.DisplayName =
                string.IsNullOrWhiteSpace(fullName)
                    ? "Atlas User"
                    : fullName.Trim();


            // 4. Retrieve visible tasks.

            var tasks = TaskAccess.GetVisibleTasks(
                _db,
                _teamDb,
                _identityDb,
                User);


            // 5. Retrieve visible projects.

            var projects = TaskAccess.GetVisibleProjects(
                _db,
                User,
                tasks);


            // 6. Calculate dashboard statistics.

            ViewBag.ActiveProjects = projects.Count(
                p => p.Status == "Active");

            ViewBag.ProjectList = projects;


            // 7. Return the Dashboard View.

            return View(tasks);
        }
    }
}
