using System;
using System.Collections.Generic;

namespace InstitutionManagement.Models;

public partial class InstitutionRequest
{
    public int Id { get; set; }

    public string InstitutionName { get; set; } = null!;

    public string ApplicantFullName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string? Phone { get; set; }

    public string Login { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public string Status { get; set; } = null!;

    public DateTime CreatedAt { get; set; }
}
