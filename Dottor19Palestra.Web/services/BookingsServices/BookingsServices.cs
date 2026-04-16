using Dapper;
using Dottor19Palestra.Web.models;
using Npgsql;

namespace Dottor19Palestra.Web.services.BookingsServices;

public class BookingsServices : IBookingsServices
{
    private readonly string _connectionString;

    public BookingsServices(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("db")!;
    }

    public async Task<IEnumerable<Booking>> GetBookingsAsync()
    {
        using NpgsqlConnection connection = new(_connectionString);
        await connection.OpenAsync();

        string query = """
            SELECT
                booking_id,
                course_id,
                member_name,
                phone,
                email,
                booking_date
            FROM public.course_bookings
            ORDER BY booking_id desc;
            """;

        return await connection.QueryAsync<Booking>(query);
    }

    public async Task<Booking?> GetBookingByIdAsync(int id)
    {
        using NpgsqlConnection connection = new(_connectionString);
        await connection.OpenAsync();

        string query = """
            SELECT
                booking_id,
                course_id,
                member_name,
                phone,
                email,
                booking_date
            FROM public.course_bookings
            WHERE 
                booking_id = @BookingId;
            """;

        return await connection.QueryFirstOrDefaultAsync<Booking>(query, new { BookingId = id });
    }

    public async Task<int> InsertBookingAsync(Booking booking)
    {
        using NpgsqlConnection connection = new(_connectionString);
        await connection.OpenAsync();

        string query = """
            INSERT INTO public.course_bookings
                (course_id, member_name, phone, email)
            VALUES
                (@CourseId, @MemberName, @Phone, @Email)
            RETURNING booking_id;
            """;

        booking.BookingId = await connection.ExecuteScalarAsync<int>(query, booking);
        return booking.BookingId;
    }

    public async Task UpdateBookingAsync(Booking booking)
    {
        using NpgsqlConnection connection = new(_connectionString);
        await connection.OpenAsync();

        string query = """
            UPDATE public.course_bookings
            SET
                course_id = @CourseId,
                member_name = @MemberName,
                phone = @Phone,
                email = @Email,
                booking_date = @BookingDate
            WHERE
                booking_id = @BookingId;
            """;

        await connection.ExecuteAsync(query, booking);
    }

    public async Task DeleteBookingAsync(int id)
    {
        using NpgsqlConnection connection = new(_connectionString);
        await connection.OpenAsync();

        string query = """
            DELETE FROM public.course_bookings
            WHERE booking_id = @BookingId
            """;

        await connection.ExecuteAsync(query, new { BookingId = id });
    }
}
