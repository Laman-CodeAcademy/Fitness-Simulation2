using Fitness_Simulation.Context;
using Fitness_Simulation.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace Fitness_Simulation.Areas.Admin.Controllers;
[Area("Admin")]
    public class CategoryController: Controller
    {

    private readonly AppDbContext _context;
    public CategoryController(AppDbContext context)
    {
        _context = context;
    }
        
    public IActionResult Index()
        {
        var categories = _context.Category.ToList();
            return View(categories);
        }


    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(Category category)
    {
        if (!ModelState.IsValid)
        {
            return View(category);
        }

        bool existCategory = _context.Category.Any(c => c.Name.ToLower() == category.Name.ToLower());

        if (existCategory)
        {
            ModelState.AddModelError("category", "category already exists");
            return View(category);
        }
        _context.Category.Add(category);
        _context.SaveChanges();
            return RedirectToAction(nameof(Index));
    }


}
