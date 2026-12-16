using Microsoft.AspNetCore.Mvc;
using SupportTicketTracker.DTO;
using SupportTicketTracker.Models;
using SupportTicketTracker.Services;

namespace SupportTicketTracker.Controllers.Api
{
    [ApiController]
    [Route("api/tickets")]
    public class TicketsApiController : ControllerBase
    {
        private readonly ITicketService _ticketService;

        public TicketsApiController(ITicketService ticketService)
        {
            _ticketService = ticketService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] TicketStatus? status,
            [FromQuery] string? search)
        {
            var tickets = await _ticketService.GetAllTicketsAsync(
                status, search);

            return Ok(tickets.Select(MapToDto));
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var ticket = await _ticketService.GetTicketByIdAsync(id);

            if (ticket == null)
                return NotFound(new { message = "Ticket not found." });

            return Ok(MapToDto(ticket));
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] TicketCreateDto model)
        {
            if (!Enum.IsDefined(typeof(TicketPriority), model.Priority.Value))
                return BadRequest(new { message = "Invalid priority." });

            var ticket = await _ticketService.CreateTicketAsync(
                model.Title,
                model.Description,
                model.CustomerEmail,
                model.Priority.Value);

            return CreatedAtAction(
                nameof(GetById),
                new { id = ticket.Id },
                MapToDto(ticket));
        }

        [HttpPatch("{id:int}/status")]
        public async Task<IActionResult> UpdateStatus(
            int id,
            [FromBody] TicketStatusUpdateDto model)
        {
            if (!Enum.IsDefined(typeof(TicketStatus), model.Status))
                return BadRequest(new { message = "Invalid status." });

            var result = await _ticketService.UpdateStatusAsync(
                id, model.Status);

            if (result == TicketStatusUpdateResult.NotFound)
                return NotFound(new { message = "Ticket not found." });

            if (result == TicketStatusUpdateResult.AlreadyClosed)
                return Conflict(new
                {
                    message = "Closed tickets cannot be updated."
                });

            return Ok(new
            {
                message = "Ticket status updated successfully."
            });
        }

        private static TicketResponseDto MapToDto(Ticket ticket)
        {
            return new TicketResponseDto
            {
                Id = ticket.Id,
                Title = ticket.Title,
                Description = ticket.Description,
                CustomerEmail = ticket.CustomerEmail,
                Priority = ticket.Priority.ToString(),
                Status = ticket.Status.ToString(),
                CreatedDate = ticket.CreatedDate
            };
        }
    }
}
