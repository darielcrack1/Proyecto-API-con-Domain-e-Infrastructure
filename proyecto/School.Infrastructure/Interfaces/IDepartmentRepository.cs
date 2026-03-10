using School.Domain.Entities;

namespace School.Infrastructure.Interfaces
{
    public interface IDepartmentRepository
    {
        Task<List<Department>> GetAll();
        Task<Department?> GetById(int id);
        Task Add(Department department);
    }
}