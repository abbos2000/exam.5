using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using exam._5.Services;
using Microsoft.AspNetCore.Mvc;

namespace exam._5.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class QueueEventController(IQueueEventServices queue) : ControllerBase
    {
        private readonly IQueueEventServices _service = queue;


        [HttpGet("{appointmentId:int}")]
        public async Task GetEvents(int appointmentId)
        {
            await _service.GetEvents(appointmentId);
        }   
    }
}