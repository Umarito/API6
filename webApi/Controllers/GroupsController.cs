using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class GroupsController(IGroupService GroupService) : ControllerBase
{
    [HttpPost]
    public async Task<Response<string>> AddAsync(GroupInsertDto Group)
    {
        return await GroupService.AddGroupAsync(Group);
    }
    [HttpPut]
    public async Task<Response<string>> UpdateAsync(GroupUpdateDto Group)
    {
        return await GroupService.UpdateAsync(Group);
    }
    [HttpDelete("{GroupId}")]
    public async Task<Response<string>> DeleteAsync(int GroupId)
    {
        return await GroupService.DeleteAsync(GroupId);
    }
    [HttpGet]
    public async Task<List<Group>> GetGroupsAsync()
    {
        return await GroupService.GetAllGroupsAsync();
    }
    
    [HttpGet("{GroupId}")]
    public async Task<Response<Group>> GetGroupByIdAsync(int GroupId)
    {
        return await GroupService.GetGroupByIdAsync(GroupId);
    }
    [HttpPut("{name}/{gradeId}")]
    public async Task<Response<string>> UpdateNameAsync(string name,int gradeId)
    {
        return await GroupService.UpdateNameAsync(name,gradeId);
    }
    [HttpPatch("{groupId}")]
    public async Task<Response<string>> SoftDeleteAsync(int groupId)
    {
        return await GroupService.SoftDeleteAsync(groupId);
    }
}