public interface ISubjectService
{
    Task<Response<string>> AddSubjectAsync(SubjectInsertDto SubjectInsertDto);
    Task<Response<Subject>> GetSubjectByIdAsync(int SubjectId);
    Task<List<Subject>> GetAllSubjectsAsync();
    Task<Response<string>> DeleteAsync(int SubjectId);
    Task<Response<string>> UpdateAsync(SubjectUpdateDto SubjectUpdateDto);
    Task<Response<string>> UpdateNameAsync(string name,int subjectId);
}