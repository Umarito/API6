using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class TeachersController(ITeacherService TeacherService) : ControllerBase
{
    [HttpPost]
    public async Task<Response<string>> AddAsync(TeacherInsertDto Teacher)
    {
        return await TeacherService.AddTeacherAsync(Teacher);
    }
    [HttpPut]
    public async Task<Response<string>> UpdateAsync(TeacherUpdateDto Teacher)
    {
        return await TeacherService.UpdateAsync(Teacher);
    }
    [HttpDelete("{TeacherId}")]
    public async Task<Response<string>> DeleteAsync(int TeacherId)
    {
        return await TeacherService.DeleteAsync(TeacherId);
    }
    [HttpGet]
    public async Task<List<Teacher>> GetTeachersAsync()
    {
        return await TeacherService.GetAllTeachersAsync();
    }
    
    [HttpGet("{TeacherId}")]
    public async Task<Response<Teacher>> GetTeacherByIdAsync(int TeacherId)
    {
        return await TeacherService.GetTeacherByIdAsync(TeacherId);
    }
    [HttpPut("{name}/{TeacherId}")]
    public async Task<Response<string>> UpdateNameAsync(string name,int TeacherId)
    {
        return await TeacherService.UpdateNameAsync(name,TeacherId);
    }
    [HttpPatch("{TeacherId}")]
    public async Task<Response<string>> SoftDeleteAsync(int TeacherId)
    {
        return await TeacherService.SoftDeleteAsync(TeacherId);
    }
}