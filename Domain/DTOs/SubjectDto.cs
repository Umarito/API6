public class SubjectInsertDto
{
    public string? Name{get;set;}
    public string Description{get;set;}=null!;
    public int Hours{get;set;}=1;
}
public class SubjectUpdateDto
{
    public int Id{get;set;}
    public string? Name{get;set;}
    public string Description{get;set;}=null!;
    public int Hours{get;set;}=1;
}