namespace InstitutionManagement.ViewModel
{
    namespace InstitutionManagement.ViewModel
    {
        public class StudentDashboardViewModel
        {
            public int StudentId { get; set; }

            public string FullName { get; set; } = "";
            public string Email { get; set; } = "";

            public int GroupId { get; set; }
            public string GroupNumber { get; set; } = "";
            public string FacultyName { get; set; } = "";

            public int SubjectsCount { get; set; }
            public double AverageGrade { get; set; }

            public List<StudentSubjectGradeViewModel> SubjectGrades { get; set; } = new();
        }

        public class StudentSubjectGradeViewModel
        {
            public int SubjectId { get; set; }
            public string SubjectName { get; set; } = "";
            public double AverageGrade { get; set; }
            public int GradesCount { get; set; }
        }
    }
}
