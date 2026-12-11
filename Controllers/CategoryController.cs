using GemJam.Data;
using GemJam.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace GemJam.Controllers
{
    public class CategoryController : Controller
    {
        private readonly ApplicationDBContext _context;
        public CategoryController(ApplicationDBContext context)
        {
            _context = context;
        }
        public IActionResult index()
        {
            var categories = _context.Categories.ToList();
            return View(categories);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Create")]
        public IActionResult CreatePost(Category category)
        {
            if(!String.IsNullOrWhiteSpace(category.Name) && _context.Categories.Any(c => c.Name.ToLower() == category.Name.ToLower()))
            {
                ModelState.AddModelError("", "Category name already exists!");
            }
            if (ModelState.IsValid)
            {   
                _context.Categories.Add(category);
                _context.SaveChanges();
                TempData["success"] = "Category Created Successfully";
                return RedirectToAction("index");
            }
            return View();
        }
        public IActionResult Update(int? id){
            if(id == null || id == 0) return NotFound();
            var category = _context.Categories.Find(id);
            if(category == null) return NotFound();
            return View(category);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Update")]
        public IActionResult UpdatePost(Category category)
        {
            if(!String.IsNullOrWhiteSpace(category.Name) 
            && _context.Categories.Any(
                c => (c.Name.ToLower() == category.Name.ToLower()) 
                    && (c.CategoryId != category.CategoryId)))
            {
                ModelState.AddModelError("", "Category name already exists!");
            }
            if (ModelState.IsValid)
            {   
                _context.Categories.Update(category);
                _context.SaveChanges();
                TempData["success"] = "Category Updates Successfully";
                return RedirectToAction("index");
            }
            return View();
        }
        public IActionResult Delete(int? id){
            if(id == null || id == 0) return NotFound();
            var category = _context.Categories.Find(id);
            if(category == null) return NotFound();
            return View(category);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]
        public IActionResult DeletePost(int? id)
        {
            var category = _context.Categories.Find(id);
            if(category == null) return NotFound();
            _context.Categories.Remove(category);
            _context.SaveChanges();
            TempData["success"] = "Category Deleted Successfully";
            return RedirectToAction("index");
        }
    }
}
