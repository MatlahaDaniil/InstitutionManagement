namespace InstitutionManagement.ViewModel
{
    public class InstitutionAdminViewModel
    {
        public int AdminId { get; set; }
        public int InstitutionId { get; set; }
        public string InstitutionName { get; set; } = "";

        public string CurrentTab { get; set; } = "Teachers";

        public int TeachersCount { get; set; }
        public int StudentsCount { get; set; }
        public int GroupsCount { get; set; }
        public int SubjectsCount { get; set; }

        public List<TeacherRowViewModel> Teachers { get; set; } = new();
        public List<StudentRowViewModel> Students { get; set; } = new();
        public List<GroupRowViewModel> Groups { get; set; } = new();
        public List<SubjectRowViewModel> Subjects { get; set; } = new();
        public List<FacultyRowViewModel> Faculties { get; set; } = new();
    }

    public class TeacherRowViewModel
    {
        public int Id { get; set; }
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public string? Phone { get; set; }
        public string Login { get; set; } = "";

        public string Initials =>
            string.Join("", FullName.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Take(2)
                .Select(x => x[0]))
            .ToUpper();
    }

    public class StudentRowViewModel
    {
        public int Id { get; set; }
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public string Login { get; set; } = "";
        public string GroupName { get; set; } = "";
        public int GroupId { get; set; }

        public string Initials =>
            string.Join("", FullName.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Take(2)
                .Select(x => x[0]))
            .ToUpper();
    }

    public class GroupRowViewModel
    {
        public int Id { get; set; }
        public string GroupNumber { get; set; } = "";
        public int FacultyId { get; set; }
        public string FacultyName { get; set; } = "";
    }

    public class SubjectRowViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public int FacultyId { get; set; }
        public string FacultyName { get; set; } = "";
    }

    public class FacultyRowViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
    }
}