using System.ComponentModel.DataAnnotations;

namespace Dottor19Palestra.Web.models;

public class Booking
{
    public int BookingId { get; set; }
    
    [Required]
    public int CourseId { get; set; }

    [Required]
    public string MemberName { get; set; } = string.Empty;

    public string? Phone { get; set; }

    public string? Email { get; set; }

    [Required]
    public DateTime BookingDate { get; set;}
}