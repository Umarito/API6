public interface ITeacherService
{
    Task<Response<string>> AddTeacherAsync(TeacherInsertDto TeacherInsertDto);
    Task<Response<Teacher>> GetTeacherByIdAsync(int TeacherId);
    Task<List<Teacher>> GetAllTeachersAsync();
    Task<Response<string>> DeleteAsync(int TeacherId);
    Task<Response<string>> UpdateAsync(TeacherUpdateDto TeacherUpdateDto);
    Task<Response<string>> UpdateNameAsync(string name,int teacherId);
    Task<Response<string>> SoftDeleteAsync(int teacherId);
}