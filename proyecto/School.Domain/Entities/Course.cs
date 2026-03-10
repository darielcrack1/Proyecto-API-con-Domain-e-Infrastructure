using School.Domain.Core;

namespace School.Domain.Entities
{
    public class Course : BaseEntity
    {
        public required string Name { get; set; }
        public int Credits { get; set; }
    }
}