using System.ComponentModel.DataAnnotations;

namespace Dottor19Palestra.Web.models;

public class Course
{
    public int CourseId { get; set; }

    [Required]
    public string CourseName { get; set; } = string.Empty;

    [Required]
    public string InstructorName { get; set; } = string.Empty;

    [Required]
    public DateTime CourseDate { get; set; }

    [Required]
    public DateTime StartTime { get; set; }

    [Required]
    public DateTime EndTime { get; set; }

    [Required, Range(1, int.MaxValue, ErrorMessage = "Max participants must be greater than 0")]
    public int MaxParticipants { get; set; }
}