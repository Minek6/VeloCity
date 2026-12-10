using System.Net.Http.Json;
using VeloCity.Admin.Models.Dto;

namespace VeloCity.Admin.Services;

public sealed class ScheduledTripsApiService(
    AdminApiClientFactory apiClientFactory)
{
    public async Task<List<ServiceCalendarDto>>
        GetServiceCalendarsAsync()
    {
        using var client =
            await apiClientFactory.CreateAsync();

        return await client.GetFromJsonAsync<
            List<ServiceCalendarDto>>(
                "service-calendars")
            ?? throw new InvalidOperationException(
                "API zwróciło pustą odpowiedź kalendarzy.");
    }

    public async Task<int> CreateAsync(
        CreateScheduledTripDto request)
    {
        using var client =
            await apiClientFactory.CreateAsync();

        using var response = await client.PostAsJsonAsync(
            "scheduled-trips",
            request);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content
                .ReadAsStringAsync();

            throw new HttpRequestException(
                $"API error {(int)response.StatusCode}: {error}",
                null,
                response.StatusCode);
        }

        return await response.Content.ReadFromJsonAsync<int>();
    }

    public async Task<List<AdminScheduledTripDto>> GetAllAsync()
    {
        using var client =
            await apiClientFactory.CreateAsync();

        return await client.GetFromJsonAsync<
            List<AdminScheduledTripDto>>(
                "scheduled-trips/admin")
            ?? throw new InvalidOperationException(
                "API zwróciło pustą odpowiedź kursów.");
    }

    public async Task<ScheduledTripDetailsDto> GetByIdAsync(
        int scheduledTripId)
    {
        using var client =
            await apiClientFactory.CreateAsync();

        return await client.GetFromJsonAsync<
            ScheduledTripDetailsDto>(
                $"scheduled-trips/{scheduledTripId}")
            ?? throw new InvalidOperationException(
                "API nie zwróciło szczegółów kursu.");
    }

    public async Task UpdateAsync(
        int scheduledTripId,
        UpdateScheduledTripDto request)
    {
        using var client =
            await apiClientFactory.CreateAsync();

        using var response = await client.PutAsJsonAsync(
            $"scheduled-trips/{scheduledTripId}",
            request);

        if (response.StatusCode ==
            System.Net.HttpStatusCode.Unauthorized)
        {
            throw new UnauthorizedAccessException(
                "Sesja administratora wygasła.");
        }

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content
                .ReadAsStringAsync();

            throw new HttpRequestException(
                $"Błąd aktualizacji kursu: " +
                $"{(int)response.StatusCode}. {error}",
                null,
                response.StatusCode);
        }
    }

    public async Task DeleteAsync(int scheduledTripId)
    {
        using var client =
            await apiClientFactory.CreateAsync();

        using var response = await client.DeleteAsync(
            $"scheduled-trips/{scheduledTripId}");

        if (response.StatusCode ==
            System.Net.HttpStatusCode.Unauthorized)
        {
            throw new UnauthorizedAccessException(
                "Sesja administratora wygasła.");
        }

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content
                .ReadAsStringAsync();

            throw new HttpRequestException(
                $"Błąd usuwania kursu: " +
                $"{(int)response.StatusCode}. {error}",
                null,
                response.StatusCode);
        }
    }

    public async Task<List<ScheduledTripListItemDto>> GetForDateAsync(DateOnly date)
    {
        using var client =
            await apiClientFactory.CreateAsync();

        return await client.GetFromJsonAsync<
            List<ScheduledTripListItemDto>>(
                $"scheduled-trips?date={date:yyyy-MM-dd}")
            ?? throw new InvalidOperationException(
                "API nie zwróciło listy kursów.");
    }
}