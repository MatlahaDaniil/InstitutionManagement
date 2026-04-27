namespace InstitutionManagement.ViewModel
{
    public class StudentGradesViewModel
    {
        public int StudentId { get; set; }
        public string FullName { get; set; } = "";

        public double AverageGrade { get; set; }

        public List<StudentSubjectGradesDetailsViewModel> Subjects { get; set; } = new();
    }

    public class StudentSubjectGradesDetailsViewModel
    {
        public int SubjectId { get; set; }
        public string SubjectName { get; set; } = "";

        public double AverageGrade { get; set; }
        public int GradesCount { get; set; }

        public List<StudentGradeItemViewModel> Grades { get; set; } = new();
    }

    public class StudentGradeItemViewModel
    {
        public int Id { get; set; }
        public int Grade { get; set; }
        public string WorkType { get; set; } = "";
        public DateOnly GradeDate { get; set; }
        public string? Comment { get; set; }
    }
}
