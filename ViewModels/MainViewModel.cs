using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace MauiApp.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    // Tamaños
    private bool _esChica = true;
    private bool _esMediana;
    private bool _esGrande;

    // Ingredientes
    private bool _tieneJamon;
    private bool _tienePepperoni;
    private bool _tieneChampinones;
    private bool _tienePimientos;
    private bool _tienePina;
    private bool _tieneAceitunas;

    // Resumen
    private string _resumenOrden = string.Empty;

    public bool EsChica
    {
        get => _esChica;
        set { _esChica = value; OnPropertyChanged(); }
    }

    public bool EsMediana
    {
        get => _esMediana;
        set { _esMediana = value; OnPropertyChanged(); }
    }

    public bool EsGrande
    {
        get => _esGrande;
        set { _esGrande = value; OnPropertyChanged(); }
    }

    public bool TieneJamon
    {
        get => _tieneJamon;
        set { _tieneJamon = value; OnPropertyChanged(); }
    }

    public bool TienePepperoni
    {
        get => _tienePepperoni;
        set { _tienePepperoni = value; OnPropertyChanged(); }
    }

    public bool TieneChampinones
    {
        get => _tieneChampinones;
        set { _tieneChampinones = value; OnPropertyChanged(); }
    }

    public bool TienePimientos
    {
        get => _tienePimientos;
        set { _tienePimientos = value; OnPropertyChanged(); }
    }

    public bool TienePina
    {
        get => _tienePina;
        set { _tienePina = value; OnPropertyChanged(); }
    }

    public bool TieneAceitunas
    {
        get => _tieneAceitunas;
        set { _tieneAceitunas = value; OnPropertyChanged(); }
    }

    public string ResumenOrden
    {
        get => _resumenOrden;
        set { _resumenOrden = value; OnPropertyChanged(); }
    }

    public ICommand OrdenarCommand { get; }

    public MainViewModel()
    {
        OrdenarCommand = new Command(CrearOrden);
    }

    private void CrearOrden()
    {
        string tamano = EsChica ? "Chica" :
                        EsMediana ? "Mediana" :
                        EsGrande ? "Grande" : "Sin seleccionar";

        var ingredientes = new List<string>();
        if (TieneJamon) ingredientes.Add("Jamón");
        if (TienePepperoni) ingredientes.Add("Pepperoni");
        if (TieneChampinones) ingredientes.Add("Champiñones");
        if (TienePimientos) ingredientes.Add("Pimientos");
        if (TienePina) ingredientes.Add("Piña");
        if (TieneAceitunas) ingredientes.Add("Aceitunas");

        string listaIngredientes = ingredientes.Count > 0
            ? string.Join(", ", ingredientes)
            : "Solo queso";

        ResumenOrden = $"Orden creada:\n" +
                       $"• Tamaño: {tamano}\n" +
                       $"• Ingredientes: {listaIngredientes}";
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}