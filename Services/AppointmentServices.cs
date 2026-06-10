using System.Net;
using Dapper;
using exam._5.Common;
using exam._5.DTOs;
using exam._5.Models;
namespace exam._5.Interface;
    public class AppointmentServices : IApointmentServices
    {
    private  readonly AppDbContext  db = new();

    public async Task AddAppointment(CreateAppointmentDtO dto)
    {
        using var c = db.Connection();

        await c.ExecuteAsync(
            @"insert into appointments(patientid, slotid, status, createdat)
              values(@PatientId, @SlotId, 'booked', now())",
            dto);
    }

    public async Task<ApiResponse<List<Appointments>>> GetAppointments()
    {
        using var c = db.Connection();

        var list = await c.QueryAsync<Appointments>(
            "select * from appointments");

        return new ApiResponse<List<Appointments>>(HttpStatusCode.OK, "Appointments list", list.ToList());
    }

    public async Task<ApiResponse<Appointments>> GetAppointment(int id)
    {
        using var c = db.Connection();

        var appt = await c.QuerySingleOrDefaultAsync<Appointments>(
            "select * from appointments where id=@Id",
            new { Id = id });

        if (appt != null)
            return new ApiResponse<Appointments>(HttpStatusCode.OK, "Appointment found", appt);

        return new ApiResponse<Appointments>(HttpStatusCode.NotFound, "Appointment not found");
    }

    public async Task<ApiResponse<List<Appointments>>> GetByDoctor(int doctorId)
    {
        using var c = db.Connection();

        var list = await c.QueryAsync<Appointments>(
            @"select a.*
              from appointments a
              join slots s on s.id = a.slotid
              where s.doctorid = @DoctorId",
            new { DoctorId = doctorId });

        return new ApiResponse<List<Appointments>>(HttpStatusCode.OK, "Doctor appointments", list.ToList());
    }

    public async Task<ApiResponse<int>> CheckIn(int id)
    {
        using var c = db.Connection();

        var res = await c.ExecuteAsync(
            "update appointments set status='checked_in' where id=@Id",
            new { Id = id });

        return res == 0
            ? new ApiResponse<int>(HttpStatusCode.NotFound, "Not found")
            : new ApiResponse<int>(HttpStatusCode.OK, "Checked in");
    }

    public async Task<ApiResponse<int>> Start(int id)
    {
        using var c = db.Connection();

        var res = await c.ExecuteAsync(
            "update appointments set status='in_progress' where id=@Id",
            new { Id = id });

        return new ApiResponse<int>(HttpStatusCode.OK, "Started");
    }

    public async Task<ApiResponse<int>> Finish(int id)
    {
        using var c = db.Connection();

        var res = await c.ExecuteAsync(
            "update appointments set status='done' where id=@Id",
            new { Id = id });

        return new ApiResponse<int>(HttpStatusCode.OK, "Finished");
    }

    public async Task<ApiResponse<int>> Cancel(int id)
    {
        using var c = db.Connection();

        var res = await c.ExecuteAsync(
            "update appointments set status='cancelled' where id=@Id",
            new { Id = id });

        return new ApiResponse<int>(HttpStatusCode.OK, "Cancelled");
    }
    }

