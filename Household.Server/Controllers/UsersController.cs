using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Household.Server.Models; 
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;

public class UsersController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;

    public UsersController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
    {
        _context = context;
        _userManager = userManager;
        _signInManager = signInManager;
    }

    // GET: Users
    public async Task<IActionResult> Index()
    {
        return View(await _context.Users.ToListAsync());
    }

    // GET: Users/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: Users/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("UserName,Email,FullName")] ApplicationUser user, string password)
    {
        if (string.IsNullOrEmpty(password))
        {
            ModelState.AddModelError("Password", "Пароль обязателен.");
        }
        else if (password.Length < 6) // Пример минимальной длины
        {
            ModelState.AddModelError("Password", "Пароль должен содержать минимум 6 символов.");
        }

        if (ModelState.IsValid)
        {
            var result = await _userManager.CreateAsync(user, password);
            if (result.Succeeded)
            {
                return RedirectToAction(nameof(Index));
            }
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
        }
        return View(user);
    }

    // Метод для логина (для API)
    [HttpPost("login")]
    [Route("api/users/login")]
    public async Task<IActionResult> Login([FromBody] LoginModel model)
    {
        var user = await _userManager.FindByNameAsync(model.Username);
        if (user != null && await _userManager.CheckPasswordAsync(user, model.Password))
        {
            await _signInManager.SignInAsync(user, isPersistent: false);
            var token = "dummy-jwt-token"; // Замените на реальный JWT
            return Ok(new { success = true, token = token, message = "Успешный вход" });
        }
        return Unauthorized(new { success = false, message = "Неверные учетные данные" });
    }
}

public class LoginModel
{
    [Required]
    public string Username { get; set; }
    [Required]
    public string Password { get; set; }
}