using Microsoft.Extensions.Logging;
using Dapper;
using Npgsql;
using System.Net;
public class GroupService(ApplicationDBContext applicationDBContext,ILogger<GroupService> logger) : IGroupService
{
    private readonly ApplicationDBContext _context = applicationDBContext;
    private readonly ILogger<GroupService> _logger = logger;

    public async Task<Response<string>> AddGroupAsync(GroupInsertDto GroupInsertDto)
    {
        var Group = new Group()
        {
            Name = GroupInsertDto.Name,
            StartDate = GroupInsertDto.StartDate,
            EndDate = GroupInsertDto.EndDate,
            IsActive = GroupInsertDto.IsActive,
            CuratorTeacherId = GroupInsertDto.CuratorTeacherId
        };
        try
        {
            var conn = _context.Connection();
            var query = "insert into groups(name,start_date,end_date,curator_teacher_id) values(@name,@start_date,@end_date,@id)";
            var res = await conn.ExecuteAsync(query,new{name=Group.Name,start_date=Group.StartDate,end_date=Group.EndDate,id=Group.CuratorTeacherId});
            if(res == 0)
            {
                _logger.LogWarning("In the process something went wrong");
                return new Response<string>(HttpStatusCode.InternalServerError, "Group not added");
            }
            else
            {
                _logger.LogInformation("In the process nothing went wrong");
                return new Response<string>(HttpStatusCode.OK, "Group was added successfully");
            }
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> DeleteAsync(int GroupId)
    {
        try
        {
            var conn = _context.Connection();
            var query = "delete from groups where id = @id";
            var res = await conn.ExecuteAsync(query,new{id = GroupId});
            if(res == 0)
            {
                _logger.LogWarning("Something went wrong in the process of deleting Group");
                return new Response<string>(HttpStatusCode.InternalServerError, "Group not deleted");
            }
            else
            {
                _logger.LogInformation("In the process of deleting Group nothing went wrong");
                return new Response<string>(HttpStatusCode.OK, "Group was deleted successfully");
            }
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<List<Group>> GetAllGroupsAsync()
    {
        var conn = _context.Connection();
        var query = "select * from groups";
        var res = await conn.QueryAsync<Group>(query);
        return res.ToList();
    }

    public async Task<Response<Group>> GetGroupByIdAsync(int GroupId)
    {
        try
        {
            var conn = _context.Connection();
            var query = "select * from groups where id = @id";
            var res = await conn.QueryFirstOrDefaultAsync<Group>(query,new{id = GroupId});
            return res==null
                ? new Response<Group>(HttpStatusCode.InternalServerError,"Couldn't find Group")
                : new Response<Group>(HttpStatusCode.OK,"The data that you were searching for:",res);
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<Group>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> UpdateAsync(GroupUpdateDto GroupUpdateDto)
    {
        var Group = new Group()
        {
            Name = GroupUpdateDto.Name,
            StartDate = GroupUpdateDto.StartDate,
            EndDate = GroupUpdateDto.EndDate,
            IsActive = GroupUpdateDto.IsActive,
            CuratorTeacherId = GroupUpdateDto.CuratorTeacherId,
            Id = GroupUpdateDto.Id
        };
        try
        {
            var conn = _context.Connection();
            var query = "update groups set name=@name,start_date=@start_date,end_date=@end_date,curator_teacher_id=@cId where id = @id";
            var res = await conn.ExecuteAsync(query,new{name=Group.Name,start_date=Group.StartDate,end_date=Group.EndDate,cId=Group.CuratorTeacherId,id=Group.Id});
            if(res == 0)
            {   
                _logger.LogWarning("Something went wrong in the process of updating Group");
                return new Response<string>(HttpStatusCode.InternalServerError, "Group not updated");
            }
            else
            {
                _logger.LogInformation("In the process of updating Group nothing went wrong");
                return new Response<string>(HttpStatusCode.OK, "Group was updated successfully");
            }
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }
    public async Task<Response<string>> UpdateNameAsync(string name,int groupId)
    {
        try
        {
            var conn = _context.Connection();
            var query = "update groups set name=@name where id = @id";
            var res = await conn.ExecuteAsync(query,new{name=name,id=groupId});
            if(res == 0)
            {   
                _logger.LogWarning("Something went wrong in the process of updating Group");
                return new Response<string>(HttpStatusCode.InternalServerError, "Group not updated");
            }
            else
            {
                _logger.LogInformation("In the process of updating Group nothing went wrong");
                return new Response<string>(HttpStatusCode.OK, "Group was updated successfully");
            }
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }
    public async Task<Response<string>> SoftDeleteAsync(int GroupId)
    {
        try
        {
            var conn = _context.Connection();
            var query = "update groups set is_active=false where id = @id";
            var res = await conn.ExecuteAsync(query,new{id = GroupId});
            if(res == 0)
            {
                _logger.LogWarning("Something went wrong in the process of deleting Group");
                return new Response<string>(HttpStatusCode.InternalServerError, "Group not deleted");
            }
            else
            {
                _logger.LogInformation("In the process of deleting Group nothing went wrong");
                return new Response<string>(HttpStatusCode.OK, "Group was deleted successfully");
            }
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }
}