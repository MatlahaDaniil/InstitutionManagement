namespace InstitutionManagement.ViewModel
{
    public class TeacherGroupDetailsViewModel
    {
        public int TeacherId { get; set; }
        public int GroupId { get; set; }

        public string GroupNumber { get; set; } = "";
        public string FacultyName { get; set; } = "";

        public List<TeacherGroupStudentViewModel> Students { get; set; } = new();
    }

    public class TeacherGroupStudentViewModel
    {
        public int Id { get; set; }
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public string Login { get; set; } = "";

        public string Initials =>
            string.Join("", FullName.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Take(2)
                .Select(x => x[0]))
            .ToUpper();
    }
}
