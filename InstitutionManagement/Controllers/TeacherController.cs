using InstitutionManagement.Database;
using InstitutionManagement.Models;
using InstitutionManagement.ViewModel;
using InstitutionManagement.ViewModel.InstitutionManagement.ViewModel;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace InstitutionManagement.Controllers
{
    public class TeacherController : Controller
    {
        private readonly Requests _requests;

        public TeacherController(Requests requests)
        {
            _requests = requests;
        }

        public IActionResult Index(int teacherId)
        {
            var teacher = _requests.GetTeacherById(teacherId);

            if (teacher == null)
                return RedirectToAction("LogIn", "Auth");

            var groups = _requests.GetGroupsByTeacherId(teacherId);
            var subjects = _requests.GetSubjectsByTeacherId(teacherId);
            var faculties = _requests.GetFacultiesByInstitutionId(teacher.InstitutionId);

            var model = new TeacherDashboardViewModel
            {
                TeacherId = teacher.Id,
                FullName = teacher.FullName,
                Email = teacher.Email,

                GroupsCount = groups.Count,
                SubjectsCount = subjects.Count,
                StudentsCount = _requests.GetStudentsCountByTeacherId(teacher.Id),

                Groups = groups.Select(g => new TeacherGroupItemViewModel
                {
                    Id = g.Id,
                    GroupNumber = g.GroupNumber,
                    FacultyName = faculties.FirstOrDefault(f => f.Id == g.FacultyId)?.Name ?? "—",
                    StudentsCount = _requests.GetStudentsByGroupId(g.Id).Count
                }).ToList(),

                Subjects = subjects.Select(s => new TeacherSubjectItemViewModel
                {
                    Id = s.Id,
                    Name = s.Name,
                    FacultyName = faculties.FirstOrDefault(f => f.Id == s.FacultyId)?.Name ?? "—"
                }).ToList()
            };

            return View(model);
        }
        public IActionResult Groups(int teacherId)
        {
            var teacher = _requests.GetTeacherById(teacherId);

            if (teacher == null)
                return RedirectToAction("LogIn", "Auth");

            ViewBag.TeacherId = teacher.Id;

            var groups = _requests.GetGroupsByTeacherId(teacherId);
            var faculties = _requests.GetFacultiesByInstitutionId(teacher.InstitutionId);

            var model = new TeacherGroupsViewModel
            {
                TeacherId = teacher.Id,
                TeacherName = teacher.FullName,

                Groups = groups.Select(g => new TeacherGroupItemViewModel
                {
                    Id = g.Id,
                    GroupNumber = g.GroupNumber,
                    FacultyName = faculties.FirstOrDefault(f => f.Id == g.FacultyId)?.Name ?? "—",
                    StudentsCount = _requests.GetStudentsByGroupId(g.Id).Count
                }).ToList()
            };

            return View(model);
        }

        public IActionResult GroupDetails(int teacherId, int groupId)
        {
            var teacher = _requests.GetTeacherById(teacherId);

            if (teacher == null)
                return RedirectToAction("LogIn", "Auth");

            var teacherGroups = _requests.GetGroupsByTeacherId(teacherId);

            var group = teacherGroups.FirstOrDefault(g => g.Id == groupId);

            if (group == null)
                return RedirectToAction("Groups", new { teacherId });

            ViewBag.TeacherId = teacher.Id;

            var faculties = _requests.GetFacultiesByInstitutionId(teacher.InstitutionId);
            var students = _requests.GetStudentsByGroupId(groupId);

            var model = new TeacherGroupDetailsViewModel
            {
                TeacherId = teacher.Id,
                GroupId = group.Id,
                GroupNumber = group.GroupNumber,
                FacultyName = faculties.FirstOrDefault(f => f.Id == group.FacultyId)?.Name ?? "—",

                Students = students.Select(s => new TeacherGroupStudentViewModel
                {
                    Id = s.Id,
                    FullName = s.FullName,
                    Email = s.Email,
                    Login = s.Login
                }).ToList()
            };

            return View(model);
        }

        public IActionResult Subjects(int teacherId)
        {
            var teacher = _requests.GetTeacherById(teacherId);

            if (teacher == null)
                return RedirectToAction("LogIn", "Auth");

            ViewBag.TeacherId = teacher.Id;

            var subjects = _requests.GetSubjectsByTeacherId(teacherId);
            var faculties = _requests.GetFacultiesByInstitutionId(teacher.InstitutionId);

            var model = new TeacherSubjectsViewModel
            {
                TeacherId = teacher.Id,
                TeacherName = teacher.FullName,

                Subjects = subjects.Select(s => new TeacherSubjectItemViewModel
                {
                    Id = s.Id,
                    Name = s.Name,
                    FacultyName = faculties.FirstOrDefault(f => f.Id == s.FacultyId)?.Name ?? "—"
                }).ToList()
            };

            return View(model);
        }

        public IActionResult SubjectDetails(int teacherId, int subjectId)
        {
            var teacher = _requests.GetTeacherById(teacherId);

            if (teacher == null)
                return RedirectToAction("LogIn", "Auth");

            ViewBag.TeacherId = teacher.Id;

            var subjects = _requests.GetSubjectsByTeacherId(teacherId);
            var subject = subjects.FirstOrDefault(s => s.Id == subjectId);

            if (subject == null)
                return RedirectToAction("Subjects", new { teacherId });

            var faculties = _requests.GetFacultiesByInstitutionId(teacher.InstitutionId);

            // всі групи вчителя
            var groups = _requests.GetGroupsByTeacherId(teacherId);

            // всі студенти з цих груп
            var students = new List<Student>();

            foreach (var g in groups)
            {
                students.AddRange(_requests.GetStudentsByGroupId(g.Id));
            }

            var model = new TeacherSubjectDetailsViewModel
            {
                TeacherId = teacher.Id,
                SubjectId = subject.Id,
                SubjectName = subject.Name,
                FacultyName = faculties.FirstOrDefault(f => f.Id == subject.FacultyId)?.Name ?? "—",

                Groups = groups.Select(g => new TeacherGroupItemViewModel
                {
                    Id = g.Id,
                    GroupNumber = g.GroupNumber,
                    FacultyName = faculties.FirstOrDefault(f => f.Id == g.FacultyId)?.Name ?? "—",
                    StudentsCount = _requests.GetStudentsByGroupId(g.Id).Count
                }).ToList(),

                Students = students.Select(s => new TeacherGroupStudentViewModel
                {
                    Id = s.Id,
                    FullName = s.FullName,
                    Email = s.Email,
                    Login = s.Login
                }).ToList()
            };

            return View(model);
        }
        public IActionResult JournalSelect(int teacherId)
        {
            var teacher = _requests.GetTeacherById(teacherId);

            if (teacher == null)
                return RedirectToAction("LogIn", "Auth");

            ViewBag.TeacherId = teacher.Id;

            var groups = _requests.GetGroupsByTeacherId(teacherId);
            var subjects = _requests.GetSubjectsByTeacherId(teacherId);
            var faculties = _requests.GetFacultiesByInstitutionId(teacher.InstitutionId);

            var model = new TeacherDashboardViewModel
            {
                TeacherId = teacher.Id,
                FullName = teacher.FullName,
                Email = teacher.Email,

                Groups = groups.Select(g => new TeacherGroupItemViewModel
                {
                    Id = g.Id,
                    GroupNumber = g.GroupNumber,
                    FacultyName = faculties.FirstOrDefault(f => f.Id == g.FacultyId)?.Name ?? "—",
                    StudentsCount = _requests.GetStudentsByGroupId(g.Id).Count
                }).ToList(),

                Subjects = subjects.Select(s => new TeacherSubjectItemViewModel
                {
                    Id = s.Id,
                    Name = s.Name,
                    FacultyName = faculties.FirstOrDefault(f => f.Id == s.FacultyId)?.Name ?? "—"
                }).ToList()
            };

            return View(model);
        }

        public IActionResult Journal(int teacherId, int groupId, int subjectId)
        {
            var teacher = _requests.GetTeacherById(teacherId);

            if (teacher == null)
                return RedirectToAction("LogIn", "Auth");

            var groups = _requests.GetGroupsByTeacherId(teacherId);
            var subjects = _requests.GetSubjectsByTeacherId(teacherId);

            var group = groups.FirstOrDefault(g => g.Id == groupId);
            var subject = subjects.FirstOrDefault(s => s.Id == subjectId);

            if (group == null || subject == null)
                return RedirectToAction("Index", new { teacherId });

            ViewBag.TeacherId = teacherId;

            var students = _requests.GetStudentsByGroupId(groupId);
            var progress = _requests.GetProgressByGroupAndSubject(groupId, subjectId);

            var model = new TeacherJournalViewModel
            {
                TeacherId = teacherId,
                GroupId = groupId,
                SubjectId = subjectId,
                GroupNumber = group.GroupNumber,
                SubjectName = subject.Name,

                Students = students.Select(s => new JournalStudentViewModel
                {
                    StudentId = s.Id,
                    FullName = s.FullName,
                    Email = s.Email,

                    Grades = progress
                        .Where(p => p.StudentId == s.Id)
                        .OrderByDescending(p => p.GradeDate)
                        .Select(p => new JournalGradeViewModel
                        {
                            Id = p.Id,
                            Grade = p.Grade,
                            WorkType = p.WorkType,
                            GradeDate = p.GradeDate,
                            Comment = p.Comment
                        })
                        .ToList()
                }).ToList()
            };

            return View(model);
        }

        [HttpPost]
        public IActionResult AddGrade(int teacherId, int groupId, int subjectId, int studentId, int grade, string workType, string? comment)
        {
            var progress = new Progress
            {
                StudentId = studentId,
                SubjectId = subjectId,
                TeacherId = teacherId,
                Grade = grade,
                WorkType = workType,
                Comment = comment,
                GradeDate = DateOnly.FromDateTime(DateTime.Now)
            };

            _requests.AddProgress(progress);

            return RedirectToAction("Journal", new { teacherId, groupId, subjectId });
        }

        public IActionResult Schedule(int teacherId, int? groupId, string? weekStart)
        {
            var teacher = _requests.GetTeacherById(teacherId);

            if (teacher == null)
                return RedirectToAction("LogIn", "Auth");

            ViewBag.TeacherId = teacher.Id;

            DateOnly currentWeekStart;

            if (!string.IsNullOrWhiteSpace(weekStart) &&
                DateOnly.TryParse(weekStart, out var parsedWeekStart))
            {
                currentWeekStart = parsedWeekStart;
            }
            else
            {
                var today = DateOnly.FromDateTime(DateTime.Today);

                currentWeekStart = today.AddDays(
                    -((int)today.DayOfWeek == 0 ? 6 : (int)today.DayOfWeek - 1)
                );
            }

            var groups = _requests.GetGroupsByTeacherId(teacherId);
            var subjects = _requests.GetSubjectsByTeacherId(teacherId);
            var faculties = _requests.GetFacultiesByInstitutionId(teacher.InstitutionId);

            var scheduleItems = groupId.HasValue
                ? _requests.GetScheduleByGroupAndWeek(groupId.Value, currentWeekStart)
                : new List<Schedule>();

            var model = new TeacherScheduleViewModel
            {
                TeacherId = teacher.Id,
                SelectedGroupId = groupId,
                WeekStart = currentWeekStart,

                WeekDays = Enumerable.Range(0, 6)
                    .Select(i => currentWeekStart.AddDays(i))
                    .ToList(),

                Groups = groups.Select(g => new TeacherGroupItemViewModel
                {
                    Id = g.Id,
                    GroupNumber = g.GroupNumber,
                    FacultyName = faculties.FirstOrDefault(f => f.Id == g.FacultyId)?.Name ?? "—",
                    StudentsCount = _requests.GetStudentsByGroupId(g.Id).Count
                }).ToList(),

                Subjects = subjects.Select(s => new TeacherSubjectItemViewModel
                {
                    Id = s.Id,
                    Name = s.Name,
                    FacultyName = faculties.FirstOrDefault(f => f.Id == s.FacultyId)?.Name ?? "—"
                }).ToList(),

                ScheduleItems = scheduleItems.Select(x => new ScheduleItemViewModel
                {
                    Id = x.Id,
                    GroupId = x.GroupId,
                    SubjectId = x.SubjectId,
                    TeacherId = x.TeacherId,
                    LessonDate = x.LessonDate!.Value,
                    LessonNumber = x.LessonNumber,
                    Description = x.Description,
                    SubjectName = subjects.FirstOrDefault(s => s.Id == x.SubjectId)?.Name ?? "—"
                }).ToList()
            };

            return View(model);
        }
     
        
        [HttpPost]
        public IActionResult SaveSchedule(
            int teacherId,
            int groupId,
            int subjectId,
            string lessonDate,
            int lessonNumber,
            string? description)
        {
            var teacher = _requests.GetTeacherById(teacherId);

            if (teacher == null)
                return RedirectToAction("LogIn", "Auth");

            if (!DateOnly.TryParse(lessonDate, out var parsedDate))
                return RedirectToAction("Schedule", new { teacherId, groupId });

            var item = new Schedule
            {
                TeacherId = teacherId,
                GroupId = groupId,
                SubjectId = subjectId,
                LessonDate = parsedDate,
                LessonNumber = lessonNumber,
                Description = description
            };

            _requests.SaveScheduleItem(item);

            var weekStart = parsedDate.AddDays(
                -((int)parsedDate.DayOfWeek == 0 ? 6 : (int)parsedDate.DayOfWeek - 1)
            );

            return RedirectToAction("Schedule", new
            {
                teacherId,
                groupId,
                weekStart = weekStart.ToString("yyyy-MM-dd")
            });
        }
    }
}
