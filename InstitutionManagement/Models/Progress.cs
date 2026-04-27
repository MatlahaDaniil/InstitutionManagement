using System;
using System.Collections.Generic;

namespace InstitutionManagement.Models;

public partial class Progress
{
    public int Id { get; set; }

    public int StudentId { get; set; }

    public int SubjectId { get; set; }

    public int Grade { get; set; }

    public string WorkType { get; set; } = null!;

    public DateOnly GradeDate { get; set; }

    public int? TeacherId { get; set; }

    public string? Comment { get; set; }

    public virtual Student Student { get; set; } = null!;

    public virtual Subject Subject { get; set; } = null!;

    public virtual Teacher? Teacher { get; set; }
}
