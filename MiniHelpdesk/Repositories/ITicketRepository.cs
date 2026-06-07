using MiniHelpdesk.Models;

namespace MiniHelpdesk.Repositories;

public interface ITicketRepository
{
    Task<List<Ticket>> GetAllAsync();
    Task<Ticket?> GetByIdAsync(int id);
    Task AddTicketAsync(Ticket ticket);
    Task AddCommentAsync(TicketComment comment);
    Task UpdateTicketAsync(Ticket ticket);
    Task SaveChangesAsync();
}
