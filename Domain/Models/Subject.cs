public class Subject : BaseEntity
{
    public string? Name{get;set;}
    public string Description{get;set;}=null!;
    public int Hours{get;set;}=1;
}