using CorbettTheGrandApi.Data;
using CorbettTheGrandApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace CorbettTheGrandApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoomController : ControllerBase
    {
        private readonly RoomSqlService _roomService;
        public RoomController(RoomSqlService roomService)
        {
            _roomService = roomService;
        }
        
        [HttpGet]
        public async Task<IEnumerable<Room>> Get()
        {
            try
            {
                return await _roomService.GetRoomDataAsync();
            }
            catch (Exception ex) 
            {
                throw ex;
            }
        }

        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        [HttpPost]
        public async Task<ActionResult<int>> Post([FromBody] Room room)
        {
            try
            {
                if (room == null)
                    return BadRequest("User data is required.");

                var userId = await _roomService.SaveRoomAsync(room);

                return Ok(userId);
            }
            catch (Exception ex) 
            {
                throw ex;
            }
        }

        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _roomService.DeleteRoomAsync(id);
                return Ok(new { success = true, message = "Room deleted successfully" });
            }
            catch (Exception ex) 
            {
                throw ex;
            }
        }
    }
}
