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
    public class RoomServices : IRoomServices
    {
    private readonly AppDbContext db = new();

    public async Task AddRoom(CreateRoomsDTO dto)
    {
        using var c = db.Connection();

        await c.ExecuteAsync(
            "insert into rooms(name, floor, isactive) values(@Name, @Floor, true)",
            dto);
    }

    public async Task<ApiResponse<List<Rooms>>> GetRooms()
    {
        using var c = db.Connection();

        var rooms = await c.QueryAsync<Rooms>(
            "select * from rooms where isactive = true");

        return new ApiResponse<List<Rooms>>(HttpStatusCode.OK, "Rooms list", rooms.ToList());
    }

    public async Task UpdateRoom(UpdateRoomDTO dto)
    {
        using var c = db.Connection();

        await c.ExecuteAsync(
            "update rooms set name=@Name, floor=@Floor where id=@Id",
            dto);
    }

    public async Task<ApiResponse<int>> DeactivateRoom(int id)
    {
        using var c = db.Connection();

        var res = await c.ExecuteAsync(
            "update rooms set isactive=false where id=@Id",
            new { Id = id });

        if (res == 0)
            return new ApiResponse<int>(HttpStatusCode.NotFound, "Room not found");

        return new ApiResponse<int>(HttpStatusCode.OK, "Room deactivated");
    }
    }
}