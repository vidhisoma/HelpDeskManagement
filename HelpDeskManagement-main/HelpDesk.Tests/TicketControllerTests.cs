using HelpDesk.Api.Controllers;
using HelpDesk.Api.Models;
using HelpDesk.Api.Repositories;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace HelpDesk.Tests;

public class TicketControllerTests
{
    private readonly Mock<ITicketRepository> _repository;
    private readonly TicketController _controller;

    public TicketControllerTests()
    {
        _repository = new Mock<ITicketRepository>();
        _controller = new TicketController(_repository.Object);
    }

    [Fact]
    public async Task GetAllTickets_ReturnsOkResult_WhenTicketsExist()
    {
        var tickets = new List<Ticket>
        {
            new() { Id = 1, Title = "Test Ticket", Status = "Open", Priority = "High", RaisedBy = "Rahul" }
        };

        _repository.Setup(r => r.GetAllTicketsAsync()).ReturnsAsync(tickets);

        var result = await _controller.GetAllTickets();

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var model = Assert.IsAssignableFrom<List<Ticket>>(okResult.Value);
        Assert.Single(model);
    }

    [Fact]
    public async Task GetTicketById_ReturnsOkResult_WhenTicketExists()
    {
        var ticket = new Ticket { Id = 3, Title = "Details", Status = "Closed", Priority = "Low", RaisedBy = "UserA" };
        _repository.Setup(r => r.GetTicketByIdAsync(3)).ReturnsAsync(ticket);

        var result = await _controller.GetTicketById(3);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var model = Assert.IsType<Ticket>(okResult.Value);
        Assert.Equal(3, model.Id);
    }

    [Fact]
    public async Task GetTicketById_ReturnsNotFound_WhenTicketDoesNotExist()
    {
        _repository.Setup(r => r.GetTicketByIdAsync(99)).ReturnsAsync((Ticket?)null);

        var result = await _controller.GetTicketById(99);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task CreateTicket_ReturnsOkResult_WhenTicketIsCreatedSuccessfully()
    {
        var ticket = new Ticket { Id = 4, Title = "New Ticket", Description = "Desc", Status = "Open", Priority = "High", RaisedBy = "UserB" };
        _repository.Setup(r => r.CreateTicketAsync(It.IsAny<Ticket>())).ReturnsAsync(ticket.Id);

        var result = await _controller.CreateTicket(ticket);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var model = Assert.IsType<Ticket>(okResult.Value);
        Assert.Equal("New Ticket", model.Title);
    }

    [Fact]
    public async Task CreateTicket_ReturnsBadRequest_WhenTicketIsNull()
    {
        Ticket? ticket = null;

        var result = await _controller.CreateTicket(ticket!);

        Assert.IsType<BadRequestResult>(result.Result);
    }

    [Fact]
    public async Task GetTicketsByStatus_ReturnsOkResult_WhenMatchingTicketsExist()
    {
        var tickets = new List<Ticket>
        {
            new() { Id = 2, Title = "In Progress", Status = "In Progress", Priority = "Medium", RaisedBy = "UserC" }
        };

        _repository.Setup(r => r.GetTicketsByStatusAsync("In Progress")).ReturnsAsync(tickets);

        var result = await _controller.GetTicketsByStatus("In Progress");

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var model = Assert.IsAssignableFrom<List<Ticket>>(okResult.Value);
        Assert.Contains(model, t => t.Status == "In Progress");
    }

    [Fact]
    public async Task UpdateTicket_ReturnsOkResult_WhenUpdateIsSuccessful()
    {
        var ticket = new Ticket { Id = 5, Title = "Updated", Description = "Updated Desc", Status = "Closed", Priority = "Low", RaisedBy = "UserD" };
        _repository.Setup(r => r.UpdateTicketAsync(ticket)).Returns(Task.CompletedTask);

        var result = await _controller.UpdateTicket(5, ticket);

        Assert.IsType<OkResult>(result);
    }

    [Fact]
    public async Task UpdateTicket_ReturnsNotFound_WhenTicketDoesNotExist()
    {
        var ticket = new Ticket { Id = 6, Title = "Mismatch", Status = "Open", Priority = "Medium", RaisedBy = "UserE" };
        _repository.Setup(r => r.UpdateTicketAsync(ticket)).ThrowsAsync(new KeyNotFoundException());

        var result = await _controller.UpdateTicket(6, ticket);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task DeleteTicket_ReturnsOkResult_WhenTicketIsDeletedSuccessfully()
    {
        _repository.Setup(r => r.DeleteTicketAsync(8)).Returns(Task.CompletedTask);

        var result = await _controller.DeleteTicket(8);

        Assert.IsType<OkResult>(result);
    }

    [Fact]
    public async Task DeleteTicket_ReturnsNotFound_WhenTicketDoesNotExist()
    {
        _repository.Setup(r => r.DeleteTicketAsync(9)).ThrowsAsync(new KeyNotFoundException());

        var result = await _controller.DeleteTicket(9);

        Assert.IsType<NotFoundResult>(result);
    }
}
