using Microsoft.Extensions.Logging;
using Dapper;
using Npgsql;
using System.Net;

public class StudentService(ApplicationDBContext applicationDBContext,ILogger<StudentService> logger) : IStudentService
{
    private readonly ApplicationDBContext _context = applicationDBContext;
    private readonly ILogger<StudentService> _logger = logger;

    public async Task<Response<string>> AddStudentAsync(StudentInsertDto StudentInsertDto)
    {
        var Student = new Student()
        {
            FullName = StudentInsertDto.FullName,
            BirthDate = StudentInsertDto.BirthDate,
            Phone = StudentInsertDto.Phone,
            Email = StudentInsertDto.Email,
            IsActive = StudentInsertDto.IsActive,
            GroupId = StudentInsertDto.GroupId
        };
        try
        {
            var conn = _context.Connection();
            var query = "insert into students(fullname,birth_date,phone,email,group_id) values(@name,@birth_date,@phone,@email,@id)";
            var res = await conn.ExecuteAsync(query,new{name=Student.FullName,birth_date=Student.BirthDate,phone=Student.Phone,email=Student.Email,id=Student.GroupId});
            if(res == 0)
            {
                _logger.LogWarning("In the process something went wrong");
                return new Response<string>(HttpStatusCode.InternalServerError, "Student not added");
            }
            else
            {
                _logger.LogInformation("In the process nothing went wrong");
                return new Response<string>(HttpStatusCode.OK, "Student was added successfully");
            }
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> DeleteAsync(int StudentId)
    {
        try
        {
            var conn = _context.Connection();
            var query = "delete from students where id = @id";
            var res = await conn.ExecuteAsync(query,new{id = StudentId});
            if(res == 0)
            {
                _logger.LogWarning("Something went wrong in the process of deleting Student");
                return new Response<string>(HttpStatusCode.InternalServerError, "Student not deleted");
            }
            else
            {
                _logger.LogInformation("In the process of deleting Student nothing went wrong");
                return new Response<string>(HttpStatusCode.OK, "Student was deleted successfully");
            }
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<List<Student>> GetAllStudentsAsync()
    {
        var conn = _context.Connection();
        var query = "select * from students";
        var res = await conn.QueryAsync<Student>(query);
        return res.ToList();
    }

    public async Task<Response<Student>> GetStudentByIdAsync(int StudentId)
    {
        try
        {
            var conn = _context.Connection();
            var query = "select * from students where id = @id";
            var res = await conn.QueryFirstOrDefaultAsync<Student>(query,new{id = StudentId});
            return res==null
                ? new Response<Student>(HttpStatusCode.InternalServerError,"Couldn't find Student")
                : new Response<Student>(HttpStatusCode.OK,"The data that you were searching for:",res);
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<Student>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> UpdateAsync(StudentUpdateDto StudentUpdateDto)
    {
        var Student = new Student()
        {
            FullName = StudentUpdateDto.FullName,
            BirthDate = StudentUpdateDto.BirthDate,
            Phone = StudentUpdateDto.Phone,
            Email = StudentUpdateDto.Email,
            IsActive = StudentUpdateDto.IsActive,
            GroupId = StudentUpdateDto.GroupId,
            Id = StudentUpdateDto.Id
        };
        try
        {
            var conn = _context.Connection();
            var query = "update students set fullname=@name,birth_date=@birth_date,phone=@phone,email=@email,group_id=@group_id where id = @id";
            var res = await conn.ExecuteAsync(query,new{name=Student.FullName,birth_date=Student.BirthDate,phone=Student.Phone,email=Student.Email,group_id=Student.GroupId,id=Student.Id});
            if(res == 0)
            {   
                _logger.LogWarning("Something went wrong in the process of updating Student");
                return new Response<string>(HttpStatusCode.InternalServerError, "Student not updated");
            }
            else
            {
                _logger.LogInformation("In the process of updating Student nothing went wrong");
                return new Response<string>(HttpStatusCode.OK, "Student was updated successfully");
            }
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }
    public async Task<Response<string>> SoftDeleteAsync(int StudentId)
    {
        try
        {
            var conn = _context.Connection();
            var query = "update students set is_active=false where id = @id";
            var res = await conn.ExecuteAsync(query,new{id = StudentId});
            if(res == 0)
            {
                _logger.LogWarning("Something went wrong in the process of deleting Student");
                return new Response<string>(HttpStatusCode.InternalServerError, "Student not deleted");
            }
            else
            {
                _logger.LogInformation("In the process of deleting Student nothing went wrong");
                return new Response<string>(HttpStatusCode.OK, "Student was deleted successfully");
            }
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }
    public async Task<Response<string>> UpdateNameAsync(string name,int studentId)
    {
        try
        {
            var conn = _context.Connection();
            var query = "update students set name=@name where id = @id";
            var res = await conn.ExecuteAsync(query,new{name=name,id=studentId});
            if(res == 0)
            {   
                _logger.LogWarning("Something went wrong in the process of updating Student");
                return new Response<string>(HttpStatusCode.InternalServerError, "Student not updated");
            }
            else
            {
                _logger.LogInformation("In the process of updating Student nothing went wrong");
                return new Response<string>(HttpStatusCode.OK, "Student was updated successfully");
            }
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }
}