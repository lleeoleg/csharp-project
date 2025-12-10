using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Csharp_project.Data;
using Csharp_project.Models;
using System.Security.Cryptography;
using System.Text;

namespace Csharp_project.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Account/Register
        public IActionResult Register()
        {
            return View();
        }

        // POST: Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register([Bind("Login,Password,Email")] User user)
        {
            if (ModelState.IsValid)
            {
                // Проверяем, не существует ли уже пользователь с таким логином или email
                if (await _context.Users.AnyAsync(u => u.Login == user.Login && !u.IsDeleted))
                {
                    ModelState.AddModelError("Login", "Пользователь с таким логином уже существует");
                    return View(user);
                }

                if (await _context.Users.AnyAsync(u => u.Email == user.Email && !u.IsDeleted))
                {
                    ModelState.AddModelError("Email", "Пользователь с таким email уже существует");
                    return View(user);
                }

                // Хешируем пароль
                user.Password = HashPassword(user.Password);
                user.IsDeleted = false;

                _context.Add(user);
                await _context.SaveChangesAsync();

                // Сохраняем информацию о пользователе в сессии
                HttpContext.Session.SetInt32("UserId", user.Id);
                HttpContext.Session.SetString("UserName", user.Login);

                return RedirectToAction("Index", "Home");
            }
            return View(user);
        }

        // GET: Account/Login
        public IActionResult Login()
        {
            return View();
        }

        // POST: Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string login, string password)
        {
            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                ModelState.AddModelError("", "Введите логин и пароль");
                return View();
            }

            var hashedPassword = HashPassword(password);
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Login == login && u.Password == hashedPassword && !u.IsDeleted);

            if (user == null)
            {
                ModelState.AddModelError("", "Неверный логин или пароль");
                return View();
            }

            // Сохраняем информацию о пользователе в сессии
            HttpContext.Session.SetInt32("UserId", user.Id);
            HttpContext.Session.SetString("UserName", user.Login);

            return RedirectToAction("Index", "Home");
        }

        // GET: Account/Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        // GET: Account/Profile
        public async Task<IActionResult> Profile()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login");
            }

            var user = await _context.Users.FindAsync(userId);
            if (user == null || user.IsDeleted)
            {
                return NotFound();
            }

            // Не передаем пароль в представление
            user.Password = "";
            return View(user);
        }

        // GET: Account/Edit
        public async Task<IActionResult> Edit()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login");
            }

            var user = await _context.Users.FindAsync(userId);
            if (user == null || user.IsDeleted)
            {
                return NotFound();
            }

            // Не передаем пароль в представление
            user.Password = "";
            return View(user);
        }

        // POST: Account/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Login,Password,Email")] User user, string? newPassword)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null || userId != id)
            {
                return RedirectToAction("Login");
            }

            if (id != user.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var existingUser = await _context.Users.FindAsync(id);
                    if (existingUser == null || existingUser.IsDeleted)
                    {
                        return NotFound();
                    }

                    // Проверяем уникальность логина и email (кроме текущего пользователя)
                    if (await _context.Users.AnyAsync(u => u.Login == user.Login && u.Id != id && !u.IsDeleted))
                    {
                        ModelState.AddModelError("Login", "Пользователь с таким логином уже существует");
                        user.Password = "";
                        return View(user);
                    }

                    if (await _context.Users.AnyAsync(u => u.Email == user.Email && u.Id != id && !u.IsDeleted))
                    {
                        ModelState.AddModelError("Email", "Пользователь с таким email уже существует");
                        user.Password = "";
                        return View(user);
                    }

                    existingUser.Login = user.Login;
                    existingUser.Email = user.Email;

                    // Обновляем пароль только если указан новый
                    if (!string.IsNullOrEmpty(newPassword))
                    {
                        existingUser.Password = HashPassword(newPassword);
                    }

                    await _context.SaveChangesAsync();

                    // Обновляем сессию
                    HttpContext.Session.SetString("UserName", existingUser.Login);

                    return RedirectToAction(nameof(Profile));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!UserExists(user.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }
            user.Password = "";
            return View(user);
        }

        // GET: Account/Delete
        public async Task<IActionResult> Delete()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login");
            }

            var user = await _context.Users.FindAsync(userId);
            if (user == null || user.IsDeleted)
            {
                return NotFound();
            }

            return View(user);
        }

        // POST: Account/Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null || userId != id)
            {
                return RedirectToAction("Login");
            }

            var user = await _context.Users.FindAsync(id);
            if (user != null && !user.IsDeleted)
            {
                // Мягкое удаление - помечаем как удаленного, но не удаляем из БД
                user.IsDeleted = true;
                await _context.SaveChangesAsync();

                // Очищаем сессию
                HttpContext.Session.Clear();
            }

            return RedirectToAction("Index", "Home");
        }

        private bool UserExists(int id)
        {
            return _context.Users.Any(e => e.Id == id);
        }

        private string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hashedBytes);
            }
        }
    }
}

