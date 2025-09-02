using API_Assesment.Data;
using API_Assesment.Interface;
using API_Assesment.Models;
using Microsoft.EntityFrameworkCore;

namespace API_Assesment.Services
{
    public class SessionService : ISessions
    {
        private readonly AppDbContext _context;
        public SessionService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<Session> CreateSessionAsync(Session newSession)
        {
            _context.Sessions.Add(newSession);
            await _context.SaveChangesAsync();
            return newSession;
        }
        public async Task<List<Session>> GetSessionForEvnet(int eventId)
        {
            return await _context.Sessions
                .Where(s =>  s.EventId == eventId)
                .ToListAsync();
        }

    }

}
