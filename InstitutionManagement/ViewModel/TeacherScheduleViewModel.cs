using InstitutionManagement.ViewModel.InstitutionManagement.ViewModel;

namespace InstitutionManagement.ViewModel
{
    public class TeacherScheduleViewModel
    {
        public int TeacherId { get; set; }
        public int? SelectedGroupId { get; set; }

        public DateOnly WeekStart { get; set; }

        public List<DateOnly> WeekDays { get; set; } = new();

        public List<TeacherGroupItemViewModel> Groups { get; set; } = new();
        public List<TeacherSubjectItemViewModel> Subjects { get; set; } = new();
        public List<ScheduleItemViewModel> ScheduleItems { get; set; } = new();

        public List<string> Days { get; set; } = new()
        {
            "Понеділок",
            "Вівторок",
            "Середа",
            "Четвер",
            "Пʼятниця",
            "Субота"
        };
    }

    public class ScheduleItemViewModel
    {
        public int Id { get; set; }
        public int GroupId { get; set; }
        public int SubjectId { get; set; }
        public string SubjectName { get; set; } = "";

        public int TeacherId { get; set; }

        public DateOnly LessonDate { get; set; }
        public int LessonNumber { get; set; }

        public string? Description { get; set; }
    }
}
