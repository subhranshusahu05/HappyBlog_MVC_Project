using HappyBlog.Data;
using HappyBlog.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Runtime.CompilerServices;

namespace HappyBlog.Controllers
{
    [Authorize(Roles = "Admin")]
    public class CategoryController : Controller
    {
        private readonly AppDbContext _context;
        public CategoryController(AppDbContext context)
        {
            _context = context;
        }

        //GET:Category
        public async Task<IActionResult> Index()
        {
            var categories = await _context.Categories.OrderBy(c => c.Id).ToListAsync();

            return View(categories);
        }

        //GET:Categories/Create

        public IActionResult Create()
        {
            return View();
        }

        //POST:Categories/Create
        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> Create(Category category)
        {
            if (ModelState.IsValid)
            {
                _context.Categories.Add(category);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Category Created Successfully";

                return RedirectToAction(nameof(Index));
            }
            return View(category);
        }

        //GET:Categories/Edit/Id
        public async Task<IActionResult> Edit(int id)
        {
            var category = await _context.Categories.FindAsync(id);

            if (category == null)
            {
                return NotFound();
            }

            return View(category);
        }

        //POST:Categories/Edit/Id

        [HttpPost]

        [ValidateAntiForgeryToken]

        public async Task<IActionResult> Edit(int id, Category category)
        {
            if (id != category.Id)
            {
                return BadRequest();
            }

            if (ModelState.IsValid)
            {
                _context.Categories.Update(category);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Category Updated Successfully";

                return RedirectToAction(nameof(Index));
            }

            return View(category);
        }

        //GET:Categories/Delete/Id

        public async Task<IActionResult> Delete(int id)
        {
            var category = await _context.Categories.Include(c => c.Posts).FirstOrDefaultAsync(c => c.Id == id);

            if (category == null)
            {
                return NotFound();
            }

            return View(category);

        }

        //POST:Categories/Delete/Id

        [HttpPost,ActionName("Delete")]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var category = await _context.Categories.Include(c => c.Posts).FirstOrDefaultAsync(c => c.Id == id);

            if (category == null)
            {
                return NotFound();
            }


            if (category.Posts != null && category.Posts.Any())
            {
                TempData["Error"] = "Cannot delete this category because posts are associated with it.";

                return RedirectToAction(nameof(Index));
            }

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Category Deleted Successfully";
            return RedirectToAction(nameof(Index));


        }




    }
}
