using Dapper;
using Dottor19Palestra.Web.models;
using Npgsql;

namespace Dottor19Palestra.Web.services.CoursesServices;

public class CoursesServices : ICoursesServices
{
    private readonly string _connectionString;

    public CoursesServices(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("db")!;
    }

    public async Task<IEnumerable<Course>> GetCoursesAsync()
    {
        using NpgsqlConnection connection = new(_connectionString);
        await connection.OpenAsync();

        string query = """
            SELECT
                course_id,
                course_name,
                instructor_name,
                course_date,
                start_time,
                end_time,
                max_participants
            FROM public.courses
            ORDER BY course_id desc;
            """;

        return await connection.QueryAsync<Course>(query);
    }

    public async Task<Course?> GetCourseByIdAsync(int id)
    {
        using NpgsqlConnection connection = new(_connectionString);
        await connection.OpenAsync();

        string query = """
            SELECT
                course_id,
                course_name,
                instructor_name,
                course_date,
                start_time,
                end_time,
                max_participants
            FROM public.courses
            WHERE course_id = @CourseId;
            """;

        return await connection.QueryFirstOrDefaultAsync<Course>(query, new { CourseId = id });
    }

    public async Task<int> InsertCourseAsync(Course course)
    {
        using NpgsqlConnection connection = new(_connectionString);
        await connection.OpenAsync();

        string query = """
            INSERT INTO public.courses
                (course_name, instructor_name, course_date, start_time, end_time, max_participants)
            VALUES
                (@CourseName, @InstructorName, @CourseDate, @StartTime, @EndTime, @MaxParticipants)
            RETURNING course_id;
            """;

        course.CourseId = await connection.ExecuteScalarAsync<int>(query, course);
        return course.CourseId;
    }

    public async Task UpdateCourseAsync(Course course)
    {
        using NpgsqlConnection connection = new(_connectionString);
        await connection.OpenAsync();

        string query = """
            UPDATE public.courses
            SET
                course_name = @CourseName,
                instructor_name = @InstructorName,
                course_date = @CourseDate,
                start_time = @StartTime,
                end_time = @EndTime,
                max_participants = @MaxParticipants
            WHERE
                course_id = @CourseId;
            """;

        await connection.ExecuteAsync(query, course);
    }

    public async Task DeleteCourseAsync(int id)
    {
        using NpgsqlConnection connection = new(_connectionString);
        await connection.OpenAsync();

        string query = """
            DELETE FROM public.courses
            WHERE course_id = @CourseId;
            """;

        await connection.ExecuteAsync(query, new { CourseId = id });
    }
}
