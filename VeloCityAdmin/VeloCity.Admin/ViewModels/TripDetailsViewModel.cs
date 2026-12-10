using VeloCity.Admin.Models.Dto;
using VeloCity.Admin.Models.Enums;
using VeloCity.Admin.Services;

namespace VeloCity.Admin.ViewModels;

public sealed class TripDetailsViewModel(
    TripsApiService tripsApiService,
    VehiclesApiService vehiclesApiService,
    UsersApiService usersApiService)
{
    public TripDto? Trip { get; private set; }

    public List<TripPlannedStopTimeDto> PlannedStopTimes
        { get; private set; } = new();

    public List<TripStatusHistoryDto> StatusHistory
        { get; private set; } = new();

    public List<VehicleDto> Vehicles
        { get; private set; } = new();

    public List<UserDto> Drivers
        { get; private set; } = new();

    public int SelectedVehicleId { get; set; }
    public int SelectedDriverId { get; set; }

    public bool IsLoading { get; private set; }

    public bool IsLoadingAssignments
        { get; private set; }

    public bool IsSaving { get; private set; }

    public bool IsEditingAssignment
        { get; private set; }

    public TripStatus? PendingStatus
        { get; private set; }

    public string CancelReason { get; set; }
        = string.Empty;

    public string? ErrorMessage { get; private set; }

    public string? ActionErrorMessage
        { get; private set; }

    public string? SuccessMessage
        { get; private set; }

    public bool IsBusy =>
        IsLoading || IsLoadingAssignments || IsSaving;

    public bool HasOpenForm =>
        IsEditingAssignment || PendingStatus.HasValue;

    private int loadVersion;

    private static DateTime WarsawNow =>
        TimeZoneInfo.ConvertTimeBySystemTimeZoneId(
            DateTime.UtcNow, "Europe/Warsaw");

    public bool CanEditAssignment
    {
        get
        {
            if (Trip is not { } trip ||
                !trip.IsActive ||
                trip.Status != "Scheduled" ||
                !trip.PlannedDepartureTime.HasValue)
            {
                return false;
            }

            var now = WarsawNow;

            return trip.Date >= DateOnly.FromDateTime(now)
                && trip.Date.ToDateTime(TimeOnly.MinValue)
                    .Add(trip.PlannedDepartureTime.Value) > now;
        }
    }

    public bool CanStart =>
        Trip is
        {
            IsActive: true,
            Status: "Scheduled"
        };

    public bool CanComplete =>
        Trip is
        {
            IsActive: true,
            Status: "InProgress"
        };

    public bool CanCancel =>
        Trip?.IsActive == true &&
        (Trip.Status == "Scheduled" ||
         Trip.Status == "InProgress");

    public bool CanSaveAssignment =>
        !IsBusy &&
        IsEditingAssignment &&
        CanEditAssignment &&
        Vehicles.Any(v => v.Id == SelectedVehicleId) &&
        Drivers.Any(d => d.Id == SelectedDriverId) &&
        (SelectedVehicleId != Trip?.VehicleId ||
         SelectedDriverId != Trip?.DriverId);

    public bool CanConfirmStatus =>
        !IsBusy &&
        (PendingStatus switch
        {
            TripStatus.InProgress => CanStart,

            TripStatus.Completed => CanComplete,

            TripStatus.Cancelled =>
                CanCancel &&
                !string.IsNullOrWhiteSpace(CancelReason) &&
                CancelReason.Trim().Length <= 500,

            _ => false
        });

    public async Task LoadAsync(int tripId)
    {
        var version = ++loadVersion;

        IsLoading = true;
        IsSaving = false;
        IsLoadingAssignments = false;

        ErrorMessage = null;
        ActionErrorMessage = null;
        SuccessMessage = null;

        ResetForms();

        Trip = null;
        PlannedStopTimes = new();
        StatusHistory = new();

        try
        {
            var trip = await tripsApiService
                .GetByIdAsync(tripId);

            var stopTimes = await tripsApiService
                .GetPlannedStopTimesAsync(tripId);

            var history = await tripsApiService
                .GetStatusHistoryAsync(tripId);

            if (version != loadVersion)
                return;

            Trip = trip;

            PlannedStopTimes = stopTimes
                .OrderBy(t => t.Sequence)
                .ToList();

            StatusHistory = history
                .OrderBy(h => h.ChangedAt)
                .ThenBy(h => h.Id)
                .ToList();
        }
        catch (Exception ex)
        {
            if (version == loadVersion)
                ErrorMessage = ex.Message;
        }
        finally
        {
            if (version == loadVersion)
                IsLoading = false;
        }
    }

    public async Task OpenAssignmentFormAsync()
    {
        if (IsBusy ||
            HasOpenForm ||
            !CanEditAssignment ||
            Trip is not { } trip)
        {
            return;
        }

        var version = loadVersion;

        IsLoadingAssignments = true;
        ActionErrorMessage = null;
        SuccessMessage = null;

        try
        {
            var vehicles = (await vehiclesApiService
                .GetAllAsync())
                .Where(v => v.IsActive)
                .OrderBy(v => v.SideNumber)
                .ToList();

            var drivers = await usersApiService
                .GetActiveDriversAsync();

            if (version != loadVersion)
                return;

            Vehicles = vehicles;
            Drivers = drivers;

            SelectedVehicleId = Vehicles.Any(
                v => v.Id == trip.VehicleId)
                ? trip.VehicleId
                : 0;

            SelectedDriverId = Drivers.Any(
                d => d.Id == trip.DriverId)
                ? trip.DriverId
                : 0;

            IsEditingAssignment = true;
        }
        catch (Exception ex)
        {
            if (version == loadVersion)
                ActionErrorMessage = ex.Message;
        }
        finally
        {
            if (version == loadVersion)
                IsLoadingAssignments = false;
        }
    }

    public async Task SaveAssignmentAsync()
    {
        if (!CanSaveAssignment)
            return;

        var vehicleId = SelectedVehicleId;
        var driverId = SelectedDriverId;

        await ExecuteActionAsync(
            id => tripsApiService.UpdateAssignmentAsync(
                id, vehicleId, driverId),

            "Przydział pojazdu i kierowcy został zmieniony.");
    }

    public void OpenStatusConfirmation(TripStatus status)
    {
        if (IsBusy || HasOpenForm)
            return;

        var allowed = status switch
        {
            TripStatus.InProgress => CanStart,
            TripStatus.Completed => CanComplete,
            TripStatus.Cancelled => CanCancel,
            _ => false
        };

        if (!allowed)
            return;

        ActionErrorMessage = null;
        SuccessMessage = null;

        CancelReason = string.Empty;
        PendingStatus = status;
    }

    public async Task ConfirmStatusAsync()
    {
        if (!CanConfirmStatus)
            return;

        switch (PendingStatus)
        {
            case TripStatus.InProgress:

                await ExecuteActionAsync(
                    id => tripsApiService.StartAsync(id),
                    "Realizacja kursu została rozpoczęta.");

                break;

            case TripStatus.Completed:

                await ExecuteActionAsync(
                    id => tripsApiService.CompleteAsync(id),
                    "Realizacja kursu została zakończona.");

                break;

            case TripStatus.Cancelled:

                var reason = CancelReason.Trim();

                await ExecuteActionAsync(
                    id => tripsApiService.CancelAsync(
                        id, reason),
                    "Realizacja kursu została anulowana.");

                break;
        }
    }

    private async Task ExecuteActionAsync(
        Func<int, Task> action,
        string successMessage)
    {
        if (IsBusy || Trip is not { } trip)
            return;

        var version = loadVersion;
        var tripId = trip.Id;

        IsSaving = true;
        ActionErrorMessage = null;
        SuccessMessage = null;

        try
        {
            await action(tripId);

            if (version != loadVersion)
                return;

            await LoadAsync(tripId);

            if (loadVersion == version + 1)
                SuccessMessage = successMessage;
        }
        catch (Exception ex)
        {
            if (version == loadVersion)
                ActionErrorMessage = ex.Message;
        }
        finally
        {
            if (version == loadVersion)
                IsSaving = false;
        }
    }

    public void CloseForms()
    {
        if (IsBusy)
            return;

        ResetForms();

        ActionErrorMessage = null;
    }

    private void ResetForms()
    {
        IsEditingAssignment = false;
        PendingStatus = null;
        CancelReason = string.Empty;

        SelectedVehicleId = 0;
        SelectedDriverId = 0;

        Vehicles = new();
        Drivers = new();
    }
}