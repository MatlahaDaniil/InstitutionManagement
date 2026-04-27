using System;
using System.Collections.Generic;

namespace InstitutionManagement.Models;

public partial class Student
{
    public int Id { get; set; }

    public string FullName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Login { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public int GroupId { get; set; }

    public int InstitutionId { get; set; }

    public virtual Group Group { get; set; } = null!;

    public virtual Institution Institution { get; set; } = null!;

    public virtual ICollection<Progress> Progresses { get; set; } = new List<Progress>();
}
