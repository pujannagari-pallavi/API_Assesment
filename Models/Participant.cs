using Microsoft.AspNetCore.Mvc;
using System.Collections;
using System.ComponentModel.DataAnnotations;

namespace API_Assesment.Models
{
    public class Participant
    {
        [Key]
        public int ParticipantId { get; set; }
        [Required]
        [StringLength(150)]
        public string Name { get; set; }
        [Required]
        
        public string Email { get; set; }
        [Required]
        [MinLength(10), MaxLength(10)]
        public string Phone { get; set; }



        //Navigation property
        public IEnumerable<SessionParticipants>? SessionParticipants { get; set; }


    }
}
