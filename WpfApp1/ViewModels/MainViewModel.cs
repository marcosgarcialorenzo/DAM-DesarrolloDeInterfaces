using CommunityToolkit.Mvvm.ComponentModel;
using WpfApp1.Models;
using WpfApp1.Repositories;
using WpfApp1.Services;

namespace WpfApp1.ViewModels;

public partial class MainViewModel(CosaService cosaService) : ObservableObject
{

    [ObservableProperty] private List<Cosa> _cosas;
}