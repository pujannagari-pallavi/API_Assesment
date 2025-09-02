using API_Assesment.Data;
using API_Assesment.Interface;
using API_Assesment.Models;
using Microsoft.EntityFrameworkCore;

namespace API_Assesment.Services
{

    public class ParticipantService : IParticipants
    {
        private readonly AppDbContext _context;
        public ParticipantService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<Participant> RegisterParticipantAsync(Participant participant)
        {
            _context.Participants.Add(participant);
            await _context.SaveChangesAsync();

            return participant;
        }

        public async Task<List<Participant>> GetParticipantsBySession(int SessionID)
        {
            return await _context.SessionParticipants.Where(sp => sp.SessionId == SessionID).Select(sp => sp.Participant).ToListAsync();
        }
    }
}
