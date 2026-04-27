using InstitutionManagement.Database;
using InstitutionManagement.Models;
using InstitutionManagement.ViewModel;
using Microsoft.AspNetCore.Mvc;

namespace InstitutionManagement.Controllers
{
    public class InstitutionAdminController : Controller
    {
        private readonly Requests _requests;

        public InstitutionAdminController(Requests requests)
        {
            _requests = requests;
        }

        public IActionResult Index(int adminId, string tab = "Teachers")
        {
            var admin = _requests.GetAdminById(adminId);

            if (admin == null)
                return RedirectToAction("LogIn", "Auth");

            ViewBag.AdminId = admin.Id;
            ViewBag.CurrentTab = tab;

            var institution = _requests.GetInstitutionById(admin.InstitutionId);

            var teachers = _requests.GetTeachersByInstitutionId(admin.InstitutionId);
            var students = _requests.GetStudentsByInstitutionId(admin.InstitutionId);
            var faculties = _requests.GetFacultiesByInstitutionId(admin.InstitutionId);
            var groups = _requests.GetGroupsByInstitutionId(admin.InstitutionId);
            var subjects = _requests.GetSubjectsByInstitutionId(admin.InstitutionId);

            var model = new InstitutionAdminViewModel
            {
                AdminId = admin.Id,
                InstitutionId = admin.InstitutionId,
                InstitutionName = institution?.Name ?? "Установа",
                CurrentTab = tab,

                TeachersCount = teachers.Count,
                StudentsCount = students.Count,
                GroupsCount = groups.Count,
                SubjectsCount = subjects.Count,

                Teachers = teachers.Select(t => new TeacherRowViewModel
                {
                    Id = t.Id,
                    FullName = t.FullName,
                    Email = t.Email,
                    Phone = t.Phone,
                    Login = t.Login
                }).ToList(),

                Students = students.Select(s => new StudentRowViewModel
                {
                    Id = s.Id,
                    FullName = s.FullName,
                    Email = s.Email,
                    Login = s.Login,
                    GroupId = s.GroupId,
                    GroupName = groups.FirstOrDefault(g => g.Id == s.GroupId)?.GroupNumber ?? "—"
                }).ToList(),

                Groups = groups.Select(g => new GroupRowViewModel
                {
                    Id = g.Id,
                    GroupNumber = g.GroupNumber,
                    FacultyId = g.FacultyId,
                    FacultyName = faculties.FirstOrDefault(f => f.Id == g.FacultyId)?.Name ?? "—"
                }).ToList(),

                Subjects = subjects.Select(s => new SubjectRowViewModel
                {
                    Id = s.Id,
                    Name = s.Name,
                    FacultyId = s.FacultyId,
                    FacultyName = faculties.FirstOrDefault(f => f.Id == s.FacultyId)?.Name ?? "—"
                }).ToList(),

                Faculties = faculties.Select(f => new FacultyRowViewModel
                {
                    Id = f.Id,
                    Name = f.Name
                }).ToList()
            };

            return View(model);
        }

        // ================= CREATE / UPDATE =================

        [HttpPost]
        public IActionResult CreateTeacher(Teacher model, int adminId)
        {
            var admin = _requests.GetAdminById(adminId);
            if (admin == null) return RedirectToAction("LogIn", "Auth");

            model.InstitutionId = admin.InstitutionId;

            if (model.Id == 0)
                _requests.AddTeacher(model);
            else
                _requests.UpdateTeacher(model);

            return RedirectToAction("Index", new { adminId, tab = "Teachers" });
        }

        [HttpPost]
        public IActionResult CreateStudent(Student model, int adminId)
        {
            var admin = _requests.GetAdminById(adminId);
            if (admin == null) return RedirectToAction("LogIn", "Auth");

            model.InstitutionId = admin.InstitutionId;

            var groups = _requests.GetGroupsByInstitutionId(admin.InstitutionId);

            if (!groups.Any(g => g.Id == model.GroupId))
            {
                TempData["ErrorMessage"] = "Обрана група не належить установі.";
                return RedirectToAction("Index", new { adminId, tab = "Students" });
            }

            if (model.Id == 0)
                _requests.AddStudent(model);
            else
                _requests.UpdateStudent(model);

            return RedirectToAction("Index", new { adminId, tab = "Students" });
        }

