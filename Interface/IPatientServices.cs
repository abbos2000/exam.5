
using exam._5.Common;
using exam._5.DTOs;
using exam._5.Models;

namespace exam._5.Services
{
    public interface IPatientServices
    {
    Task AddPatient(CreatePatientsDTO dto);

    Task<ApiResponse<List<Patients>>> GetPatients();

    Task<ApiResponse<Patients>> GetPatient(int id);

    Task UpdatePatient(UpdatePatientDTO dto);

    Task<ApiResponse<int>> DeactivatePatient(int id); 
    }
}