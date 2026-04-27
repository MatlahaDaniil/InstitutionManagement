namespace InstitutionManagement.ViewModel
{
    public class UsersPageViewModel
    {
        public List<UserItemViewModel> Users { get; set; } = new();
        public int StudentsCount { get; set; }
        public int TeachersCount { get; set; }
        public int AdminsCount { get; set; }
        public int TotalCount { get; set; }
    }
}