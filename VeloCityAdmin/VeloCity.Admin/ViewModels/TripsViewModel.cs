using VeloCity.Admin.Models.Dto;
using VeloCity.Admin.Models.Enums;
using VeloCity.Admin.Services;

namespace VeloCity.Admin.ViewModels;

public sealed class TripsViewModel(
    TripsApiService tripsApiService)
{
    public List<TripDto> Trips
        { get; private set; } = new();

    public string SearchTerm { get; set; }
        = string.Empty;

    public DateOnly? SelectedDate { get; set; }

    public TripStatus? SelectedStatus { get; set; }

    public int PageNumber { get; private set; } = 1;

    public int PageSize { get; private set; } = 10;

    public int TotalCount { get; private set; }

    public int TotalPages { get; private set; }

    public bool IsLoading { get; private set; }

    public string? ErrorMessage { get; private set; }

    public bool HasPreviousPage => PageNumber > 1;

    public bool HasNextPage => PageNumber < TotalPages;

    public async Task LoadAsync()
    {
        if (IsLoading)
            return;

        IsLoading = true;
        ErrorMessage = null;

        try
        {
            var result = await tripsApiService.GetAllAsync(
                PageNumber,
                PageSize,
                SearchTerm,
                SelectedDate,
                SelectedStatus);

            Trips = result.Items;
            TotalCount = result.TotalCount;
            TotalPages = result.TotalPages;
            PageNumber = result.PageNumber;
        }
        catch (Exception ex)
        {
            Trips = new();
            TotalCount = 0;
            TotalPages = 0;
            ErrorMessage = ex.Message;
        }
        finally
        {
            IsLoading = false;
        }
    }

    public async Task ApplyFiltersAsync()
    {
        PageNumber = 1;
        await LoadAsync();
    }

    public async Task ClearFiltersAsync()
    {
        SearchTerm = string.Empty;
        SelectedDate = null;
        SelectedStatus = null;
        PageNumber = 1;

        await LoadAsync();
    }

    public async Task PreviousPageAsync()
    {
        if (!HasPreviousPage || IsLoading)
            return;

        PageNumber--;
        await LoadAsync();
    }

    public async Task NextPageAsync()
    {
        if (!HasNextPage || IsLoading)
            return;

        PageNumber++;
        await LoadAsync();
    }
}