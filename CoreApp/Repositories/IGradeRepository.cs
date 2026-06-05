using CoreApp.Entities;

namespace CoreApp.Repositories;

public interface IGradeRepository : IGenericRepositoryAsync<Grade>
{
    Task<PagedResult<Grade>> FindAllPagedForStudent(Guid studentId, int page, int size);
    Task<IEnumerable<Grade>> FindAllForCourseAsync(Guid courseId);
}
