using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using TestCoz.Models;

namespace TestCoz.Controllers
{
    public class QuizController : Controller
    {
        private static readonly List<Question> Questions = new List<Question>
        {
            new Question { Id = 1, Text = "ASP.NET hangi şirket tarafından geliştirilmiştir?", Options = new List<string> { "Google", "Microsoft", "Apple" }, CorrectAnswerIndex = 1 },
            new Question { Id = 2, Text = "HTML ne için kullanılır?", Options = new List<string> { "Sayfa yapısı", "Veritabanı", "Sunucu yönetimi" }, CorrectAnswerIndex = 0 },
            new Question { Id = 3, Text = "CSS ne işe yarar?", Options = new List<string> { "Veri depolar", "Tasarımı düzenler", "Sunucu kurar" }, CorrectAnswerIndex = 1 }
        };

        [HttpGet]
        public IActionResult Index()
        {
            return View(Questions);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Submit(Dictionary<int, int> answers)
        {
            int correct = 0;
            foreach (var question in Questions)
            {
                if (answers.TryGetValue(question.Id, out int selected) && selected == question.CorrectAnswerIndex)
                    correct++;
            }
            ViewBag.Score = correct;
            ViewBag.Total = Questions.Count;
            return View("Result");
        }
    }
}
