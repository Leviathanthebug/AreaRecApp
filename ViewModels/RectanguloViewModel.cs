using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using AreaRecApp.Models;

namespace AreaRecApp.ViewModels;

public partial class RectanguloViewModel : ObservableObject
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Area))]
    private double _base;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Area))]
    private double _altura;

    public double Area => Base * Altura;

    [RelayCommand]
    private void CalcularArea()
    {
        OnPropertyChanged(nameof(Area));
    }

    [RelayCommand]
    private void Limpiar()
    {
        Base = 0;
        Altura = 0;
        OnPropertyChanged(nameof(Area));
    }
}
