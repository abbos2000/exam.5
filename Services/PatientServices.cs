using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Dapper;
using exam._5.Common;
using exam._5.DTOs;
using exam._5.Models;

namespace exam._5.Services
{
    public class PatientServices : IPatientServices
    {
            private readonly AppDbContext db = new();

    public async Task AddPatient(CreatePatientsDTO dto)
    {
        using var c = db.Connection();

        await c.ExecuteAsync(
            @"insert into patients(fullname, phone, birthdate)
              values(@FullName, @Phone, @BirthDate)",
            dto);
    }

    public async Task<ApiResponse<List<Patients>>> GetPatients()
{
    using var c = db.Connection();

    var patients = await c.QueryAsync<Patients>(
        "select * from patients where isactive = true");

    return new ApiResponse<List<Patients>>
    (
        HttpStatusCode.OK,
        "Patients list",
        patients.ToList()
    );
}

    public async Task<ApiResponse<Patients>> GetPatient(int id)
    {
        using var c = db.Connection();

        var patient = await c.QuerySingleOrDefaultAsync<Patients>(
            "select * from patients where id=@Id",
            new { Id = id });

        if (patient == null)
        {
            return new ApiResponse<Patients>
            (
                HttpStatusCode.NotFound,
                "Patient not found"
            );
        }

        return new ApiResponse<Patients>
        (
            HttpStatusCode.OK,
            "Patient found",
            patient
        );
    }

    public async Task UpdatePatient(UpdatePatientDTO dto)
    {
        using var c = db.Connection();

        await c.ExecuteAsync(
            @"update patients
              set fullname=@FullName,
                  phone=@Phone,
                  birthdate=@BirthDate
              where id=@Id",
            dto);
    }

    public async Task<ApiResponse<int>> DeactivatePatient(int id)
{
    using var c = db.Connection();

    var res = await c.ExecuteAsync(
        @"update patients
          set isactive = false
          where id = @Id",
        new { Id = id });

    if (res == 0)
    {
        return new ApiResponse<int>
        (
            HttpStatusCode.NotFound,
            "Patient not found"
        );
    }

    return new ApiResponse<int>
    (
        HttpStatusCode.OK,
        "Patient deactivated"
    );
}
    }
}