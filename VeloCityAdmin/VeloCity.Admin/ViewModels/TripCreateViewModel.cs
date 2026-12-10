using VeloCity.Admin.Models.Dto;
using VeloCity.Admin.Services;

namespace VeloCity.Admin.ViewModels;

public sealed class TripCreateViewModel(
    TripsApiService tripsApiService,
    ScheduledTripsApiService scheduledTripsApiService,
    VehiclesApiService vehiclesApiService,
    UsersApiService usersApiService)
{
    private static DateTime WarsawNow =>
        TimeZoneInfo.ConvertTimeBySystemTimeZoneId(
            DateTime.UtcNow, "Europe/Warsaw");

    public DateOnly Today =>
        DateOnly.FromDateTime(WarsawNow);

    public DateOnly? Date { get; set; } =
        DateOnly.FromDateTime(WarsawNow);

    public int SelectedLineId { get; set; }
    public int SelectedRouteId { get; set; }
    public int SelectedTripId { get; set; }
    public int SelectedVehicleId { get; set; }
    public int SelectedDriverId { get; set; }

    public List<ScheduledTripListItemDto> Courses
        { get; private set; } = new();

    public List<VehicleDto> Vehicles
        { get; private set; } = new();

    public List<UserDto> Drivers
        { get; private set; } = new();

    public bool IsLoading { get; private set; }
    public bool IsSaving { get; private set; }

    public bool IsBusy => IsLoading || IsSaving;

    public string? ErrorMessage { get; private set; }

    public int? CreatedTripId { get; private set; }

    public List<ScheduledTripListItemDto> Lines =>
        Courses
            .DistinctBy(t => t.LineId)
            .OrderBy(t => t.LineName)
            .ToList();

    public List<ScheduledTripListItemDto> Routes =>
        Courses
            .Where(t => t.LineId == SelectedLineId)
            .DistinctBy(t => t.RouteId)
            .OrderBy(t => t.RouteName)
            .ToList();

    public List<ScheduledTripListItemDto> AvailableTrips =>
        Courses
            .Where(t =>
                t.LineId == SelectedLineId &&
                t.RouteId == SelectedRouteId)
            .OrderBy(t => t.DepartureTime)
            .ToList();

    public bool CanSave =>
        !IsBusy &&
        !CreatedTripId.HasValue &&
        Date.HasValue &&
        Date.Value >= Today &&
        AvailableTrips.Any(t => t.Id == SelectedTripId) &&
        Vehicles.Any(v => v.Id == SelectedVehicleId) &&
        Drivers.Any(d => d.Id == SelectedDriverId);

    public async Task InitializeAsync()
    {
        if (IsBusy)
            return;

        IsLoading = true;
        ErrorMessage = null;

        try
        {
            Vehicles = (await vehiclesApiService.GetAllAsync())
                .Where(v => v.IsActive)
                .OrderBy(v => v.SideNumber)
                .ToList();

            Drivers =
                await usersApiService.GetActiveDriversAsync();

            await LoadCoursesCoreAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
        finally
        {
            IsLoading = false;
        }
    }

    public async Task ReloadCoursesAsync()
    {
        if (IsBusy)
            return;

        IsLoading = true;
        ErrorMessage = null;

        try
        {
            await LoadCoursesCoreAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task LoadCoursesCoreAsync()
    {
        SelectedLineId = 0;
        SelectedRouteId = 0;
        SelectedTripId = 0;

        Courses.Clear();

        if (!Date.HasValue)
            return;

        var date = Date.Value;

        if (date < Today ||
            date > DateOnly.MaxValue.AddDays(-2))
        {
            ErrorMessage =
                "Wybierz poprawną datę realizacji.";

            return;
        }

        var courses = await scheduledTripsApiService
            .GetForDateAsync(date);

        // Pobranie kursów, które mają już realizację.
        var assignedTripIds = new HashSet<int>();

        var page = 1;

        while (true)
        {
            var result = await tripsApiService.GetAllAsync(
                pageNumber: page,
                pageSize: 100,
                date: date);

            foreach (var trip in result.Items)
            {
                if (trip.ScheduledTripId is int id)
                    assignedTripIds.Add(id);
            }

            if (!result.HasNextPage)
                break;

            page++;
        }

        var now = WarsawNow;

        Courses = courses
            .Where(t =>
                !assignedTripIds.Contains(t.Id) &&

                date.ToDateTime(TimeOnly.MinValue)
                    .Add(t.DepartureTime) > now)
            .ToList();
    }

    public void OnLineChanged()
    {
        SelectedRouteId = 0;
        SelectedTripId = 0;
    }

    public void OnRouteChanged()
    {
        SelectedTripId = 0;
    }

    public async Task SaveAsync()
    {
        if (!CanSave)
            return;

        IsSaving = true;
        ErrorMessage = null;

        try
        {
            var request = new CreateTripDto(
                SelectedTripId,
                SelectedVehicleId,
                SelectedDriverId,
                Date!.Value);

            CreatedTripId =
                await tripsApiService.CreateAsync(request);
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
        finally
        {
            IsSaving = false;
        }
    }
}