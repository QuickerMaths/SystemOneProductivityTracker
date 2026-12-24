using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows.Input;
using SystemOneProductivityTracker.Application.Interfaces;
using SystemOneProductivityTracker.Domain.Entities;
using SystemOneProductivityTracker.Domain.Enums;
using SystemOneProductivityTracker.Wpf.Core;

namespace SystemOneProductivityTracker.Wpf.ViewModels;

public sealed class PlannedBlockViewModel : ViewModelBase
{
    private readonly IPlannedBlockRepository _plannedBlockRepository;
    private readonly IAuthService _authService;
    private readonly IBlockScheduleService _blockScheduleService;
    private readonly AsyncRelayCommand _saveCommand;
    private string _title = string.Empty;
    private DateTime _startDate = DateTime.Today;
    private string _startTime = "09:00";
    private string _endTime = "10:00";
    private DateTime? _repeatUntil;
    private RecurrenceType _recurrenceType;
    private EnforcementMode _enforcementMode = EnforcementMode.StrictBlock;
    private string _statusMessage = string.Empty;

    #region Bindings
    public string Title
    {
        get => _title;
        set => SetProperty(ref _title, value);
    }
    public DateTime StartDate
    {
        get => _startDate;
        set => SetProperty(ref _startDate, value);
    }
    public string StartTime
    {
        get => _startTime;
        set => SetProperty(ref _startTime, value);
    }
    public string EndTime
    {
        get => _endTime;
        set => SetProperty(ref _endTime, value);
    }
    public DateTime? RepeatUntil
    {
        get => _repeatUntil;
        set => SetProperty(ref _repeatUntil, value);
    }
    public RecurrenceType RecurrenceType
    {
        get => _recurrenceType;
        set
        {
            if (SetProperty(ref _recurrenceType, value))
            {
                OnPropertyChanged(nameof(IsRepeatUntilVisible));
                OnPropertyChanged(nameof(IsWeeklyDaysVisible));
            }
        }
    }
    public bool IsRepeatUntilVisible => RecurrenceType != RecurrenceType.None;
    public bool IsWeeklyDaysVisible => RecurrenceType == RecurrenceType.Weekly;
    public EnforcementMode EnforcementMode
    {
        get => _enforcementMode;
        set => SetProperty(ref _enforcementMode, value);
    }
    public string StatusMessage
    {
        get => _statusMessage;
        private set => SetProperty(ref _statusMessage, value);
    }
    public IReadOnlyList<EnumOption<RecurrenceType>> RecurrenceOptions { get; } =
    [
        new(RecurrenceType.None, Strings.RecurrenceNone),
        new(RecurrenceType.Daily, Strings.RecurrenceDaily),
        new(RecurrenceType.Weekly, Strings.RecurrenceWeekly)
    ];

    public IReadOnlyList<EnumOption<EnforcementMode>> EnforcementOptions { get; } =
    [
        new(EnforcementMode.StrictBlock, Strings.EnforcementStrict),
        new(EnforcementMode.SoftBlock, Strings.EnforcementSoft)
    ];
    #endregion

    public ObservableCollection<DaySelectionViewModel> Days { get; } = new(CreateDays());

    public ICommand SaveCommand { get; }
    public ICommand CancelCommand { get; }

    public event Action? CloseRequested;

    public PlannedBlockViewModel(
        IPlannedBlockRepository plannedBlockRepository,
        IAuthService authService,
        IBlockScheduleService blockScheduleService)
    {
        _plannedBlockRepository = plannedBlockRepository;
        _authService = authService;
        _blockScheduleService = blockScheduleService;

        _saveCommand = new AsyncRelayCommand((_, cancellationToken) => SaveAsync(cancellationToken));
        SaveCommand = _saveCommand;
        CancelCommand = new AsyncRelayCommand(_ =>
        {
            _saveCommand.Cancel();
            CloseRequested?.Invoke();
            return Task.CompletedTask;
        });
    }

