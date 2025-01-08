  using Microsoft.AspNetCore.Mvc;

using Self_SATUDY.Models;

namespace Self_SATUDY.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoomController : ControllerBase
    {
        private static readonly List<Room> Rooms = new List<Room>
        {
            new Room { Id = 1, Name = "Conference Room", Capacity = 50 },
            new Room { Id = 2, Name = "Meeting Room", Capacity = 20 },
            new Room { Id = 3, Name = "Training Room", Capacity = 30 }
        };
        [HttpGet]
        public IActionResult GetRooms()
        {
            // Return the list of rooms
            return Ok(Rooms);
        }

        // GET: api/Rooms/{id}
        [HttpGet("{id}")]
        public IActionResult GetRoom(int id)
        {
            var room = Rooms.FirstOrDefault(r => r.Id == id);
            if (room == null)
            {
                return NotFound(new { Message = $"Room with ID {id} not found." });
            }
            return Ok(room);
        }

        // POST: api/Rooms
        [HttpPost]
        public IActionResult AddRoom([FromBody] Room newRoom)
        {
            if (newRoom == null || string.IsNullOrWhiteSpace(newRoom.Name) || newRoom.Capacity <= 0)
            {
                return BadRequest(new { Message = "Invalid room data." });
            }

            newRoom.Id = Rooms.Count + 1;
            Rooms.Add(newRoom);
            return CreatedAtAction(nameof(GetRoom), new { id = newRoom.Id }, newRoom);
        }
    }
}
