using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Csharp_project.Data;
using Csharp_project.Models;

namespace Csharp_project.Controllers
{
    public class WorksController : Controller
    {
        private readonly ApplicationDbContext _context;
        private const int ItemsPerPage = 50; // Для чтения произведения
        private const int WorksPerPage = 10; // Для списка произведений

        public WorksController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Works
        public async Task<IActionResult> Index(string? search, string? searchType, Genre? genre, string? sortBy, int page = 1)
        {
            var query = _context.Works
                .Include(w => w.Author)
                .Include(w => w.Comments)
                .Include(w => w.Ratings)
                .Where(w => w.Author == null || !w.Author.IsDeleted)
                .AsQueryable();

            // Поиск
            if (!string.IsNullOrEmpty(search))
            {
                switch (searchType?.ToLower())
                {
                    case "author":
                        query = query.Where(w => w.Author != null && w.Author.Login.Contains(search));
                        break;
                    case "title":
                        query = query.Where(w => w.Title.Contains(search));
                        break;
                    case "genre":
                        if (Enum.TryParse<Genre>(search, true, out var genreValue))
                        {
                            query = query.Where(w => w.Genre == genreValue);
                        }
                        break;
                    default:
                        query = query.Where(w => w.Title.Contains(search) || 
                                                (w.Author != null && w.Author.Login.Contains(search)));
                        break;
                }
            }

            // Фильтр по жанру
            if (genre.HasValue)
            {
                query = query.Where(w => w.Genre == genre.Value);
            }

            // Сортировка
            switch (sortBy?.ToLower())
            {
                case "rating":
                    query = query.OrderByDescending(w => w.Ratings.Any() ? w.Ratings.Average(r => r.Value) : 0);
                    break;
                case "comments":
                    query = query.OrderByDescending(w => w.Comments.Count);
                    break;
                case "date":
                    query = query.OrderByDescending(w => w.PublicationDate);
                    break;
                case "genre":
                    query = query.OrderBy(w => w.Genre);
                    break;
                default:
                    query = query.OrderByDescending(w => w.PublicationDate);
                    break;
            }

            var totalItems = await query.CountAsync();
            var works = await query
                .Skip((page - 1) * WorksPerPage)
                .Take(WorksPerPage)
                .ToListAsync();

            ViewBag.Search = search;
            ViewBag.SearchType = searchType;
            ViewBag.Genre = genre;
            ViewBag.SortBy = sortBy;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling(totalItems / (double)WorksPerPage);

            return View(works);
        }

        // GET: Works/Top50
        public async Task<IActionResult> Top50(string? sortBy, Genre? genre)
        {
            var query = _context.Works
                .Include(w => w.Author)
                .Include(w => w.Comments)
                .Include(w => w.Ratings)
                .Where(w => w.Author == null || !w.Author.IsDeleted)
                .AsQueryable();

            // Фильтр по жанру
            if (genre.HasValue)
            {
                query = query.Where(w => w.Genre == genre.Value);
            }

            // Сортировка
            switch (sortBy?.ToLower())
            {
                case "rating":
                    query = query.OrderByDescending(w => w.Ratings.Any() ? w.Ratings.Average(r => r.Value) : 0);
                    break;
                case "comments":
                    query = query.OrderByDescending(w => w.Comments.Count);
                    break;
                case "genre":
                    query = query.OrderBy(w => w.Genre).ThenByDescending(w => w.Ratings.Any() ? w.Ratings.Average(r => r.Value) : 0);
                    break;
                default:
                    query = query.OrderByDescending(w => w.Ratings.Any() ? w.Ratings.Average(r => r.Value) : 0);
                    break;
            }

            var topWorks = await query.Take(50).ToListAsync();

            ViewBag.SortBy = sortBy;
            ViewBag.Genre = genre;

            return View(topWorks);
        }

        // GET: Works/Details/5
        public async Task<IActionResult> Details(int? id, int page = 1)
        {
            if (id == null)
            {
                return NotFound();
            }

            var work = await _context.Works
                .Include(w => w.Author)
                .Include(w => w.Comments)
                    .ThenInclude(c => c.User)
                .Include(w => w.Ratings)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (work == null)
            {
                return NotFound();
            }

            // Разбиваем произведение на страницы
            var content = work.Content;
            var words = content.Split(new[] { ' ', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
            var totalPages = (int)Math.Ceiling(words.Length / (double)ItemsPerPage);
            
            var startIndex = (page - 1) * ItemsPerPage;
            var pageWords = words.Skip(startIndex).Take(ItemsPerPage);
            var pageContent = string.Join(" ", pageWords);

            ViewBag.PageContent = pageContent;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.WorkId = id;

            // Проверяем, оценил ли текущий пользователь это произведение
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId.HasValue)
            {
                ViewBag.UserRating = await _context.Ratings
                    .FirstOrDefaultAsync(r => r.WorkId == id && r.UserId == userId);
            }

            return View(work);
        }

        // GET: Works/Create
        public IActionResult Create()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            return View();
        }

        // POST: Works/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Title,Genre,Content")] Work work)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            if (ModelState.IsValid)
            {
                work.AuthorId = userId;
                work.PublicationDate = DateTime.Now;
                work.Rating = 0;

                _context.Add(work);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Details), new { id = work.Id });
            }
            return View(work);
        }

        // POST: Works/Rate
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Rate(int workId, int value)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return Json(new { success = false, message = "Необходимо войти в систему" });
            }

            if (value < 0 || value > 100)
            {
                return Json(new { success = false, message = "Оценка должна быть от 0 до 100" });
            }

            // Проверяем, не оценил ли уже пользователь это произведение
            var existingRating = await _context.Ratings
                .FirstOrDefaultAsync(r => r.WorkId == workId && r.UserId == userId);

            if (existingRating != null)
            {
                existingRating.Value = value;
                existingRating.CreatedDate = DateTime.Now;
            }
            else
            {
                var rating = new Rating
                {
                    WorkId = workId,
                    UserId = userId,
                    Value = value,
                    CreatedDate = DateTime.Now
                };
                _context.Add(rating);
            }

            await _context.SaveChangesAsync();

            // Пересчитываем средний рейтинг
            var work = await _context.Works
                .Include(w => w.Ratings)
                .FirstOrDefaultAsync(w => w.Id == workId);

            if (work != null)
            {
                work.Rating = work.Ratings.Any() ? work.Ratings.Average(r => r.Value) : 0;
                await _context.SaveChangesAsync();
            }

            return Json(new { success = true, rating = work?.Rating ?? 0 });
        }
    }
}

