
namespace exam._5.Models;

public class Doctors
{
    public int Id { get; set; }
    public string FullName { get; set; } = null!;
    public string Specialty { get; set; } = null!;
    public bool IsActive { get; set; } = true;
    public DateTime HiredAt { get; set; }
}
