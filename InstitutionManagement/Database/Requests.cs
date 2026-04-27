using InstitutionManagement.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace InstitutionManagement.Database
{
    public class Requests
    {
        private readonly InstitutionContext _context;

        public Requests(InstitutionContext context)
        {
            _context = context;
        }

        public Student GetStudentByLoginAndPassword(string login, string password)
        {
            return _context.Students
                .FromSqlRaw(
                    "SELECT * FROM Students WHERE Login = @login AND PasswordHash = @password",
                    new SqlParameter("@login", login),
                    new SqlParameter("@password", password)
                )
                .AsEnumerable()
                .FirstOrDefault();
        }

        public Teacher GetTeacherByLoginAndPassword(string login, string password)
        {
            return _context.Teachers
                .FromSqlRaw(
                    "SELECT * FROM Teachers WHERE Login = @login AND PasswordHash = @password",
                    new SqlParameter("@login", login),
                    new SqlParameter("@password", password)
                )
                .AsEnumerable()
                .FirstOrDefault();
        }

        public Admin? GetAdminById(int id)
        {
            return _context.Admins.FirstOrDefault(a => a.Id == id);
        }

        public Institution? GetInstitutionById(int id)
        {
            return _context.Institutions.FirstOrDefault(i => i.Id == id);
        }

        public List<Teacher> GetTeachersByInstitutionId(int institutionId)
        {
            return _context.Teachers
                .Where(t => t.InstitutionId == institutionId)
                .ToList();
        }

        public void AddFaculty(Faculty faculty)
        {
            _context.Faculties.Add(faculty);
            _context.SaveChanges();
        }
        public List<Student> GetStudentsByInstitutionId(int institutionId)
        {
            return _context.Students
                .Where(s => s.InstitutionId == institutionId)
                .ToList();
        }

        public List<Faculty> GetFacultiesByInstitutionId(int institutionId)
        {
            return _context.Faculties
                .Where(f => f.InstitutionId == institutionId)
                .ToList();
        }

        public List<Group> GetGroupsByInstitutionId(int institutionId)
        {
            var facultyIds = _context.Faculties
                .Where(f => f.InstitutionId == institutionId)
                .Select(f => f.Id)
                .ToList();

            return _context.Groups
                .Where(g => facultyIds.Contains(g.FacultyId))
                .ToList();
        }

        public List<Subject> GetSubjectsByInstitutionId(int institutionId)
        {
            var facultyIds = _context.Faculties
                .Where(f => f.InstitutionId == institutionId)
                .Select(f => f.Id)
                .ToList();

            return _context.Subjects
                .Where(s => facultyIds.Contains(s.FacultyId))
                .ToList();
        }

        public void DeleteTeacher(int id)
        {
            var t = _context.Teachers.Find(id);
            if (t != null)
            {
                _context.Teachers.Remove(t);
                _context.SaveChanges();
            }
        }

        public void DeleteStudent(int id)
        {
            var s = _context.Students.Find(id);
            if (s != null)
            {
                _context.Students.Remove(s);
                _context.SaveChanges();
            }
        }

        public void DeleteGroup(int id)
        {
            var g = _context.Groups.Find(id);
            if (g != null)
            {
                _context.Groups.Remove(g);
                _context.SaveChanges();
            }
        }

        public void DeleteSubject(int id)
        {
            var s = _context.Subjects.Find(id);
            if (s != null)
            {
                _context.Subjects.Remove(s);
                _context.SaveChanges();
            }
        }

        public void DeleteFaculty(int id)
        {
            var f = _context.Faculties.Find(id);
            if (f != null)
            {
                _context.Faculties.Remove(f);
                _context.SaveChanges();
            }
        }

        public Admin GetAdminByLoginAndPassword(string login, string password)
        {
            return _context.Admins
                .FromSqlRaw(
                    "SELECT * FROM Admins WHERE Login = @login AND PasswordHash = @password",
                    new SqlParameter("@login", login),
                    new SqlParameter("@password", password)
                )
                .AsEnumerable()
                .FirstOrDefault();
        }
        public Teacher? GetTeacherById(int id)
        {
            return _context.Teachers.FirstOrDefault(t => t.Id == id);
        }

        public List<Group> GetGroupsByTeacherId(int teacherId)
        {
            var groupIds = _context.TeacherGroups
                .Where(x => x.TeacherId == teacherId)
                .Select(x => x.GroupId)
                .ToList();

            return _context.Groups
                .Where(g => groupIds.Contains(g.Id))
                .ToList();
        }

        public List<Student> GetStudentsByGroupId(int groupId)
        {
            return _context.Students
                .Where(s => s.GroupId == groupId)
                .ToList();
        }
        public int GetStudentsCountByTeacherId(int teacherId)
        {
            var groupIds = _context.TeacherGroups
                .Where(x => x.TeacherId == teacherId)
                .Select(x => x.GroupId)
                .Distinct()
                .ToList();

            return _context.Students
                .Count(s => groupIds.Contains(s.GroupId));
        }
        public List<Progress> GetProgressByGroupAndSubject(int groupId, int subjectId)
        {
            var studentIds = _context.Students
                .Where(s => s.GroupId == groupId)
                .Select(s => s.Id)
                .ToList();

            return _context.Progresses
                .Where(p => studentIds.Contains(p.StudentId) && p.SubjectId == subjectId)
                .ToList();
        }

        public void AddProgress(Progress progress)
        {
            _context.Progresses.Add(progress);
            _context.SaveChanges();
        }

        //public List<Schedule> GetScheduleByGroupId(int groupId)
        //{
        //    return _context.Schedules
        //        .Where(x => x.GroupId == groupId)
        //        .ToList();
        //}

        //public void SaveScheduleItem(Schedule model)
        //{
        //    var existing = _context.Schedules.FirstOrDefault(x =>
        //        x.GroupId == model.GroupId &&
        //        x.DayOfWeek == model.DayOfWeek &&
        //        x.LessonNumber == model.LessonNumber);

        //    if (existing == null)
        //    {
        //        _context.Schedules.Add(model);
        //    }
        //    else
        //    {
        //        existing.SubjectId = model.SubjectId;
        //        existing.TeacherId = model.TeacherId;
        //        existing.Description = model.Description;
        //    }

        //    _context.SaveChanges();
        //}
        public List<Schedule> GetScheduleByGroupId(int groupId)
        {
            return _context.Schedules
                .Where(x => x.GroupId == groupId)
                .ToList();
        }

        public List<Schedule> GetScheduleByGroupAndWeek(int groupId, DateOnly weekStart)
        {
            var weekEnd = weekStart.AddDays(6);

            return _context.Schedules
                .Where(x =>
                    x.GroupId == groupId &&
                    x.LessonDate >= weekStart &&
                    x.LessonDate <= weekEnd)
                .ToList();
        }
        public void SaveScheduleItem(Schedule model)
        {
            var existing = _context.Schedules.FirstOrDefault(x =>
                x.GroupId == model.GroupId &&
                x.LessonDate == model.LessonDate &&
                x.LessonNumber == model.LessonNumber
            );

            if (existing == null)
            {
                _context.Schedules.Add(model);
            }
            else
            {
                existing.SubjectId = model.SubjectId;
                existing.TeacherId = model.TeacherId;
                existing.Description = model.Description;
                existing.LessonDate = model.LessonDate;
                existing.LessonNumber = model.LessonNumber;
            }

            _context.SaveChanges();
        }
        public Student? GetStudentById(int id)
        {
            return _context.Students.FirstOrDefault(s => s.Id == id);
        }

        public Group? GetGroupById(int id)
        {
            return _context.Groups.FirstOrDefault(g => g.Id == id);
        }

        public Faculty? GetFacultyById(int id)
        {
            return _context.Faculties.FirstOrDefault(f => f.Id == id);
        }

        public List<Progress> GetProgressByStudentId(int studentId)
        {
            return _context.Progresses
                .Where(p => p.StudentId == studentId)
                .ToList();
        }

        public List<Schedule> GetScheduleByGroupAndWeekForStudent(int groupId, DateOnly weekStart)
        {
            var weekEnd = weekStart.AddDays(6);

            return _context.Schedules
                .Where(s =>
                    s.GroupId == groupId &&
                    s.LessonDate >= weekStart &&
                    s.LessonDate <= weekEnd)
                .ToList();
        }
        public List<Subject> GetSubjectsByTeacherId(int teacherId)
        {
            var subjectIds = _context.TeacherSubjects
                .Where(x => x.TeacherId == teacherId)
                .Select(x => x.SubjectId)
                .ToList();

            return _context.Subjects
                .Where(s => subjectIds.Contains(s.Id))
                .ToList();
        }
        public List<InstitutionRequest> GetAllRq()
        {
            return _context.InstitutionRequests
                .FromSqlRaw(
                    "SELECT * FROM InstitutionRequests"
                )
                .AsEnumerable()
                .ToList();
        }
        public bool HasTeacherDependencies(int id)
        {
            return _context.TeacherGroups.Any(x => x.TeacherId == id)
                || _context.TeacherSubjects.Any(x => x.TeacherId == id);
        }

        public bool HasFacultyDependencies(int id)
        {
            return _context.Groups.Any(x => x.FacultyId == id)
                || _context.Subjects.Any(x => x.FacultyId == id);
        }

        public bool HasGroupDependencies(int id)
        {
            return _context.Students.Any(x => x.GroupId == id)
                || _context.TeacherGroups.Any(x => x.GroupId == id);
        }

        public bool HasSubjectDependencies(int id)
        {
            return _context.TeacherSubjects.Any(x => x.SubjectId == id);
        }

        public bool AddInstitutionRequest(InstitutionRequest request)
        {
            var existing = _context.InstitutionRequests
                .FromSqlRaw(
                    "SELECT * FROM InstitutionRequests WHERE Login = @login OR InstitutionName = @name",
                    new SqlParameter("@login", request.Login),
                    new SqlParameter("@name", request.InstitutionName)
                )
                .AsEnumerable()
                .FirstOrDefault();

            if (existing != null)
                return false;

            _context.InstitutionRequests.Add(request);
            _context.SaveChanges();
            return true;
        }

        public List<Institution> GetAllInstitutions()
        {
            return _context.Institutions
                .FromSqlRaw("SELECT * FROM Institutions")
                .AsEnumerable()
                .ToList();
        }
        public List<Student> GetAllStudents()
        {
            return _context.Students
                .FromSqlRaw("SELECT * FROM Students")
                .AsEnumerable()
                .ToList();
        }

        public List<Teacher> GetAllTeachers()
        {
            return _context.Teachers
                .FromSqlRaw("SELECT * FROM Teachers")
                .AsEnumerable()
                .ToList();
        }

        public List<Admin> GetAllAdmins()
        {
            return _context.Admins
                .FromSqlRaw("SELECT * FROM Admins")
                .AsEnumerable()
                .ToList();
        }
        public List<Faculty> GetAllFaculties()
        {
            return _context.Faculties
                .FromSqlRaw("SELECT * FROM Faculties")
                .AsEnumerable()
                .ToList();
        }
        public List<Group> GetAllGroups()
        {
            return _context.Groups
                .FromSqlRaw("SELECT * FROM Groups")
                .AsEnumerable()
                .ToList();
        }

        public List<Subject> GetAllSubjects()
        {
            return _context.Subjects
                .FromSqlRaw("SELECT * FROM Subjects")
                .AsEnumerable()
                .ToList();
        }

        public void ChangeStatus(int id, string status)
        {
            if (status == "Approved")
                ApproveRequest(id);
            else if (status == "Rejected")
                RejectRequest(id);
        }

        public bool ApproveRequest(int id)
        {
            var request = _context.InstitutionRequests.Find(id);
            if (request == null)
                return false;

            using var transaction = _context.Database.BeginTransaction();

            try
            {
                var institution = _context.Institutions
                    .FirstOrDefault(i => i.Name == request.InstitutionName);

                if (institution == null)
                {
                    institution = new Institution
                    {
                        Name = request.InstitutionName
                    };

                    _context.Institutions.Add(institution);
                    _context.SaveChanges();
                }

                var admin = _context.Admins
                    .FirstOrDefault(a => a.Login == request.Login);

                if (admin == null)
                {
                    admin = new Admin
                    {
                        FullName = request.ApplicantFullName,
                        Login = request.Login,
                        PasswordHash = request.PasswordHash,
                        InstitutionId = institution.Id
                    };

                    _context.Admins.Add(admin);
                }

                request.Status = "Approved";

                _context.SaveChanges();
                transaction.Commit();

                return true;
            }
            catch
            {
                transaction.Rollback();
                return false;
            }
        }
        public bool RejectRequest(int id)
        {
            var request = _context.InstitutionRequests.Find(id);
            if (request == null)
                return false;

            using var transaction = _context.Database.BeginTransaction();

            try
            {
                // Якщо заявка ще не була approved — просто відхиляємо
                if (request.Status != "Approved")
                {
                    request.Status = "Rejected";
                    _context.SaveChanges();
                    transaction.Commit();
                    return true;
                }

                // Якщо була approved — треба прибрати створеного адміна
                var admin = _context.Admins
                    .FirstOrDefault(a => a.Login == request.Login);

                int? institutionId = null;

                if (admin != null)
                {
                    institutionId = admin.InstitutionId;
                    _context.Admins.Remove(admin);
                    _context.SaveChanges();
                }

                // Видаляємо установу тільки якщо там більше нікого нема
                if (institutionId != null)
                {
                    bool hasStudents = _context.Students.Any(s => s.InstitutionId == institutionId);
                    bool hasTeachers = _context.Teachers.Any(t => t.InstitutionId == institutionId);
                    bool hasAdmins = _context.Admins.Any(a => a.InstitutionId == institutionId);
                    bool hasFaculties = _context.Faculties.Any(f => f.InstitutionId == institutionId);

                    if (!hasStudents && !hasTeachers && !hasAdmins && !hasFaculties)
                    {
                        var institution = _context.Institutions.Find(institutionId);

                        if (institution != null)
                        {
                            _context.Institutions.Remove(institution);
                        }
                    }
                }

                request.Status = "Rejected";

                _context.SaveChanges();
                transaction.Commit();

                return true;
            }
            catch
            {
                transaction.Rollback();
                return false;
            }
        }

        public void AddTeacher(Teacher teacher)
        {
            _context.Teachers.Add(teacher);
            _context.SaveChanges();
        }

        public void AddStudent(Student student)
        {
            _context.Students.Add(student);
            _context.SaveChanges();
        }

        public void AddGroup(Group group)
        {
            _context.Groups.Add(group);
            _context.SaveChanges();
        }

        public void AddSubject(Subject subject)
        {
            _context.Subjects.Add(subject);
            _context.SaveChanges();
        }

        public void UpdateTeacher(Teacher model)
        {
            var t = _context.Teachers.Find(model.Id);

            if (t != null)
            {
                t.FullName = model.FullName;
                t.Email = model.Email;
                t.Phone = model.Phone;
                t.Login = model.Login;

                if (!string.IsNullOrWhiteSpace(model.PasswordHash))
                    t.PasswordHash = model.PasswordHash;

                _context.SaveChanges();
            }
        }

        public void UpdateStudent(Student model)
        {
            var s = _context.Students.Find(model.Id);

            if (s != null)
            {
                s.FullName = model.FullName;
                s.Email = model.Email;
                s.Login = model.Login;
                s.GroupId = model.GroupId;

                if (!string.IsNullOrWhiteSpace(model.PasswordHash))
                    s.PasswordHash = model.PasswordHash;

                _context.SaveChanges();
            }
        }

        public void UpdateFaculty(Faculty model)
        {
            var f = _context.Faculties.Find(model.Id);

            if (f != null)
            {
                f.Name = model.Name;
                _context.SaveChanges();
            }
        }

        public void UpdateGroup(Group model)
        {
            var g = _context.Groups.Find(model.Id);

            if (g != null)
            {
                g.GroupNumber = model.GroupNumber;
                g.FacultyId = model.FacultyId;

                _context.SaveChanges();
            }
        }

        public void UpdateSubject(Subject model)
        {
            var s = _context.Subjects.Find(model.Id);

            if (s != null)
            {
                s.Name = model.Name;
                s.FacultyId = model.FacultyId;

                _context.SaveChanges();
            }
        }


        public void SetTeacherGroups(int teacherId, List<int> groupIds)
        {
            var oldLinks = _context.TeacherGroups
                .Where(x => x.TeacherId == teacherId)
                .ToList();

            _context.TeacherGroups.RemoveRange(oldLinks);

            foreach (var groupId in groupIds.Distinct())
            {
                _context.TeacherGroups.Add(new TeacherGroup
                {
                    TeacherId = teacherId,
                    GroupId = groupId
                });
            }

            _context.SaveChanges();
        }

        public void SetTeacherSubjects(int teacherId, List<int> subjectIds)
        {
            var oldLinks = _context.TeacherSubjects
                .Where(x => x.TeacherId == teacherId)
                .ToList();

            _context.TeacherSubjects.RemoveRange(oldLinks);

            foreach (var subjectId in subjectIds.Distinct())
            {
                _context.TeacherSubjects.Add(new TeacherSubject
                {
                    TeacherId = teacherId,
                    SubjectId = subjectId
                });
            }

            _context.SaveChanges();
        }
    }
}