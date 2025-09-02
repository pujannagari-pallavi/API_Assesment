using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices;

namespace API_Assesment.Models
{
    public class Event
    {
        [Key]
        public int EventId { get; set; }
        [Required]
        [StringLength(150)]
        public string Tittle { get; set; }
        [Required]
        [StringLength(100)]
        public string Description { get; set; }
        [Required]
        public DateTime Date { get; set; }
        [Required]
        public string Location { get; set; }
        public IEnumerable<Session>? Sessions { get; set; }
    }
}
