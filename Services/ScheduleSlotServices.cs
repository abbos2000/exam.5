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
    public class ScheduleSlotServices : IScheduleSlotServices
    {
            private readonly AppDbContext db = new();

    public async Task AddSlot(CreateScheduleSlotsDTO dto)
    {
        using var c = db.Connection();

        await c.ExecuteAsync(
            @"insert into slots(doctorid, roomid, starttime, endtime, isactive)
              values(@DoctorId, @RoomId, @StartTime, @EndTime, true)",
            dto);
    }

    public async Task<ApiResponse<List<ScheduleSlots>>> GetSlots()
    {
        using var c = db.Connection();

        var slots = await c.QueryAsync<ScheduleSlots>(
            "select * from slots");

        return new ApiResponse<List<ScheduleSlots>>(HttpStatusCode.OK, "Slots list", slots.ToList());
    }

    public async Task<ApiResponse<ScheduleSlots>> GetSlot(int id)
    {
        using var c = db.Connection();

        var slot = await c.QuerySingleOrDefaultAsync<ScheduleSlots>(
            "select * from slots where id=@Id",
            new { Id = id });

        if (slot != null)
            return new ApiResponse<ScheduleSlots>(HttpStatusCode.OK, "Slot found", slot);

        return new ApiResponse<ScheduleSlots>(HttpStatusCode.NotFound, "Slot not found");
    }

    public async Task<ApiResponse<List<ScheduleSlots>>> GetSlotsByDoctor(int doctorId)
    {
        using var c = db.Connection();

        var slots = await c.QueryAsync<ScheduleSlots>(
            "select * from slots where doctorid=@DoctorId",
            new { DoctorId = doctorId });

        return new ApiResponse<List<ScheduleSlots>>(HttpStatusCode.OK, "Doctor slots", slots.ToList());
    }

    public async Task<ApiResponse<int>> DeactivateSlot(int id)
    {
        using var c = db.Connection();

        var res = await c.ExecuteAsync(
            "update slots set isactive=false where id=@Id",
            new { Id = id });

        if (res == 0)
            return new ApiResponse<int>(HttpStatusCode.NotFound, "Slot not found");

        return new ApiResponse<int>(HttpStatusCode.OK, "Slot deactivated");
    }
    }
}