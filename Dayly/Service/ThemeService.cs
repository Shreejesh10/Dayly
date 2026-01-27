namespace Dayly.Service;

public class ThemeService
{
    private string _currentTheme = "light";

    public event Action? OnChange;

    public string GetCurrentTheme() => _currentTheme;

    public void ToggleTheme()
    {
        _currentTheme = _currentTheme == "light" ? "dark" : "light";
        OnChange?.Invoke();
    }

    public bool IsDark => _currentTheme == "dark";
}
