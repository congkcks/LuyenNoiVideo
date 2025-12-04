using System;
using System.Collections.Generic;

namespace LuyenNgheVideo.Models;

public partial class Lesson
{
    public int Id { get; set; }

    public int? TopicId { get; set; }

    public string Title { get; set; } = null!;

    public string VideoUrl { get; set; } = null!;

    public string? ThumbnailUrl { get; set; }

    public int? DurationSeconds { get; set; }

    public string? Level { get; set; }

    public int? ViewCount { get; set; }

    public bool? IsShadowingEnabled { get; set; }

    public bool? IsDictationEnabled { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<LessonSentence> LessonSentences { get; set; } = new List<LessonSentence>();

    public virtual Topic? Topic { get; set; }
}
