using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project.Data;
using Project.Models;
using Project.ViewModels;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace Project.Controllers
{
    public class ParentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ParentController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Parent/Register
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // POST: Parent/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Check if email already exists
            if (await _context.Parents.AnyAsync(p => p.Email == model.Email))
            {
                ModelState.AddModelError("Email", "Email is already registered");
                return View(model);
            }

            // Create new parent
            var parent = new Parent
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                Email = model.Email,
                PhoneNumber = model.PhoneNumber,
                PasswordHash = HashPassword(model.Password)
            };

            _context.Parents.Add(parent);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Registration successful! Please login.";
            return RedirectToAction(nameof(Login));
        }

        // GET: Parent/Login
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // POST: Parent/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var parent = await _context.Parents
                .FirstOrDefaultAsync(p => p.Email == model.Email);

            if (parent == null || !VerifyPassword(model.Password, parent.PasswordHash))
            {
                ModelState.AddModelError(string.Empty, "Invalid email or password");
                return View(model);
            }

            // Create claims
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, parent.ParentId.ToString()),
                new Claim(ClaimTypes.Name, $"{parent.FirstName} {parent.LastName}"),
                new Claim(ClaimTypes.Email, parent.Email)
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var authProperties = new AuthenticationProperties
            {
                IsPersistent = model.RememberMe,
                ExpiresUtc = model.RememberMe ? DateTimeOffset.UtcNow.AddDays(30) : DateTimeOffset.UtcNow.AddHours(2)
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProperties);

            return RedirectToAction(nameof(Dashboard));
        }

        // GET: Parent/Dashboard
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Dashboard()
        {
            var parentId = GetCurrentParentId();
            if (parentId == null)
            {
                return RedirectToAction(nameof(Login));
            }

            var parent = await _context.Parents
                .Include(p => p.Children)
                .FirstOrDefaultAsync(p => p.ParentId == parentId.Value);

            if (parent == null)
            {
                return RedirectToAction(nameof(Login));
            }

            var viewModel = new DashboardViewModel
            {
                Parent = parent,
                Children = parent.Children.ToList()
            };

            return View(viewModel);
        }

        // GET: Parent/AddChild
        [Authorize]
        [HttpGet]
        public IActionResult AddChild()
        {
            return View();
        }

        // POST: Parent/AddChild
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddChild(AddChildViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var parentId = GetCurrentParentId();
            if (parentId == null)
            {
                return RedirectToAction(nameof(Login));
            }

            // Validate birth date (not in future)
            if (model.BirthDate > DateTime.Today)
            {
                ModelState.AddModelError("BirthDate", "Birth date cannot be in the future");
                return View(model);
            }

            var child = new Child
            {
                ParentId = parentId.Value,
                FirstName = model.FirstName,
                LastName = model.LastName,
                BirthDate = model.BirthDate,
                Gender = model.Gender
            };

            _context.Children.Add(child);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Child added successfully!";
            return RedirectToAction(nameof(Dashboard));
        }

        // GET: Parent/ChildDetails/5
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> ChildDetails(int id)
        {
            var parentId = GetCurrentParentId();
            if (parentId == null)
            {
                return RedirectToAction(nameof(Login));
            }

            var child = await _context.Children
                .Include(c => c.Parent)
                .Include(c => c.Measurements.OrderByDescending(m => m.Date))
                .Include(c => c.ChildVaccineSchedules)
                    .ThenInclude(cvs => cvs.Vaccine)
                .FirstOrDefaultAsync(c => c.ChildId == id);

            if (child == null)
            {
                return NotFound();
            }

            // Ensure parent can only access their own children
            if (child.ParentId != parentId.Value)
            {
                return Forbid();
            }

            var viewModel = new ChildDetailsViewModel
            {
                Child = child,
                VaccinationSchedules = child.ChildVaccineSchedules
                    .OrderBy(cvs => cvs.DueDate)
                    .ToList(),
                Measurements = child.Measurements.ToList()
            };

            return View(viewModel);
        }

        // GET: Parent/Logout
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction(nameof(Login));
        }

        // Helper Methods
        private int? GetCurrentParentId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim != null && int.TryParse(userIdClaim.Value, out int parentId))
            {
                return parentId;
            }
            return null;
        }

        private string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hashedBytes);
            }
        }

        private bool VerifyPassword(string password, string hash)
        {
            var hashOfInput = HashPassword(password);
            return hashOfInput == hash;
        }
    }
}
