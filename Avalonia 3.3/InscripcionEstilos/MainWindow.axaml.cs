using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Styling;
using System;

namespace Formulario;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        Title = "Inscripción · " + DateTime.Now.Year;

        TextBlock etiqueta = new TextBlock
        {
            Text = "Formulario abierto el " + DateTime.Now.ToString("dd/MM/yyyy"),
            FontSize = 12,
            Margin = new Thickness(0, 8, 0, 0)
        };

        PanelFormulario.Children.Add(etiqueta);

        TituloFormulario.Text = "¡Bienvenido al formulario!";
    }

    private void TemaOscuroSwitch_IsCheckedChanged(object? sender, RoutedEventArgs e)
    {
        if (TemaOscuroSwitch.IsChecked == true)
        {
            Application.Current!.RequestedThemeVariant = ThemeVariant.Dark;
        }
        else
        {
            Application.Current!.RequestedThemeVariant = ThemeVariant.Light;
        }
    }
}