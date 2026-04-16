using Dottor19Palestra.Web.models;

namespace Dottor19Palestra.Web.services.CoursesServices;

public interface ICoursesServices
{
    Task<IEnumerable<Course>> GetCoursesAsync();
    Task<Course?> GetCourseByIdAsync(int id);
    Task<int> InsertCourseAsync(Course course);
    Task UpdateCourseAsync(Course course);
    Task DeleteCourseAsync(int id);
}