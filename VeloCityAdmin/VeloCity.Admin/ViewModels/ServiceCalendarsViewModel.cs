using VeloCity.Admin.Models.Dto;
using VeloCity.Admin.Models.Forms;
using VeloCity.Admin.Services;

namespace VeloCity.Admin.ViewModels;

public sealed class ServiceCalendarsViewModel(
    ServiceCalendarsApiService calendarsApiService)
{
    public List<ServiceCalendarDto> Calendars
        { get; private set; } = new();

    public ServiceCalendarFormModel Form
        { get; private set; } = new();

    public bool IsLoading { get; private set; }

    public bool IsSaving { get; private set; }

    public bool IsFormVisible { get; private set; }

    public bool IsDeleting { get; private set; }

    public string? ErrorMessage { get; private set; }

    public string? SuccessMessage { get; private set; }

    public bool IsBusy =>
        IsLoading || IsSaving || IsDeleting;

    public bool CanCreate =>
        !IsBusy && !IsFormVisible && PendingDeleteCalendarId is null;

    public int? EditingCalendarId { get; private set; }

    public bool IsEditing =>
        EditingCalendarId.HasValue;

    public bool CanEdit =>
        !IsBusy && !IsFormVisible && PendingDeleteCalendarId is null;

    public int? PendingDeleteCalendarId
        { get; private set; }

    public bool CanDelete =>
        !IsBusy && !IsFormVisible;

    public ServiceCalendarDto? PendingDeleteCalendar =>
        Calendars.FirstOrDefault(c =>
            c.Id == PendingDeleteCalendarId);



    public async Task LoadAsync()
    {
        if (IsBusy)
            return;

        IsLoading = true;
        ErrorMessage = null;
        PendingDeleteCalendarId = null;

        try
        {
            await RefreshCalendarsAsync();
        }
        catch (UnauthorizedAccessException)
        {
            ErrorMessage = "Sesja administratora wygasła.";
        }
        catch (Exception ex)
        {
            ErrorMessage =
                $"Nie udało się pobrać kalendarzy. {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    public void OpenCreateForm()
    {
        if (!CanCreate)
            return;

        EditingCalendarId = null;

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

        EditingCalendarId = null;

        Form = new();

        ErrorMessage = null;
    }

    public async Task SaveAsync()
    {
        if (IsBusy || !IsFormVisible)
            return;

        IsSaving = true;

        ErrorMessage = null;
        SuccessMessage = null;

        try
        {
            var request = new CreateServiceCalendarDto(
                Form.Name.Trim(),
                Form.ValidFrom,
                Form.ValidTo,
                Form.Monday,
                Form.Tuesday,
                Form.Wednesday,
                Form.Thursday,
                Form.Friday,
                Form.Saturday,
                Form.Sunday);

            if (EditingCalendarId.HasValue)
            {
                await calendarsApiService.UpdateAsync(
                    EditingCalendarId.Value,
                    request);

                SuccessMessage =
                    $"Kalendarz #{EditingCalendarId.Value} " +
                    "został zaktualizowany.";
            }
            else
            {
                var calendarId = await calendarsApiService
                    .CreateAsync(request);

                SuccessMessage =
                    $"Kalendarz #{calendarId} został utworzony.";
            }

            IsFormVisible = false;

            EditingCalendarId = null;

            Form = new();

            try
            {
                await RefreshCalendarsAsync();
            }
            catch (Exception ex)
            {
                ErrorMessage =
                    "Kalendarz został zapisany, ale nie udało się " +
                    $"odświeżyć listy. {ex.Message}";
            }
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
                $"Nie można zmienić kalendarza. {ex.Message}";
        }
        catch (Exception ex)
        {
            ErrorMessage =
                $"Nie udało się zapisać kalendarza. {ex.Message}";
        }
        finally
        {
            IsSaving = false;
        }
    }

    private async Task RefreshCalendarsAsync()
    {
        Calendars = await calendarsApiService.GetAllAsync();
    }

    public void OpenEditForm(int calendarId)
    {
        if (!CanEdit)
            return;

        var calendar = Calendars.FirstOrDefault(
            c => c.Id == calendarId);

        if (calendar is null)
            return;

        EditingCalendarId = calendar.Id;

        Form = new ServiceCalendarFormModel
        {
            Name = calendar.Name,
            ValidFrom = calendar.ValidFrom,
            ValidTo = calendar.ValidTo,

            Monday = calendar.Monday,
            Tuesday = calendar.Tuesday,
            Wednesday = calendar.Wednesday,
            Thursday = calendar.Thursday,
            Friday = calendar.Friday,
            Saturday = calendar.Saturday,
            Sunday = calendar.Sunday
        };

        ErrorMessage = null;
        SuccessMessage = null;

        IsFormVisible = true;
    }

    public void RequestDeleteCalendar(int calendarId)
    {
        if (!CanDelete ||
            PendingDeleteCalendarId.HasValue)
        {
            return;
        }

        if (!Calendars.Any(c => c.Id == calendarId))
            return;

        PendingDeleteCalendarId = calendarId;

        ErrorMessage = null;
        SuccessMessage = null;
    }

    public void CancelDeleteCalendar()
    {
        if (IsDeleting)
            return;

        PendingDeleteCalendarId = null;
    }

    public async Task ConfirmDeleteCalendarAsync()
    {
        if (!CanDelete ||
            PendingDeleteCalendarId is null)
        {
            return;
        }

        var calendarId = PendingDeleteCalendarId.Value;

        IsDeleting = true;

        ErrorMessage = null;
        SuccessMessage = null;

        try
        {
            var alreadyDeleted = false;

            try
            {
                await calendarsApiService
                    .DeleteAsync(calendarId);
            }
            catch (HttpRequestException ex)
                when (ex.StatusCode ==
                    System.Net.HttpStatusCode.NotFound)
            {
                alreadyDeleted = true;
            }

            Calendars.RemoveAll(c =>
                c.Id == calendarId);

            SuccessMessage = alreadyDeleted
                ? $"Kalendarz #{calendarId} już nie istnieje."
                : $"Kalendarz #{calendarId} został usunięty.";

            try
            {
                await RefreshCalendarsAsync();
            }
            catch (Exception ex)
            {
                ErrorMessage =
                    "Kalendarz już nie istnieje, ale nie udało się " +
                    $"odświeżyć listy. {ex.Message}";
            }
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
                "Nie można usunąć kalendarza, " +
                "ponieważ jest przypisany do kursów.";
        }
        catch (Exception ex)
        {
            ErrorMessage =
                $"Nie udało się usunąć kalendarza. {ex.Message}";
        }
        finally
        {
            PendingDeleteCalendarId = null;
            IsDeleting = false;
        }
    }
}