using SupportTicketTracker.Models;

namespace SupportTicketTracker.Services
{
    public interface ITicketService
    {
        Task<List<Ticket>> GetAllTicketsAsync( TicketStatus? status = null, string? search = null);

        Task<Ticket?> GetTicketByIdAsync(int id);

        Task<Ticket> CreateTicketAsync( string title, string description, string customerEmail, TicketPriority priority);

        Task<TicketStatusUpdateResult> UpdateStatusAsync( int id, TicketStatus newStatus);
    }

    public enum TicketStatusUpdateResult
    {
        Updated,
        NotFound,
        AlreadyClosed
    }
}
