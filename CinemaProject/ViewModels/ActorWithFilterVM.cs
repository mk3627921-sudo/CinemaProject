
public class ActorWithFilterVM
{
    public string? Q {  get; set; } = null;
    public  IEnumerable<Actor> Actors {  get; set; }=new List<Actor>();
    public double totalpages { get; set; }
    public int currentpage { get; set; }



}
