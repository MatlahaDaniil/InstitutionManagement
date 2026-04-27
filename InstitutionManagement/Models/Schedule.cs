using System;
using System.Collections.Generic;

namespace InstitutionManagement.Models;

public partial class Schedule
{
    public int Id { get; set; }

    public int GroupId { get; set; }

    public int SubjectId { get; set; }

    public int TeacherId { get; set; }

    public int LessonNumber { get; set; }

    public string? Description { get; set; }

    public DateOnly? LessonDate { get; set; }

    public virtual Group Group { get; set; } = null!;

    public virtual Subject Subject { get; set; } = null!;

    public virtual Teacher Teacher { get; set; } = null!;
}
