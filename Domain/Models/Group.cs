public class Group : BaseEntity
{
    public string? Name{get;set;}
    public DateTime StartDate{get;set;}
    public DateTime EndDate{get;set;}
    public bool IsActive{get;set;}=true;
    public int CuratorTeacherId{get;set;}
}