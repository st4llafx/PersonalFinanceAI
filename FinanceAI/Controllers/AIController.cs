using Microsoft.AspNetCore.Mvc;

namespace FinanceAI.Controllers
{
    public class AIController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Analyze(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return View("Index");
            }

            ViewBag.Result = "📊 AI Analiz: Harcama düzenin incelendi... tasarruf potansiyelin var.";

            return View("Index");
        }
    }
}