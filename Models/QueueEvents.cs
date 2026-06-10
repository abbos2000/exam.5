
namespace exam._5.Models;

public class QueueEvents
{
    public int Id { get; set; }
    public int AppointmentId { get; set; }
    public int EventType { get; set; }
    public DateTime CreatedAt { get; set; }
}