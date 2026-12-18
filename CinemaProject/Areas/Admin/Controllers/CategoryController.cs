
using CinemaProject.ViewModels;
using CinemaProject.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.Internal;
using System.Diagnostics.Contracts;
using CinemaProject.Utilities;

namespace CinemaProject.Areas.Admin.Controllers;

[Area(AreasConstant.Admin_Areas)]
public class CategoryController : Controller
{
    //private readonly ApplicationDbContext context;
    private readonly IRepository<Category> _categoryRepository;//=new Repository<Category>();
    public CategoryController(IRepository<Category> categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public IActionResult Index(string? q, PaginationVM pagination, CancellationToken ct)
    {
        var categories = _categoryRepository.Get(IsTracked:false);
            
            if (q is not null)
            {
                categories = categories.Where(e => e.Name.ToLower().Contains(q.ToLower()) || e.Id.ToString() == q);
            }

            double totalpages = Math.Ceiling(categories.Count() / (double)pagination.PageSize);
            categories = categories.Skip((pagination.Pg - 1) * pagination.PageSize).Take(pagination.PageSize);


        return View( new CategoryWithFilterVM
        {
            Categories = categories,
            Q = q,
            totalpages = totalpages,
            currentpage = pagination.Pg

        });

    }

    [HttpGet]
    public IActionResult Create()
    {

        return View(new Category());

    }
    [HttpPost]
    public async Task<IActionResult> Create(Category category, CancellationToken ct)
    {
         await _categoryRepository.Create(category,ct);
         await  _categoryRepository.CommitAsync();
        return RedirectToAction("Index");

    }



    [HttpGet]
    public IActionResult Edit(int id)
    {
       var category = _categoryRepository.GetOne(e => e.Id == id);
        
        return View(category);
    }
    [HttpPost]
    public async Task<IActionResult> Edit(Category category, CancellationToken ct)
    {

        await  _categoryRepository.Edit(category,ct);
        await  _categoryRepository.CommitAsync(ct);

        return RedirectToAction("Index");
    }

    public async Task<IActionResult> Delete(int id, CancellationToken ct)

    {
        var category = _categoryRepository.GetOne(c => c.Id == id);
        if (category == null) { return NotFound(); }

        await  _categoryRepository.Delete(category,ct);
        await _categoryRepository.CommitAsync(ct);

        return RedirectToAction("Index");


    }
}
