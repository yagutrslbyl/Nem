using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nem.DAL;
using Nem.Models;
using Nem.Utilities;
using Nem.ViewModels;

namespace Nem.Areas.Admin.Controllers
{
    [Area("Admin")]

    public class ProductController : Controller
    {
        AppDbContext _context;
        IWebHostEnvironment _env;
        public ProductController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }
        public IActionResult Index()
        {
          
            var products = _context.Products
                .Include(c=> c.Category)
                .ToList();
            return View(products);
        }
        public IActionResult Create()
        {
            ViewBag.Categories = _context.Categories.ToList();

            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(ProductCreateVM vm)
        {
            ViewBag.Categories = _context.Categories.ToList();

            var image = await vm.ImageUrl.UploadImage(_env, "Upload/Product");
            Category category = _context.Categories.FirstOrDefault(c => c.Id == vm.CategoryId);
            Product product = new()
            {
                Name = vm.Name,
                Description = vm.Description,
                ImageUrl = image,
                Category = category
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }
    }
}
