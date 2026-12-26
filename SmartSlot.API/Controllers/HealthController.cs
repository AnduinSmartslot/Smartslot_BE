using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartSlot.DataTier.Models;

namespace SmartSlot.API.Controllers
{
    [ApiController]
    [AllowAnonymous]
    [Route("api/[controller]")]
    public class HealthController : ControllerBase
    {
        private readonly AppDbContext _context;

        public HealthController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Check()
        {
            return Ok(new
            {
                success = true,
                message = "SmartSlot API is running"
            });
        }

        [HttpGet("database")]
        public async Task<IActionResult> CheckDatabase(CancellationToken cancellationToken)
        {
            var canConnect = await _context.Database.CanConnectAsync(cancellationToken);

            return Ok(new
            {
                success = canConnect,
                message = canConnect
                    ? "Database connection is working"
                    : "Database connection failed"
            });
        }
    }
}
