using HelpDesk.Api.Data;
using HelpDesk.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace HelpDesk.Api.Repositories;

public class TicketRepository : ITicketRepository
{
    private readonly AppDbContext _context;

    public TicketRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Ticket>> GetAllTicketsAsync()
    {
        return await _context.Tickets.OrderByDescending(t => t.CreatedDate).ToListAsync();
    }

    public async Task<List<Ticket>> GetTicketsByStatusAsync(string status)
    {
        return await _context.Tickets
            .Where(t => t.Status == status)
            .OrderByDescending(t => t.CreatedDate)
            .ToListAsync();
    }

    public async Task<Ticket?> GetTicketByIdAsync(int id)
    {
        return await _context.Tickets.FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<int> CreateTicketAsync(Ticket ticket)
    {
        _context.Tickets.Add(ticket);
        await _context.SaveChangesAsync();
        return ticket.Id;
    }

    public async Task UpdateTicketAsync(Ticket ticket)
    {
        var existingTicket = await _context.Tickets.FindAsync(ticket.Id);
        if (existingTicket is null)
        {
            throw new KeyNotFoundException($"Ticket with id {ticket.Id} was not found.");
        }

        existingTicket.Title = ticket.Title;
        existingTicket.Description = ticket.Description;
        existingTicket.Status = ticket.Status;
        existingTicket.Priority = ticket.Priority;
        existingTicket.RaisedBy = ticket.RaisedBy;
        existingTicket.CreatedDate = ticket.CreatedDate;

        await _context.SaveChangesAsync();
    }

    public async Task DeleteTicketAsync(int id)
    {
        var ticket = await _context.Tickets.FindAsync(id);
        if (ticket is null)
        {
            throw new KeyNotFoundException($"Ticket with id {id} was not found.");
        }

        _context.Tickets.Remove(ticket);
        await _context.SaveChangesAsync();
    }
}
