using Microsoft.AspNetCore.Mvc;
using FinanceAI.Models;

namespace FinanceAI.Controllers
{
    public class FormController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(SinavForm model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            return Content("Form başarılı!");
        }
    }
}