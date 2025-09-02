using API_Assesment.Data;
using API_Assesment.Interface;
using API_Assesment.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace API_Assesment.Services
{
    public class EventService : IEvent
    {
        private readonly AppDbContext _context;
        public EventService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<Event> CreateEventAsync(Event newEvent)
        {
            _context.Events.Add(newEvent);
            await _context.SaveChangesAsync();
            return newEvent;
        }
        public async Task<Event> GetEventByIdAsync(int eventId)
        {
            return await _context.Events.Include(s=>s.Sessions).ThenInclude(sp=>sp.SessionParticipants).ThenInclude(p => p.Participant).FirstOrDefaultAsync(e=>e.EventId == eventId);
        }
        public async Task<IEnumerable<Event>> GetAllEventsAsync()
        {
            return await _context.Events.Include(s => s.Sessions).ThenInclude(sp=>sp.SessionParticipants).ThenInclude(p=>p.Participant).ToListAsync();
        }
        public async Task<Event>UpdateEventAsync(int eventId,Event updatedEvent)
        {
            var existingEvent=await _context.Events.FindAsync(eventId);
            if(existingEvent==null)
            {
                return null;
            }
            existingEvent.Tittle=updatedEvent.Tittle;
            existingEvent.Description=updatedEvent.Description;
            existingEvent.Date=updatedEvent.Date;
            existingEvent.Location=updatedEvent.Location;
            await _context.SaveChangesAsync();
            return existingEvent;
        }
        public async Task<bool>DeleteEventAsync(int eventId)
        {
            var existingEvent=await _context.Events.FindAsync(eventId);
            if(existingEvent==null)
            {
                return false;
            }
            _context.Events.Remove(existingEvent);
            await _context.SaveChangesAsync();
            return true;
        }
    }
    

      
}
