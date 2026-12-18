using CinemaProject.Repositories;
using CinemaProject.Services;
using CinemaProject.Services.IService;
using CinemaProject.Utilities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata;
using static System.Net.WebRequestMethods;

namespace ActorProject.Areas.Admin.Controllers;

[Area(AreasConstant.Admin_Areas)]
public class ActorController : Controller
{
    //private readonly ApplicationDbContext context;
    private readonly IRepository<Actor> _ActorRepository;//= new Repository<Actor>();
    public ActorController(IRepository<Actor> ActorRepository)
    {
        _ActorRepository = ActorRepository;
    }
    private readonly IFileUpload _file = new FileUpload();
   
    public IActionResult Index(  String? q,PaginationVM pagination)
    {
        var actors = _ActorRepository.Get(IsTracked:false);

        if (q is not null)
        {
            actors = actors.Where(e => e.Name.ToLower().Contains(q.ToLower()) || e.Id.ToString() == q);
        }

        double totalpages = Math.Ceiling(actors.Count() / (double)pagination.PageSize);
        actors = actors.Skip((pagination.Pg - 1) * pagination.PageSize).Take(pagination.PageSize);


        return View(new ActorWithFilterVM
        {
            Actors = actors,
            Q = q,
            totalpages = totalpages,
            currentpage = pagination.Pg

        });
    }


    [HttpGet]
    public IActionResult Create()
    {

        return View(new Actor());

    }
    [HttpPost]
    public async Task<IActionResult> Create(Actor actor, IFormFile Img, CancellationToken ct)
    {

        if (Img is not null && Img.Length > 0)
        {

            var filename = _file.GetFileName(Img.FileName);
            var filepath = _file.GetFilePath(filename, FileType.Img, EntityType.Actor);
            await _file.UploadAsync(filepath, Img);

            actor.Image = filename;
        }
          await  _ActorRepository.Create(actor,ct);
          await   _ActorRepository.CommitAsync(ct);
         return RedirectToAction("Index");

    }

    [HttpGet]
    public IActionResult Edit(int id, CancellationToken ct)
    {
        var actor = _ActorRepository.GetOne(e => e.Id == id);

        return View(actor);
    }



    [HttpPost]
    public async Task<IActionResult> Edit(Actor actor, IFormFile? Img, CancellationToken ct)
    {
        var actorInDb = _ActorRepository.GetOne(e => e.Id == actor.Id);
        if (actorInDb is null) return NotFound();

        actorInDb.Name = actor.Name;

        if (Img is not null && Img.Length > 0)
            actorInDb.Image = await UploadFile(Img, EntityType.Actor);

       await   _ActorRepository.CommitAsync(ct);
        return RedirectToAction(nameof(Index));
    }

    public  async Task<IActionResult> Delete(int id, CancellationToken ct)

    {
        var actor = _ActorRepository.GetOne(c => c.Id == id);
        if (actor == null) { return NotFound(); }

       await _ActorRepository.Delete(actor, ct);
       await _ActorRepository.CommitAsync(ct);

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
