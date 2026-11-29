
// App #1 - Atlas TaskFlow
// Sprint 7 - Improved Team Member Management

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

using Atlas_TaskFlow_App.Data;
using Atlas_TaskFlow_App.Models;
using Atlas_TaskFlow_App.ViewModels;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Atlas_TaskFlow_App.Controllers
{
    [Authorize]
    public class WorkspaceController : Controller
    {
        private readonly TaskFlowDbContext _db;
        private readonly TeamDataContext _team;
        private readonly ApplicationDbContext _identity;
        private readonly UserSettingsDataContext _settings;


        public WorkspaceController(
            TaskFlowDbContext db,
            TeamDataContext team,
            ApplicationDbContext identity,
            UserSettingsDataContext settings)
        {
            _db = db;
            _team = team;
            _identity = identity;
            _settings = settings;
        }


        private string CurrentUserId()
        {
            return TaskAccess.CurrentUserId(User);
        }


        // ==========================================
        // 1. TEAM TASKS - ADMIN ONLY
        // ==========================================

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult TeamTasks(
            string? search,
            int? projectId,
            int? memberId,
            string? priority,
            string? status)
        {
            string userId = CurrentUserId();

            var projects = _db.Projects
                .AsNoTracking()
                .Where(p => p.OwnerUserId == userId)
                .OrderBy(p => p.Name)
                .ToList();


            var tasks = _db.Tasks
                .AsNoTracking()
                .Include(t => t.Project)
                .Where(t =>
                    t.Project != null &&
                    t.Project.OwnerUserId == userId)
                .OrderBy(t => t.DueDate)
                .ToList();


            var members = _team.TeamMembers
                .AsNoTracking()
                .Where(m =>
                    m.OwnerUserId == userId &&
                    m.IsActive)
                .OrderBy(m => m.FullName)
                .ToList();


            int[] taskIds = tasks
                .Select(t => t.TaskId)
                .ToArray();


            var assignments = _team.TaskAssignments
                .AsNoTracking()
                .Where(a =>
                    taskIds.Contains(a.TaskId) &&
                    a.Member.OwnerUserId == userId)
                .ToList();


            var assignmentMap = assignments
                .ToDictionary(
                    a => a.TaskId,
                    a => a.MemberId);


            var membersById = members
                .ToDictionary(m => m.MemberId);


            var allRows =
                new List<TeamTaskRowViewModel>();


            foreach (var task in tasks)
            {
                int? assignedMemberId =
                    assignmentMap.TryGetValue(
                        task.TaskId,
                        out int foundMemberId)
                    ? foundMemberId
                    : null;


                string assignedName = "Unassigned";


                if (assignedMemberId.HasValue &&
                    membersById.TryGetValue(
                        assignedMemberId.Value,
                        out var assignedMember))
                {
                    assignedName =
                        assignedMember.FullName;
                }


                allRows.Add(new TeamTaskRowViewModel
                {
                    TaskId = task.TaskId,
                    Title = task.Title,
                    ProjectId = task.ProjectId,

                    ProjectName =
                        task.Project?.Name
                        ?? "Unknown Project",

                    DueDate = task.DueDate,
                    Priority = task.Priority,
                    Status = task.Status,

                    MemberId = assignedMemberId,
                    AssigneeName = assignedName
                });
            }


            IEnumerable<TeamTaskRowViewModel> filtered =
                allRows;


            if (!string.IsNullOrWhiteSpace(search))
            {
                string term = search.Trim();

                filtered = filtered.Where(t =>
                    t.Title.Contains(
                        term,
                        StringComparison.OrdinalIgnoreCase) ||

                    t.ProjectName.Contains(
                        term,
                        StringComparison.OrdinalIgnoreCase) ||

                    t.AssigneeName.Contains(
                        term,
                        StringComparison.OrdinalIgnoreCase));
            }


            if (projectId.HasValue)
            {
                filtered = filtered.Where(t =>
                    t.ProjectId == projectId.Value);
            }


            if (memberId.HasValue)
            {
                filtered = memberId.Value == 0

                    ? filtered.Where(t =>
                        !t.MemberId.HasValue)

                    : filtered.Where(t =>
                        t.MemberId == memberId.Value);
            }


            if (!string.IsNullOrWhiteSpace(priority))
            {
                filtered = filtered.Where(t =>
                    t.Priority == priority);
            }


            if (!string.IsNullOrWhiteSpace(status))
            {
                filtered = filtered.Where(t =>
                    t.Status == status);
            }


            var model = new TeamTasksPageViewModel
            {
                AllTasks = allRows,
                Tasks = filtered.ToList(),

                Members = members,
                Projects = projects,

                Statuses = allRows
                    .Select(t => t.Status)
                    .Distinct()
                    .OrderBy(s => s)
                    .ToList(),

                Priorities = allRows
                    .Select(t => t.Priority)
                    .Distinct()
                    .OrderBy(p => p)
                    .ToList(),

                Search = search ?? "",
                ProjectId = projectId,
                MemberId = memberId,
                Priority = priority ?? "",
                Status = status ?? ""
            };


            ViewBag.ProjectList = projects;

            return View(model);
        }


        // ==========================================
        // 2. FIND A REGISTERED MEMBER
        // ==========================================

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult FindMember(string? email)
        {
            string ownerId = CurrentUserId();

            email = email?.Trim().ToLowerInvariant();


            if (string.IsNullOrWhiteSpace(email) ||
                email.Length > 256 ||
                !new EmailAddressAttribute().IsValid(email))
            {
                return Json(new
                {
                    success = false,

                    message =
                        "Please enter a valid email address."
                });
            }


            var user = FindEligibleMember(email, ownerId);


            if (user == null)
            {
                return Json(new
                {
                    success = false,

                    message =
                        "No eligible confirmed Member account found."
                });
            }


            bool alreadyExists = _team.TeamMembers
                .AsNoTracking()
                .Any(m =>
                    m.OwnerUserId == ownerId &&
                    m.Email == email);


            if (alreadyExists)
            {
                return Json(new
                {
                    success = false,

                    message =
                        "This user is already in your team."
                });
            }


            string? fullName = GetProfileName(user.Id);


            if (string.IsNullOrWhiteSpace(fullName))
            {
                return Json(new
                {
                    success = false,

                    message =
                        "Ask this user to complete their profile first."
                });
            }


            return Json(new
            {
                success = true,

                fullName = fullName,

                email = email,

                message = "Registered member found."
            });
        }


        // ==========================================
        // 3. ADD REGISTERED MEMBER
        // ==========================================

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateMember(
            string? email,
            string role = "Member")
        {
            string ownerId = CurrentUserId();

            email = email?.Trim().ToLowerInvariant();


            if (string.IsNullOrWhiteSpace(email) ||
                email.Length > 256 ||
                !new EmailAddressAttribute().IsValid(email))
            {
                TempData["TeamError"] =
                    "Please enter a valid registered email.";

                return RedirectToAction(nameof(TeamTasks));
            }


            // Recheck the account on the server.

            var user = FindEligibleMember(email, ownerId);


            if (user == null)
            {
                TempData["TeamError"] =
                    "No eligible confirmed Member account found.";

                return RedirectToAction(nameof(TeamTasks));
            }


            bool alreadyExists = _team.TeamMembers
                .Any(m =>
                    m.OwnerUserId == ownerId &&
                    m.Email == email);


            if (alreadyExists)
            {
                TempData["TeamError"] =
                    "This user is already in your team.";

                return RedirectToAction(nameof(TeamTasks));
            }


            // Read the actual name from SQL Server.

            string? fullName = GetProfileName(user.Id);


            if (string.IsNullOrWhiteSpace(fullName))
            {
                TempData["TeamError"] =
                    "This user must complete their profile first.";

                return RedirectToAction(nameof(TeamTasks));
            }


            // Team role is display-only.
            // It does not grant Identity Admin permission.

            role = role == "Lead"
                ? "Lead"
                : "Member";


            var member = new TeamMember
            {
                FullName = fullName,

                Email = email,

                Role = role,

                IsActive = true,

                OwnerUserId = ownerId
            };


            try
            {
                _team.TeamMembers.Add(member);

                _team.SaveChanges();


                TempData["TeamMessage"] =
                    fullName +
                    " was added to your team successfully.";
            }
            catch (DbUpdateException)
            {
                TempData["TeamError"] =
                    "Could not add this team member. Please try again.";
            }


            return RedirectToAction(nameof(TeamTasks));
        }


        // ==========================================
        // 4. VALIDATE ELIGIBLE MEMBER ACCOUNT
        // ==========================================

        private Microsoft.AspNetCore.Identity.IdentityUser?
            FindEligibleMember(
                string email,
                string ownerId)
        {
            string normalizedEmail =
                email.ToUpperInvariant();


            var user = _identity.Users
                .AsNoTracking()
                .FirstOrDefault(u =>
                    u.NormalizedEmail == normalizedEmail &&
                    u.EmailConfirmed &&
                    u.Id != ownerId);


            if (user == null)
            {
                return null;
            }


            bool isMember =

                (from userRole in _identity.UserRoles

                 join role in _identity.Roles

                 on userRole.RoleId equals role.Id

                 where userRole.UserId == user.Id &&
                       role.NormalizedName == "MEMBER"

                 select userRole.UserId)

                .Any();


            return isMember ? user : null;
        }


        // ==========================================
        // 5. READ PROFILE NAME
        // ==========================================

        private string? GetProfileName(string userId)
        {
            string? fullName = _settings.UserSettings
                .AsNoTracking()
                .Where(s => s.UserId == userId)
                .Select(s => s.FullName)
                .FirstOrDefault();


            return fullName?.Trim();
        }


        // ==========================================
        // 6. ASSIGN TASK - ADMIN ONLY
        // ==========================================

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AssignTask(
            int taskId,
            int memberId)
        {
            string userId = CurrentUserId();


            bool ownsTask = _db.Tasks.Any(t =>
                t.TaskId == taskId &&
                t.Project != null &&
                t.Project.OwnerUserId == userId);


            if (!ownsTask)
            {
                return NotFound();
            }


            var existingAssignment =
                _team.TaskAssignments
                    .SingleOrDefault(a =>
                        a.TaskId == taskId);


            // Remove assignment.

            if (memberId == 0)
            {
                if (existingAssignment != null)
                {
                    _team.TaskAssignments.Remove(
                        existingAssignment);

                    _team.SaveChanges();
                }


                TempData["TeamMessage"] =
                    "Task is now unassigned.";


                return RedirectToAction(nameof(TeamTasks));
            }


            // Only members owned by the current Admin.

            var member = _team.TeamMembers
                .AsNoTracking()
                .FirstOrDefault(m =>
                    m.MemberId == memberId &&
                    m.OwnerUserId == userId &&
                    m.IsActive);


            if (member == null ||
                string.IsNullOrWhiteSpace(member.Email))
            {
                return NotFound();
            }


            var registeredUser = FindEligibleMember(
                member.Email.Trim(),
                userId);


            if (registeredUser == null)
            {
                TempData["TeamError"] =
                    "This team member needs a confirmed Member account.";

                return RedirectToAction(nameof(TeamTasks));
            }


            if (existingAssignment == null)
            {
                _team.TaskAssignments.Add(
                    new TaskAssignment
                    {
                        TaskId = taskId,
                        MemberId = memberId
                    });
            }
            else
            {
                existingAssignment.MemberId = memberId;
            }


            try
            {
                _team.SaveChanges();

                TempData["TeamMessage"] =
                    "Task assignment saved successfully!";
            }
            catch (DbUpdateException)
            {
                TempData["TeamError"] =
                    "Could not save the assignment.";
            }


            return RedirectToAction(nameof(TeamTasks));
        }


        // ==========================================
        // 7. CALENDAR - ADMIN AND MEMBER
        // ==========================================

        [HttpGet]
        public IActionResult Calendar()
        {
            var visibleTasks = TaskAccess.GetVisibleTasks(
                _db,
                _team,
                _identity,
                User);


            var projects = TaskAccess.GetVisibleProjects(
                _db,
                User,
                visibleTasks);


            var scheduledTasks = visibleTasks
                .Where(t => t.DueDate.HasValue)
                .OrderBy(t => t.DueDate)
                .ToList();


            ViewBag.ProjectList = projects;


            return View(scheduledTasks);
        }


        // ==========================================
        // 8. NAVIGATION
        // ==========================================

        [HttpGet]
        public IActionResult Notifications()
        {
            return RedirectToAction(
                "Index",
                "Notifications");
        }


        [HttpGet]
        public IActionResult Settings()
        {
            return RedirectToAction(
                "Index",
                "Settings");
        }


        [HttpGet]
        public IActionResult Help()
        {
            return View();
        }
    }
}
