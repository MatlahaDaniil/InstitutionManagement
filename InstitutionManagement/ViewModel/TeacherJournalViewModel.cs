namespace InstitutionManagement.ViewModel
{
    public class TeacherJournalViewModel
    {
        public int TeacherId { get; set; }
        public int GroupId { get; set; }
        public int SubjectId { get; set; }

        public string GroupNumber { get; set; } = "";
        public string SubjectName { get; set; } = "";

        public List<JournalStudentViewModel> Students { get; set; } = new();
    }

    public class JournalStudentViewModel
    {
        public int StudentId { get; set; }
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";

        public List<JournalGradeViewModel> Grades { get; set; } = new();
    }

    public class JournalGradeViewModel
    {
        public int Id { get; set; }
        public int Grade { get; set; }
        public string WorkType { get; set; } = "";
        public DateOnly GradeDate { get; set; }
        public string? Comment { get; set; }
    }
}
