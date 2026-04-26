using ExamTimerDemo.Models;
using Microsoft.AspNetCore.Mvc;

namespace ExamTimerDemo.Controllers
{
    public class ExamController
        :Controller 
    {

         public ExamController() { }

        public IActionResult Start()
        {
            var userId = "user1"; // normalde identityden gelir

            ExamStore.Exams[userId] = new ExamSession
            {
                UserId = userId,
                StartTime = DateTime.UtcNow,
                DurationMinutes = 10

            };
            return RedirectToAction("Index");
        }

        public IActionResult Index()
        {
            var userId = "user1";
            if (!ExamStore.Exams.ContainsKey(userId))
                return RedirectToAction("Start");

            var exam = ExamStore.Exams[userId];
            var elapsed = DateTime.UtcNow - exam.StartTime;

            var remaining = TimeSpan.FromMinutes(exam.DurationMinutes) - elapsed;
            if (remaining.TotalSeconds <= 0)
                return RedirectToAction("Finish");

            ViewBag.Remaining = remaining.ToString(@"mm\:ss");

            return View();

        }

        public IActionResult Finish()
        {
            var userId = "user1";

            ExamStore.Exams.TryRemove(userId, out _);

            return View();
        }
    }
}
