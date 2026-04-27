namespace InstitutionManagement.ViewModel
{
    public class UserItemViewModel
    {
        public int Id { get; set; }
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public string Login { get; set; } = "";
        public string Role { get; set; } = ""; 
        public string InstitutionName { get; set; } = "";
        public string ExtraInfo { get; set; } = "";
    }
}