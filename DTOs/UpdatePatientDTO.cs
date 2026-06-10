using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace exam._5.DTOs
{
    public class UpdatePatientDTO
    {
    public string? FullName { get; set; }
    public string? Phone { get; set; }
    public DateTime BirthDate { get; set; } 
    }
}