using CinemaProject.Services;
using CinemaProject.Services.IService;
using Microsoft.AspNetCore.Mvc;

namespace CinemaProject.Areas.Admin.Controllers;

[Area("Admin")]
public class DashBoardController : Controller
{
    private readonly IRepository<Moive> _MoiveRepository;//= new Repository<Moive>();
    private readonly IRepository<Cinema> _CinemaRepository;//= new Repository<Cinema>();
    private readonly IRepository<Category> _CategoryRepository;//= new Repository<Category>();
    private readonly IRepository<Actor> _ActorRepository;// = new Repository<Actor>();
    private readonly IFileUpload _file = new FileUpload();
    public DashBoardController(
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


   
    public IActionResult DashBoard()
    {
        var MoivesOrderedById = _MoiveRepository.Get().OrderBy(e => e.Id).Take(5);
        var CinemasOrderedById = _CinemaRepository.Get().OrderBy(e => e.Id).Take(5);
        var GroupedCategories = _MoiveRepository.Get().GroupBy(e => e.Category.Name).Select(e => new CategoryCount
        {
            CategoryName = e.Key,
            MoivesCount = e.Count()
        }).ToList();
        return View(new DashBoard
        {
            Moives= _MoiveRepository.Get(),
            Cinemas= _CinemaRepository.Get(),
            Categories= _CategoryRepository.Get(),
            Actors= _ActorRepository.Get(),
            CategoriesGroupedBy= GroupedCategories,
            MoivesOrderedById= MoivesOrderedById,
            CinemasOrderedById= CinemasOrderedById
            
        });
    }
}
