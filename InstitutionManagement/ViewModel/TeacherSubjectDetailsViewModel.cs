using InstitutionManagement.ViewModel.InstitutionManagement.ViewModel;

namespace InstitutionManagement.ViewModel
{
    public class TeacherSubjectDetailsViewModel
    {
        public int TeacherId { get; set; }
        public int SubjectId { get; set; }

        public string SubjectName { get; set; } = "";
        public string FacultyName { get; set; } = "";

        public List<TeacherGroupItemViewModel> Groups { get; set; } = new();
        public List<TeacherGroupStudentViewModel> Students { get; set; } = new();
    }
}
