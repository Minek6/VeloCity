
using VeloCity.Admin.Models.Dto;
using VeloCity.Admin.Services;
using VeloCity.Admin.Models.Forms;

namespace VeloCity.Admin.ViewModels;

public sealed class RoutesViewModel(
    LinesApiService linesApiService,
    RoutesApiService routesApiService,
    StopsApiService stopsApiService)
{
    public LineDetailsDto? Line { get; private set; }

    public List<RouteDto> Routes { get; private set; } = new();

    public RouteDetailsDto? SelectedRoute { get; private set; }

    public int SelectedDirection { get; private set; } = 0;

    public bool IsLoading { get; private set; }

    public bool IsLoadingRoute { get; private set; }

    public string? ErrorMessage { get; private set; }

    public List<RouteStopDto> EditableStops { get; private set; }
        = new();

    private List<int> OriginalRouteStopIds { get; set; }
        = new();

    public bool IsSavingSequence { get; private set; }

    public bool HasUnsavedSequenceChanges =>
        !EditableStops.Select(s => s.Id)
            .SequenceEqual(OriginalRouteStopIds);


    public List<RouteDto> CurrentRoutes =>
        Routes
            .Where(r => r.Direction == SelectedDirection)
            .OrderBy(r => r.Id)
            .ToList();

    public List<RouteStopDto> CurrentStops =>
        SelectedRoute?.Stops
            .OrderBy(s => s.Sequence)
            .ThenBy(s => s.Id)
            .ToList() ?? new();

    public bool IsChangingStatus { get; private set; }

    public string? SuccessMessage { get; private set; }

    public string StopSearchTerm { get; set; } = string.Empty;

    public List<StopDto> AvailableStops { get; private set; } = new();

    public int? SelectedStopId { get; set; }

    public bool IsSearchingStops { get; private set; }

    public bool IsAddingStop { get; private set; }

    public string? StopErrorMessage { get; private set; }

    public int? PendingDeleteStopId { get; private set; }

    public bool IsRemovingStop { get; private set; }

    private void InitializeEditableStops()
    {
        EditableStops = SelectedRoute?.Stops
            .OrderBy(s => s.Sequence)
            .ThenBy(s => s.Id)
            .ToList() ?? new();

        OriginalRouteStopIds = EditableStops
            .Select(s => s.Id)
            .ToList();
    }

    public RouteFormModel RouteForm
        { get; private set; } = new();

    public bool IsRouteFormVisible
        { get; private set; }

    public int? EditingRouteId
        { get; private set; }

    public bool IsEditingRoute =>
        EditingRouteId.HasValue;

    public bool IsSavingRoute
        { get; private set; }

    public string? RouteFormErrorMessage
        { get; private set; }

    public bool CanOpenRouteForm =>
        Line is not null &&
        !IsRouteFormVisible &&
        !IsLoading &&
        !IsLoadingRoute &&
        !IsSavingRoute &&
        !IsSavingSequence &&
        !IsChangingStatus &&
        !IsAddingStop &&
        !IsRemovingStop &&
        !IsSearchingStops &&
        !PendingDeleteStopId.HasValue &&
        !IsDeletingRoute &&
        !HasUnsavedSequenceChanges;

    public bool CanCreateRoute =>
        CanOpenRouteForm &&
        PendingDeleteRouteId is null;

    public bool CanEditRoute =>
        CanOpenRouteForm &&
        PendingDeleteRouteId is null &&
        SelectedRoute is not null;

    public bool CanChangeRouteDirection =>
        !IsSavingRoute &&
        (!IsEditingRoute ||
            (SelectedRoute is not null &&
            !SelectedRoute.IsActive &&
            SelectedRoute.Stops.Count == 0));

    public int? PendingDeleteRouteId
        { get; private set; }

    public bool IsDeletingRoute
        { get; private set; }

    public bool CanDeleteRoute =>
        CanOpenRouteForm &&
        SelectedRoute?.IsActive == false;



    public async Task LoadAsync(int lineId, int? routeId = null)
    {
        IsLoading = true;
        ErrorMessage = null;
        Line = null;
        SelectedRoute = null;
        PendingDeleteStopId = null;
        PendingDeleteRouteId = null;
        
        Routes = new();
        EditableStops = new();
        OriginalRouteStopIds = new();
        SelectedDirection = 0;

        try
        {
            Line = await linesApiService.GetByIdAsync(lineId);

            Routes = await routesApiService.GetByLineIdAsync(lineId);

            if (Routes.Count > 0)
            {
                var selectedRoute = Routes
                    .FirstOrDefault(r => r.Id == routeId);

                selectedRoute ??= Routes
                    .OrderBy(r => r.Direction)
                    .ThenBy(r => r.Id)
                    .First();

                SelectedDirection = selectedRoute.Direction;

                await SelectRouteAsync(selectedRoute.Id);
            }
        }
        catch (HttpRequestException ex)
        {
            ErrorMessage =
                $"Nie udało się pobrać wariantów. {ex.Message}";
        }
        catch (UnauthorizedAccessException)
        {
            ErrorMessage = "Sesja administratora wygasła.";
        }
        catch (Exception)
        {
            ErrorMessage =
                "Wystąpił błąd podczas pobierania tras.";
        }
        finally
        {
            IsLoading = false;
        }
    }

    public async Task ChangeDirectionAsync(int direction)
    {
        if (HasUnsavedSequenceChanges || IsSavingSequence)
            return;

        if (IsLoading || IsLoadingRoute)
            return;

        if (direction is not (0 or 1))
            return;

        SelectedDirection = direction;
        SelectedRoute = null;
        ErrorMessage = null;
        PendingDeleteStopId = null;

        var firstRoute = CurrentRoutes.FirstOrDefault();

        if (firstRoute is not null)
            await SelectRouteAsync(firstRoute.Id);
    }

    public async Task SelectRouteAsync(int routeId)
    {
        if (HasUnsavedSequenceChanges || IsSavingSequence)
            return;

        if (IsLoadingRoute)
            return;

        var route = Routes.FirstOrDefault(r =>
            r.Id == routeId &&
            r.Direction == SelectedDirection);

        if (route is null)
            return;

        IsLoadingRoute = true;
        ErrorMessage = null;
        SelectedRoute = null;

        try
        {
            SelectedRoute = await routesApiService
                .GetByIdAsync(routeId);

            if (SelectedRoute.Id != routeId ||
                SelectedRoute.LineId != Line?.Id ||
                SelectedRoute.Direction != SelectedDirection)
            {
                SelectedRoute = null;
                ErrorMessage =
                    "API zwróciło wariant niezgodny z wybraną linią.";
            }
            InitializeEditableStops();
        }
        catch (HttpRequestException ex)
        {
            ErrorMessage =
                $"Nie udało się pobrać trasy. {ex.Message}";
        }
        catch (UnauthorizedAccessException)
        {
            ErrorMessage = "Sesja administratora wygasła.";
        }
        catch (Exception)
        {
            ErrorMessage =
                "Wystąpił błąd podczas pobierania przystanków.";
        }
        finally
        {
            IsLoadingRoute = false;
        }
    }

    public async Task ChangeStatusAsync(
        int routeId,
        bool activate)
    {
        if (IsChangingStatus || IsLoading || IsLoadingRoute || HasUnsavedSequenceChanges || IsSavingSequence)
            return;

        var route = Routes.FirstOrDefault(r => r.Id == routeId);

        if (route is null || route.IsActive == activate)
            return;

        IsChangingStatus = true;
        ErrorMessage = null;
        SuccessMessage = null;

        try
        {
            if (activate)
            {
                await routesApiService.ActivateAsync(routeId);
            }
            else
            {
                await routesApiService.DeactivateAsync(routeId);
            }

            // Pobranie aktualnych wariantów z API.
            Routes = await routesApiService.GetByLineIdAsync(
                route.LineId);

            // Odświeżamy szczegóły, jeśli zmieniono
            // status aktualnie wybranego wariantu.
            if (SelectedRoute?.Id == routeId)
            {
                SelectedRoute = await routesApiService
                    .GetByIdAsync(routeId);
            }

            SuccessMessage = activate
                ? "Wariant trasy został aktywowany."
                : "Wariant trasy został dezaktywowany.";
        }
        catch (UnauthorizedAccessException)
        {
            ErrorMessage = "Sesja administratora wygasła.";
        }
        catch (HttpRequestException ex)
        {
            ErrorMessage =
                $"Nie udało się zmienić statusu wariantu. {ex.Message}";
        }
        catch (Exception)
        {
            ErrorMessage =
                "Wystąpił błąd podczas zmiany statusu wariantu.";
        }
        finally
        {
            IsChangingStatus = false;
        }
    }

    public async Task SearchStopsAsync()
    {
        if (IsSearchingStops)
            return;

        IsSearchingStops = true;
        StopErrorMessage = null;
        SelectedStopId = null;
        PendingDeleteStopId = null;
        StopErrorMessage = null;
        AvailableStops = new();

        try
        {
            var result = await stopsApiService.GetAllAsync(
                searchTerm: StopSearchTerm,
                pageNumber: 1,
                pageSize: 20,
                isActive: true);

            AvailableStops = result.Items
                .Where(s => s.IsActive)
                .ToList();
        }
        catch (Exception ex)
        {
            StopErrorMessage =
                $"Nie udało się wyszukać przystanków: {ex.Message}";
        }
        finally
        {
            IsSearchingStops = false;
        }
    }

    public async Task AddStopAsync()
    {
        if (IsAddingStop || IsChangingStatus ||
            IsLoadingRoute || SelectedRoute is null ||
            SelectedStopId is null || HasUnsavedSequenceChanges || IsSavingSequence)
            return;

        if (SelectedRoute.IsActive)
        {
            StopErrorMessage =
                "Najpierw aktywuj wariant trasy.";
            return;
        }

        var routeId = SelectedRoute.Id;
        var stopId = SelectedStopId.Value;

        if (CurrentStops.Any(s => s.StopId == stopId))
        {
            StopErrorMessage =
                "Ten przystanek jest już przypisany do wariantu.";
            return;
        }

        IsAddingStop = true;
        StopErrorMessage = null;
        ErrorMessage = null;
        SuccessMessage = null;
        InitializeEditableStops();

        try
        {
            var nextSequence = CurrentStops.Count == 0
                ? 0
                : CurrentStops.Max(s => s.Sequence) + 1;

            await routesApiService.AddStopAsync(
                routeId,
                stopId,
                nextSequence);

            SelectedRoute = await routesApiService
                .GetByIdAsync(routeId);

            InitializeEditableStops();

            Routes = await routesApiService
                .GetByLineIdAsync(SelectedRoute.LineId);

            SelectedStopId = null;
            AvailableStops = new();
            StopSearchTerm = string.Empty;

            SuccessMessage =
                "Przystanek został dodany do wariantu trasy.";
        }
        catch (HttpRequestException ex)
        {
            StopErrorMessage =
                $"Nie udało się dodać przystanku. {ex.Message}";
        }
        catch (Exception)
        {
            StopErrorMessage =
                "Wystąpił błąd podczas dodawania przystanku.";
        }
        finally
        {
            IsAddingStop = false;
        }
    }

    public void RequestRemoveStop(int routeStopId)
    {
        if (IsRemovingStop || IsLoadingRoute ||
            IsAddingStop || IsChangingStatus || HasUnsavedSequenceChanges || IsSavingSequence)
            return;

        if (SelectedRoute?.IsActive != false)
            return;

        if (!CurrentStops.Any(s => s.Id == routeStopId))
            return;

        PendingDeleteStopId = routeStopId;
        StopErrorMessage = null;
        SuccessMessage = null;
    }

    public void CancelRemoveStop()
    {
        PendingDeleteStopId = null;
    }

    public async Task ConfirmRemoveStopAsync()
    {
        if (IsRemovingStop || IsAddingStop ||
            IsChangingStatus || IsLoadingRoute ||
            SelectedRoute?.IsActive != false ||
            PendingDeleteStopId is null || HasUnsavedSequenceChanges || IsSavingSequence)
            return;

        var routeId = SelectedRoute.Id;
        var routeStopId = PendingDeleteStopId.Value;

        if (!CurrentStops.Any(s => s.Id == routeStopId))
            return;

        IsRemovingStop = true;
        StopErrorMessage = null;
        SuccessMessage = null;

        try
        {
            await routesApiService.RemoveStopAsync(
                routeId,
                routeStopId);

            PendingDeleteStopId = null;

            SelectedRoute = await routesApiService
                .GetByIdAsync(routeId);

            InitializeEditableStops();

            Routes = await routesApiService
                .GetByLineIdAsync(SelectedRoute.LineId);

            SuccessMessage =
                "Przystanek został usunięty z wariantu trasy.";
        }
        catch (HttpRequestException ex)
        {
            StopErrorMessage =
                $"Nie udało się usunąć przystanku. {ex.Message}";
        }
        catch (Exception ex)
        {
            StopErrorMessage =
                $"Wystąpił błąd: {ex.Message}";
        }
        finally
        {
            IsRemovingStop = false;
        }
    }

    public void MoveStopUp(int routeStopId)
    {
        if (!CanEditSequence())
            return;

        var index = EditableStops
            .FindIndex(s => s.Id == routeStopId);

        if (index <= 0)
            return;

        (EditableStops[index - 1], EditableStops[index]) =
            (EditableStops[index], EditableStops[index - 1]);
    }

    public void MoveStopDown(int routeStopId)
    {
        if (!CanEditSequence())
            return;

        var index = EditableStops
            .FindIndex(s => s.Id == routeStopId);

        if (index < 0 || index >= EditableStops.Count - 1)
            return;

        (EditableStops[index], EditableStops[index + 1]) =
            (EditableStops[index + 1], EditableStops[index]);
    }

    private bool CanEditSequence()
    {
        return SelectedRoute?.IsActive == false &&
            !IsSavingSequence &&
            !IsAddingStop &&
            !IsRemovingStop &&
            !IsChangingStatus &&
            !IsLoading &&
            !IsLoadingRoute;
    }

    public void CancelSequenceChanges()
    {
        if (IsSavingSequence)
            return;

        var stopsById = EditableStops
            .ToDictionary(s => s.Id);

        EditableStops = OriginalRouteStopIds
            .Select(id => stopsById[id])
            .ToList();

        StopErrorMessage = null;
    }

    public async Task SaveSequenceAsync()
    {
        if (!CanEditSequence() ||
            !HasUnsavedSequenceChanges ||
            SelectedRoute is null)
            return;

        IsSavingSequence = true;
        StopErrorMessage = null;
        ErrorMessage = null;
        SuccessMessage = null;

        var routeId = SelectedRoute.Id;

        var routeStopIds = EditableStops
            .Select(s => s.Id)
            .ToList();

        try
        {
            await routesApiService.UpdateSequenceAsync(
                routeId,
                routeStopIds);

            // Ponowne pobranie danych z PostgreSQL.
            SelectedRoute = await routesApiService
                .GetByIdAsync(routeId);

            InitializeEditableStops();

            SuccessMessage =
                "Kolejność przystanków została zapisana.";
        }
        catch (HttpRequestException ex)
        {
            if (ex.StatusCode == System.Net.HttpStatusCode.Conflict)
            {
                StopErrorMessage =
                    "Nie można zmienić kolejności przystanków, " +
                    "ponieważ ten wariant jest wykorzystywany " +
                    "w rozkładzie jazdy.";
            }
            else
            {
                StopErrorMessage =
                    $"Nie udało się zapisać kolejności. {ex.Message}";
            }
        }
        catch (Exception ex)
        {
            StopErrorMessage =
                $"Wystąpił błąd podczas zapisu: {ex.Message}";
        }
        finally
        {
            IsSavingSequence = false;
        }
    }

    public void OpenCreateRouteForm()
    {
        if (!CanCreateRoute)
            return;

        EditingRouteId = null;

        RouteForm = new RouteFormModel
        {
            Direction = SelectedDirection
        };

        ErrorMessage = null;
        SuccessMessage = null;
        RouteFormErrorMessage = null;

        IsRouteFormVisible = true;
    }

    public void OpenEditRouteForm()
    {
        if (!CanEditRoute || SelectedRoute is null)
            return;

        EditingRouteId = SelectedRoute.Id;

        RouteForm = new RouteFormModel
        {
            Name = SelectedRoute.Name,
            Direction = SelectedRoute.Direction
        };

        ErrorMessage = null;
        SuccessMessage = null;
        RouteFormErrorMessage = null;

        IsRouteFormVisible = true;
    }

    public void CloseRouteForm()
    {
        if (IsSavingRoute)
            return;

        IsRouteFormVisible = false;

        EditingRouteId = null;

        RouteForm = new();

        RouteFormErrorMessage = null;
    }

    public async Task SaveRouteAsync()
    {
        if (IsSavingRoute ||
            !IsRouteFormVisible ||
            Line is null)
        {
            return;
        }

        var name = RouteForm.Name.Trim();

        if (string.IsNullOrWhiteSpace(name) ||
            name.Length > 150)
        {
            RouteFormErrorMessage =
                "Podaj prawidłową nazwę wariantu.";

            return;
        }

        if (RouteForm.Direction is not (0 or 1))
        {
            RouteFormErrorMessage =
                "Wybierz prawidłowy kierunek.";

            return;
        }

        IsSavingRoute = true;

        RouteFormErrorMessage = null;
        ErrorMessage = null;
        SuccessMessage = null;

        var lineId = Line.Id;
        var editingRouteId = EditingRouteId;

        int routeId;

        try
        {
            if (editingRouteId.HasValue)
            {
                var request = new UpdateRouteDto(
                    name,
                    RouteForm.Direction);

                await routesApiService.UpdateAsync(
                    editingRouteId.Value,
                    request);

                routeId = editingRouteId.Value;
            }
            else
            {
                var request = new CreateRouteDto(
                    lineId,
                    name,
                    RouteForm.Direction);

                routeId = await routesApiService
                    .CreateAsync(request);
            }
        }
        catch (UnauthorizedAccessException)
        {
            RouteFormErrorMessage =
                "Sesja administratora wygasła.";

            IsSavingRoute = false;
            return;
        }
        catch (Exception ex)
        {
            RouteFormErrorMessage =
                $"Nie udało się zapisać wariantu. {ex.Message}";

            IsSavingRoute = false;
            return;
        }

        IsRouteFormVisible = false;
        EditingRouteId = null;
        RouteForm = new();

        try
        {
            await LoadAsync(lineId, routeId);

            SuccessMessage = editingRouteId.HasValue
                ? "Wariant został zaktualizowany."
                : "Wariant został utworzony.";

            if (SelectedRoute?.Id != routeId)
            {
                ErrorMessage =
                    "Wariant został zapisany, ale nie udało się " +
                    "automatycznie wyświetlić jego szczegółów.";
            }
        }
        catch (Exception ex)
        {
            ErrorMessage =
                $"Wariant został zapisany, ale nie udało się " +
                $"odświeżyć danych. {ex.Message}";
        }
        finally
        {
            IsSavingRoute = false;
        }
    }

    public void RequestDeleteRoute()
    {
        if (!CanDeleteRoute ||
            SelectedRoute is null ||
            PendingDeleteRouteId.HasValue)
        {
            return;
        }

        PendingDeleteRouteId = SelectedRoute.Id;

        ErrorMessage = null;
        SuccessMessage = null;
        StopErrorMessage = null;
    }

    public void CancelDeleteRoute()
    {
        if (IsDeletingRoute)
            return;

        PendingDeleteRouteId = null;
    }

    public async Task ConfirmDeleteRouteAsync()
    {
        if (!CanDeleteRoute ||
            PendingDeleteRouteId is null ||
            SelectedRoute is null ||
            Line is null)
        {
            return;
        }

        var routeId = PendingDeleteRouteId.Value;

        if (SelectedRoute.Id != routeId)
        {
            PendingDeleteRouteId = null;
            return;
        }

        var lineId = Line.Id;
        var direction = SelectedDirection;

        IsDeletingRoute = true;

        ErrorMessage = null;
        SuccessMessage = null;

        try
        {
            bool alreadyDeleted = false;

            try
            {
                await routesApiService.DeleteAsync(routeId);
            }
            catch (HttpRequestException ex)
                when (ex.StatusCode ==
                    System.Net.HttpStatusCode.NotFound)
            {
                alreadyDeleted = true;
            }

            // Usunięcie wariantu z lokalnej listy.
            Routes.RemoveAll(r => r.Id == routeId);

            SelectedRoute = null;

            PendingDeleteStopId = null;

            SelectedStopId = null;
            AvailableStops = new();
            StopSearchTerm = string.Empty;
            StopErrorMessage = null;

            InitializeEditableStops();

            // Ponowne pobranie wariantów.
            try
            {
                Routes = await routesApiService
                    .GetByLineIdAsync(lineId);

                // Preferujemy wariant z tego samego kierunku.
                var nextRoute = Routes
                    .Where(r => r.Direction == direction)
                    .OrderBy(r => r.Id)
                    .FirstOrDefault();

                // Jeśli nie ma wariantów w tym kierunku,
                // wybieramy pierwszy dostępny.
                nextRoute ??= Routes
                    .OrderBy(r => r.Direction)
                    .ThenBy(r => r.Id)
                    .FirstOrDefault();

                if (nextRoute is not null)
                {
                    SelectedDirection = nextRoute.Direction;

                    await SelectRouteAsync(nextRoute.Id);
                }
            }
            catch (Exception ex)
            {
                ErrorMessage =
                    $"Wariant został usunięty, ale nie udało się " +
                    $"odświeżyć listy. {ex.Message}";
            }

            SuccessMessage = alreadyDeleted
                ? $"Wariant #{routeId} już nie istnieje."
                : $"Wariant #{routeId} został usunięty.";
        }
        catch (UnauthorizedAccessException)
        {
            ErrorMessage =
                "Sesja administratora wygasła.";
        }
        catch (HttpRequestException ex)
            when (ex.StatusCode ==
                System.Net.HttpStatusCode.Conflict)
        {
            ErrorMessage =
                $"Nie można usunąć wariantu. {ex.Message}";
        }
        catch (Exception ex)
        {
            ErrorMessage =
                $"Nie udało się usunąć wariantu. {ex.Message}";
        }
        finally
        {
            PendingDeleteRouteId = null;

            IsDeletingRoute = false;
        }
    }
}
