
public class CategoryWithFilterVM
{
    public string? Q {  get; set; } = null;
    public  IEnumerable<Category> Categories {  get; set; }=new List<Category>();
    public double totalpages { get; set; }
    public int currentpage { get; set; }



}
