using Learnix.Application.Dtos;
using Learnix.Application.Models.CourseManagement;
using Learnix.Application.Models.UserManagement;

namespace Learnix.Application.Queries
{
    internal static class DtoMappers
    {
        public static UserDto ToDto(this UserReadModel user)
        {
            return new UserDto
            {
                Id = user.Id,
                Email = user.Email,
                IsConfirmed = user.IsConfirmed,
                Password = user.Password,
                UserName = user.UserName,
            };
        }

        public static CourseDto ToDto(this CourseReadModel course)
        {
            return new CourseDto
            {
                Id = course.Id,
                Title = course.Title,
                Description = course.Desctiption,
                InstructorId = course.InstructorId,
                IsFree = course.IsFree,
                Price = course.Price,
            };
        }
    }
}
