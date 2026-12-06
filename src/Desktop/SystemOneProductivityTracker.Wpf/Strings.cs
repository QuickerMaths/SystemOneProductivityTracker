using System.Globalization;
using System.Resources;

namespace SystemOneProductivityTracker.Wpf;

public static class Strings
{
    private static readonly ResourceManager ResourceManager = new(
        "SystemOneProductivityTracker.Wpf.Strings",
        typeof(Strings).Assembly);

    private static string Get(string name) =>
        ResourceManager.GetString(name, CultureInfo.CurrentUICulture) ?? name;

    public static string AppTitle => Get(nameof(AppTitle));
    public static string TrayOpen => Get(nameof(TrayOpen));
    public static string TrayExit => Get(nameof(TrayExit));
    public static string EmailLabel => Get(nameof(EmailLabel));
    public static string PasswordLabel => Get(nameof(PasswordLabel));
    public static string LoginButton => Get(nameof(LoginButton));
    public static string RegisterButton => Get(nameof(RegisterButton));
    public static string LoginPasswordRequired => Get(nameof(LoginPasswordRequired));
    public static string LoginFailure => Get(nameof(LoginFailure));
    public static string RegisterPasswordRequired => Get(nameof(RegisterPasswordRequired));
    public static string RegisterFailure => Get(nameof(RegisterFailure));
    public static string DashboardWaiting => Get(nameof(DashboardWaiting));
    public static string WelcomeTextFormat => Get(nameof(WelcomeTextFormat));
    public static string CreateBlockButton => Get(nameof(CreateBlockButton));
    public static string LogoutButton => Get(nameof(LogoutButton));
    public static string PlannedBlockTitle => Get(nameof(PlannedBlockTitle));
    public static string PlannedBlockTitleLabel => Get(nameof(PlannedBlockTitleLabel));
    public static string StartDateLabel => Get(nameof(StartDateLabel));
    public static string StartTimeLabel => Get(nameof(StartTimeLabel));
    public static string EndTimeLabel => Get(nameof(EndTimeLabel));
    public static string RecurrenceLabel => Get(nameof(RecurrenceLabel));
    public static string RepeatUntilLabel => Get(nameof(RepeatUntilLabel));
    public static string WeeklyDaysLabel => Get(nameof(WeeklyDaysLabel));
    public static string EnforcementLabel => Get(nameof(EnforcementLabel));
    public static string CancelButton => Get(nameof(CancelButton));
    public static string SaveBlockButton => Get(nameof(SaveBlockButton));
    public static string RecurrenceNone => Get(nameof(RecurrenceNone));
    public static string RecurrenceDaily => Get(nameof(RecurrenceDaily));
    public static string RecurrenceWeekly => Get(nameof(RecurrenceWeekly));
    public static string EnforcementStrict => Get(nameof(EnforcementStrict));
    public static string EnforcementSoft => Get(nameof(EnforcementSoft));
    public static string PlannedBlockTitleValidation => Get(nameof(PlannedBlockTitleValidation));
    public static string PlannedBlockTimeValidation => Get(nameof(PlannedBlockTimeValidation));
    public static string PlannedBlockRepeatUntilValidation => Get(nameof(PlannedBlockRepeatUntilValidation));
    public static string PlannedBlockWeeklyDaysValidation => Get(nameof(PlannedBlockWeeklyDaysValidation));
    public static string PlannedBlockAuthenticationValidation => Get(nameof(PlannedBlockAuthenticationValidation));
    public static string PlannedBlockOverlapValidation => Get(nameof(PlannedBlockOverlapValidation));
    public static string PlannedBlockSaveFailure => Get(nameof(PlannedBlockSaveFailure));
}
