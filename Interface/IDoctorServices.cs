
using exam._5.Common;
using exam._5.DTOs;
using exam._5.Models;

namespace exam._5.Services;
    public interface     IDoctorServices
    {
    Task AddDoctor(CreateDoctorsDTO dto);
    Task<ApiResponse<List<Doctors>>> GetDoctors();
    Task<ApiResponse<Doctors>> GetDoctor(int id);
    Task UpdateDoctor(UpdateDoctorDTO dto);
    Task<ApiResponse<int>> DeactivateDoctor(int id);
    }
