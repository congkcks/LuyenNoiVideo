namespace LuyenNgheVideo.DTO;

public class LessonDto
{
    public int Id { get; set; }
    public int TopicId { get; set; }
    public string Title { get; set; } = "";
    public string VideoUrl { get; set; } = "";
    public string? ThumbnailUrl { get; set; }
    public int? DurationSeconds { get; set; }
    public string? Level { get; set; }
    public int ViewCount { get; set; }
}

