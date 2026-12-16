namespace Learnix.Infrastructure.Ef.Models.CourseManagement
{
    public class CourseCatalogReadModel : BaseReadModel
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public Guid CourseId { get; set; }
        public CourseCatalogReadModel Course { get; set; }
        public IReadOnlyList<LessonReadModel> Lessons { get; set; }
    }
}
