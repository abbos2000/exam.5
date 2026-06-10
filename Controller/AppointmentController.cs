
namespace exam._5.Controller;

using exam._5.Common;
using exam._5.DTOs;
using exam._5.Interface;
using exam._5.Services;
using Microsoft.AspNetCore.Mvc;
[Route("api/[controller]")]
[ApiController]
public class AppointmentController(IApointmentServices apointment) : ControllerBase
{
    private readonly IApointmentServices _service = apointment;

        [HttpPost]
        public async Task Add(CreateAppointmentDtO dto)
        {
            await _service.AddAppointment(dto);
        }

        [HttpGet("{id:int}")]
        public async Task Get(int id)
        {
            await _service.GetAppointment(id);
        }

        [HttpGet]
        public async Task GetAll()
        {
            await _service.GetAppointments();
        }

        [HttpPatch("{id:int}/cancel")]
        public async Task Cancel(int id)
        {
            await _service.Cancel(id);
        }

        [HttpPatch("{id:int}/checkin")]
        public async Task CheckIn(int id)
        {
            await _service.CheckIn(id);
        }
    }

