using System.Collections;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace API_Assesment.Models
{
    public class Session
    {
        [Key]
        public int SessionId { get; set; }
        [Required]
        [StringLength(100)]
        public string Tittle { get; set; }
        public String Speaker { get; set; }
        
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        [ForeignKey("Event")]
        public int EventId { get; set; }
        // Navigation property
        public Event Event { get; set; }
        public IEnumerable<SessionParticipants>? SessionParticipants { get; set; }

    }
}
