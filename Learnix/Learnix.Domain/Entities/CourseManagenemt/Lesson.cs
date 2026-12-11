namespace Learnix.Domain.Entities.CourseManagenemt
{
    public class Lesson
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public Guid CourseCatalogId { get; set; }

        public CourseCatalog CourseCatalog { get; set; }
    }
}
