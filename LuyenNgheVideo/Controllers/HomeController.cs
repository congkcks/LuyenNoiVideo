using LuyenNgheVideo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LuyenNgheVideo.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HomeController : ControllerBase
{
    private readonly PostgresContext _db;

    public HomeController(PostgresContext db)
    {
        _db = db;
    }

    // GET: api/home/topics
    [HttpGet("topics")]
    public async Task<IActionResult> GetTopics()
    {
        var list = await _db.Topics
            .OrderBy(t => t.Id)
            .ToListAsync();

        return Ok(list);
    }

    // GET: api/home/topics/1/lessons
    [HttpGet("topics/{topicId}/lessons")]
    public async Task<IActionResult> GetLessonsByTopic(int topicId)
    {
        var list = await _db.Lessons
            .Where(l => l.TopicId == topicId)
            .OrderBy(l => l.Id)
            .ToListAsync();

        return Ok(list);
    }

    // GET: api/home/lessons/1/sentences
    [HttpGet("lessons/{lessonId}/sentences")]
    public async Task<IActionResult> GetSentencesByLesson(int lessonId)
    {
        var list = await _db.LessonSentences
            .Where(s => s.LessonId == lessonId)
            .OrderBy(s => s.Sequence)
            .ToListAsync();

        return Ok(list);
    }
}
