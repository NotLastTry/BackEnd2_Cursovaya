using LearningService.Data;
using LearningService.Messaging;
using LearningService.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LearningService.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/courses")]
    public class CoursesController : ControllerBase
    {
        private readonly LearningDbContext _db;
        private readonly RabbitPublisher _publisher;

        public CoursesController(LearningDbContext db, RabbitPublisher publisher)
        {
            _db = db;
            _publisher = publisher;
        }

        /// <summary>Получение списка курсов</summary>
        [HttpGet]
        public IActionResult Get()
        {
            var courses = _db.Courses.ToList();

            // Публикуем событие получения списка курсов
            var evt = new CoursesFetchedEvent
            {
                UserId = User.Identity?.Name ?? "Unknown",
                CoursesCount = courses.Count,
                FetchedAt = DateTime.UtcNow
            };
            _publisher.Publish(evt);

            return Ok(courses);
        }

        /// <summary>Создание курса</summary>
        [HttpPost]
        public IActionResult Create([FromBody] CreateCourseRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Title))
                return BadRequest("Title is required");

            var course = new Course { Title = request.Title };
            _db.Courses.Add(course);
            _db.SaveChanges();

            // -------------------------------
            // Публикация события
            var evt = new LessonCompletedEvent
            {
                UserId = User.Identity?.Name ?? "Unknown",
                CourseId = course.Id.ToString(),
                CompletedAt = DateTime.UtcNow
            };
            _publisher.Publish(evt);
            // -------------------------------

            return Ok(course);
        }
    }
}
