using School.Domain.Core;

namespace School.Domain.Entities
{
    public class Department : BaseEntity
    {
        public required string Name { get; set; }
    }
}