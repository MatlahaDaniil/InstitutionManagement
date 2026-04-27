using InstitutionManagement.Models;

namespace InstitutionManagement.ViewModel
{
    namespace InstitutionManagement.ViewModel
    {
        public class TeacherDashboardViewModel
        {
            public int TeacherId { get; set; }

            public string FullName { get; set; } = "";
            public string Email { get; set; } = "";

            public int GroupsCount { get; set; }
            public int SubjectsCount { get; set; }
            public int StudentsCount { get; set; }

            public List<TeacherGroupItemViewModel> Groups { get; set; } = new();
            public List<TeacherSubjectItemViewModel> Subjects { get; set; } = new();
        }

        public class TeacherGroupItemViewModel
        {
            public int Id { get; set; }
            public string GroupNumber { get; set; } = "";
            public string FacultyName { get; set; } = "";
            public int StudentsCount { get; set; }
        }

        public class TeacherSubjectItemViewModel
        {
            public int Id { get; set; }
            public string Name { get; set; } = "";
            public string FacultyName { get; set; } = "";
        }
    }
}
