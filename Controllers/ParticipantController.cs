using API_Assesment.Interface;
using API_Assesment.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API_Assesment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
  
    public class ParticipantController : ControllerBase
    {
        private readonly IParticipants _ParticipantService; 
        public ParticipantController(IParticipants ParticipantService)
        {
            _ParticipantService = ParticipantService;
        }
        [HttpPost]
        
        public async Task<IActionResult> RegisterParticipant(Participant newpart)
        {
            var createdPart = await _ParticipantService.RegisterParticipantAsync(newpart);
            return Ok(createdPart);

        }
        [HttpGet("{SessionID}")]
     
        public async Task<ActionResult<List<Participant>>> GetParticipantsBySession(int SessionID)
        {
            var participants = await _ParticipantService.GetParticipantsBySession(SessionID);
            if(participants==null)
            {
                return NotFound();
            }
            return Ok(participants);
        }
    }
}
