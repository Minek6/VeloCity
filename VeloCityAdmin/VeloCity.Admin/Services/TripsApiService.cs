using System.Net.Http.Json;
using System.Text.Json;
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

    public async Task<List<TripPlannedStopTimeDto>> GetPlannedStopTimesAsync(int id)
    {
        using var client =
            await apiClientFactory.CreateAsync();

        return await client.GetFromJsonAsync<
            List<TripPlannedStopTimeDto>>(
                $"trips/{id}/planned-stop-times")
            ?? throw new InvalidOperationException(
                "API nie zwróciło godzin realizacji.");
    }

    public async Task<List<TripStatusHistoryDto>> GetStatusHistoryAsync(int id)
    {
        using var client =
            await apiClientFactory.CreateAsync();

        return await client.GetFromJsonAsync<
            List<TripStatusHistoryDto>>(
                $"trips/{id}/status-history")
            ?? throw new InvalidOperationException(
                "API nie zwróciło historii realizacji.");
    }

    public async Task<int> CreateAsync(CreateTripDto request)
    {
        using var client =
            await apiClientFactory.CreateAsync();

        using var response = await client.PostAsJsonAsync(
            "trips",
            request);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content
                .ReadAsStringAsync();

            throw new HttpRequestException(
                $"Błąd tworzenia realizacji " +
                $"({(int)response.StatusCode}): {error}",
                null,
                response.StatusCode);
        }

        var result = await response.Content
            .ReadFromJsonAsync<CreateTripResultDto>();

        return result?.Id
            ?? throw new InvalidOperationException(
                "API nie zwróciło identyfikatora realizacji.");
    }

    public async Task UpdateAssignmentAsync(
        int id,
        int vehicleId,
        int driverId)
    {
        using var client =
            await apiClientFactory.CreateAsync();

        using var response = await client.PutAsJsonAsync(
            $"trips/{id}",
            new
            {
                VehicleId = vehicleId,
                DriverId = driverId
            });

        await EnsureSuccessAsync(response);
    }

    public async Task StartAsync(int id)
    {
        using var client =
            await apiClientFactory.CreateAsync();

        using var response = await client.PostAsync(
            $"trips/{id}/start",
            content: null);

        await EnsureSuccessAsync(response);
    }

    public async Task CompleteAsync(int id)
    {
        using var client =
            await apiClientFactory.CreateAsync();

        using var response = await client.PostAsync(
            $"trips/{id}/complete",
            content: null);

        await EnsureSuccessAsync(response);
    }

    public async Task CancelAsync(int id, string reason)
    {
        using var client =
            await apiClientFactory.CreateAsync();

        using var response = await client.PostAsJsonAsync(
            $"trips/{id}/cancel",
            new
            {
                Reason = reason.Trim()
            });

        await EnsureSuccessAsync(response);
    }

    private static async Task EnsureSuccessAsync(HttpResponseMessage response)
        {
            if (response.IsSuccessStatusCode)
                return;

            var body = await response.Content.ReadAsStringAsync();

            var message =
                $"Błąd API ({(int)response.StatusCode}).";

            try
            {
                using var document = JsonDocument.Parse(body);

                if (document.RootElement.ValueKind ==
                    JsonValueKind.Object &&
                    document.RootElement.TryGetProperty(
                        "detail", out var detail) &&
                    detail.ValueKind == JsonValueKind.String)
                {
                    message = detail.GetString() ?? message;
                }
            }
            catch (JsonException)
            {
                // Odpowiedź nie zawiera poprawnego JSON.
            }

            throw new HttpRequestException(
                message,
                null,
                response.StatusCode);
        }
}