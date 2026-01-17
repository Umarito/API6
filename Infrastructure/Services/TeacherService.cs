using Microsoft.Extensions.Logging;
using Dapper;
using Npgsql;
using System.Net;

public class TeacherService(ApplicationDBContext applicationDBContext,ILogger<TeacherService> logger) : ITeacherService
{
    private readonly ApplicationDBContext _context = applicationDBContext;
    private readonly ILogger<TeacherService> _logger = logger;

    public async Task<Response<string>> AddTeacherAsync(TeacherInsertDto TeacherInsertDto)
    {
        var Teacher = new Teacher()
        {
            FullName = TeacherInsertDto.FullName,
            Phone = TeacherInsertDto.Phone,
            Email = TeacherInsertDto.Email,
            IsActive = TeacherInsertDto.IsActive,
            HiredAt = TeacherInsertDto.HiredAt
        };
        try
        {
            var conn = _context.Connection();
            var query = "insert into teachers(fullname,phone,email,hired_at) values(@name,@phone,@email,@hired_at)";
            var res = await conn.ExecuteAsync(query,new{name=Teacher.FullName,phone=Teacher.Phone,email=Teacher.Email,hired_at=Teacher.HiredAt});
            if(res == 0)
            {
                _logger.LogWarning("In the process something went wrong");
                return new Response<string>(HttpStatusCode.InternalServerError, "Teacher not added");
            }
            else
            {
                _logger.LogInformation("In the process nothing went wrong");
                return new Response<string>(HttpStatusCode.OK, "Teacher was added successfully");
            }
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> DeleteAsync(int TeacherId)
    {
        try
        {
            var conn = _context.Connection();
            var query = "delete from teachers where id = @id";
            var res = await conn.ExecuteAsync(query,new{id = TeacherId});
            if(res == 0)
            {
                _logger.LogWarning("Something went wrong in the process of deleting Teacher");
                return new Response<string>(HttpStatusCode.InternalServerError, "Teacher not deleted");
            }
            else
            {
                _logger.LogInformation("In the process of deleting Teacher nothing went wrong");
                return new Response<string>(HttpStatusCode.OK, "Teacher was deleted successfully");
            }
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<List<Teacher>> GetAllTeachersAsync()
    {
        var conn = _context.Connection();
        var query = "select * from teachers";
        var res = await conn.QueryAsync<Teacher>(query);
        return res.ToList();
    }

    public async Task<Response<Teacher>> GetTeacherByIdAsync(int TeacherId)
    {
        try
        {
            var conn = _context.Connection();
            var query = "select * from teachers where id = @id";
            var res = await conn.QueryFirstOrDefaultAsync<Teacher>(query,new{id = TeacherId});
            return res==null
                ? new Response<Teacher>(HttpStatusCode.InternalServerError,"Couldn't find Teacher")
                : new Response<Teacher>(HttpStatusCode.OK,"The data that you were searching for:",res);
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<Teacher>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> UpdateAsync(TeacherUpdateDto TeacherUpdateDto)
    {
        var Teacher = new Teacher()
        {
            FullName = TeacherUpdateDto.FullName,
            Phone = TeacherUpdateDto.Phone,
            Email = TeacherUpdateDto.Email,
            IsActive = TeacherUpdateDto.IsActive,
            HiredAt = TeacherUpdateDto.HiredAt,
            Id = TeacherUpdateDto.Id
        };
        try
        {
            var conn = _context.Connection();
            var query = "update teachers set fullname=@name,phone=@phone,email=@email,hired_at=@hired_at where id = @id";
            var res = await conn.ExecuteAsync(query,new{name=Teacher.FullName,phone=Teacher.Phone,email=Teacher.Email,hired_at=Teacher.HiredAt,id=Teacher.Id});
            if(res == 0)
            {   
                _logger.LogWarning("Something went wrong in the process of updating Teacher");
                return new Response<string>(HttpStatusCode.InternalServerError, "Teacher not updated");
            }
            else
            {
                _logger.LogInformation("In the process of updating Teacher nothing went wrong");
                return new Response<string>(HttpStatusCode.OK, "Teacher was updated successfully");
            }
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }
    public async Task<Response<string>> SoftDeleteAsync(int teacherId)
    {
        try
        {
            var conn = _context.Connection();
            var query = "update teachers set is_active=false where id = @id";
            var res = await conn.ExecuteAsync(query,new{id = teacherId});
            if(res == 0)
            {
                _logger.LogWarning("Something went wrong in the process of deleting teacher");
                return new Response<string>(HttpStatusCode.InternalServerError, "teacher not deleted");
            }
            else
            {
                _logger.LogInformation("In the process of deleting teacher nothing went wrong");
                return new Response<string>(HttpStatusCode.OK, "teacher was deleted successfully");
            }
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }
    public async Task<Response<string>> UpdateNameAsync(string name,int teacherId)
    {
        try
        {
            var conn = _context.Connection();
            var query = "update teachers set name=@name where id = @id";
            var res = await conn.ExecuteAsync(query,new{name=name,id=teacherId});
            if(res == 0)
            {   
                _logger.LogWarning("Something went wrong in the process of updating teacher");
                return new Response<string>(HttpStatusCode.InternalServerError, "teacher not updated");
            }
            else
            {
                _logger.LogInformation("In the process of updating teacher nothing went wrong");
                return new Response<string>(HttpStatusCode.OK, "teacher was updated successfully");
            }
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }
}