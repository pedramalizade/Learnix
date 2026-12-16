namespace Learnix.Application.Dtos
{
    public class CourseDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public bool IsFree { get; set; }
        public Decimal Price { get; set; }
        public Guid InstructorId { get; set; }
    }
}
