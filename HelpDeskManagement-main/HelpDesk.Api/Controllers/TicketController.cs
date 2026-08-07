using HelpDesk.Api.Models;
using HelpDesk.Api.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace HelpDesk.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TicketController : ControllerBase
{
    private readonly ITicketRepository _repository;

    public TicketController(ITicketRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<ActionResult<List<Ticket>>> GetAllTickets()
    {
        var tickets = await _repository.GetAllTicketsAsync();
        return Ok(tickets);
    }

    [HttpGet("Status/{status}")]
    public async Task<ActionResult<List<Ticket>>> GetTicketsByStatus(string status)
    {
        var tickets = await _repository.GetTicketsByStatusAsync(status);
        return Ok(tickets);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Ticket>> GetTicketById(int id)
    {
        var ticket = await _repository.GetTicketByIdAsync(id);
        if (ticket is null)
        {
            return NotFound();
        }

        return Ok(ticket);
    }

    [HttpPost]
    public async Task<ActionResult<Ticket>> CreateTicket([FromBody] Ticket ticket)
    {
        if (ticket is null)
        {
            return BadRequest();
        }

        ticket.CreatedDate = DateTime.UtcNow;
        ticket.Status ??= "Open";
        await _repository.CreateTicketAsync(ticket);
        return Ok(ticket);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateTicket(int id, [FromBody] Ticket ticket)
    {
        if (ticket is null || id != ticket.Id)
        {
            return BadRequest();
        }

        try
        {
            await _repository.UpdateTicketAsync(ticket);
            return Ok();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteTicket(int id)
    {
        try
        {
            await _repository.DeleteTicketAsync(id);
            return Ok();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
}
