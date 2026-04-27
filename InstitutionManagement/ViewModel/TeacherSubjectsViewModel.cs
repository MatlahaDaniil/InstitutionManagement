using InstitutionManagement.ViewModel.InstitutionManagement.ViewModel;

namespace InstitutionManagement.ViewModel
{
    public class TeacherSubjectsViewModel
    {
        public int TeacherId { get; set; }
        public string TeacherName { get; set; } = "";

        public List<TeacherSubjectItemViewModel> Subjects { get; set; } = new();
    }
}
