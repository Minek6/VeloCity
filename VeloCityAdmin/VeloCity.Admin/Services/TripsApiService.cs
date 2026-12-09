using System.Net.Http.Json;
using VeloCity.Admin.Models;
using VeloCity.Admin.Models.Dto;
using VeloCity.Admin.Models.Enums;

namespace VeloCity.Admin.Services;

public sealed class TripsApiService(
    AdminApiClientFactory apiClientFactory)
{
    public async Task<PaginatedResponse<TripDto>> GetAllAsync(
        int pageNumber = 1,
        int pageSize = 10,
        string? searchTerm = null,
        DateOnly? date = null,
        TripStatus? status = null)
    {
        using var client =
            await apiClientFactory.CreateAsync();

        var parameters = new List<string>
        {
            $"PageNumber={pageNumber}",
            $"PageSize={pageSize}"
        };

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            parameters.Add(
                $"SearchTerm={Uri.EscapeDataString(searchTerm.Trim())}");
        }

        if (date.HasValue)
        {
            parameters.Add(
                $"Date={date.Value:yyyy-MM-dd}");
        }

        if (status.HasValue)
        {
            parameters.Add(
                $"Status={(int)status.Value}");
        }

        var url = $"trips?{string.Join("&", parameters)}";

        return await client.GetFromJsonAsync<
            PaginatedResponse<TripDto>>(url)
            ?? throw new InvalidOperationException(
                "API nie zwróciło realizacji kursów.");
    }

    public async Task<TripDto> GetByIdAsync(int id)
    {
        using var client =
            await apiClientFactory.CreateAsync();

        return await client.GetFromJsonAsync<TripDto>(
            $"trips/{id}")
            ?? throw new InvalidOperationException(
                "Nie znaleziono realizacji kursu.");
    }
}