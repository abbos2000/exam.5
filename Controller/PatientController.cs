using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using exam._5.DTOs;
using exam._5.Services;
using Microsoft.AspNetCore.Mvc;

namespace exam._5.Controller
{
    [Route("api/[controller]")]
    [ApiController]   
    public class PatientController(IPatientServices patient) : ControllerBase
    {
         private readonly IPatientServices _service = patient;

        [HttpPost]
        public async Task Add(CreatePatientsDTO dto)
        {
            await _service.AddPatient(dto);
        }

        [HttpGet("{id:int}")]
        public async Task Get(int id)
        {
            await _service.GetPatient(id);
        }

        [HttpGet]
        public async Task GetAll()
        {
            await _service.GetPatients();
        }

        [HttpPut("{id:int}")]
        public async Task Update(UpdatePatientDTO dto)
        {
            await _service.UpdatePatient(dto);
        }

        [HttpPatch("{id:int}/deactivate")]
        public async Task Deactivate(int id)
        {
            await _service.DeactivatePatient(id);
        }  
    }
}