
using exam._5.DTOs;
using exam._5.Services;
using Microsoft.AspNetCore.Mvc;

namespace exam._5.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class DoctorController(IDoctorServices doctor) :ControllerBase
    {
            private readonly IDoctorServices _service = doctor;

        [HttpPost]
        public async Task Add(CreateDoctorsDTO dto)
        {
            await _service.AddDoctor(dto);
        }

        [HttpGet("{id:int}")]
        public async Task Get(int id)
        {
            await _service.GetDoctor(id);
        }

        [HttpGet]
        public async Task GetAll()
        {
            await _service.GetDoctors();
        }

        [HttpPut("{id:int}")]
        public async Task Update(UpdateDoctorDTO dto)
        {
            await _service.UpdateDoctor(dto);
        }

        [HttpPatch("{id:int}/deactivate")]
        public async Task Deactivate(int id)
        {
            await _service.DeactivateDoctor(id);
        }
    }
}