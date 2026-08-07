using System.Text;
using System.Text.Json;
using HelpDesk.Mvc.Models;

namespace HelpDesk.Mvc.Services;

public class TicketService
{
    private readonly HttpClient _httpClient;
    private readonly JsonSerializerOptions _jsonOptions = new() { PropertyNameCaseInsensitive = true };

    public TicketService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<Ticket>> GetTicketsAsync(string? status = null)
    {
        var endpoint = string.IsNullOrWhiteSpace(status) || status == "All"
            ? "api/Ticket"
            : $"api/Ticket/Status/{status}";

        var response = await _httpClient.GetAsync(endpoint);
        response.EnsureSuccessStatusCode();

        var content = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<List<Ticket>>(content, _jsonOptions) ?? new List<Ticket>();
    }

    public async Task<Ticket?> GetTicketByIdAsync(int id)
    {
        var response = await _httpClient.GetAsync($"api/Ticket/{id}");
        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        var content = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<Ticket>(content, _jsonOptions);
    }

    public async Task<Ticket> CreateTicketAsync(Ticket ticket)
    {
        var json = JsonSerializer.Serialize(ticket);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _httpClient.PostAsync("api/Ticket", content);
        response.EnsureSuccessStatusCode();

        var responseContent = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<Ticket>(responseContent, _jsonOptions) ?? ticket;
    }

    public async Task UpdateTicketAsync(int id, Ticket ticket)
    {
        var json = JsonSerializer.Serialize(ticket);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _httpClient.PutAsync($"api/Ticket/{id}", content);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteTicketAsync(int id)
    {
        var response = await _httpClient.DeleteAsync($"api/Ticket/{id}");
        response.EnsureSuccessStatusCode();
    }
}
