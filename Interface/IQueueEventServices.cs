using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using exam._5.Common;
using exam._5.Models;

namespace exam._5.Services
{
    public interface IQueueEventServices
    {
            Task<ApiResponse<List<Appointments>>> GetEvents(int appointmentId);

    }
}