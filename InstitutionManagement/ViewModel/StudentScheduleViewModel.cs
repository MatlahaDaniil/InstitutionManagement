namespace InstitutionManagement.ViewModel
{
    public class StudentScheduleViewModel
    {
        public int StudentId { get; set; }
        public int GroupId { get; set; }

        public string GroupNumber { get; set; } = "";
        public DateOnly WeekStart { get; set; }

        public List<DateOnly> WeekDays { get; set; } = new();
        public List<StudentScheduleItemViewModel> ScheduleItems { get; set; } = new();
    }

    public class StudentScheduleItemViewModel
    {
        public int Id { get; set; }
        public DateOnly LessonDate { get; set; }
        public int LessonNumber { get; set; }

        public string SubjectName { get; set; } = "";
        public string TeacherName { get; set; } = "";
        public string? Description { get; set; }
    }
}
