using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class StudentsController(IStudentService StudentService) : ControllerBase
{
    [HttpPost]
    public async Task<Response<string>> AddAsync(StudentInsertDto Student)
    {
        return await StudentService.AddStudentAsync(Student);
    }
    [HttpPut]
    public async Task<Response<string>> UpdateAsync(StudentUpdateDto Student)
    {
        return await StudentService.UpdateAsync(Student);
    }
    [HttpDelete("{StudentId}")]
    public async Task<Response<string>> DeleteAsync(int StudentId)
    {
        return await StudentService.DeleteAsync(StudentId);
    }
    [HttpGet]
    public async Task<List<Student>> GetStudentsAsync()
    {
        return await StudentService.GetAllStudentsAsync();
    }
    
    [HttpGet("{StudentId}")]
    public async Task<Response<Student>> GetStudentByIdAsync(int StudentId)
    {
        return await StudentService.GetStudentByIdAsync(StudentId);
    }
    [HttpPut("{name}/{studentId}")]
    public async Task<Response<string>> UpdateNameAsync(string name,int studentId)
    {
        return await StudentService.UpdateNameAsync(name,studentId);
    }
    [HttpPatch("{StudentId}")]
    public async Task<Response<string>> SoftDeleteAsync(int StudentId)
    {
        return await StudentService.SoftDeleteAsync(StudentId);
    }
}