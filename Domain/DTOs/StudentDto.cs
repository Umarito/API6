using System.ComponentModel.DataAnnotations;

public class StudentInsertDto
{
    public string? FullName{get;set;}
    public DateTime BirthDate{get;set;}
    public string Phone{get;set;}=null!;
    public string Email{get;set;}=null!;
    public bool IsActive{get;set;}=true;
    public int GroupId{get;set;}
}
public class StudentUpdateDto
{
    public int Id{get;set;}
    public string? FullName{get;set;}
    public DateTime BirthDate{get;set;}
    public string Phone{get;set;}=null!;
    public string Email{get;set;}=null!;
    public bool IsActive{get;set;}=true;
    public int GroupId{get;set;}
}