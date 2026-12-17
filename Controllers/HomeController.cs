using AzureYachts.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace AzureYachts.Controllers
{
    public class HomeController : Controller
    {
        // Поле для связи с базой
        private readonly AppDbContext _context;

        // Конструктор: получаем базу данных при запуске
        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            // БЕРЕМ ВСЕ ЯХТЫ ИЗ БАЗЫ ДАННЫХ
            var yachts = _context.Yachts.ToList();

            return View(yachts);
        }
        // Метод для открытия страницы с деталями
        // Он принимает ID (например, 5) из ссылки
        public IActionResult Details(int id)
        {
            // Ищем яхту И сразу подгружаем её коллекцию Images
            var yacht = _context.Yachts
                .Include(y => y.Images) // <--- ВОТ ЭТА МАГИЯ ЗАГРУЖАЕТ ГАЛЕРЕЮ
                .FirstOrDefault(y => y.Id == id);

            if (yacht == null)
            {
                return NotFound();
            }

            return View(yacht);
        }
    }

}