        [HttpPost]
        public IActionResult CreateFaculty(Faculty model, int adminId)
        {
            var admin = _requests.GetAdminById(adminId);
            if (admin == null) return RedirectToAction("LogIn", "Auth");

            model.InstitutionId = admin.InstitutionId;

            if (model.Id == 0)
                _requests.AddFaculty(model);
            else
                _requests.UpdateFaculty(model);

            return RedirectToAction("Index", new { adminId, tab = "Faculties" });
        }

        [HttpPost]
        public IActionResult CreateGroup(Group model, int adminId)
        {
            var admin = _requests.GetAdminById(adminId);
            if (admin == null) return RedirectToAction("LogIn", "Auth");

            var faculties = _requests.GetFacultiesByInstitutionId(admin.InstitutionId);

            if (!faculties.Any(f => f.Id == model.FacultyId))
            {
                TempData["ErrorMessage"] = "Факультет не належить установі.";
                return RedirectToAction("Index", new { adminId, tab = "Groups" });
            }

            if (model.Id == 0)
                _requests.AddGroup(model);
            else
                _requests.UpdateGroup(model);

            return RedirectToAction("Index", new { adminId, tab = "Groups" });
        }

        [HttpPost]
        public IActionResult CreateSubject(Subject model, int adminId)
        {
            var admin = _requests.GetAdminById(adminId);
            if (admin == null) return RedirectToAction("LogIn", "Auth");

            var faculties = _requests.GetFacultiesByInstitutionId(admin.InstitutionId);

            if (!faculties.Any(f => f.Id == model.FacultyId))
            {
                TempData["ErrorMessage"] = "Факультет не належить установі.";
                return RedirectToAction("Index", new { adminId, tab = "Subjects" });
            }

            if (model.Id == 0)
                _requests.AddSubject(model);
            else
                _requests.UpdateSubject(model);

            return RedirectToAction("Index", new { adminId, tab = "Subjects" });
        }

        // ================= DELETE З ПЕРЕВІРКОЮ =================

        [HttpPost]
        public IActionResult DeleteTeacher(int id, int adminId)
        {
            if (_requests.HasTeacherDependencies(id))
            {
                TempData["ErrorMessage"] = "Вчитель прив’язаний до груп або предметів.";
                return RedirectToAction("Index", new { adminId, tab = "Teachers" });
            }

            _requests.DeleteTeacher(id);
            return RedirectToAction("Index", new { adminId, tab = "Teachers" });
        }

        [HttpPost]
        public IActionResult DeleteStudent(int id, int adminId)
        {
            _requests.DeleteStudent(id);
            return RedirectToAction("Index", new { adminId, tab = "Students" });
        }

        [HttpPost]
        public IActionResult DeleteFaculty(int id, int adminId)
        {
            if (_requests.HasFacultyDependencies(id))
            {
                TempData["ErrorMessage"] = "Факультет містить групи або предмети.";
                return RedirectToAction("Index", new { adminId, tab = "Faculties" });
            }

            _requests.DeleteFaculty(id);
            return RedirectToAction("Index", new { adminId, tab = "Faculties" });
        }

        [HttpPost]
        public IActionResult DeleteGroup(int id, int adminId)
        {
            if (_requests.HasGroupDependencies(id))
            {
                TempData["ErrorMessage"] = "Група має студентів або прив’язки.";
                return RedirectToAction("Index", new { adminId, tab = "Groups" });
            }

            _requests.DeleteGroup(id);
            return RedirectToAction("Index", new { adminId, tab = "Groups" });
        }

        [HttpPost]
        public IActionResult DeleteSubject(int id, int adminId)
        {
            if (_requests.HasSubjectDependencies(id))
            {
                TempData["ErrorMessage"] = "Предмет прив’язаний до вчителів.";
                return RedirectToAction("Index", new { adminId, tab = "Subjects" });
            }

            _requests.DeleteSubject(id);
            return RedirectToAction("Index", new { adminId, tab = "Subjects" });
        }

        // ================= LINKS =================

        [HttpPost]
        public IActionResult SaveTeacherGroups(int adminId, int teacherId, List<int> groupIds)
        {
            _requests.SetTeacherGroups(teacherId, groupIds ?? new List<int>());
            return RedirectToAction("Index", new { adminId, tab = "TeacherGroups" });
        }

        [HttpPost]
        public IActionResult SaveTeacherSubjects(int adminId, int teacherId, List<int> subjectIds)
        {
            _requests.SetTeacherSubjects(teacherId, subjectIds ?? new List<int>());
            return RedirectToAction("Index", new { adminId, tab = "TeacherSubjects" });
        }

        public IActionResult Logout()
        {
            return RedirectToAction("LogIn", "Auth");
        }
    }
}