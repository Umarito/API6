public class GradeInsertDto
{
    public int StudentId{get;set;}
    public int SubjectId{get;set;}
    public int TeacherId{get;set;}
    public int GradeValue{get;set;}
    public string? GradeType{get;set;}
    public DateTime GradedAt{get;set;}
    public string Comment{get;set;}=null!;
}
public class GradeUpdateDto
{
    public int Id{get;set;}
    public int StudentId{get;set;}
    public int SubjectId{get;set;}
    public int TeacherId{get;set;}
    public int GradeValue{get;set;}
    public string? GradeType{get;set;}
    public DateTime GradedAt{get;set;}
    public string Comment{get;set;}=null!;
}