using Dottor19Palestra.Web.models;

namespace Dottor19Palestra.Web.services.BookingsServices;

public interface IBookingsServices
{
    Task<IEnumerable<Booking>> GetBookingsAsync();
    Task<Booking> GetBookingByIdAsync(int id);
    Task<int> InsertBookingAsync(Booking booking);
    Task UpdateBookingAsync(Booking booking);
    Task DeleteBookingAsync(int id);
}