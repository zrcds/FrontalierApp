

namespace FrontalierApp.Services;

public class LangService(IStorageService localStorage)
{
    private const string LangKey = "app_lang";
    private string _lang = "en";
    private bool _initialized;

    public string Lang => _lang;
    public event Action? Changed;

    public async Task InitAsync()
    {
        if (_initialized) return;
        _lang = await localStorage.GetItemAsync<string>(LangKey) ?? "en";
        _initialized = true;
    }

    public async Task SetAsync(string lang)
    {
        _lang = lang;
        await localStorage.SetItemAsync(LangKey, lang);
        Changed?.Invoke();
    }

    public string T(string key) => Strings.Get(_lang, key);
    public string T(string key, params object[] args) => string.Format(T(key), args);

    private static readonly string[] DaysEn = ["Sun", "Mon", "Tue", "Wed", "Thu", "Fri", "Sat"];
    private static readonly string[] DaysFr = ["dim", "lun", "mar", "mer", "jeu", "ven", "sam"];

    public string DayShort(DayOfWeek day) => (_lang == "fr" ? DaysFr : DaysEn)[(int)day];

    // Hard-coded: WebAssembly may not ship French culture data.
    private static readonly string[] MonthsEn = ["Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"];
    private static readonly string[] MonthsFr = ["janv.", "févr.", "mars", "avr.", "mai", "juin", "juil.", "août", "sept.", "oct.", "nov.", "déc."];

    public string MonthShort(int month) => (_lang == "fr" ? MonthsFr : MonthsEn)[month - 1];
}