    private async Task SaveAsync(CancellationToken cancellationToken)
    {
        StatusMessage = string.Empty;

        if (string.IsNullOrWhiteSpace(Title) || Title.Trim().Length > 150)
        {
            StatusMessage = Strings.PlannedBlockTitleValidation;
            return;
        }

        if (!TimeOnly.TryParse(StartTime, CultureInfo.CurrentCulture, DateTimeStyles.None, out var startTime) ||
            !TimeOnly.TryParse(EndTime, CultureInfo.CurrentCulture, DateTimeStyles.None, out var endTime) ||
            startTime == endTime)
        {
            StatusMessage = Strings.PlannedBlockTimeValidation;
            return;
        }

        var startDate = DateOnly.FromDateTime(StartDate);
        DateOnly? repeatUntil = RecurrenceType == RecurrenceType.None || RepeatUntil is null
            ? null
            : DateOnly.FromDateTime(RepeatUntil.Value);

        if (repeatUntil < startDate)
        {
            StatusMessage = Strings.PlannedBlockRepeatUntilValidation;
            return;
        }

        var selectedDays = Days.Where(day => day.IsSelected).ToList();
        if (RecurrenceType == RecurrenceType.Weekly && selectedDays.Count == 0)
        {
            StatusMessage = Strings.PlannedBlockWeeklyDaysValidation;
            return;
        }

        if (string.IsNullOrWhiteSpace(_authService.CurrentUserId))
        {
            StatusMessage = Strings.PlannedBlockAuthenticationValidation;
            return;
        }

        //TODO: add description field to PlannedBlock and PlannedBlockViewModel
        var plannedBlock = new PlannedBlock
        {
            Title = Title.Trim(),
            Description = "",
            StartDate = startDate,
            StartTime = startTime,
            EndTime = endTime,
            RecurrenceType = RecurrenceType,
            RepeatUntil = repeatUntil,
            StrictMode = EnforcementMode,
            UserId = _authService.CurrentUserId
        };

        foreach (var day in selectedDays)
        {
            plannedBlock.Days.Add(new PlannedBlockDay
            {
                PlannedBlockId = plannedBlock.PlannedBlockId,
                DayOfWeek = day.DayOfWeek
            });
        }

        try
        {
            if (await _blockScheduleService.FindOverlapAsync(plannedBlock, cancellationToken) is not null)
            {
                StatusMessage = Strings.PlannedBlockOverlapValidation;
                return;
            }

            await _plannedBlockRepository.AddPlannedBlockAsync(plannedBlock, cancellationToken);
            _blockScheduleService.NotifyScheduleChanged();
            CloseRequested?.Invoke();
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
        }
        catch
        {
            StatusMessage = Strings.PlannedBlockSaveFailure;
        }
    }

    private static IEnumerable<DaySelectionViewModel> CreateDays()
    {
        var firstDayOfWeek = CultureInfo.CurrentCulture.DateTimeFormat.FirstDayOfWeek;
        return Enum.GetValues<DayOfWeek>()
            .OrderBy(day => ((int)day - (int)firstDayOfWeek + 7) % 7)
            .Select(day => new DaySelectionViewModel(day));
    }
}

public sealed class DaySelectionViewModel : ViewModelBase
{
    private bool _isSelected;

    public DayOfWeek DayOfWeek { get; }
    public string DayName { get; }

    public bool IsSelected
    {
        get => _isSelected;
        set => SetProperty(ref _isSelected, value);
    }

    public DaySelectionViewModel(DayOfWeek dayOfWeek)
    {
        DayOfWeek = dayOfWeek;
        DayName = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(
            CultureInfo.CurrentCulture.DateTimeFormat.GetDayName(dayOfWeek));
    }
}

public sealed record EnumOption<TEnum>(TEnum Value, string DisplayName) where TEnum : struct, Enum;
