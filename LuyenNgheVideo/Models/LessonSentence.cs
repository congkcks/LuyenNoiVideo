using System;
using System.Collections.Generic;

namespace LuyenNgheVideo.Models;

public partial class LessonSentence
{
    public int Id { get; set; }

    public int? LessonId { get; set; }

    public int Sequence { get; set; }

    public double? StartTime { get; set; }

    public double? EndTime { get; set; }

    public string English { get; set; } = null!;

    public string? Vietnamese { get; set; }

    public virtual Lesson? Lesson { get; set; }
}
