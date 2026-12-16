namespace Learnix.Infrastructure.Ef.Models.CourseManagement
{
    public class LessonReadModel : BaseReadModel
    {
        public string Title { get; set; }
        public string VideoUrl { get; set; }
        public Guid CatalogId { get; set; }
        public CourseCatalogReadModel CourseCayalog { get; set; }
    }
}
