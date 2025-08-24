using Dashboard_TJSB.Service;
using Microsoft.AspNetCore.Mvc;

namespace TJSB_DASHBOARD.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HomeController : ControllerBase
    {
        public readonly IAuthService _context;

        public HomeController(IAuthService context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult ReadMessage(string TableName, int id)
        {
            var respone = _context.ReadMessage(TableName, id);
            return Ok(respone);
        }

        [HttpPost("Error")]
        public IActionResult ReadMessageNULL(string TableName, int id)
        {
            var respone = _context.ReadMessageNULL(TableName, id);
            return Ok(respone);
        }

        [HttpPut("update")]
        public IActionResult UpdateMessage([FromBody] UpdateRequest request)
        {
            if (request == null || string.IsNullOrEmpty(request.TableName))
                return BadRequest("Invalid request");

            try
            {
                var success = _context.UpdateMessage(request);
                if (success)
                    return Ok(new { message = "Row updated successfully" });
                else
                    return NotFound(new { message = "Row not found" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
