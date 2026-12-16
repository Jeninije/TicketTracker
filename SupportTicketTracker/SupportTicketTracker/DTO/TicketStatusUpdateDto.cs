using System.ComponentModel.DataAnnotations;
using SupportTicketTracker.Models;

namespace SupportTicketTracker.DTO
{
    public class TicketStatusUpdateDto
    {
        [EnumDataType(typeof(TicketStatus))]
        public TicketStatus Status { get; set; }
    }
}
