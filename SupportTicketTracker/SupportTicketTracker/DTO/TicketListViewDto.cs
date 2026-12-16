using SupportTicketTracker.Models;

namespace SupportTicketTracker.DTO
{
    public class TicketListViewDto
    {
        public List<Ticket> Tickets { get; set; } = new();

        public string? Search { get; set; }

        public TicketStatus? Status { get; set; }
    }
}
