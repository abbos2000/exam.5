using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using exam._5.Common;
using exam._5.DTOs;
using exam._5.Models;

namespace exam._5.Services
{
    public interface IRoomServices
    {
    Task AddRoom(CreateRoomsDTO dto);
    Task<ApiResponse<List<Rooms>>> GetRooms();
    Task UpdateRoom(UpdateRoomDTO dto);
    Task<ApiResponse<int>> DeactivateRoom(int id);
    }
}