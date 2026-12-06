
// App #1 - Atlas TaskFlow
// Dashboard Controller - Shared Admin / Member Access

using System;
using System.Linq;
using System.Security.Claims;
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
            string? userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            // 2. Get the user's full name from SQL Server.
            string? fullName = _settingsDb.UserSettings
                .AsNoTracking()
                .Where(s => s.UserId == userId)
                .Select(s => s.FullName)
                .FirstOrDefault();

            // 3. Send the full name to the Dashboard.
            ViewBag.FullName =
                string.IsNullOrWhiteSpace(fullName)
                    ? "Atlas User"
                    : fullName.Trim();

            // 4. Get tasks based on user permissions.
            var tasks = TaskAccess.GetVisibleTasks(
                _db,
                _teamDb,
                _identityDb,
                User);

            // 5. Get visible projects.
            var projects = TaskAccess.GetVisibleProjects(
                _db,
                User,
                tasks);

            // 6. Dashboard statistics.
            ViewBag.ActiveProjects = projects.Count(
                p => p.Status == "Active");

            ViewBag.ProjectList = projects;

            return View(tasks);
        }
    }
}
