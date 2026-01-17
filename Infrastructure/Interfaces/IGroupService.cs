public interface IGroupService
{
    Task<Response<string>> AddGroupAsync(GroupInsertDto GroupInsertDto);
    Task<Response<Group>> GetGroupByIdAsync(int GroupId);
    Task<List<Group>> GetAllGroupsAsync();
    Task<Response<string>> DeleteAsync(int GroupId);
    Task<Response<string>> UpdateAsync(GroupUpdateDto GroupUpdateDto);
    Task<Response<string>> UpdateNameAsync(string name,int groupId);
    Task<Response<string>> SoftDeleteAsync(int GroupId);
}