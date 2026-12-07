using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace MauiApp.ViewModels;
public class MainViewModel : INotifyPropertyChanged
{
    private string _nombre = string.Empty;
    private string _resultado = string.Empty;

    public string Nombre
    {
        get => _nombre;
        set
        {
            if (_nombre != value)
            {
                _nombre = value;
                OnPropertyChanged();
            }
        }
    }

    public string Resultado
    {
        get => _resultado;
        set
        {
            if (_resultado != value)
            {
                _resultado = value;
                OnPropertyChanged();
            }
        }
    }

    public ICommand SaludarCommand { get; }

    public MainViewModel()
    {
        SaludarCommand = new Command(Saludar);
    }

    private void Saludar()
    {
        if (string.IsNullOrWhiteSpace(Nombre))
        {
            Resultado = "Escribe tu nombre";
        }
        else
        {
            Resultado = $"Hola, {Nombre.Trim()}";
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}