
using CinemaProject.ViewModels;
using CinemaProject.Repositories;
using CinemaProject.Services;
using CinemaProject.Services.IService;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.Internal;
using System.Diagnostics.Contracts;
using CinemaProject.Utilities;

namespace CinemaProject.Areas.Admin.Controllers;


[Area(AreasConstant.Admin_Areas)]
public class CinemaController : Controller
{
    //private readonly ApplicationDbContext context;
    private readonly IRepository<Cinema> _CinemaRepository;//= new Repository<Cinema>();
    public CinemaController(IRepository<Cinema> CinemaRepository)
    {
        _CinemaRepository = CinemaRepository;
    }


    private readonly IFileUpload _file=new FileUpload();
    public IActionResult Index(string? q, PaginationVM pagination)
    {
        var cinemas = _CinemaRepository.Get(IsTracked:false);
            
            if (q is not null)
            {
                cinemas = cinemas.Where(e => e.Name.ToLower().Contains(q.ToLower()) || e.Id.ToString() == q);
            }

            double totalpages = Math.Ceiling(cinemas.Count() / (double)pagination.PageSize);
            cinemas = cinemas.Skip((pagination.Pg - 1) * pagination.PageSize).Take(pagination.PageSize);


        return View( new CinemaWithFilterVM
        {
            Cinemas = cinemas,
            Q = q,
            totalpages = totalpages,
            currentpage = pagination.Pg

        });

    }

    [HttpGet]
    public IActionResult Create()
    {

        return View(new Cinema());

    }
    [HttpPost]
    public async Task<IActionResult> Create(Cinema cinema, IFormFile Img,CancellationToken ct)
    {

        if (Img is not null && Img.Length > 0)
        {

            var filename = _file.GetFileName(Img.FileName);
            var filepath = _file.GetFilePath(filename, FileType.Img, EntityType.Cinema);
            await  _file.UploadAsync(filepath, Img);

            cinema.Image = filename;
        }
          await _CinemaRepository.Create(cinema,ct);
          await _CinemaRepository.CommitAsync(ct);
        return RedirectToAction("Index");

    }



    [HttpGet]
    public IActionResult Edit(int id)
    {
       var cinema = _CinemaRepository.GetOne(e => e.Id == id);
        
        return View(cinema);
    }



    [HttpPost]
    public async Task<IActionResult> Edit(Cinema cinema, IFormFile? Img,CancellationToken ct)
    {
        var cinemaInDb = _CinemaRepository.GetOne(e => e.Id == cinema.Id);
        if (cinemaInDb is null) return NotFound();

        cinemaInDb.Name = cinema.Name;

        if (Img is not null && Img.Length > 0)
            cinemaInDb.Image = await UploadFile(Img, EntityType.Cinema);

       await _CinemaRepository.CommitAsync(ct);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id,CancellationToken ct)

    {
        var cinema = _CinemaRepository.GetOne(c => c.Id == id);
        if (cinema == null) { return NotFound(); }

         await _CinemaRepository.Delete(cinema,ct);
        await _CinemaRepository.CommitAsync(ct);

        return RedirectToAction("Index");


    }
    private async Task<string> UploadFile(IFormFile Image, EntityType entityType)
    {

        var filename = _file.GetFileName(Image.FileName);
        var filepath = _file.GetFilePath(filename, FileType.Img, entityType);
        await _file.UploadAsync(filepath, Image);
        return filename;
    }
}
