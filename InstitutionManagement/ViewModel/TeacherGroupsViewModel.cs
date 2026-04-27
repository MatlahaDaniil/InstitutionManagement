using InstitutionManagement.ViewModel.InstitutionManagement.ViewModel;

namespace InstitutionManagement.ViewModel
{
    public class TeacherGroupsViewModel
    {
        public int TeacherId { get; set; }
        public string TeacherName { get; set; } = "";

        public List<TeacherGroupItemViewModel> Groups { get; set; } = new();
    }
}
