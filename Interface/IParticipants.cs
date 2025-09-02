using API_Assesment.Models;

namespace API_Assesment.Interface
{
    public interface IParticipants
    {

        Task<Participant> RegisterParticipantAsync( Participant newPart);
        Task<List<Participant>> GetParticipantsBySession(int SessionID);

    }
}
