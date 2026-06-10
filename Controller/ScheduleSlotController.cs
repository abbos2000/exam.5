
namespace exam._5.Controller;
using Microsoft.AspNetCore.Mvc;
using exam._5.Common;
using exam._5.DTOs;
using exam._5.Services;

[Route("api/[controller]")]
    [ApiController]
public class ScheduleSlotController(IScheduleSlotServices services) : ControllerBase
{
    private readonly IScheduleSlotServices _service = services;

        [HttpPost]
        public async Task Add(CreateScheduleSlotsDTO dto)
        {
            await _service.AddSlot(dto);
        }

        [HttpGet("{id:int}")]
        public async Task Get(int id)
        {
            await _service.GetSlot(id);
        }

        [HttpGet]
        public async Task GetAll()
        {
            await _service.GetSlots();
        }

        [HttpPatch("{id:int}/cancel")]
        public async Task Cancel(int id)
        {
            await _service.DeactivateSlot(id);
        }
    }