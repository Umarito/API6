using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class GradesController(IGradeService GradeService) : ControllerBase
{
    [HttpPost]
    public async Task<Response<string>> AddAsync(GradeInsertDto Grade)
    {
        return await GradeService.AddGradeAsync(Grade);
    }
    [HttpPut]
    public async Task<Response<string>> UpdateAsync(GradeUpdateDto Grade)
    {
        return await GradeService.UpdateAsync(Grade);
    }
    [HttpDelete("{GradeId}")]
    public async Task<Response<string>> DeleteAsync(int GradeId)
    {
        return await GradeService.DeleteAsync(GradeId);
    }
    [HttpGet]
    public async Task<List<Grade>> GetGradesAsync()
    {
        return await GradeService.GetAllGradesAsync();
    }
    
    [HttpGet("{GradeId}")]
    public async Task<Response<Grade>> GetGradeByIdAsync(int GradeId)
    {
        return await GradeService.GetGradeByIdAsync(GradeId);
    }
    [HttpPut("{comment}/{gradeId}")]
    public async Task<Response<string>> UpdateNameAsync(string comment,int gradeId)
    {
        return await GradeService.UpdateCommentAsync(comment,gradeId);
    }
}