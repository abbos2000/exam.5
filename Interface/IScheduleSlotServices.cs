
using exam._5.Common;
using exam._5.DTOs;
using exam._5.Models;

namespace exam._5.Services;
public interface IScheduleSlotServices
{
    Task AddSlot(CreateScheduleSlotsDTO dto);

    Task<ApiResponse<List<ScheduleSlots>>> GetSlots();

    Task<ApiResponse<ScheduleSlots>> GetSlot(int id);

    Task<ApiResponse<List<ScheduleSlots>>> GetSlotsByDoctor(int doctorId);

    Task<ApiResponse<int>> DeactivateSlot(int id);  
}