using API_Assesment.Interface;
using API_Assesment.Models;
using API_Assesment.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;

namespace API_Assesment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class SessionController : ControllerBase
    {
        private readonly ISessions _SessionService;
        public SessionController(ISessions SessionService)
        {
            _SessionService = SessionService;

        }
        [HttpPost]
        
        public async Task<IActionResult> CreateSession(Session newSession)
        {
            var createdSession = await _SessionService.CreateSessionAsync(newSession);
            return Ok(createdSession);
        }
        [HttpGet("{eventId}")]
      
        public async Task<ActionResult<List<Session>>> GetSessionsForEvent(int eventId)
        {
            var sessions = await _SessionService.GetSessionForEvnet( eventId);

            if (sessions == null || !sessions.Any())
                return NotFound("No sessions found for this event.");

            return Ok(sessions);
        }

    }
}
