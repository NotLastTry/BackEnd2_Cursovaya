
namespace LearningService.Models
{
    public class CoursesFetchedEvent
    {
        public string UserId { get; set; } = "";
        public int CoursesCount { get; set; }
        public DateTime FetchedAt { get; set; } = DateTime.UtcNow;
    }
}
