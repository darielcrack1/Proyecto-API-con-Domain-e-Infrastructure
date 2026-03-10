using School.Domain.Core;

namespace School.Domain.Entities
{
    public class Instructor : Person
    {
        public required string Specialty { get; set; }
    }
}