using MiniHelpdesk.Models;

namespace MiniHelpdesk.Services;

public interface ITicketService
{
    Task<List<Ticket>> GetAllTicketsAsync();
    Task<Ticket?> GetTicketByIdAsync(int id);
    Task CreateTicketWithCommentAsync(Ticket ticket, TicketComment comment);
    Task CloseTicketAsync(int id);
}
