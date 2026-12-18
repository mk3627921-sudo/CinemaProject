namespace CinemaProject.ViewModels;

public class DashBoard
{
    public IEnumerable<Moive> Moives { get; set; }=new List<Moive>();
    public IEnumerable<Cinema> Cinemas { get; set; } = new List<Cinema>();
    public IEnumerable<Category> Categories { get; set; } = new List<Category>();
    public IEnumerable<Actor> Actors { get; set; } = new List<Actor>();
    public IEnumerable<CategoryCount> CategoriesGroupedBy { get; set; } = new List<CategoryCount>();
    public IEnumerable<Moive> MoivesOrderedById { get; set; } = new List<Moive>();
    public IEnumerable<Cinema> CinemasOrderedById { get; set; } = new List<Cinema>();
}
