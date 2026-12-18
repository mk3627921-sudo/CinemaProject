
namespace CinemaProject.Models;

public class Moive
{

    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Discription { get; set; }= null!;
    public decimal Price { get; set; }
    public bool Status {  get; set; }
    public List<Actor>? Actors {  get; set; }=new List<Actor>();
    public Actor Actor { get; set; }=null!;
    public int ActorId { get; set; } 
    public Category Category { get; set; } = null!;
    public int CategoryId { get; set; }
    public int CinemaId {  get; set; }
    public Cinema Cinema { get; set; } = null!;
    public DateTime Date { get; set; }
    public string MainImage { get; set; } = null!;
    //public List<string>? SubImages { get; set; } = null;

}
