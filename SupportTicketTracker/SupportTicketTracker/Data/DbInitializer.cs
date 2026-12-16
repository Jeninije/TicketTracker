using SupportTicketTracker.Models;

namespace SupportTicketTracker.Data
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(
            ApplicationDbContext context)
        {
            if (context.Tickets.Any())
            {
                return;
            }

            var tickets = new List<Ticket>
            {
                new Ticket
                {
                    Title = "Login issue",
                    Description = "Unable to login to the application.",
                    CustomerEmail = "john@example.com",
                    Priority = TicketPriority.High,
                    Status = TicketStatus.Open,
                    CreatedDate = DateTime.UtcNow
                },
                new Ticket
                {
                    Title = "Payment failure",
                    Description = "Payment transaction failed.",
                    CustomerEmail = "mary@example.com",
                    Priority = TicketPriority.High,
                    Status = TicketStatus.InProgress,
                    CreatedDate = DateTime.UtcNow
                },
                new Ticket
                {
                    Title = "Profile update issue",
                    Description = "Unable to update profile information.",
                    CustomerEmail = "alex@example.com",
                    Priority = TicketPriority.Medium,
                    Status = TicketStatus.Open,
                    CreatedDate = DateTime.UtcNow
                },
                new Ticket
                {
                    Title = "Application loading slowly",
                    Description = "Dashboard takes too long to load.",
                    CustomerEmail = "sara@example.com",
                    Priority = TicketPriority.Low,
                    Status = TicketStatus.Closed,
                    CreatedDate = DateTime.UtcNow
                },
                new Ticket
                {
                    Title = "Password reset issue",
                    Description = "Password reset email not received.",
                    CustomerEmail = "david@example.com",
                    Priority = TicketPriority.High,
                    Status = TicketStatus.Open,
                    CreatedDate = DateTime.UtcNow
                },
                new Ticket
                {
                    Title = "Incorrect invoice",
                    Description = "Invoice contains incorrect details.",
                    CustomerEmail = "lisa@example.com",
                    Priority = TicketPriority.Medium,
                    Status = TicketStatus.InProgress,
                    CreatedDate = DateTime.UtcNow
                },
                new Ticket
                {
                    Title = "Notification not received",
                    Description = "Email notifications are not working.",
                    CustomerEmail = "mark@example.com",
                    Priority = TicketPriority.Low,
                    Status = TicketStatus.Open,
                    CreatedDate = DateTime.UtcNow
                },
                new Ticket
                {
                    Title = "Account access issue",
                    Description = "Unable to access account settings.",
                    CustomerEmail = "emma@example.com",
                    Priority = TicketPriority.Medium,
                    Status = TicketStatus.Closed,
                    CreatedDate = DateTime.UtcNow
                }
            };

            await context.Tickets.AddRangeAsync(tickets);
            await context.SaveChangesAsync();
        }
    }
}
