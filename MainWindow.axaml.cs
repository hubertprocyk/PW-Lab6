using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace PW_Lab6;

public partial class MainWindow : Window {
    public MainWindow() {
        InitializeComponent();
    }

    private void UpdateStartEnabled()
    {
        var w = (int)WidthInput.Value!;
        var h = (int)HeightInput.Value!;
        var dyd = (int)DydelfyInput.Value!;
        var szp = (int)SzopyInput.Value!;
        var kro = (int)KrokodyleInput.Value!;

        var totalCells = w * h;
        var totalAnimals = dyd + szp + kro;

        StartButton.IsEnabled = totalAnimals <= totalCells;
    }

    private void Inputs_ValueChanged(object? sender, NumericUpDownValueChangedEventArgs numericUpDownValueChangedEventArgs)
    {
        UpdateStartEnabled();
    }
    
    private async void StartButton_Click(object sender, RoutedEventArgs e)
    {
        var w = (int)WidthInput.Value!;
        var h = (int)HeightInput.Value!;
        var dyd = (int)DydelfyInput.Value!;
        var szp = (int)SzopyInput.Value!;
        var kro = (int)KrokodyleInput.Value!;
        
        var gameWindow = new GameWindow(w, h, (int)TimeInput.Value!, dyd, szp, kro);
        gameWindow.Show();
    }

    private void ExitButton_Click(object sender, RoutedEventArgs e) {
        Close();
    }
}