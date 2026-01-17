public interface IGradeService
{
    Task<Response<string>> AddGradeAsync(GradeInsertDto gradeInsertDto);
    Task<Response<Grade>> GetGradeByIdAsync(int gradeId);
    Task<List<Grade>> GetAllGradesAsync();
    Task<Response<string>> DeleteAsync(int gradeId);
    Task<Response<string>> UpdateAsync(GradeUpdateDto gradeUpdateDto);
    Task<Response<string>> UpdateCommentAsync(string comm,int gradeId);
}