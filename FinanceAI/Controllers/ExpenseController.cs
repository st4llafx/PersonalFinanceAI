using Microsoft.AspNetCore.Mvc;
using FinanceAI.Data;
using ClosedXML.Excel;
using System.IO;

namespace FinanceAI.Controllers
{
    public class ExpenseController : Controller
    {
        private readonly AppDbContext _context;

        public ExpenseController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var data = _context.Expenses.ToList();
            return View(data);
        }

        public IActionResult ExportExcel()
        {
            var data = _context.Expenses.ToList();

            using var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("Harcamalar");

            ws.Cell(1, 1).Value = "Kategori";
            ws.Cell(1, 2).Value = "Tutar";
            ws.Cell(1, 3).Value = "Açıklama";

            int row = 2;

            foreach (var item in data)
            {
                ws.Cell(row, 1).Value = item.Category;
                ws.Cell(row, 2).Value = item.Amount;
                ws.Cell(row, 3).Value = item.Description;
                row++;
            }

            using var stream = new MemoryStream();
            wb.SaveAs(stream);

            return File(stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "harcamalar.xlsx");
        }
    }
}