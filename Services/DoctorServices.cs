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
    public class DoctorServices : IDoctorServices
    {
            private readonly AppDbContext db = new();

    public async Task AddDoctor(CreateDoctorsDTO dto)
    {
        using var c = db.Connection();

        await c.ExecuteAsync(
            "insert into doctors(fullname, specialization, phone, isactive) values(@FullName, @Specialization, @Phone, true)",
            dto);
    }

    public async Task<ApiResponse<List<Doctors>>> GetDoctors()
    {
        using var c = db.Connection();

        var doctors = await c.QueryAsync<Doctors>(
            "select * from doctors where isactive = true");

        return new ApiResponse<List<Doctors>>(HttpStatusCode.OK, "Doctors list", doctors.ToList());
    }

    public async Task<ApiResponse<Doctors>> GetDoctor(int id)
    {
        using var c = db.Connection();

        var doctor = await c.QuerySingleOrDefaultAsync<Doctors>(
            "select * from doctors where id=@Id",
            new { Id = id });

        if (doctor != null)
        {
            return new ApiResponse<Doctors>(HttpStatusCode.OK, "Doctor found", doctor);
        }

        return new ApiResponse<Doctors>(HttpStatusCode.NotFound, "Doctor not found");
    }

    public async Task UpdateDoctor(UpdateDoctorDTO dto)
    {
        using var c = db.Connection();

        await c.ExecuteAsync(
            "update doctors set fullname=@FullName, specialization=@Specialization, phone=@Phone where id=@Id",
            dto);
    }

    public async Task<ApiResponse<int>> DeactivateDoctor(int id)
    {
        using var c = db.Connection();

        var res = await c.ExecuteAsync(
            "update doctors set isactive=false where id=@Id",
            new { Id = id });

        if (res == 0)
            return new ApiResponse<int>(HttpStatusCode.NotFound, "Doctor not found");

        return new ApiResponse<int>(HttpStatusCode.OK, "Doctor deactivated");
    }
    }
}