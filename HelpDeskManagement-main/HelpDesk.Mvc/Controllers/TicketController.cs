using HelpDesk.Mvc.Models;
using HelpDesk.Mvc.Services;
using Microsoft.AspNetCore.Mvc;

namespace HelpDesk.Mvc.Controllers;

public class TicketController : Controller
{
    private readonly TicketService _ticketService;

    public TicketController(TicketService ticketService)
    {
        _ticketService = ticketService;
    }

    public async Task<IActionResult> Index(string? status = null)
    {
        var tickets = await _ticketService.GetTicketsAsync(status);
        var viewModel = tickets ?? new List<Ticket>();

        ViewBag.SelectedStatus = string.IsNullOrWhiteSpace(status) ? "All" : status;
        ViewBag.StatusOptions = new[] { "All", "Open", "In Progress", "Closed" };
        ViewBag.TotalTickets = viewModel.Count;
        ViewBag.OpenTickets = viewModel.Count(t => t.Status == "Open");
        ViewBag.ClosedTickets = viewModel.Count(t => t.Status == "Closed");

        return View(viewModel);
    }

    public IActionResult Create()
    {
        var ticket = new Ticket { Status = "Open", Priority = "Low" };
        return View(ticket);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Ticket ticket)
    {
        if (!ModelState.IsValid)
        {
            return View(ticket);
        }

        ticket.Status = "Open";
        await _ticketService.CreateTicketAsync(ticket);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var ticket = await _ticketService.GetTicketByIdAsync(id);
        if (ticket is null)
        {
            return NotFound();
        }

        return View(ticket);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Ticket ticket)
    {
        if (!ModelState.IsValid)
        {
            return View(ticket);
        }

        await _ticketService.UpdateTicketAsync(id, ticket);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var ticket = await _ticketService.GetTicketByIdAsync(id);
        if (ticket is null)
        {
            return NotFound();
        }

        return View(ticket);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _ticketService.DeleteTicketAsync(id);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(int id)
    {
        var ticket = await _ticketService.GetTicketByIdAsync(id);
        if (ticket is null)
        {
            return NotFound();
        }

        return View(ticket);
    }
}
