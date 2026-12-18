
public class MoiveWithFilterVM
{
    public string? Q {  get; set; } = null;
    public  IEnumerable<Moive> Moives {  get; set; }=new List<Moive>();
    public double totalpages { get; set; }
    public int currentpage { get; set; }



}
