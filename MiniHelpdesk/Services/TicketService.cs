using MiniHelpdesk.Data;
using MiniHelpdesk.Models;
using MiniHelpdesk.Repositories;

namespace MiniHelpdesk.Services;

public class TicketService : ITicketService
{
    private readonly ITicketRepository _repository;
    private readonly AppDbContext _context;

    public TicketService(ITicketRepository repository, AppDbContext context)
    {
        _repository = repository;
        _context = context;
    }

    public async Task<List<Ticket>> GetAllTicketsAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<Ticket?> GetTicketByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task CreateTicketWithCommentAsync(Ticket ticket, TicketComment comment)
    {
        if (string.IsNullOrWhiteSpace(ticket.Title))
            throw new ArgumentException("Title cannot be empty");

        if (string.IsNullOrWhiteSpace(comment.Content))
            throw new ArgumentException("First comment content cannot be empty");

        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            await _repository.AddTicketAsync(ticket);
            await _repository.SaveChangesAsync();

            comment.TicketId = ticket.Id;
            await _repository.AddCommentAsync(comment);
            await _repository.SaveChangesAsync();

            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task CloseTicketAsync(int id)
    {
        var ticket = await _repository.GetByIdAsync(id);
        if (ticket != null)
        {
            ticket.Status = "Closed";
            await _repository.UpdateTicketAsync(ticket);
            await _repository.SaveChangesAsync();
        }
    }
}
