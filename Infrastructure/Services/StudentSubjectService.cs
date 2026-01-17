using Microsoft.Extensions.Logging;
using Dapper;
using Npgsql;
using System.Net;

public class StudentSubjectService(ApplicationDBContext applicationDBContext,ILogger<StudentSubjectService> logger) : IStudentSubjectService
{
    private readonly ApplicationDBContext _context = applicationDBContext;
    private readonly ILogger<StudentSubjectService> _logger = logger;

    public async Task<Response<string>> AddStudentSubjectAsync(StudentSubjectInsertDto StudentSubjectInsertDto)
    {
        var StudentSubject = new StudentSubject()
        {
            StudentId = StudentSubjectInsertDto.StudentId,
            SubjectId = StudentSubjectInsertDto.SubjectId,
            EnrolledAt = StudentSubjectInsertDto.EnrolledAt,
            IsActive = StudentSubjectInsertDto.IsActive
        };
        try
        {
            var conn = _context.Connection();
            var query = "insert into student_subjects(student_id,subject_id,enrolled_at) values(@student_id,@subject_id,@enrolled)";
            var res = await conn.ExecuteAsync(query,new{student_id = StudentSubject.StudentId,subject_id=StudentSubject.SubjectId,enrolled=StudentSubject.EnrolledAt});
            if(res == 0)
            {
                _logger.LogWarning("In the process something went wrong");
                return new Response<string>(HttpStatusCode.InternalServerError, "StudentSubject not added");
            }
            else
            {
                _logger.LogInformation("In the process nothing went wrong");
                return new Response<string>(HttpStatusCode.OK, "StudentSubject was added successfully");
            }
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> DeleteAsync(int StudentSubjectId)
    {
        try
        {
            var conn = _context.Connection();
            var query = "delete from student_subjects where id = @id";
            var res = await conn.ExecuteAsync(query,new{id = StudentSubjectId});
            if(res == 0)
            {
                _logger.LogWarning("Something went wrong in the process of deleting StudentSubject");
                return new Response<string>(HttpStatusCode.InternalServerError, "StudentSubject not deleted");
            }
            else
            {
                _logger.LogInformation("In the process of deleting StudentSubject nothing went wrong");
                return new Response<string>(HttpStatusCode.OK, "StudentSubject was deleted successfully");
            }
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<List<StudentSubject>> GetAllStudentSubjectsAsync()
    {
        var conn = _context.Connection();
        var query = "select * from student_subjects";
        var res = await conn.QueryAsync<StudentSubject>(query);
        return res.ToList();
    }

    public async Task<Response<StudentSubject>> GetStudentSubjectByIdAsync(int StudentSubjectId)
    {
        try
        {
            var conn = _context.Connection();
            var query = "select * from student_subjects where id = @id";
            var res = await conn.QueryFirstOrDefaultAsync<StudentSubject>(query,new{id = StudentSubjectId});
            return res==null
                ? new Response<StudentSubject>(HttpStatusCode.InternalServerError,"Couldn't find StudentSubject")
                : new Response<StudentSubject>(HttpStatusCode.OK,"The data that you were searching for:",res);
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<StudentSubject>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> UpdateAsync(StudentSubjectUpdateDto StudentSubjectUpdateDto)
    {
        var StudentSubject = new StudentSubject()
        {
            StudentId = StudentSubjectUpdateDto.StudentId,
            SubjectId = StudentSubjectUpdateDto.SubjectId,
            EnrolledAt = StudentSubjectUpdateDto.EnrolledAt,
            IsActive = StudentSubjectUpdateDto.IsActive,
            Id = StudentSubjectUpdateDto.Id
        };
        try
        {
            var conn = _context.Connection();
            var query = "update student_subjects set student_id = @student_id,subject_id = @subject_id,enrolled_at=@enrolled where id = @id";
            var res = await conn.ExecuteAsync(query,new{student_id = StudentSubject.StudentId,subject_id=StudentSubject.SubjectId,enrolled=StudentSubject.EnrolledAt,id=StudentSubject.Id});
            if(res == 0)
            {   
                _logger.LogWarning("Something went wrong in the process of updating StudentSubject");
                return new Response<string>(HttpStatusCode.InternalServerError, "StudentSubject not updated");
            }
            else
            {
                _logger.LogInformation("In the process of updating StudentSubject nothing went wrong");
                return new Response<string>(HttpStatusCode.OK, "StudentSubject was updated successfully");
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
            var query = "update student_subjects set is_active=false where id = @id";
            var res = await conn.ExecuteAsync(query,new{id = StudentId});
            if(res == 0)
            {
                _logger.LogWarning("Something went wrong in the process of deleting Student Subject");
                return new Response<string>(HttpStatusCode.InternalServerError, "Student Subject not deleted");
            }
            else
            {
                _logger.LogInformation("In the process of deleting Student Subject nothing went wrong");
                return new Response<string>(HttpStatusCode.OK, "Student Subject was deleted successfully");
            }
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }
}