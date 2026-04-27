namespace InstitutionManagement.Controllers
{
    using global::InstitutionManagement.Database;
    using global::InstitutionManagement.ViewModel;
    using global::InstitutionManagement.ViewModel.InstitutionManagement.ViewModel;
    using Microsoft.AspNetCore.Mvc;

    namespace InstitutionManagement.Controllers
    {
        public class StudentController : Controller
        {
            private readonly Requests _requests;

            public StudentController(Requests requests)
            {
                _requests = requests;
            }

            public IActionResult Index(int studentId)
            {
                var student = _requests.GetStudentById(studentId);

                if (student == null)
                    return RedirectToAction("LogIn", "Auth");

                ViewBag.StudentId = student.Id;

                var group = _requests.GetGroupById(student.GroupId);
                var faculty = group != null ? _requests.GetFacultyById(group.FacultyId) : null;

                var progress = _requests.GetProgressByStudentId(student.Id);
                var subjects = _requests.GetAllSubjects();

                var subjectGrades = progress
                    .GroupBy(p => p.SubjectId)
                    .Select(g =>
                    {
                        var subject = subjects.FirstOrDefault(s => s.Id == g.Key);

                        return new StudentSubjectGradeViewModel
                        {
                            SubjectId = g.Key,
                            SubjectName = subject?.Name ?? "—",
                            AverageGrade = Math.Round(g.Average(x => x.Grade), 1),
                            GradesCount = g.Count()
                        };
                    })
                    .ToList();

                var model = new StudentDashboardViewModel
                {
                    StudentId = student.Id,
                    FullName = student.FullName,
                    Email = student.Email,

                    GroupId = student.GroupId,
                    GroupNumber = group?.GroupNumber ?? "—",
                    FacultyName = faculty?.Name ?? "—",

                    SubjectsCount = subjectGrades.Count,
                    AverageGrade = progress.Any()
                        ? Math.Round(progress.Average(p => p.Grade), 1)
                        : 0,

                    SubjectGrades = subjectGrades
                };

                return View(model);
            }

            public IActionResult Schedule(int studentId, string? weekStart)
            {
                var student = _requests.GetStudentById(studentId);

                if (student == null)
                    return RedirectToAction("LogIn", "Auth");

                ViewBag.StudentId = student.Id;

                var today = DateOnly.FromDateTime(DateTime.Today);

                DateOnly currentWeekStart;

                if (!string.IsNullOrWhiteSpace(weekStart) &&
                    DateOnly.TryParse(weekStart, out var parsed))
                {
                    currentWeekStart = parsed;
                }
                else
                {
                    currentWeekStart = today.AddDays(
                        -((int)today.DayOfWeek == 0 ? 6 : (int)today.DayOfWeek - 1)
                    );
                }

                var group = _requests.GetGroupById(student.GroupId);
                var schedule = _requests.GetScheduleByGroupAndWeek(student.GroupId, currentWeekStart);
                var subjects = _requests.GetAllSubjects();
                var teachers = _requests.GetAllTeachers();

                var model = new StudentScheduleViewModel
                {
                    StudentId = student.Id,
                    GroupId = student.GroupId,
                    GroupNumber = group?.GroupNumber ?? "—",
                    WeekStart = currentWeekStart,

                    WeekDays = Enumerable.Range(0, 6)
                        .Select(i => currentWeekStart.AddDays(i))
                        .ToList(),

                    ScheduleItems = schedule.Select(x => new StudentScheduleItemViewModel
                    {
                        Id = x.Id,
                        LessonDate = x.LessonDate!.Value,
                        LessonNumber = x.LessonNumber,
                        Description = x.Description,
                        SubjectName = subjects.FirstOrDefault(s => s.Id == x.SubjectId)?.Name ?? "—",
                        TeacherName = teachers.FirstOrDefault(t => t.Id == x.TeacherId)?.FullName ?? "—"
                    }).ToList()
                };

                return View(model);
            }
            public IActionResult Grades(int studentId)
            {
                var student = _requests.GetStudentById(studentId);

                if (student == null)
                    return RedirectToAction("LogIn", "Auth");

                ViewBag.StudentId = student.Id;

                var progress = _requests.GetProgressByStudentId(student.Id);
                var subjects = _requests.GetAllSubjects();

                var model = new StudentGradesViewModel
                {
                    StudentId = student.Id,
                    FullName = student.FullName,

                    AverageGrade = progress.Any()
                        ? Math.Round(progress.Average(p => p.Grade), 1)
                        : 0,

                    Subjects = progress
                        .GroupBy(p => p.SubjectId)
                        .Select(g =>
                        {
                            var subject = subjects.FirstOrDefault(s => s.Id == g.Key);

                            return new StudentSubjectGradesDetailsViewModel
                            {
                                SubjectId = g.Key,
                                SubjectName = subject?.Name ?? "—",
                                AverageGrade = Math.Round(g.Average(x => x.Grade), 1),
                                GradesCount = g.Count(),

                                Grades = g
                                    .OrderByDescending(x => x.GradeDate)
                                    .Select(x => new StudentGradeItemViewModel
                                    {
                                        Id = x.Id,
                                        Grade = x.Grade,
                                        WorkType = x.WorkType,
                                        GradeDate = x.GradeDate,
                                        Comment = x.Comment
                                    })
                                    .ToList()
                            };
                        })
                        .ToList()
                };

                return View(model);
            }
        }
    }
}
