public interface IStudentService
{
    Task<Response<string>> AddStudentAsync(StudentInsertDto StudentInsertDto);
    Task<Response<Student>> GetStudentByIdAsync(int StudentId);
    Task<List<Student>> GetAllStudentsAsync();
    Task<Response<string>> DeleteAsync(int StudentId);
    Task<Response<string>> UpdateAsync(StudentUpdateDto StudentUpdateDto);
    Task<Response<string>> SoftDeleteAsync(int StudentId);
    Task<Response<string>> UpdateNameAsync(string name,int studentId);
}