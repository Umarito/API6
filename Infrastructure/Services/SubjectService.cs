using Microsoft.Extensions.Logging;
using Dapper;
using Npgsql;
using System.Net;

public class SubjectService(ApplicationDBContext applicationDBContext,ILogger<SubjectService> logger) : ISubjectService
{
    private readonly ApplicationDBContext _context = applicationDBContext;
    private readonly ILogger<SubjectService> _logger = logger;

    public async Task<Response<string>> AddSubjectAsync(SubjectInsertDto SubjectInsertDto)
    {
        var Subject = new Subject()
        {
            Name = SubjectInsertDto.Name,
            Description = SubjectInsertDto.Description,
            Hours = SubjectInsertDto.Hours
        };
        try
        {
            var conn = _context.Connection();
            var query = "insert into subjects(name,description,hours) values(@name,@des,@hours)";
            var res = await conn.ExecuteAsync(query,new{name=Subject.Name,des=Subject.Description,hours=Subject.Hours});
            if(res == 0)
            {
                _logger.LogWarning("In the process something went wrong");
                return new Response<string>(HttpStatusCode.InternalServerError, "Subject not added");
            }
            else
            {
                _logger.LogInformation("In the process nothing went wrong");
                return new Response<string>(HttpStatusCode.OK, "Subject was added successfully");
            }
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> DeleteAsync(int SubjectId)
    {
        try
        {
            var conn = _context.Connection();
            var query = "delete from subjects where id = @id";
            var res = await conn.ExecuteAsync(query,new{id = SubjectId});
            if(res == 0)
            {
                _logger.LogWarning("Something went wrong in the process of deleting Subject");
                return new Response<string>(HttpStatusCode.InternalServerError, "Subject not deleted");
            }
            else
            {
                _logger.LogInformation("In the process of deleting Subject nothing went wrong");
                return new Response<string>(HttpStatusCode.OK, "Subject was deleted successfully");
            }
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<List<Subject>> GetAllSubjectsAsync()
    {
        var conn = _context.Connection();
        var query = "select * from subjects";
        var res = await conn.QueryAsync<Subject>(query);
        return res.ToList();
    }

    public async Task<Response<Subject>> GetSubjectByIdAsync(int SubjectId)
    {
        try
        {
            var conn = _context.Connection();
            var query = "select * from subjects where id = @id";
            var res = await conn.QueryFirstOrDefaultAsync<Subject>(query,new{id = SubjectId});
            return res==null
                ? new Response<Subject>(HttpStatusCode.InternalServerError,"Couldn't find Subject")
                : new Response<Subject>(HttpStatusCode.OK,"The data that you were searching for:",res);
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<Subject>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> UpdateAsync(SubjectUpdateDto SubjectUpdateDto)
    {
        var Subject = new Subject()
        {
            Name = SubjectUpdateDto.Name,
            Description = SubjectUpdateDto.Description,
            Hours = SubjectUpdateDto.Hours,
            Id = SubjectUpdateDto.Id
        };
        try
        {
            var conn = _context.Connection();
            var query = "update subjects set name=@name,description=@des,hours=@hours where id = @id";
            var res = await conn.ExecuteAsync(query,new{name=Subject.Name,des=Subject.Description,hours=Subject.Hours,id=Subject.Id});
            if(res == 0)
            {   
                _logger.LogWarning("Something went wrong in the process of updating Subject");
                return new Response<string>(HttpStatusCode.InternalServerError, "Subject not updated");
            }
            else
            {
                _logger.LogInformation("In the process of updating Subject nothing went wrong");
                return new Response<string>(HttpStatusCode.OK, "Subject was updated successfully");
            }
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }
    public async Task<Response<string>> UpdateNameAsync(string name,int subjectId)
    {
        try
        {
            var conn = _context.Connection();
            var query = "update subjects set name=@name where id = @id";
            var res = await conn.ExecuteAsync(query,new{name=name,id=subjectId});
            if(res == 0)
            {   
                _logger.LogWarning("Something went wrong in the process of updating Subject");
                return new Response<string>(HttpStatusCode.InternalServerError, "Subject not updated");
            }
            else
            {
                _logger.LogInformation("In the process of updating Subject nothing went wrong");
                return new Response<string>(HttpStatusCode.OK, "Subject was updated successfully");
            }
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }
}