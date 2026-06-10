using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Dapper;
using exam._5.Common;
using exam._5.Models;

namespace exam._5.Services
{
    public class QueueEventServices : IQueueEventServices
    {
         private readonly AppDbContext db = new();

    public async Task<ApiResponse<List<Appointments>>> GetEvents(int appointmentId)
    {
        using var c = db.Connection();

        var events = await c.QueryAsync<Appointments>(
            @"select *
              from appointmentevents
              where appointmentid=@AppointmentId
              order by createdat",
            new { AppointmentId = appointmentId });

        return new ApiResponse<List<Appointments>>
        (
            HttpStatusCode.OK,
            "Appointment events",
            events.ToList()
        );
    }   
    }
}