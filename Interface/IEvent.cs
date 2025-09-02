using API_Assesment.Models;

namespace API_Assesment.Interface
{
    public interface IEvent
    {
        Task<Event> GetEventByIdAsync(int eventId);
        Task<IEnumerable<Event>> GetAllEventsAsync();
        Task<Event> CreateEventAsync(Event newEvent);
        Task<Event> UpdateEventAsync(int eventId, Event updatedEvent);
        Task<bool> DeleteEventAsync(int eventId);
    }
}
