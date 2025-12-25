namespace LearningService.Models
{
    public class LessonCompletedEvent
    {
        public string UserId { get; set; } = "";
        public string CourseId { get; set; } = "";
        public DateTime CompletedAt { get; set; } = DateTime.UtcNow;
    }
}
