using CorbettTheGrandApi.Data;
using CorbettTheGrandApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace CorbettTheGrandApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly UserSqlService _sqlService;
        public UserController(UserSqlService sqlService)
        {
            _sqlService = sqlService;
        }

        [HttpGet]
        public async Task<IEnumerable<User>> Get()
        {
            try
            {
                return await _sqlService.GetUserDataAsync();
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
        public async Task<ActionResult<int>> Post([FromBody] User user)
        {
            try
            {
                if (user == null)
                    return BadRequest("User data is required.");

                var userId = await _sqlService.SaveUserAsync(user);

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
                await _sqlService.DeleteUserAsync(id);
                return Ok(new { success = true, message = "User deleted successfully" });
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
