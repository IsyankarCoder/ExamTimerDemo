namespace ExamTimerDemo.Models
{
    public class ExamSession
    {
        public string UserId { get; set; }
        public DateTime StartTime { get; set; }

        public int DurationMinutes { get; set; }

    }
}
