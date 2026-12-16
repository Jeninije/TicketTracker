using Microsoft.AspNetCore.Mvc;
using SupportTicketTracker.DTO;
using SupportTicketTracker.Models;
using SupportTicketTracker.Services;

namespace ticket_tracker.Controllers
{

    public class TicketsController : Controller
    {
        private readonly ITicketService _ticketService;

        public TicketsController(ITicketService ticketService)
        {
            _ticketService = ticketService;
        }

        //Tickets
        public async Task<IActionResult> Index(
            TicketStatus? status,
            string? search)
        {
            var tickets = await _ticketService.GetAllTicketsAsync(
                status, search);

            var model = new TicketListViewDto
            {
                Tickets = tickets,
                Search = search,
                Status = status
            };

            return View(model);
        }

        //Tickets/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        //Tickets/Details
        public async Task<IActionResult> Details(int id)
        {
            var ticket = await _ticketService.GetTicketByIdAsync(id);

            if (ticket == null)
                return NotFound();

            var model = new TicketDetailsViewDto
            {
                Id = ticket.Id,
                Title = ticket.Title,
                Description = ticket.Description,
                CustomerEmail = ticket.CustomerEmail,
                Priority = ticket.Priority.ToString(),
                Status = ticket.Status.ToString(),
                CreatedDate = ticket.CreatedDate
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TicketCreateDto model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (!model.Priority.HasValue ||
                !Enum.IsDefined(typeof(TicketPriority), model.Priority.Value))
            {
                ModelState.AddModelError(
                    nameof(model.Priority),
                    "Please select a valid priority.");

                return View(model);
            }

            await _ticketService.CreateTicketAsync(
                model.Title,
                model.Description,
                model.CustomerEmail,
                model.Priority.Value
            );

            TempData["SuccessMessage"] = "Ticket created successfully!";

            return RedirectToAction(nameof(Index));
        }
    }

}
