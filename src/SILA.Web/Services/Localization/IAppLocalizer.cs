using System.Globalization;

namespace SILA.Web.Services.Localization;

public interface IAppLocalizer
{
    string CurrentLanguage { get; }
    bool IsRtl { get; }
    string this[string key] { get; }
    string this[string key, params object[] args] { get; }
    string Status(object? status);
    string Role(object? role);
}

public static class AppLocalizerExtensions
{
    public static string TimeAgo(this IAppLocalizer localizer, DateTime utcTime)
    {
        var elapsed = DateTime.UtcNow - utcTime;
        if (elapsed.TotalMinutes < 1) return localizer["Time_JustNow"];
        if (elapsed.TotalMinutes < 60) return localizer["Time_MinutesAgo", (int)elapsed.TotalMinutes];
        if (elapsed.TotalHours < 24) return localizer["Time_HoursAgo", (int)elapsed.TotalHours];
        if (elapsed.TotalDays < 7) return localizer["Time_DaysAgo", (int)elapsed.TotalDays];
        return utcTime.ToString("dd MMM yyyy");
    }
}

public sealed class NullAppLocalizer : IAppLocalizer
{
    private static readonly Lazy<NullAppLocalizer> Lazy = new(() => new NullAppLocalizer());
    public static NullAppLocalizer Instance => Lazy.Value;

    private readonly JsonLocalizationStore _store = new(AppContext.BaseDirectory);

    private NullAppLocalizer() { }

    public string CurrentLanguage =>
        string.Equals(CultureInfo.CurrentUICulture.TwoLetterISOLanguageName, "ar", StringComparison.OrdinalIgnoreCase)
            ? "ar"
            : "en";

    public bool IsRtl => CurrentLanguage == "ar";

    public string this[string key] => _store.GetString(key, CurrentLanguage);

    public string this[string key, params object[] args]
    {
        get
        {
            var template = _store.GetString(key, CurrentLanguage);
            try
            {
                return string.Format(CultureInfo.CurrentCulture, template, args);
            }
            catch (FormatException)
            {
                return template;
            }
        }
    }

    public string Status(object? status)
    {
        var raw = status?.ToString() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(raw)) return string.Empty;
        var key = $"Status_{raw}";
        var localized = this[key];
        return localized == key ? raw : localized;
    }

    public string Role(object? role)
    {
        var raw = role?.ToString() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(raw)) return string.Empty;
        var key = $"Role_{raw}";
        var localized = this[key];
        return localized == key ? raw : localized;
    }
}
