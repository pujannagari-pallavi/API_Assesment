using API_Assesment.Models;

namespace API_Assesment.Interface
{
    public interface ISessions
    {
        Task<Session> CreateSessionAsync(Session newSession);
        Task<List<Session>> GetSessionForEvnet(int eventId);


    }
}
