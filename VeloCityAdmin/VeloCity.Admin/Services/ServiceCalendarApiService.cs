using System.Net.Http.Json;
using VeloCity.Admin.Models.Dto;

namespace VeloCity.Admin.Services;

public sealed class ServiceCalendarsApiService(
    AdminApiClientFactory apiClientFactory)
{
    public async Task<List<ServiceCalendarDto>> GetAllAsync()
    {
        using var client =
            await apiClientFactory.CreateAsync();

        return await client.GetFromJsonAsync<
            List<ServiceCalendarDto>>("service-calendars")
            ?? throw new InvalidOperationException(
                "API zwróciło pustą odpowiedź kalendarzy.");
    }

    public async Task<int> CreateAsync(
        CreateServiceCalendarDto request)
    {
        using var client =
            await apiClientFactory.CreateAsync();

        using var response = await client.PostAsJsonAsync(
            "service-calendars",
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
                $"API error {(int)response.StatusCode}: {error}",
                null,
                response.StatusCode);
        }

        return await response.Content.ReadFromJsonAsync<int>();
    }

    public async Task UpdateAsync(
        int calendarId,
        CreateServiceCalendarDto request)
    {
        using var client =
            await apiClientFactory.CreateAsync();

        using var response = await client.PutAsJsonAsync(
            $"service-calendars/{calendarId}",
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
                $"API error {(int)response.StatusCode}: {error}",
                null,
                response.StatusCode);
        }
    }

    public async Task DeleteAsync(int calendarId)
    {
        using var client =
            await apiClientFactory.CreateAsync();

        using var response = await client.DeleteAsync(
            $"service-calendars/{calendarId}");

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
                $"API error {(int)response.StatusCode}: {error}",
                null,
                response.StatusCode);
        }
    }

    public async Task<List<ServiceCalendarExceptionDto>>
        GetExceptionsAsync(int calendarId)
    {
        using var client =
            await apiClientFactory.CreateAsync();

        using var response = await client.GetAsync(
            $"service-calendars/{calendarId}/exceptions");

        await EnsureExceptionResponseAsync(response);

        return await response.Content.ReadFromJsonAsync<
            List<ServiceCalendarExceptionDto>>()
            ?? throw new InvalidOperationException(
                "API zwróciło pustą odpowiedź.");
    }

    public async Task<int> CreateExceptionAsync(
        int calendarId,
        CreateServiceCalendarExceptionDto request)
    {
        using var client =
            await apiClientFactory.CreateAsync();

        using var response = await client.PostAsJsonAsync(
            $"service-calendars/{calendarId}/exceptions",
            request);

        await EnsureExceptionResponseAsync(response);

        return await response.Content.ReadFromJsonAsync<int>();
    }

    public async Task DeleteExceptionAsync(
        int calendarId,
        int exceptionId)
    {
        using var client =
            await apiClientFactory.CreateAsync();

        using var response = await client.DeleteAsync(
            $"service-calendars/{calendarId}/exceptions/{exceptionId}");

        await EnsureExceptionResponseAsync(response);
    }

    private static async Task EnsureExceptionResponseAsync(
        HttpResponseMessage response)
    {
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
                $"API error {(int)response.StatusCode}: {error}",
                null,
                response.StatusCode);
        }
    }
}