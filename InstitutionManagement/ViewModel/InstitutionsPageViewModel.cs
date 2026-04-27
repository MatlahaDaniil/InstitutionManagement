namespace InstitutionManagement.ViewModel
{
    public class InstitutionsPageViewModel
    {
        public List<InstitutionItemViewModel> Institutions { get; set; } = new();
        public int TotalInstitutions { get; set; }
        public int TotalStudents { get; set; }
        public int TotalTeachers { get; set; }
        public int TotalAdmins { get; set; }
    }
}