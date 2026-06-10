using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace exam._5.DTOs
{
    public class UpdateScheduleSlotDTO
    {
         public int DoctorId { get; set; }
    public int RoomId { get; set; }

    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }   
    }
}