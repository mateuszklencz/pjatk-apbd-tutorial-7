using Microsoft.AspNetCore.Mvc;
using MiniHelpdesk.Models;
using MiniHelpdesk.Services;

namespace MiniHelpdesk.Controllers;

public class TicketsController : Controller
{
    private readonly ITicketService _ticketService;

    public TicketsController(ITicketService ticketService)
    {
        _ticketService = ticketService;
    }

    public async Task<IActionResult> Index()
    {
        var tickets = await _ticketService.GetAllTicketsAsync();
        return View(tickets);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(string title, string? description, string author, string content)
    {
        if (string.IsNullOrWhiteSpace(title))
            ModelState.AddModelError("Title", "Title cannot be empty");
        
        if (string.IsNullOrWhiteSpace(content))
            ModelState.AddModelError("Content", "First comment content cannot be empty");

        if (!ModelState.IsValid)
        {
            ViewBag.Description = description;
            ViewBag.Author = author;
            return View();
        }

        var ticket = new Ticket { Title = title, Description = description };
        var comment = new TicketComment { Author = author, Content = content };

        await _ticketService.CreateTicketWithCommentAsync(ticket, comment);

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(int id)
    {
        var ticket = await _ticketService.GetTicketByIdAsync(id);
        if (ticket == null) return NotFound();
        return View(ticket);
    }

    [HttpPost]
    public async Task<IActionResult> Close(int id)
    {
        await _ticketService.CloseTicketAsync(id);
        return RedirectToAction(nameof(Details), new { id });
    }
}
