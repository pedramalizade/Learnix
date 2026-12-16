namespace Learnix.Infrastructure.Ef.Models.CourseManagement
{
    public class InstructorReadModel : BaseReadModel
    {
        public string FullName { get; set; }
        public string Bio { get; set; }
        public int Experience { get; set; }
        public double Raiting { get; set; }
        public IReadOnlyList<CourseReadModel> Courses { get; set; }
    }
}
