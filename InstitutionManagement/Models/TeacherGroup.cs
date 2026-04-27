using System;
using System.Collections.Generic;

namespace InstitutionManagement.Models;

public partial class TeacherGroup
{
    public int Id { get; set; }

    public int TeacherId { get; set; }

    public int GroupId { get; set; }

    public virtual Group Group { get; set; } = null!;

    public virtual Teacher Teacher { get; set; } = null!;
}
