

using CinemaProject.Repositories;
using CinemaProject.Services;
using CinemaProject.Services.IService;
using CinemaProject.Utilities;
using CinemaProject .ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Query.Internal;
using System.Diagnostics.Contracts;

namespace MoiveProject.Areas.Admin.Controllers;
[Area(AreasConstant.Admin_Areas)]
public class MoiveController : Controller
{
    //private readonly ApplicationDbContext context;
    private readonly IRepository<Moive> _MoiveRepository;//= new Repository<Moive>();
    private readonly IRepository<Cinema> _CinemaRepository;//= new Repository<Cinema>();
    private readonly IRepository<Category> _CategoryRepository;//= new Repository<Category>();
    private readonly IRepository<Actor> _ActorRepository;// = new Repository<Actor>();
    private readonly IFileUpload _file = new FileUpload();
    public MoiveController(
    IRepository<Moive> moiveRepository,
    IRepository<Cinema> cinemaRepository,
    IRepository<Category> categoryRepository,
    IRepository<Actor> actorRepository)
    {
        _MoiveRepository = moiveRepository;
        _CinemaRepository = cinemaRepository;
        _CategoryRepository = categoryRepository;
        _ActorRepository = actorRepository;
    }

    public IActionResult Details(int id)
    {

        var moive = _MoiveRepository.GetOne(e => e.Id == id,  [e=>e.Cinema, e=>e.Actor,e=> e.Category]);
        if (moive == null)
        { return NotFound(); }
        return View(moive);

    }
    public IActionResult Index(string? q, PaginationVM pagination)
    {
        var moives = _MoiveRepository.Get(include: [e=>e.Actor,e=>e.Category], IsTracked: false);

        if (q is not null)
        {
            moives = moives.Where(e => e.Name.ToLower().Contains(q.ToLower()) || e.Id.ToString() == q);
        }

        double totalpages = Math.Ceiling(moives.Count() / (double)pagination.PageSize);
        moives = moives.Skip((pagination.Pg - 1) * pagination.PageSize).Take(pagination.PageSize);


        return View(new MoiveWithFilterVM
        {
            Moives = moives,
            Q = q,
            totalpages = totalpages,
            currentpage = pagination.Pg

        });

    }

    [HttpGet]
    public IActionResult Create()
    {

        return View(new MoiveVM
        {
            Movie=new(),
            Actors = _ActorRepository.Get(),
            Categories = _CategoryRepository.Get(),
            cinemas = _CinemaRepository.Get(),
        });

    }
    [HttpPost]
    public async Task<IActionResult> Create(Moive moive, IFormFile Img,CancellationToken ct)
    {

        if (Img is not null && Img.Length > 0)
        {

            var filename = _file.GetFileName(Img.FileName);
            var filepath = _file.GetFilePath(filename, FileType.Img, EntityType.Moive);
            await _file.UploadAsync(filepath, Img);

            moive.MainImage = filename;
        }

       await _MoiveRepository.Create(moive,ct);
        await _MoiveRepository.CommitAsync(ct);

        return RedirectToAction("Index");

    }



    [HttpGet]
    public IActionResult Edit(int id)
    {
        var moive = _MoiveRepository.GetOne(e => e.Id == id, IsTracked: false);
        if (moive is  null)
        {
            return NotFound();
        }
      
            return View(new UpdateResponses
            {
                Moive= moive,
                Actors= _ActorRepository.Get(),
                Categories= _CategoryRepository.Get(),
                Cinemas= _CinemaRepository.Get(),
        });
    }




    [HttpPost]
    public async Task<IActionResult> Edit(
        Moive movie,
        IFormFile Img,
        CancellationToken ct)
    {
        var movieInDb = _MoiveRepository.GetOne(
            e => e.Id == movie.Id,
            IsTracked: false
        );

        if (movieInDb is null)
            return NotFound();

        
        if (Img is not null && Img.Length > 0)
        {
            movie.MainImage = await UploadFile(
                Img,
                EntityType.Moive
            );
        }
        else
        {
            // الاحتفاظ بالصورة القديمة
            movie.MainImage = movieInDb.MainImage;
        }

        // حفظ كل التعديلات مرة واحدة
        await _MoiveRepository.Edit(movie, ct);

        await _MoiveRepository.CommitAsync(ct);

        return RedirectToAction(nameof(Index));
    }


    public async Task<IActionResult> Delete(int id,CancellationToken ct)

    {
        var moive = _MoiveRepository.GetOne(c => c.Id == id);
        if (moive == null) { return NotFound(); }

        await _MoiveRepository.Delete(moive,ct);
        await  _MoiveRepository.CommitAsync(ct);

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
