using CommunityToolkit.Mvvm.ComponentModel;

namespace CatalogoDeVideojuegos.ViewModels;

public record NavigationItem(string Nombre, string Glyph, ObservableObject ViewModel);