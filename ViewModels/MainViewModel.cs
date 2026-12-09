using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace MauiApp.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    private bool _esChica = true;
    private bool _esMediana;
    private bool _esGrande;

    private bool _tieneJamon;
    private bool _tienePepperoni;
    private bool _tieneChampinones;
    private bool _tienePimientos;
    private bool _tienePina;
    private bool _tieneAceitunas;

    private string _resumenOrden = string.Empty;

    public bool EsChica
    {
        get => _esChica;
        set { if (_esChica != value) { _esChica = value; OnPropertyChanged(); } }
    }

    public bool EsMediana
    {
        get => _esMediana;
        set { if (_esMediana != value) { _esMediana = value; OnPropertyChanged(); } }
    }

    public bool EsGrande
    {
        get => _esGrande;
        set { if (_esGrande != value) { _esGrande = value; OnPropertyChanged(); } }
    }

    public bool TieneJamon
    {
        get => _tieneJamon;
        set { if (_tieneJamon != value) { _tieneJamon = value; OnPropertyChanged(); } }
    }

    public bool TienePepperoni
    {
        get => _tienePepperoni;
        set { if (_tienePepperoni != value) { _tienePepperoni = value; OnPropertyChanged(); } }
    }

    public bool TieneChampinones
    {
        get => _tieneChampinones;
        set { if (_tieneChampinones != value) { _tieneChampinones = value; OnPropertyChanged(); } }
    }

    public bool TienePimientos
    {
        get => _tienePimientos;
        set { if (_tienePimientos != value) { _tienePimientos = value; OnPropertyChanged(); } }
    }

    public bool TienePina
    {
        get => _tienePina;
        set { if (_tienePina != value) { _tienePina = value; OnPropertyChanged(); } }
    }

    public bool TieneAceitunas
    {
        get => _tieneAceitunas;
        set { if (_tieneAceitunas != value) { _tieneAceitunas = value; OnPropertyChanged(); } }
    }

    public string ResumenOrden
    {
        get => _resumenOrden;
        set { if (_resumenOrden != value) { _resumenOrden = value; OnPropertyChanged(); } }
    }

    public ICommand OrdenarCommand { get; }
    public ICommand LimpiarCommand { get; }

    public MainViewModel()
    {
        OrdenarCommand = new Command(CrearOrden);
        LimpiarCommand = new Command(LimpiarOrden);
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

    private void LimpiarOrden()
    {
        EsChica = false;
        EsMediana = false;
        EsGrande = false;

        TieneJamon = false;
        TienePepperoni = false;
        TieneChampinones = false;
        TienePimientos = false;
        TienePina = false;
        TieneAceitunas = false;

        ResumenOrden = string.Empty;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}