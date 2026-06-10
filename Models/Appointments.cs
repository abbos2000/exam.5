
namespace exam._5.Models;

public class Appointments
{
    public int Id { get; set; }
    public int PatientId { get; set; }
    public int SlotId { get; set; }
    public int Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
