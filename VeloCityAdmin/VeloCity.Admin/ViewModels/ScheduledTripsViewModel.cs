using System.Globalization;
using VeloCity.Admin.Models.Dto;
using VeloCity.Admin.Models.Forms;
using VeloCity.Admin.Services;

namespace VeloCity.Admin.ViewModels;

public sealed class ScheduledTripsViewModel(
    LinesApiService linesApiService,
    RoutesApiService routesApiService,
    ScheduledTripsApiService scheduledTripsApiService)
{
    public List<LineDto> Lines { get; private set; } = new();

    public List<RouteDto> Routes { get; private set; } = new();

    public List<ServiceCalendarDto> Calendars
        { get; private set; } = new();

    public ScheduledTripFormModel Form
        { get; private set; } = new();

    public bool IsLoading { get; private set; }

    public bool IsLoadingRoutes { get; private set; }

    public bool IsLoadingStops { get; private set; }

    public bool IsSaving { get; private set; }

    public bool IsFormVisible { get; private set; }

    public string? ErrorMessage { get; private set; }

    public string? SuccessMessage { get; private set; }

    public bool IsBusy =>
        IsLoading ||
        IsLoadingRoutes ||
        IsLoadingStops ||
        IsLoadingTripDetails ||
        IsSaving ||
        IsDeleting;

    public bool CanSave =>
        IsFormVisible &&
        !IsBusy &&
        Form.LineId > 0 &&
        Form.RouteId > 0 &&
        Form.ServiceCalendarId > 0 &&
        Form.StopTimes.Count >= 2;
    
    public List<AdminScheduledTripDto> Trips
        { get; private set; } = new();

    public int TotalTrips => Trips.Count;

    public int CompleteTrips => Trips.Count(t =>
        t.StopsCount >= 2 &&
        t.StopTimesCount == t.StopsCount);

    public int IncompleteTrips => TotalTrips - CompleteTrips;

    public int SelectedLineId { get; private set; }

    public RouteDetailsDto? SelectedRoute
        { get; private set; }

    public int SelectedRouteId => SelectedRoute?.Id ?? 0;

    public List<AdminScheduledTripDto> SelectedRouteTrips =>
        Trips
            .Where(t => t.RouteId == SelectedRouteId)
            .OrderBy(t => t.DepartureTime == null)
            .ThenBy(t => t.DepartureTime)
            .ThenBy(t => t.Id)
            .ToList();

    public bool CanCreateTrip =>
        !IsBusy &&
        !IsFormVisible &&
        SelectedRoute?.IsActive == true &&
        SelectedRoute.Stops.Count >= 2 &&
        Lines.Any(l =>
            l.Id == SelectedLineId &&
            l.IsActive);

    public ScheduledTripDetailsDto? SelectedTrip
        { get; private set; }

    public bool IsLoadingTripDetails
        { get; private set; }

    public int? EditingTripId
        { get; private set; }

    public bool IsEditingTrip =>
        EditingTripId.HasValue;

    public bool CanEditTrip =>
        !IsBusy &&
        !IsFormVisible &&
        SelectedTrip is not null &&
        SelectedRoute is not null &&
        SelectedRoute.Stops.Count >= 2 &&
        SelectedTrip.RouteId == SelectedRoute.Id;

    public int? PendingDeleteTripId
        { get; private set; }

    public bool IsDeleting
        { get; private set; }

    public bool CanDeleteTrip =>
        !IsBusy &&
        !IsFormVisible &&
        SelectedRoute is not null;



    private static string FormatEditableTime(
        TimeSpan? time)
    {
        if (!time.HasValue)
            return string.Empty;

        var hours = (int)time.Value.TotalHours;
        var minutes = time.Value.Minutes;

        return $"{hours:00}:{minutes:00}";
    }


    public async Task LoadAsync()
    {
        if (IsBusy)
            return;

        IsLoading = true;
        ErrorMessage = null;
        PendingDeleteTripId = null;

        try
        {
            Lines = new();

            var pageNumber = 1;

            do
            {
                var result = await linesApiService.GetAllAsync(
                    pageNumber: pageNumber,
                    pageSize: 20);

                Lines.AddRange(result.Items);

                if (pageNumber >= result.TotalPages)
                    break;

                pageNumber++;
            }
            while (true);

            Calendars = await scheduledTripsApiService
                .GetServiceCalendarsAsync();
            
            await RefreshTripsAsync();
        }
        catch (UnauthorizedAccessException)
        {
            ErrorMessage = "Sesja administratora wygasła.";
        }
        catch (Exception ex)
        {
            ErrorMessage =
                $"Nie udało się pobrać danych. {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    public void OpenCreateForm()
    {
        if (!CanCreateTrip || SelectedRoute is null)
            return;

        EditingTripId = null;

        Form = new ScheduledTripFormModel
        {
            LineId = SelectedLineId,

            RouteId = SelectedRoute.Id,

            StopTimes = SelectedRoute.Stops
                .OrderBy(s => s.Sequence)
                .Select(s => new ScheduledStopTimeFormModel
                {
                    RouteStopId = s.Id,
                    StopName = s.StopName,
                    Sequence = s.Sequence
                })
                .ToList()
        };

        ErrorMessage = null;
        SuccessMessage = null;
        SelectedTrip = null;

        IsFormVisible = true;
        PendingDeleteTripId = null;
    }

    public void CloseForm()
    {
        if (IsBusy)
            return;

        IsFormVisible = false;

        EditingTripId = null;

        Form = new();

        ErrorMessage = null;
    }

    public async Task SelectLineAsync(int lineId)
    {
        if (IsBusy || IsFormVisible)
            return;

        SelectedLineId = 0;
        SelectedRoute = null;
        SelectedTrip = null;
        PendingDeleteTripId = null;

        Routes = new();
        Form = new();

        ErrorMessage = null;
        SuccessMessage = null;

        if (!Lines.Any(l => l.Id == lineId))
            return;

        SelectedLineId = lineId;

        IsLoadingRoutes = true;

        try
        {
            var routes = await routesApiService
                .GetByLineIdAsync(lineId);

            Routes = routes
                .OrderBy(r => r.Direction)
                .ThenBy(r => r.Name)
                .ThenBy(r => r.Id)
                .ToList();
        }
        catch (Exception ex)
        {
            ErrorMessage =
                $"Nie udało się pobrać wariantów. {ex.Message}";
        }
        finally
        {
            IsLoadingRoutes = false;
        }
    }

    public async Task SelectRouteAsync(int routeId)
    {
        if (IsBusy || IsFormVisible)
            return;

        SelectedRoute = null;
        Form = new();
        SelectedTrip = null;
        PendingDeleteTripId = null;

        ErrorMessage = null;
        SuccessMessage = null;

        if (!Routes.Any(r =>
            r.Id == routeId &&
            r.LineId == SelectedLineId))
        {
            return;
        }

        IsLoadingStops = true;

        try
        {
            var route = await routesApiService
                .GetByIdAsync(routeId);

            if (route.Id != routeId ||
                route.LineId != SelectedLineId)
            {
                ErrorMessage =
                    "Wariant nie należy do wybranej linii.";

                return;
            }

            SelectedRoute = route;
        }
        catch (Exception ex)
        {
            ErrorMessage =
                $"Nie udało się pobrać wariantu. {ex.Message}";
        }
        finally
        {
            IsLoadingStops = false;
        }
    }

    public async Task SaveAsync()
    {
        if (!CanSave)
            return;

        ErrorMessage = null;
        SuccessMessage = null;

        if (!Calendars.Any(c =>
            c.Id == Form.ServiceCalendarId))
        {
            ErrorMessage = "Wybierz poprawny kalendarz.";
            return;
        }

        if (!TryBuildRequest(out var request) ||
            request is null)
        {
            return;
        }

        IsSaving = true;

        try
        {
            var editingTripId = EditingTripId;

            int scheduledTripId;

            if (editingTripId.HasValue)
            {
                var updateRequest = new UpdateScheduledTripDto(
                    request.ServiceCalendarId,
                    request.StopTimes);

                await scheduledTripsApiService.UpdateAsync(
                    editingTripId.Value,
                    updateRequest);

                scheduledTripId = editingTripId.Value;

                SuccessMessage =
                    $"Kurs został zaktualizowany. " +
                    $"ID: {scheduledTripId}.";
            }
            else
            {
                scheduledTripId =
                    await scheduledTripsApiService
                        .CreateAsync(request);

                SuccessMessage =
                    $"Kurs został dodany. " +
                    $"ID: {scheduledTripId}.";
            }

            IsFormVisible = false;

            EditingTripId = null;

            Form = new();

            SelectedTrip = null;

            await RefreshTripsAsync();

            try
            {
                SelectedTrip = await scheduledTripsApiService
                    .GetByIdAsync(scheduledTripId);
            }
            catch (Exception ex)
            {
                ErrorMessage =
                    $"Kurs został zapisany, ale nie udało się " +
                    $"odświeżyć jego szczegółów. {ex.Message}";
            }
        }
        catch (UnauthorizedAccessException)
        {
            ErrorMessage =
                "Sesja administratora wygasła.";
        }
        catch (Exception ex)
        {
            ErrorMessage =
                $"Nie udało się zapisać kursu. {ex.Message}";
        }
        finally
        {
            IsSaving = false;
        }
    }

    private bool TryBuildRequest(
        out CreateScheduledTripDto? request)
    {
        request = null;

        var stopTimes = new List<CreateScheduledStopTimeDto>();

        TimeSpan? previousDeparture = null;

        foreach (var stop in Form.StopTimes
                     .OrderBy(s => s.Sequence))
        {
            if (!TryParseTime(stop.ArrivalTime, out var arrival))
            {
                ErrorMessage =
                    $"Nieprawidłowy czas przyjazdu: {stop.StopName}.";

                return false;
            }

            if (!TryParseTime(stop.DepartureTime, out var departure))
            {
                ErrorMessage =
                    $"Nieprawidłowy czas odjazdu: {stop.StopName}.";

                return false;
            }

            if (departure < arrival)
            {
                ErrorMessage =
                    $"Odjazd nie może być wcześniejszy od przyjazdu: " +
                    $"{stop.StopName}.";

                return false;
            }

            if (previousDeparture.HasValue &&
                arrival < previousDeparture.Value)
            {
                ErrorMessage =
                    $"Przyjazd nie może być wcześniejszy od " +
                    $"poprzedniego odjazdu: {stop.StopName}.";

                return false;
            }

            stopTimes.Add(
                new CreateScheduledStopTimeDto(
                    stop.RouteStopId,
                    arrival,
                    departure));

            previousDeparture = departure;
        }

        request = new CreateScheduledTripDto(
            Form.RouteId,
            Form.ServiceCalendarId,
            stopTimes);

        return true;
    }

    private static bool TryParseTime(
        string? value,
        out TimeSpan time)
    {
        time = TimeSpan.Zero;

        if (string.IsNullOrWhiteSpace(value))
            return false;

        var parts = value.Trim().Split(':');

        if (parts.Length != 2 ||
            parts[0].Length is < 1 or > 2 ||
            parts[1].Length != 2)
        {
            return false;
        }

        if (!int.TryParse(
                parts[0],
                NumberStyles.None,
                CultureInfo.InvariantCulture,
                out var hours) ||
            !int.TryParse(
                parts[1],
                NumberStyles.None,
                CultureInfo.InvariantCulture,
                out var minutes))
        {
            return false;
        }

        if (hours < 0 || hours >= 48 ||
            minutes < 0 || minutes >= 60)
        {
            return false;
        }

        time = TimeSpan.FromHours(hours)
             + TimeSpan.FromMinutes(minutes);

        return true;
    }

    private async Task RefreshTripsAsync()
    {
        try
        {
            Trips = await scheduledTripsApiService.GetAllAsync();
        }
        catch (UnauthorizedAccessException)
        {
            ErrorMessage = "Sesja administratora wygasła.";
        }
        catch (Exception ex)
        {
            ErrorMessage =
                $"Nie udało się pobrać kursów. {ex.Message}";
        }
    }

    public async Task SelectTripAsync(int scheduledTripId)
    {
        if (IsBusy ||
            IsFormVisible ||
            SelectedRoute is null)
        {
            return;
        }

        if (!SelectedRouteTrips.Any(t =>
            t.Id == scheduledTripId))
        {
            return;
        }

        IsLoadingTripDetails = true;
        PendingDeleteTripId = null;

        SelectedTrip = null;
        ErrorMessage = null;
        SuccessMessage = null;

        try
        {
            var trip = await scheduledTripsApiService
                .GetByIdAsync(scheduledTripId);

            if (trip.Id != scheduledTripId ||
                trip.RouteId != SelectedRoute.Id ||
                trip.LineId != SelectedLineId)
            {
                ErrorMessage =
                    "Kurs nie należy do wybranego wariantu.";

                return;
            }

            SelectedTrip = trip;
        }
        catch (UnauthorizedAccessException)
        {
            ErrorMessage =
                "Sesja administratora wygasła.";
        }
        catch (Exception ex)
        {
            ErrorMessage =
                $"Nie udało się pobrać szczegółów kursu. {ex.Message}";
        }
        finally
        {
            IsLoadingTripDetails = false;
        }
    }

    public void CloseTripDetails()
    {
        if (IsBusy)
            return;

        SelectedTrip = null;
    }

    public void OpenEditForm()
    {
        if (!CanEditTrip ||
            SelectedTrip is null ||
            SelectedRoute is null)
        {
            return;
        }

        var trip = Trips.FirstOrDefault(t =>
            t.Id == SelectedTrip.Id);

        if (trip is null)
        {
            ErrorMessage =
                "Nie znaleziono kursu na liście.";

            return;
        }

        EditingTripId = SelectedTrip.Id;

        Form = new ScheduledTripFormModel
        {
            LineId = SelectedLineId,

            RouteId = SelectedRoute.Id,

            ServiceCalendarId = trip.ServiceCalendarId,

            StopTimes = SelectedRoute.Stops
                .OrderBy(s => s.Sequence)
                .Select(stop =>
                {
                    var existingTime = SelectedTrip.Stops
                        .FirstOrDefault(st =>
                            st.StopId == stop.StopId &&
                            st.Sequence == stop.Sequence);

                    return new ScheduledStopTimeFormModel
                    {
                        RouteStopId = stop.Id,

                        StopName = stop.StopName,

                        Sequence = stop.Sequence,

                        ArrivalTime = FormatEditableTime(
                            existingTime?.ArrivalTime),

                        DepartureTime = FormatEditableTime(
                            existingTime?.DepartureTime)
                    };
                })
                .ToList()
        };

        ErrorMessage = null;
        SuccessMessage = null;

        IsFormVisible = true;
        PendingDeleteTripId = null;
    }

    public void RequestDeleteTrip(int scheduledTripId)
    {
        if (!CanDeleteTrip)
            return;

        if (!SelectedRouteTrips.Any(t =>
            t.Id == scheduledTripId))
        {
            return;
        }

        PendingDeleteTripId = scheduledTripId;

        ErrorMessage = null;
        SuccessMessage = null;
    }

    public void CancelDeleteTrip()
    {
        if (IsDeleting)
            return;

        PendingDeleteTripId = null;
    }

    public async Task ConfirmDeleteTripAsync()
    {
        if (!CanDeleteTrip ||
            PendingDeleteTripId is null)
        {
            return;
        }

        var tripId = PendingDeleteTripId.Value;

        if (!SelectedRouteTrips.Any(t => t.Id == tripId))
        {
            PendingDeleteTripId = null;
            return;
        }

        IsDeleting = true;

        ErrorMessage = null;
        SuccessMessage = null;

        try
        {
            await scheduledTripsApiService
                .DeleteAsync(tripId);

            // Usunięcie kursu z lokalnej listy.
            Trips.RemoveAll(t => t.Id == tripId);

            // Zamknięcie szczegółów usuniętego kursu.
            if (SelectedTrip?.Id == tripId)
            {
                SelectedTrip = null;
            }

            SuccessMessage =
                $"Kurs #{tripId} został usunięty.";

            await RefreshTripsAsync();
        }
        catch (UnauthorizedAccessException)
        {
            ErrorMessage =
                "Sesja administratora wygasła.";
        }
        catch (HttpRequestException ex)
            when (ex.StatusCode ==
                System.Net.HttpStatusCode.NotFound)
        {
            Trips.RemoveAll(t => t.Id == tripId);

            if (SelectedTrip?.Id == tripId)
            {
                SelectedTrip = null;
            }

            await RefreshTripsAsync();

            ErrorMessage =
                "Kurs już nie istnieje.";
        }
        catch (HttpRequestException ex)
            when (ex.StatusCode ==
                System.Net.HttpStatusCode.Conflict)
        {
            ErrorMessage =
                $"Nie można usunąć kursu. {ex.Message}";
        }
        catch (Exception ex)
        {
            ErrorMessage =
                $"Nie udało się usunąć kursu. {ex.Message}";
        }
        finally
        {
            PendingDeleteTripId = null;
            IsDeleting = false;
        }
    }
}