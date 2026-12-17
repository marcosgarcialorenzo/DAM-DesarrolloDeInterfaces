using CommunityToolkit.Mvvm.ComponentModel;
using WpfApp1.Models;
using WpfApp1.Repositories;
using WpfApp1.Services;

namespace WpfApp1.ViewModels;

internal partial class MainViewModel : ObservableObject
{

    [ObservableProperty] private List<Cosa> _cosas;

    public MainViewModel()
    {
        var repository = new CosaRepository();
        _cosas = repository.GetAll();
    }
}