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
    public class RoomController(IRoomServices room) : ControllerBase
    {
      private readonly IRoomServices _service = room;

        [HttpPost]
        public async Task Add(CreateRoomsDTO dto)
        {
            await _service.AddRoom(dto);
        }

        [HttpGet]
        public async Task GetAll()
        {
            await _service.GetRooms();
        }

        [HttpPut("{id:int}")]
        public async Task Update(UpdateRoomDTO dto)
        {
            await _service.UpdateRoom(dto);
        }

        [HttpPatch("{id:int}/deactivate")]
        public async Task Deactivate(int id)
        {
            await _service.DeactivateRoom(id);
        }  
    }
}