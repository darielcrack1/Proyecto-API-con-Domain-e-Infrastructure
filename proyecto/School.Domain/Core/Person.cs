namespace School.Domain.Core
{
    public class Person : BaseEntity
    {
        public required string Name { get; set; }
        public required string Email { get; set; }
    }
}