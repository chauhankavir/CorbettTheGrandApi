using CorbettTheGrandApi.Data;
using CorbettTheGrandApi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CorbettTheGrandApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PriceDetailsController : ControllerBase
    {
        private readonly PriceDetailsSqlService _priceDetailsService;
        public PriceDetailsController(PriceDetailsSqlService priceDetailsService)
        {
            _priceDetailsService = priceDetailsService;
        }
        
        [HttpGet]
        public async Task<IEnumerable<PriceDetails>> Get()
        {
            try
            {
                return await _priceDetailsService.GetPriceDetailsDataAsync();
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
        public async Task<ActionResult<int>> Post([FromBody] PriceDetails priceDetails)
        {
            try
            {
                if (priceDetails == null)
                    return BadRequest("Price details data is required.");

                var userId = await _priceDetailsService.SavePriceDetailsAsync(priceDetails);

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
                await _priceDetailsService.DeleteRoomAsync(id);
                return Ok(new { success = true, message = "Price Details deleted successfully" });
            }
            catch (Exception ex) 
            {
                throw ex;
            }
        }
    }
}
