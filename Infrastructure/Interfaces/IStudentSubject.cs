public interface IStudentSubjectService
{
    Task<Response<string>> AddStudentSubjectAsync(StudentSubjectInsertDto StudentSubjectInsertDto);
    Task<Response<StudentSubject>> GetStudentSubjectByIdAsync(int StudentSubjectId);
    Task<List<StudentSubject>> GetAllStudentSubjectsAsync();
    Task<Response<string>> DeleteAsync(int StudentSubjectId);
    Task<Response<string>> UpdateAsync(StudentSubjectUpdateDto StudentSubjectUpdateDto);
    Task<Response<string>> SoftDeleteAsync(int StudentId);
}