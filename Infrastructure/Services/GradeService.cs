using System.Net;
using Microsoft.Extensions.Logging;
using Dapper;

public class GradeService(ApplicationDBContext applicationDBContext,ILogger<GradeService> logger) : IGradeService
{
    private readonly ApplicationDBContext _context = applicationDBContext;
    private readonly ILogger<GradeService> _logger = logger;

    public async Task<Response<string>> AddGradeAsync(GradeInsertDto gradeInsertDto)
    {
        var grade = new Grade()
        {
            StudentId = gradeInsertDto.StudentId,
            SubjectId = gradeInsertDto.SubjectId,
            TeacherId = gradeInsertDto.TeacherId,
            GradeValue = gradeInsertDto.GradeValue,
            GradeType = gradeInsertDto.GradeType,
            GradedAt = gradeInsertDto.GradedAt,
            Comment = gradeInsertDto.Comment
        };
        try
        {
            var conn = _context.Connection();
            var query = "insert into grades(student_id,subject_id,teacher_id,grade_value,grade_type,graded_at,comment) values(@studentId,@subjectId,@teacherId,@gradeValue,@gradeType,@gradedAt,@comment)";
            var res = await conn.ExecuteAsync(query,new{studentId=grade.StudentId,subjectId=grade.SubjectId,teacherId=grade.TeacherId,gradeValue=grade.GradeValue,gradeType=grade.GradeType,gradedAt=grade.GradedAt,comment=grade.Comment});
            if(res == 0)
            {
                _logger.LogWarning("In the process something went wrong");
                return new Response<string>(HttpStatusCode.InternalServerError, "Grade not added");
            }
            else
            {
                _logger.LogInformation("In the process nothing went wrong");
                return new Response<string>(HttpStatusCode.OK, "Grade was added successfully");
            }
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> DeleteAsync(int gradeId)
    {
        try
        {
            var conn = _context.Connection();
            var query = "delete from grades where id = @id";
            var res = await conn.ExecuteAsync(query,new{id = gradeId});
            if(res == 0)
            {
                _logger.LogWarning("Something went wrong in the process of deleting grade");
                return new Response<string>(HttpStatusCode.InternalServerError, "Grade not deleted");
            }
            else
            {
                _logger.LogInformation("In the process of deleting grade nothing went wrong");
                return new Response<string>(HttpStatusCode.OK, "Grade was deleted successfully");
            }
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<List<Grade>> GetAllGradesAsync()
    {
        var conn = _context.Connection();
        var query = "select * from grades";
        var res = await conn.QueryAsync<Grade>(query);
        return res.ToList();
    }

    public async Task<Response<Grade>> GetGradeByIdAsync(int gradeId)
    {
        try
        {
            var conn = _context.Connection();
            var query = "select * from grades where id = @id";
            var res = await conn.QueryFirstOrDefaultAsync<Grade>(query,new{id = gradeId});
            return res==null
                ? new Response<Grade>(HttpStatusCode.InternalServerError,"Couldn't find grade")
                : new Response<Grade>(HttpStatusCode.OK,"The data that you were searching for:",res);
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<Grade>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> UpdateAsync(GradeUpdateDto gradeUpdateDto)
    {
        var grade = new Grade()
        {
            StudentId = gradeUpdateDto.StudentId,
            SubjectId = gradeUpdateDto.SubjectId,
            TeacherId = gradeUpdateDto.TeacherId,
            GradeValue = gradeUpdateDto.GradeValue,
            GradeType = gradeUpdateDto.GradeType,
            GradedAt = gradeUpdateDto.GradedAt,
            Comment = gradeUpdateDto.Comment,
            Id = gradeUpdateDto.Id
        };
        try
        {
            var conn = _context.Connection();
            var query = "update grades set student_id = @studentId,subject_id = @subjectId,teacher_id = @teacherId,grade_value=@gradeValue,grade_type=@gradeType,graded_at=@gradedAt where id = @id";
            var res = await conn.ExecuteAsync(query,new{studentId=grade.StudentId,subjectId=grade.SubjectId,teacherId=grade.TeacherId,gradeValue=grade.GradeValue,gradeType=grade.GradeType,gradedAt=grade.GradedAt,id = grade.Id});
            if(res == 0)
            {   
                _logger.LogWarning("Something went wrong in the process of updating Grade");
                return new Response<string>(HttpStatusCode.InternalServerError, "Grade not updated");
            }
            else
            {
                _logger.LogInformation("In the process of updating Grade nothing went wrong");
                return new Response<string>(HttpStatusCode.OK, "Grade was updated successfully");
            }
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }
    public async Task<Response<string>> UpdateCommentAsync(string comm,int gradeId)
    {
        try
        {
            var conn = _context.Connection();
            var query = "update grades set comment=@comment where id = @id";
            var res = await conn.ExecuteAsync(query,new{comment=comm,id=gradeId});
            if(res == 0)
            {   
                _logger.LogWarning("Something went wrong in the process of updating Grade");
                return new Response<string>(HttpStatusCode.InternalServerError, "Grade not updated");
            }
            else
            {
                _logger.LogInformation("In the process of updating Grade nothing went wrong");
                return new Response<string>(HttpStatusCode.OK, "Grade was updated successfully");
            }
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }
}