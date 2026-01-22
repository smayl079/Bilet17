
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Bilet17.Areas.Admin.ViewModels.CategoryVMs;
using Bilet17.Models;
using Bilet17.Data;
using Microsoft.EntityFrameworkCore;

namespace Bilet17.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public class CategoryController : Controller
    {
        private readonly AppDbContext _context;

        public CategoryController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            IEnumerable<Category> categories = await _context.Categories.OrderByDescending(m => m.Id)
                .Where(c => !c.IsDeleted).ToListAsync();

            IEnumerable<GetAllCategoryVM> getAllCategoryVMs = categories.Select(c => new GetAllCategoryVM()
            {
                Id = c.Id,
                Name = c.Name
            });

            return View(getAllCategoryVMs);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateCategoryVM request)
        {
            if (!ModelState.IsValid) return View();

            bool isExist = await _context.Categories.AnyAsync(c => c.Name.Trim().ToLower() == request.Name.Trim().ToLower());

            if (isExist)
            {
                ModelState.AddModelError("Name", "Bu adda movcuddur!");
                return View();
            }

            Category newCategory = new()
            {
                Name = request.Name
            };

            await _context.Categories.AddAsync(newCategory);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Detail(int? id)
        {
            if (id is null) return BadRequest();

            Category category = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted);

            if (category == null) return NotFound();

            DetailCategoryVM detailCategoryVM = new()
            {
                Id = category.Id,
                Name = category.Name
            };

            return View(detailCategoryVM);
        }

        [HttpGet]
        public async Task<IActionResult> Update(int? id)
        {
            if (id is null) return BadRequest();

            Category category = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted);

            if (category == null) return NotFound();

            UpdateCategoryVM updateCategoryVM = new()
            {
                Name = category.Name
            };

            return View(updateCategoryVM);
        }

        [HttpPost]
        public async Task<IActionResult> Update(int? id, UpdateCategoryVM request)
        {
            if (id is null) return BadRequest();

            if (!ModelState.IsValid) return View();

            Category category = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted);
            if (category == null) return NotFound();

            bool isExist = await _context.Categories.AnyAsync(c => c.Name.Trim().ToLower() == request.Name.Trim().ToLower() && c.Id != id);

            if (isExist)
            {
                ModelState.AddModelError("Name", "Bu adda movcuddur!");
                return View();
            }

            category.Name = request.Name;

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id is null) return BadRequest();

            Category category = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted);
            if (category == null) return NotFound();

            // Soft delete - mark as deleted
            category.IsDeleted = true;
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}