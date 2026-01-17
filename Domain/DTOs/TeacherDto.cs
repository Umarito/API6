public class TeacherInsertDto
{
    public string? FullName{get;set;}
    public string Phone{get;set;}=null!;
    public string Email{get;set;}=null!;
    public bool IsActive{get;set;}=true;
    public DateTime HiredAt{get;set;}
}
public class TeacherUpdateDto
{
    public int Id{get;set;}
    public string? FullName{get;set;}
    public string Phone{get;set;}=null!;
    public string Email{get;set;}=null!;
    public bool IsActive{get;set;}=true;
    public DateTime HiredAt{get;set;}
}