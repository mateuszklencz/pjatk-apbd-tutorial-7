using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniHelpdesk.Data;
using MiniHelpdesk.Models;
using MiniHelpdesk.Repositories;
using MiniHelpdesk.Services;
using Moq;

namespace MiniHelpdesk.Tests;

public class TicketServiceTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly AppDbContext _context;

    public TicketServiceTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;

        _context = new AppDbContext(options);
        _context.Database.EnsureCreated();
    }

    public void Dispose()
    {
        _connection.Close();
        _context.Dispose();
    }

    [Fact]
    public async Task CreateTicketWithCommentAsync_ValidTicket_SavesBoth()
    {
        var repoMock = new Mock<ITicketRepository>();
        var service = new TicketService(repoMock.Object, _context);

        var ticket = new Ticket { Title = "Test Title" };
        var comment = new TicketComment { Content = "Test Comment" };

        await service.CreateTicketWithCommentAsync(ticket, comment);

        repoMock.Verify(r => r.AddTicketAsync(ticket), Times.Once);
        repoMock.Verify(r => r.AddCommentAsync(comment), Times.Once);
        repoMock.Verify(r => r.SaveChangesAsync(), Times.Exactly(2));
    }

    [Fact]
    public async Task CreateTicketWithCommentAsync_EmptyTitle_ThrowsArgumentException()
    {
        var repoMock = new Mock<ITicketRepository>();
        var service = new TicketService(repoMock.Object, _context);

        var ticket = new Ticket { Title = "" };
        var comment = new TicketComment { Content = "Test Comment" };

        var ex = await Assert.ThrowsAsync<ArgumentException>(() => service.CreateTicketWithCommentAsync(ticket, comment));
        Assert.Equal("Title cannot be empty", ex.Message);
    }

    [Fact]
    public async Task CloseTicketAsync_UpdatesStatusToClosed()
    {
        var repoMock = new Mock<ITicketRepository>();
        var service = new TicketService(repoMock.Object, _context);

        var ticket = new Ticket { Id = 1, Title = "Title", Status = "Open" };
        repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(ticket);

        await service.CloseTicketAsync(1);

        Assert.Equal("Closed", ticket.Status);
        repoMock.Verify(r => r.UpdateTicketAsync(ticket), Times.Once);
        repoMock.Verify(r => r.SaveChangesAsync(), Times.Once);
    }
}
