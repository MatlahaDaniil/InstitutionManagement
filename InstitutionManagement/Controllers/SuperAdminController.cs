using InstitutionManagement.Database;
using InstitutionManagement.Models;
using InstitutionManagement.ViewModel;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace InstitutionManagement.Controllers
{
    public class SuperAdminController : Controller
    {
        private readonly Requests _requests;

        public SuperAdminController(Requests requests)
        {
            _requests = requests;
        }

        public IActionResult Requests(string filter = "All")
        {
            var allRequests = _requests.GetAllRq();

            var filteredRequests = allRequests;

            if (filter == "Pending")
                filteredRequests = allRequests.Where(x => x.Status == "Pending").ToList();

            if (filter == "Approved")
                filteredRequests = allRequests.Where(x => x.Status == "Approved").ToList();

            if (filter == "Rejected")
                filteredRequests = allRequests.Where(x => x.Status == "Rejected").ToList();

            var model = new RequestsViewModel
            {
                Requests = filteredRequests.OrderByDescending(x => x.CreatedAt).ToList(),
                PendingCount = allRequests.Count(x => x.Status == "Pending"),
                ApprovedCount = allRequests.Count(x => x.Status == "Approved"),
                RejectedCount = allRequests.Count(x => x.Status == "Rejected"),
                CurrentFilter = filter
            };

            return View(model);
        }

        [HttpPost]
        public IActionResult Approve(int id)
        {
            _requests.ApproveRequest(id);
            return RedirectToAction("Requests");
        }

        [HttpPost]
        public IActionResult Reject(int id)
        {
            _requests.RejectRequest(id);
            return RedirectToAction("Requests");
        }

        public IActionResult Stats()
        {
            var allRequests = _requests.GetAllRq();

            var model = new StatsViewModel
            {
                TotalRequests = allRequests.Count,
                Approved = allRequests.Count(r => r.Status == "Approved"),
                Rejected = allRequests.Count(r => r.Status == "Rejected"),
                DailyStats = allRequests
                    .GroupBy(r => r.CreatedAt.Date)
                    .Select(g => new DailyStat
                    {
                        Date = g.Key,
                        Total = g.Count(),
                        Approved = g.Count(x => x.Status == "Approved"),
                        Rejected = g.Count(x => x.Status == "Rejected")
                    })
                    .OrderByDescending(x => x.Date)
                    .ToList()
            };

            return View(model);
        }

        public IActionResult Users()
        {
            var students = _requests.GetAllStudents();
            var teachers = _requests.GetAllTeachers();
            var admins = _requests.GetAllAdmins();
            var institutions = _requests.GetAllInstitutions();
            var groups = _requests.GetAllGroups();

            var users = new List<UserItemViewModel>();

            users.AddRange(students.Select(s => new UserItemViewModel
            {
                Id = s.Id,
                FullName = s.FullName,
                Email = s.Email,
                Login = s.Login,
                Role = "Student",
                InstitutionName = institutions.FirstOrDefault(i => i.Id == s.InstitutionId)?.Name ?? "",
                ExtraInfo = groups.FirstOrDefault(g => g.Id == s.GroupId)?.GroupNumber ?? ""
            }));

            users.AddRange(teachers.Select(t => new UserItemViewModel
            {
                Id = t.Id,
                FullName = t.FullName,
                Email = t.Email,
                Login = t.Login,
                Role = "Teacher",
                InstitutionName = institutions.FirstOrDefault(i => i.Id == t.InstitutionId)?.Name ?? "",
                ExtraInfo = t.EducationDescription ?? ""
            }));

            users.AddRange(admins.Select(a => new UserItemViewModel
            {
                Id = a.Id,
                FullName = a.FullName,
                Email = "-",
                Login = a.Login,
                Role = "Admin",
                InstitutionName = institutions.FirstOrDefault(i => i.Id == a.InstitutionId)?.Name ?? "",
                ExtraInfo = ""
            }));

            var model = new UsersPageViewModel
            {
                Users = users.OrderBy(x => x.FullName).ToList(),
                StudentsCount = students.Count,
                TeachersCount = teachers.Count,
                AdminsCount = admins.Count,
                TotalCount = users.Count
            };

            return View(model);
        }

        public IActionResult Institutions()
        {
            var institutions = _requests.GetAllInstitutions();
            var faculties = _requests.GetAllFaculties();
            var groups = _requests.GetAllGroups();
            var students = _requests.GetAllStudents();
            var teachers = _requests.GetAllTeachers();
            var admins = _requests.GetAllAdmins();

            var items = institutions.Select(i => new InstitutionItemViewModel
            {
                Id = i.Id,
                Name = i.Name,
                FacultiesCount = faculties.Count(f => f.InstitutionId == i.Id),
                GroupsCount = groups.Count(g =>
                    faculties.Any(f => f.Id == g.FacultyId && f.InstitutionId == i.Id)),
                StudentsCount = students.Count(s => s.InstitutionId == i.Id),
                TeachersCount = teachers.Count(t => t.InstitutionId == i.Id),
                AdminsCount = admins.Count(a => a.InstitutionId == i.Id)
            }).OrderBy(x => x.Name).ToList();

            var model = new InstitutionsPageViewModel
            {
                Institutions = items,
                TotalInstitutions = items.Count,
                TotalStudents = students.Count,
                TotalTeachers = teachers.Count,
                TotalAdmins = admins.Count
            };

            return View(model);
        }

        public IActionResult Logout()
        {
            return RedirectToAction("LogIn", "Auth");
        }
    }
}
