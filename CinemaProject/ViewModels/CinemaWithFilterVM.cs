

public class CinemaWithFilterVM
{
    public string? Q { get; set; } = null;
    public IEnumerable<Cinema> Cinemas { get; set; } = new List<Cinema>();
    public double totalpages { get; set; }
    public int currentpage { get; set; }

}
