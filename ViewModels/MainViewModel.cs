using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace MauiApp.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    private bool _isFahrenheitToCelsius = true;
    private string _temperatureInput = string.Empty;
    private string _resultText = "-- °C";
    private string _temperatureStatus = "Ingresa un valor para convertir";
    private string _formulaHint = string.Empty;
    private Color _cardBackgroundColor = Color.FromArgb("#FFFFFF");
    private Brush _cardBorderBrush = new SolidColorBrush(Color.FromArgb("#E2E8F0"));
    private Color _accentTextColor = Color.FromArgb("#64748B");

    public event PropertyChangedEventHandler? PropertyChanged;

    public string SourceUnitName => _isFahrenheitToCelsius ? "Fahrenheit (°F)" : "Celsius (°C)";
    public string TargetUnitName => _isFahrenheitToCelsius ? "Celsius (°C)" : "Fahrenheit (°F)";
    public string InputLabel => _isFahrenheitToCelsius ? "Temperatura en Fahrenheit" : "Temperatura en Celsius";
    public string InputUnitSymbol => _isFahrenheitToCelsius ? "°F" : "°C";

    public string TemperatureInput
    {
        get => _temperatureInput;
        set => SetProperty(ref _temperatureInput, value);
    }

    public string ResultText
    {
        get => _resultText;
        set => SetProperty(ref _resultText, value);
    }

    public string TemperatureStatus
    {
        get => _temperatureStatus;
        set => SetProperty(ref _temperatureStatus, value);
    }

    public string FormulaHint
    {
        get => _formulaHint;
        set => SetProperty(ref _formulaHint, value);
    }

    public Color CardBackgroundColor
    {
        get => _cardBackgroundColor;
        set => SetProperty(ref _cardBackgroundColor, value);
    }

    public Brush CardBorderBrush
    {
        get => _cardBorderBrush;
        set => SetProperty(ref _cardBorderBrush, value);
    }

    public Color AccentTextColor
    {
        get => _accentTextColor;
        set => SetProperty(ref _accentTextColor, value);
    }

    public ICommand ConvertCommand { get; }
    public ICommand SwapCommand { get; }

    public MainViewModel()
    {
        ConvertCommand = new Command(ConvertTemperature);
        SwapCommand = new Command(SwapUnits);
    }

    private void SwapUnits()
    {
        _isFahrenheitToCelsius = !_isFahrenheitToCelsius;

        OnPropertyChanged(nameof(SourceUnitName));
        OnPropertyChanged(nameof(TargetUnitName));
        OnPropertyChanged(nameof(InputLabel));
        OnPropertyChanged(nameof(InputUnitSymbol));

        if (!string.IsNullOrWhiteSpace(TemperatureInput))
        {
            ConvertTemperature();
        }
        else
        {
            ResultText = _isFahrenheitToCelsius ? "-- °C" : "-- °F";
        }
    }

    private void ConvertTemperature()
    {
        var normalized = TemperatureInput?.Trim().Replace(',', '.');

        if (!double.TryParse(normalized, NumberStyles.Any, CultureInfo.InvariantCulture, out double input))
        {
            ResultText = "Valor inválido";
            TemperatureStatus = "⚠️ Ingresa solo números";
            FormulaHint = "Ejemplo: 77 o -4.5";
            ApplyTheme("#FEF2F2", "#FCA5A5", "#DC2626");
            return;
        }

        double result;
        double celsiusForTheme;

        if (_isFahrenheitToCelsius)
        {
            result = (input - 32.0) * 5.0 / 9.0;
            celsiusForTheme = result;
            ResultText = $"{result:0.##} °C";
            FormulaHint = $"{input:0.##} °F equivalen a {result:0.##} °C";
        }
        else
        {
            result = (input * 9.0 / 5.0) + 32.0;
            celsiusForTheme = input; 
            ResultText = $"{result:0.##} °F";
            FormulaHint = $"{input:0.##} °C equivalen a {result:0.##} °F";
        }

        if (celsiusForTheme <= 10)
        {
            TemperatureStatus = "❄️ Clima frío";
            ApplyTheme("#EFF6FF", "#93C5FD", "#1D4ED8");
        }
        else if (celsiusForTheme <= 24)
        {
            TemperatureStatus = "🌤️ Clima templado";
            ApplyTheme("#ECFDF5", "#6EE7B7", "#047857");
        }
        else if (celsiusForTheme <= 32)
        {
            TemperatureStatus = "☀️ Clima cálido";
            ApplyTheme("#FFF7ED", "#FDBA74", "#C2410C");
        }
        else
        {
            TemperatureStatus = "🔥 Calor extremo";
            ApplyTheme("#FEF2F2", "#FCA5A5", "#B91C1C");
        }
    }

    private void ApplyTheme(string bgHex, string borderHex, string textHex)
    {
        CardBackgroundColor = Color.FromArgb(bgHex);
        CardBorderBrush = new SolidColorBrush(Color.FromArgb(borderHex));
        AccentTextColor = Color.FromArgb(textHex);
    }

    protected bool SetProperty<T>(ref T backingStore, T value, [CallerMemberName] string propertyName = "")
    {
        if (EqualityComparer<T>.Default.Equals(backingStore, value))
            return false;

        backingStore = value;
        OnPropertyChanged(propertyName);
        return true;
    }

    protected void OnPropertyChanged([CallerMemberName] string propertyName = "")
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}