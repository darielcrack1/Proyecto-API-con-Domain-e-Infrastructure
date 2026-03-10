using School.Domain.Entities;

namespace School.Infrastructure.Interfaces
{
    public interface ICourseRepository
    {
        Task<List<Course>> GetAll();
        Task<Course?> GetById(int id);
        Task Add(Course course);
    }
}