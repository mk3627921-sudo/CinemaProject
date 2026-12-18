using CinemaProject.Models;
public class MoiveFormVM
{
    public Moive Movie { get; set; } = new();
    public IEnumerable<Actor> Actors { get; set; } = new List<Actor>();
    public IEnumerable<Category> Categories { get; set; } =new List<Category>();
    public IEnumerable<Cinema> cinemas { get; set; } = new List<Cinema>();

}