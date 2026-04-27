using System;
using System.Collections.Generic;

namespace InstitutionManagement.Models;

public partial class Admin
{
    public int Id { get; set; }

    public string FullName { get; set; } = null!;

    public string Login { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public int InstitutionId { get; set; }

    public virtual Institution Institution { get; set; } = null!;
}
