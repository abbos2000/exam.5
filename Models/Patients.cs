
namespace exam._5.Models;

public class Patients
{
    public int Id { get; set; }
    public string FullName { get; set; } =null!;
    public string Phone { get; set; } = null!;
    public DateTime BirthDate { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
}
