using Microsoft.EntityFrameworkCore;
using SupportTicketTracker.Data;
using SupportTicketTracker.Models;

namespace SupportTicketTracker.Services
{
    public class TicketService : ITicketService
    {
        private readonly ApplicationDbContext _context;

        public TicketService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Ticket>> GetAllTicketsAsync(TicketStatus? status = null, string? search = null)
        {
            try
            {
                var searchString = !string.IsNullOrWhiteSpace(search) ? search.ToLower().Trim(): null;

                var ticketList = await _context.Tickets.Where(t => (status.HasValue ? t.Status == status.Value : true)
                              && (!string.IsNullOrWhiteSpace(searchString) ? t.Title.ToLower().Contains(searchString) : true))
                              .OrderByDescending(t => t.CreatedDate).AsNoTracking().ToListAsync();

                return ticketList;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<Ticket?> GetTicketByIdAsync(int id)
        {
            try
            {
                return await _context.Tickets.Where(x => x.Id == id).FirstOrDefaultAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<Ticket> CreateTicketAsync(string title, string description, string customerEmail, TicketPriority priority)
        {
            try
            {
                var ticket = new Ticket
                {
                    Title = title,
                    Description = description,
                    CustomerEmail = customerEmail,
                    Priority = priority,
                    Status = TicketStatus.Open,
                    CreatedDate = DateTime.UtcNow
                };

                await _context.Tickets.AddAsync(ticket);
                await _context.SaveChangesAsync();

                return ticket;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<TicketStatusUpdateResult> UpdateStatusAsync(int id, TicketStatus newStatus)
        {
            try
            {
                var ticket = await _context.Tickets.FindAsync(id);

                if (ticket == null)
                {
                    return TicketStatusUpdateResult.NotFound;
                }

                if (ticket.Status == TicketStatus.Closed)
                {
                    return TicketStatusUpdateResult.AlreadyClosed;
                }

                ticket.Status = newStatus;

                await _context.SaveChangesAsync();

                return TicketStatusUpdateResult.Updated;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
