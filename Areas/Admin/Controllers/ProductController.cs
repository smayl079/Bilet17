


using Bilet17.Areas.Admin.ViewModels.ProductVMs;
using Bilet17.Data;
using Bilet17.Helpers;
using Bilet17.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Bilet17.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public class ProductController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public ProductController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task<IActionResult> Index()
        {
            IEnumerable<GetAllProductVM> getAllProductVMs = await _context.Products
                .Where(p => !p.IsDeleted)
                .Include(p => p.ProductImages)
                .Include(p => p.Category)
                .Select(p => new GetAllProductVM
                {
                    Id = p.Id,
                    MainImage = p.ProductImages.FirstOrDefault(m => m.IsMain).Image,
                    Name = p.Name,
                    Price = p.Price,
                    CategoryName = p.Category.Name
                }).OrderByDescending(m => m.Id).ToListAsync();

            return View(getAllProductVMs);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Categories = await GetAllCategories();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateProductVM request)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = await GetAllCategories();
                return View();
            }

            if (!request.MainImage.CheckFileType("image/"))
            {
                ViewBag.Categories = await GetAllCategories();

                ModelState.AddModelError("MainImage", "Shekil tipinde olmalidir!");
                return View();
            }

            if (request.MainImage.CheckFileSize(2000))
            {
                ViewBag.Categories = await GetAllCategories();

                ModelState.AddModelError("MainImage", "Shekil max 2mb olmalidir!");
                return View();
            }

            foreach (var item in request.AdditionalImages)
            {
                if (!item.CheckFileType("image/"))
                {
                    ViewBag.Categories = await GetAllCategories();

                    ModelState.AddModelError("AdditionalImages", "Shekil tipinde olmalidir!");
                    return View();
                }

                if (item.CheckFileSize(2000))
                {
                    ViewBag.Categories = await GetAllCategories();

                    ModelState.AddModelError("AdditionalImages", "Shekil max 2mb olmalidir!");
                    return View();
                }
            }

            bool isExist = await _context.Categories.AnyAsync(c => c.Id == request.CategoryId && !c.IsDeleted);

            if (!isExist)
            {
                ViewBag.Categories = await GetAllCategories();
                ModelState.AddModelError("CategoryId", "Category tapilmadi!");
                return View();
            }

            Product newProduct = new()
            {
                Name = request.Name,
                Description = request.Description,
                Price = request.Price,
                CategoryId = request.CategoryId
            };

            await _context.Products.AddAsync(newProduct);
            await _context.SaveChangesAsync();

            List<ProductImage> productImages = new();

            string mainFileName = request.MainImage.GenerateFileName();
            string mainImagePath = _env.WebRootPath.GetFilePath("img", mainFileName);
            request.MainImage.SaveFile(mainImagePath);

            ProductImage newMainImage = new()
            {
                Image = mainFileName,
                IsMain = true,
                ProductId = newProduct.Id
            };

            productImages.Add(newMainImage);

            foreach (var item in request.AdditionalImages)
            {
                string additionalFileName = item.GenerateFileName();
                string additionalImagePath = _env.WebRootPath.GetFilePath("img", additionalFileName);
                item.SaveFile(additionalImagePath);

                ProductImage newAdditionalImage = new()
                {
                    Image = additionalFileName,
                    ProductId = newProduct.Id,
                    IsMain = false
                };

                productImages.Add(newAdditionalImage);
            }

            await _context.ProductImages.AddRangeAsync(productImages);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Update(int? id)
        {
            if (id == null) return BadRequest();

            Product? product = await _context.Products
                .Include(p => p.ProductImages)
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => !p.IsDeleted && p.Id == id);

            if (product == null) return NotFound();

            ViewBag.Categories = await GetAllCategories();

            UpdateProductVM updateProductVM = new()
            {
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                CategoryId = product.CategoryId.Value,
                MainPhoto = product.ProductImages.FirstOrDefault(pi => pi.IsMain)?.Image,
                AdditionalPhotos = product.ProductImages.Where(pi => !pi.IsMain).Select(pi => pi.Image).ToList()
            };

            return View(updateProductVM);
        }

        [HttpPost]
        public async Task<IActionResult> Update(int? id, UpdateProductVM request)
        {
            if (id == null) return BadRequest();

            Product? product = await _context.Products
    .Include(p => p.ProductImages)
    .FirstOrDefaultAsync(p => !p.IsDeleted && p.Id == id);

            if (product == null) return NotFound();

            bool isExist = await _context.Categories.AnyAsync(c => c.Id == request.CategoryId && !c.IsDeleted);

            if (!isExist)
            {
                ViewBag.Categories = await GetAllCategories();

                request.MainPhoto = product.ProductImages.FirstOrDefault(pi => pi.IsMain)?.Image;
                request.AdditionalPhotos = product.ProductImages.Where(pi => !pi.IsMain).Select(pi => pi.Image).ToList();

                ModelState.AddModelError("CategoryId", "Category tapilmadi!");
                return View(request);
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Categories = await GetAllCategories();

                request.MainPhoto = product.ProductImages.FirstOrDefault(pi => pi.IsMain)?.Image;
                request.AdditionalPhotos = product.ProductImages.Where(pi => !pi.IsMain).Select(pi => pi.Image).ToList();

                return View(request);
            }

            if (request.MainImage != null)
            {
                if (!request.MainImage.CheckFileType("image/"))
                {
                    ViewBag.Categories = await GetAllCategories();

                    request.MainPhoto = product.ProductImages.FirstOrDefault(pi => pi.IsMain)?.Image;
                    request.AdditionalPhotos = product.ProductImages.Where(pi => !pi.IsMain).Select(pi => pi.Image).ToList();

                    ModelState.AddModelError("MainImage", "Shekil tipinde olmalidir!");
                    return View(request);
                }

                if (request.MainImage.CheckFileSize(2000))
                {
                    ViewBag.Categories = await GetAllCategories();

                    request.MainPhoto = product.ProductImages.FirstOrDefault(pi => pi.IsMain)?.Image;
                    request.AdditionalPhotos = product.ProductImages.Where(pi => !pi.IsMain).Select(pi => pi.Image).ToList();

                    ModelState.AddModelError("MainImage", "Shekil max 2mb olmalidir!");
                    return View(request);
                }
            }

            if (request.AdditionalImages != null)
            {
                foreach (var item in request.AdditionalImages)
                {
                    if (!item.CheckFileType("image/"))
                    {
                        ViewBag.Categories = await GetAllCategories();

                        request.MainPhoto = product.ProductImages.FirstOrDefault(pi => pi.IsMain)?.Image;
                        request.AdditionalPhotos = product.ProductImages.Where(pi => !pi.IsMain).Select(pi => pi.Image).ToList();

                        ModelState.AddModelError("AdditionalImages", "Shekil tipinde olmalidir!");
                        return View(request);
                    }

                    if (item.CheckFileSize(2000))
                    {
                        ViewBag.Categories = await GetAllCategories();

                        request.MainPhoto = product.ProductImages.FirstOrDefault(pi => pi.IsMain)?.Image;
                        request.AdditionalPhotos = product.ProductImages.Where(pi => !pi.IsMain).Select(pi => pi.Image).ToList();

                        ModelState.AddModelError("AdditionalImages", "Shekil max 2mb olmalidir!");
                        return View(request);
                    }
                }
            }

            if (request.MainImage != null)
            {
                var oldMainImage = product.ProductImages.FirstOrDefault(pi => pi.IsMain);
                if (oldMainImage != null)
                {
                    string oldMainPath = _env.WebRootPath.GetFilePath("img", oldMainImage.Image);
                    oldMainPath.DeleteFile();
                }

                string mainFileName = request.MainImage.GenerateFileName();
                string mainPath = _env.WebRootPath.GetFilePath("img", mainFileName);
                request.MainImage.SaveFile(mainPath);

                var mainImage = product.ProductImages.FirstOrDefault(p => p.IsMain);
                if (mainImage != null)
                {
                    mainImage.Image = mainFileName;
                }
            }

            if (request.AdditionalImages != null)
            {
                var oldAdditionalImages = product.ProductImages.Where(pi => !pi.IsMain).ToList();

                foreach (var item in oldAdditionalImages)
                {
                    string oldAdditionalPath = _env.WebRootPath.GetFilePath("img", item.Image);
                    oldAdditionalPath.DeleteFile();
                }

                // Remove old additional images from database
                _context.ProductImages.RemoveRange(oldAdditionalImages);

                // Add new additional images
                foreach (var item in request.AdditionalImages)
                {
                    string additionalFileName = item.GenerateFileName();
                    string additionalPath = _env.WebRootPath.GetFilePath("img", additionalFileName);
                    item.SaveFile(additionalPath);

                    ProductImage newAdditionalImage = new()
                    {
                        Image = additionalFileName,
                        ProductId = product.Id,
                        IsMain = false
                    };

                    product.ProductImages.Add(newAdditionalImage);
                }
            }

            product.Name = request.Name;
            product.Description = request.Description;
            product.Price = request.Price;
            product.CategoryId = request.CategoryId;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return BadRequest();

            Product? product = await _context.Products
                .Include(p => p.ProductImages)
                .FirstOrDefaultAsync(p => !p.IsDeleted && p.Id == id);

            if (product == null) return NotFound();

            // Soft delete - mark as deleted
            product.IsDeleted = true;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<SelectList> GetAllCategories()
        {
            var categories = await _context.Categories
                .Where(c => !c.IsDeleted)
                .ToListAsync();

            return new SelectList(categories, "Id", "Name");
        }
    }
}
