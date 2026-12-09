using System.Collections.Concurrent;
using System.Globalization;
using System.Text.Json;
using Microsoft.Extensions.Localization;

namespace SILA.Web.Services.Localization;

public sealed class JsonLocalizationStore
{
    private readonly ConcurrentDictionary<string, IReadOnlyDictionary<string, string>> _locales = new(StringComparer.OrdinalIgnoreCase);

    public JsonLocalizationStore(string contentRootPath)
    {
        LoadLocale("en", contentRootPath);
        LoadLocale("ar", contentRootPath);
    }

    private void LoadLocale(string lang, string contentRootPath)
    {
        var candidates = new[]
        {
            Path.Combine(contentRootPath, "Resources", "locales", $"{lang}.json"),
            Path.Combine(AppContext.BaseDirectory, "Resources", "locales", $"{lang}.json")
        };

        var filePath = candidates.FirstOrDefault(File.Exists);
        if (filePath is null)
        {
            _locales[lang] = new Dictionary<string, string>(StringComparer.Ordinal);
            return;
        }

        var json = File.ReadAllText(filePath);
        var dict = JsonSerializer.Deserialize<Dictionary<string, string>>(json)
                   ?? new Dictionary<string, string>();
        _locales[lang] = new Dictionary<string, string>(dict, StringComparer.Ordinal);
    }

    public string GetString(string key, string lang)
    {
        if (string.IsNullOrEmpty(key))
            return string.Empty;

        if (_locales.TryGetValue(lang, out var langDict) && langDict.TryGetValue(key, out var val))
            return val;

        if (!string.Equals(lang, "en", StringComparison.OrdinalIgnoreCase) &&
            _locales.TryGetValue("en", out var enDict) &&
            enDict.TryGetValue(key, out var fallback))
        {
            return fallback;
        }

        return key;
    }

    public IEnumerable<LocalizedString> GetAllStrings(string lang)
    {
        if (!_locales.TryGetValue(lang, out var dict))
            dict = _locales.GetValueOrDefault("en") ?? new Dictionary<string, string>();

        return dict.Select(kvp => new LocalizedString(kvp.Key, kvp.Value, false));
    }
}

public sealed class JsonAppLocalizer : IAppLocalizer
{
    private readonly JsonLocalizationStore _store;

    public JsonAppLocalizer(JsonLocalizationStore store)
    {
        _store = store;
    }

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
        if (string.IsNullOrWhiteSpace(raw))
            return string.Empty;

        var key = $"Status_{raw}";
        var localized = this[key];
        return localized == key ? raw : localized;
    }

    public string Role(object? role)
    {
        var raw = role?.ToString() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(raw))
            return string.Empty;

        var key = $"Role_{raw}";
        var localized = this[key];
        return localized == key ? raw : localized;
    }
}

public sealed class JsonStringLocalizer : IStringLocalizer
{
    private readonly JsonLocalizationStore _store;

    public JsonStringLocalizer(JsonLocalizationStore store)
    {
        _store = store;
    }

    private static string CurrentLang =>
        string.Equals(CultureInfo.CurrentUICulture.TwoLetterISOLanguageName, "ar", StringComparison.OrdinalIgnoreCase)
            ? "ar"
            : "en";

    public LocalizedString this[string name]
    {
        get
        {
            var value = _store.GetString(name, CurrentLang);
            return new LocalizedString(name, value, value == name);
        }
    }

    public LocalizedString this[string name, params object[] arguments]
    {
        get
        {
            var template = _store.GetString(name, CurrentLang);
            string formatted;
            try
            {
                formatted = string.Format(CultureInfo.CurrentCulture, template, arguments);
            }
            catch (FormatException)
            {
                formatted = template;
            }
            return new LocalizedString(name, formatted, template == name);
        }
    }

    public IEnumerable<LocalizedString> GetAllStrings(bool includeParentCultures) =>
        _store.GetAllStrings(CurrentLang);
}

public sealed class JsonStringLocalizerFactory : IStringLocalizerFactory
{
    private readonly JsonLocalizationStore _store;

    public JsonStringLocalizerFactory(JsonLocalizationStore store)
    {
        _store = store;
    }

    public IStringLocalizer Create(Type resourceSource) => new JsonStringLocalizer(_store);

    public IStringLocalizer Create(string baseName, string location) => new JsonStringLocalizer(_store);
}
