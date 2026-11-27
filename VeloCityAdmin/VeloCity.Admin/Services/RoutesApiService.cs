using System.Net.Http.Json;
using VeloCity.Admin.Models.Dto;

namespace VeloCity.Admin.Services;

public sealed class RoutesApiService(
    AdminApiClientFactory apiClientFactory)
{
    public async Task<List<RouteDto>> GetByLineIdAsync(
        int lineId)
    {
        using var client = await apiClientFactory.CreateAsync();

        return await client.GetFromJsonAsync<List<RouteDto>>(
            $"Lines/{lineId}/routes")
            ?? throw new InvalidOperationException(
                "API zwróciło pustą odpowiedź wariantów.");
    }

    public async Task<RouteDetailsDto> GetByIdAsync(
        int routeId)
    {
        using var client = await apiClientFactory.CreateAsync();

        return await client.GetFromJsonAsync<RouteDetailsDto>(
            $"Routes/{routeId}")
            ?? throw new InvalidOperationException(
                "API nie zwróciło szczegółów wariantu.");
    }

    public async Task ActivateAsync(int routeId)
    {
        using var client = await apiClientFactory.CreateAsync();

        using var response = await client.PutAsync(
            $"Routes/{routeId}/activate",
            content: null);

        response.EnsureSuccessStatusCode();
    }

    public async Task DeactivateAsync(int routeId)
    {
        using var client = await apiClientFactory.CreateAsync();

        using var response = await client.PutAsync(
            $"Routes/{routeId}/deactivate",
            content: null);

        response.EnsureSuccessStatusCode();
    }

    public async Task<int> AddStopAsync(
        int routeId,
        int stopId,
        int sequence)
    {
        using var client = await apiClientFactory.CreateAsync();

        using var response = await client.PostAsJsonAsync(
            $"Routes/{routeId}/stops",
            new
            {
                StopId = stopId,
                Sequence = sequence
            });

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();

            throw new HttpRequestException(
                $"API error {(int)response.StatusCode}: {error}",
                null,
                response.StatusCode);
        }

        return await response.Content.ReadFromJsonAsync<int>();
    }

    public async Task RemoveStopAsync(
        int routeId,
        int routeStopId)
    {
        using var client = await apiClientFactory.CreateAsync();

        using var response = await client.DeleteAsync(
            $"Routes/{routeId}/stops/{routeStopId}");

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();

            throw new HttpRequestException(
                $"API error {(int)response.StatusCode}: {error}",
                null,
                response.StatusCode);
        }
    }

    public async Task UpdateSequenceAsync(
        int routeId,
        List<int> routeStopIds)
    {
        using var client = await apiClientFactory.CreateAsync();

        using var response = await client.PutAsJsonAsync(
            $"Routes/{routeId}/stops/sequence",
            new
            {
                RouteStopIds = routeStopIds
            });

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();

            throw new HttpRequestException(
                $"API error {(int)response.StatusCode}: {error}",
                null,
                response.StatusCode);
        }
    }

    public async Task<int> CreateAsync(CreateRouteDto request)
    {
        using var client =
            await apiClientFactory.CreateAsync();

        using var response = await client.PostAsJsonAsync(
            "Routes",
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

    public async Task UpdateAsync(
        int routeId,
        UpdateRouteDto request)
    {
        using var client =
            await apiClientFactory.CreateAsync();

        using var response = await client.PutAsJsonAsync(
            $"Routes/{routeId}",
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
    }
    
    public async Task DeleteAsync(int routeId)
    {
        using var client =
            await apiClientFactory.CreateAsync();

        using var response = await client.DeleteAsync(
            $"Routes/{routeId}");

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

    public async Task<RouteGeometryStatusDto>
        GetGeometryStatusAsync(int routeId)
    {
        using var client =
            await apiClientFactory.CreateAsync();

        return await client
            .GetFromJsonAsync<RouteGeometryStatusDto>(
                $"Routes/{routeId}/geometry/status")

            ?? throw new InvalidOperationException(
                "API nie zwróciło statusu geometrii.");
    }

    public async Task<RouteGeometryDto>
        PreviewGeometryAsync(int routeId)
    {
        using var client =
            await apiClientFactory.CreateAsync();

        return await client
            .GetFromJsonAsync<RouteGeometryDto>(
                $"Routes/{routeId}/geometry/preview")

            ?? throw new InvalidOperationException(
                "API nie zwróciło geometrii.");
    }

    public async Task<RouteGeometryDto>
        GenerateGeometryAsync(int routeId)
    {
        using var client =
            await apiClientFactory.CreateAsync();

        using var response = await client.PostAsync(
            $"Routes/{routeId}/geometry/generate",
            content: null);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content
                .ReadAsStringAsync();

            throw new HttpRequestException(
                $"API error {(int)response.StatusCode}: {error}",
                null,
                response.StatusCode);
        }

        return await response.Content
            .ReadFromJsonAsync<RouteGeometryDto>()

            ?? throw new InvalidOperationException(
                "API nie zwróciło geometrii.");
    }
}
