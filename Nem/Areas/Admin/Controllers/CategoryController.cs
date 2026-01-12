using Microsoft.AspNetCore.Mvc;
using Nem.DAL;
using Nem.Models;
using Nem.ViewModels;

namespace Nem.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CategoryController : Controller
    {
        AppDbContext _context;
        IWebHostEnvironment _env;
        public CategoryController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }
        public IActionResult Index()
        {
            var categories = ViewBag.Categories = _context.Categories.ToList();

            return View(categories);
        }
        public IActionResult Create()
        {
            

            return View();
        }


        [HttpPost]
        public IActionResult Create(CategoryCreateVM vm)
        {
            ViewBag.Categories = _context.Categories.ToList();

        
            var category = new Category
            {
                Name = vm.Name
            };

            _context.Categories.Add(category);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
        public IActionResult Update()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Update(CategoryUpdateVM vm)
        {


            var category = _context.Categories.FirstOrDefault(x => x.Id == vm.Id);

           
            category.Name = vm.Name;

            _context.SaveChanges();

            return RedirectToAction("Index");
        }


        public IActionResult Delete(int id)
        {
            var category = _context.Categories.FirstOrDefault(x => x.Id == id);

            if (category == null)
            {
                return NotFound();
            }

            return View(category);
        }

    }
}
