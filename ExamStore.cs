using ExamTimerDemo.Models;
using System.Collections.Concurrent;

namespace ExamTimerDemo
{
    public static class ExamStore
    {
        public static ConcurrentDictionary<string, ExamSession> Exams = new();
    }
}
