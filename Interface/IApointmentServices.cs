
using exam._5.Common;
using exam._5.DTOs;
using exam._5.Models;

namespace exam._5.Interface
{
    public interface IApointmentServices
    {
    Task AddAppointment(CreateAppointmentDtO dto);

    Task<ApiResponse<List<Appointments>>> GetAppointments();

    Task<ApiResponse<Appointments>> GetAppointment(int id);

    Task<ApiResponse<List<Appointments>>> GetByDoctor(int doctorId);

    Task<ApiResponse<int>> CheckIn(int id);

    Task<ApiResponse<int>> Start(int id);

    Task<ApiResponse<int>> Finish(int id);

    Task<ApiResponse<int>> Cancel(int id);
    }
}