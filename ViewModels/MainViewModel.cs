using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace MauiApp.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    private string _fahrenheitInput = string.Empty;
    private string _resultText = "-- °C";
    private string _temperatureStatus = "Ingresa un valor para convertir";
    private string _formulaHint = string.Empty;
    private Color _cardBackgroundColor = Color.FromArgb("#FFFFFF");
    private Brush _cardBorderBrush = new SolidColorBrush(Color.FromArgb("#E2E8F0"));
    private Color _accentTextColor = Color.FromArgb("#64748B");

    public event PropertyChangedEventHandler? PropertyChanged;

    public string FahrenheitInput
    {
        get => _fahrenheitInput;
        set => SetProperty(ref _fahrenheitInput, value);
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

    public MainViewModel()
    {
        ConvertCommand = new Command(ConvertTemperature);
    }

    private void ConvertTemperature()
    {
        var normalized = FahrenheitInput?.Trim().Replace(',', '.');

        if (!double.TryParse(normalized, NumberStyles.Any, CultureInfo.InvariantCulture, out double fahrenheit))
        {
            ResultText = "Valor inválido";
            TemperatureStatus = "⚠️ Ingresa solo números";
            FormulaHint = "Ejemplo: 77 o -4.5";
            ApplyTheme("#FEF2F2", "#FCA5A5", "#DC2626");
            return;
        }

        double celsius = (fahrenheit - 32.0) * 5.0 / 9.0;
        ResultText = $"{celsius:0.##} °C";
        FormulaHint = $"{fahrenheit:0.##} °F equivalen a {celsius:0.##} °C";

        if (celsius <= 10)
        {
            TemperatureStatus = "❄️ Clima frío";
            ApplyTheme("#EFF6FF", "#93C5FD", "#1D4ED8");
        }
        else if (celsius <= 24)
        {
            TemperatureStatus = "🌤️ Clima templado";
            ApplyTheme("#ECFDF5", "#6EE7B7", "#047857");
        }
        else if (celsius <= 32)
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
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        return true;
    }
}