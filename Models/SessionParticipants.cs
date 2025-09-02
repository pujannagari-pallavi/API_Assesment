using System.ComponentModel.DataAnnotations.Schema;

namespace API_Assesment.Models
{
    public class SessionParticipants
    {
        [ForeignKey("Session")]
        public int SessionId { get; set; }
        public Session Session { get; set; }
        [ForeignKey("Participant")]
        public int ParticipantId { get; set; }
       
        public Participant Participant { get; set; }
       
    }
}
