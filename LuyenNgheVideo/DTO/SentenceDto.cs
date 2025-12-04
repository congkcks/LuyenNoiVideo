namespace LuyenNgheVideo.DTO;

public class SentenceCreateDto
{
    public int LessonId { get; set; }
    public int Sequence { get; set; }
    public float? StartTime { get; set; }
    public float? EndTime { get; set; }
    public string English { get; set; } = "";
    public string? Vietnamese { get; set; }
}
