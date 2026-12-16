using System.ComponentModel.DataAnnotations;
using SupportTicketTracker.Models;

namespace SupportTicketTracker.DTO
{
    public class TicketCreateDto
    {
        [Required]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(1000)]
        public string Description { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string CustomerEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select a priority.")]
        [EnumDataType(typeof(TicketPriority))]
        public TicketPriority? Priority { get; set; }
    }
}
