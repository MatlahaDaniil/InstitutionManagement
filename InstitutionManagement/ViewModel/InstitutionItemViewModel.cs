namespace InstitutionManagement.ViewModel
{
    public class InstitutionItemViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";

        public int FacultiesCount { get; set; }
        public int GroupsCount { get; set; }
        public int StudentsCount { get; set; }
        public int TeachersCount { get; set; }
        public int AdminsCount { get; set; }

        public int TotalUsers => StudentsCount + TeachersCount + AdminsCount;
    }
}