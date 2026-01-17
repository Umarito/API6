using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class SubjectsController(ISubjectService SubjectService) : ControllerBase
{
    [HttpPost]
    public async Task<Response<string>> AddAsync(SubjectInsertDto Subject)
    {
        return await SubjectService.AddSubjectAsync(Subject);
    }
    [HttpPut]
    public async Task<Response<string>> UpdateAsync(SubjectUpdateDto Subject)
    {
        return await SubjectService.UpdateAsync(Subject);
    }
    [HttpDelete("{SubjectId}")]
    public async Task<Response<string>> DeleteAsync(int SubjectId)
    {
        return await SubjectService.DeleteAsync(SubjectId);
    }
    [HttpGet]
    public async Task<List<Subject>> GetSubjectsAsync()
    {
        return await SubjectService.GetAllSubjectsAsync();
    }
    
    [HttpGet("{SubjectId}")]
    public async Task<Response<Subject>> GetSubjectByIdAsync(int SubjectId)
    {
        return await SubjectService.GetSubjectByIdAsync(SubjectId);
    }
    [HttpPut("{name}/{SubjectId}")]
    public async Task<Response<string>> UpdateNameAsync(string name,int SubjectId)
    {
        return await SubjectService.UpdateNameAsync(name,SubjectId);
    }
}