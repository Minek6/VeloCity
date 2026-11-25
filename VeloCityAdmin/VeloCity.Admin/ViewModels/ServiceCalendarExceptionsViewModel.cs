using System.Net;
using VeloCity.Admin.Models.Dto;
using VeloCity.Admin.Models.Forms;
using VeloCity.Admin.Services;

namespace VeloCity.Admin.ViewModels;

public sealed class ServiceCalendarExceptionsViewModel(
    ServiceCalendarsApiService calendarsApiService)
{
    public int CalendarId { get; private set; }

    public ServiceCalendarDto? Calendar
        { get; private set; }

    public List<ServiceCalendarExceptionDto> Exceptions
        { get; private set; } = new();

    public ServiceCalendarExceptionFormModel Form
        { get; private set; } = new();

    public bool IsLoading { get; private set; }

    public bool IsSaving { get; private set; }

    public bool IsDeleting { get; private set; }

    public bool IsFormVisible { get; private set; }

    public int? PendingDeleteExceptionId
        { get; private set; }

    public string? ErrorMessage { get; private set; }

    public string? SuccessMessage { get; private set; }

    public bool IsBusy =>
        IsLoading || IsSaving || IsDeleting;

    public bool CanCreate =>
        Calendar is not null &&
        !IsBusy &&
        !IsFormVisible &&
        PendingDeleteExceptionId is null;

    public bool CanDelete =>
        Calendar is not null &&
        !IsBusy &&
        !IsFormVisible;

    public ServiceCalendarExceptionDto? PendingDeleteException =>
        Exceptions.FirstOrDefault(e =>
            e.Id == PendingDeleteExceptionId);



    public async Task LoadAsync(int calendarId)
    {
        if (IsBusy)
            return;

        CalendarId = calendarId;
        Calendar = null;
        Exceptions = new();

        IsLoading = true;
        IsFormVisible = false;

        PendingDeleteExceptionId = null;

        ErrorMessage = null;
        SuccessMessage = null;

        Form = new();

        try
        {
            var calendars =
                await calendarsApiService.GetAllAsync();

            Calendar = calendars.FirstOrDefault(
                c => c.Id == calendarId);

            if (Calendar is null)
            {
                ErrorMessage = "Nie znaleziono kalendarza.";
                return;
            }

            await RefreshExceptionsAsync();
        }
        catch (UnauthorizedAccessException)
        {
            ErrorMessage =
                "Sesja administratora wygasła.";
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

    private async Task RefreshExceptionsAsync()
    {
        Exceptions = await calendarsApiService
            .GetExceptionsAsync(CalendarId);
    }

    public void OpenCreateForm()
    {
        if (!CanCreate)
            return;

        Form = new();

        ErrorMessage = null;
        SuccessMessage = null;

        IsFormVisible = true;
    }

    public void CloseForm()
    {
        if (IsBusy)
            return;

        IsFormVisible = false;
        Form = new();

        ErrorMessage = null;
    }

    public async Task SaveAsync()
    {
        if (IsBusy || !IsFormVisible || Calendar is null)
            return;

        ErrorMessage = null;
        SuccessMessage = null;

        if (Form.Date == default)
        {
            ErrorMessage = "Podaj poprawną datę.";
            return;
        }

        if (Exceptions.Any(e => e.Date == Form.Date))
        {
            ErrorMessage =
                "Dla tej daty istnieje już wyjątek.";
            return;
        }

        IsSaving = true;

        try
        {
            var request =
                new CreateServiceCalendarExceptionDto(
                    Form.Date,
                    Form.IsAdded);

            var exceptionId = await calendarsApiService
                .CreateExceptionAsync(CalendarId, request);

            Exceptions.Add(
                new ServiceCalendarExceptionDto(
                    exceptionId,
                    CalendarId,
                    request.Date,
                    request.IsAdded));

            Exceptions = Exceptions
                .OrderBy(e => e.Date)
                .ToList();

            IsFormVisible = false;
            Form = new();

            SuccessMessage =
                "Wyjątek został dodany.";

            try
            {
                await RefreshExceptionsAsync();
            }
            catch (Exception ex)
            {
                ErrorMessage =
                    "Wyjątek został zapisany, ale nie udało się " +
                    $"odświeżyć listy. {ex.Message}";
            }
        }
        catch (UnauthorizedAccessException)
        {
            ErrorMessage =
                "Sesja administratora wygasła.";
        }
        catch (HttpRequestException ex)
            when (ex.StatusCode == HttpStatusCode.Conflict)
        {
            ErrorMessage =
                $"Nie można dodać wyjątku. {ex.Message}";
        }
        catch (Exception ex)
        {
            ErrorMessage =
                $"Nie udało się dodać wyjątku. {ex.Message}";
        }
        finally
        {
            IsSaving = false;
        }
    }

    public void RequestDeleteException(int exceptionId)
    {
        if (!CanDelete ||
            PendingDeleteExceptionId.HasValue)
        {
            return;
        }

        if (!Exceptions.Any(e => e.Id == exceptionId))
            return;

        PendingDeleteExceptionId = exceptionId;

        ErrorMessage = null;
        SuccessMessage = null;
    }

    public void CancelDeleteException()
    {
        if (IsDeleting)
            return;

        PendingDeleteExceptionId = null;
    }

    public async Task ConfirmDeleteExceptionAsync()
    {
        if (!CanDelete ||
            PendingDeleteExceptionId is null)
        {
            return;
        }

        var exceptionId =
            PendingDeleteExceptionId.Value;

        IsDeleting = true;

        ErrorMessage = null;
        SuccessMessage = null;

        try
        {
            var alreadyDeleted = false;

            try
            {
                await calendarsApiService.DeleteExceptionAsync(
                    CalendarId,
                    exceptionId);
            }
            catch (HttpRequestException ex)
                when (ex.StatusCode == HttpStatusCode.NotFound)
            {
                alreadyDeleted = true;
            }

            Exceptions.RemoveAll(e =>
                e.Id == exceptionId);

            SuccessMessage = alreadyDeleted
                ? "Wyjątek już nie istnieje."
                : "Wyjątek został usunięty.";

            try
            {
                await RefreshExceptionsAsync();
            }
            catch (Exception ex)
            {
                ErrorMessage =
                    "Wyjątek już nie istnieje, ale nie udało się " +
                    $"odświeżyć listy. {ex.Message}";
            }
        }
        catch (UnauthorizedAccessException)
        {
            ErrorMessage =
                "Sesja administratora wygasła.";
        }
        catch (HttpRequestException ex)
            when (ex.StatusCode == HttpStatusCode.Conflict)
        {
            ErrorMessage =
                "Nie można usunąć wyjątku, ponieważ dla tej " +
                "daty istnieją bilety lub realizacje kursów.";
        }
        catch (Exception ex)
        {
            ErrorMessage =
                $"Nie udało się usunąć wyjątku. {ex.Message}";
        }
        finally
        {
            PendingDeleteExceptionId = null;
            IsDeleting = false;
        }
    }
}