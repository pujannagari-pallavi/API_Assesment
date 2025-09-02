using API_Assesment.Interface;
using API_Assesment.Models;
using API_Assesment.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API_Assesment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]


    public class EventController : ControllerBase
    {
        private readonly IEvent _eventService;
        public EventController(IEvent eventService)
        {
            _eventService = eventService;
        }
        [HttpGet]
        

        public async Task<IActionResult> GetAllEvents()
        {
            var events = await _eventService.GetAllEventsAsync();
            return Ok(events);
        }
        [HttpGet("{id}")]
       
        public async Task<IActionResult> GetEventByIdAsync(int eventId)
        {
            var ev=await _eventService.GetEventByIdAsync(eventId);
            if (ev == null)
            {
                return NotFound();
            }
            return Ok(ev);
        }
        [HttpPost]
        
        public async Task<IActionResult> CreateEventAsync(Event newEvent)
        {
            var createdEvent=await _eventService.CreateEventAsync(newEvent);
            return Ok(createdEvent);
        }
        [HttpPut("{id}")]
        
        public async Task<IActionResult> UpdateEventAsync(int eventId, Event updatedEvent)
        {
            var ev = await _eventService.UpdateEventAsync(eventId, updatedEvent);
            return Ok(ev);
        }
        [HttpDelete("{id}")]
    
        public async Task<IActionResult> DeleteEventAsync(int eventId)
        {
            var res = await _eventService.DeleteEventAsync(eventId);
            if (!res)
            {
                return NotFound();
            }
            return Ok();
        }




    }
}
