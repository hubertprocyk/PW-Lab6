using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Layout;

namespace PW_Lab6;

public partial class GameWindow : Window {
    private readonly int _width, _height, _time, _dydelfy, _szopy, _krokodyle;
    private readonly Button[,] _buttons;
    private readonly string[,] _board;
    private int _foundDydelfs;
    private DispatcherTimer _gameTimer = null!;
    private int _secondsLeft;

    public GameWindow(int width, int height, int time, int dydelfy, int szopy, int krokodyle) {
        InitializeComponent();
        this._width = width;
        this._height = height;
        this._time = time;
        this._dydelfy = dydelfy;
        this._szopy = szopy;
        this._krokodyle = krokodyle;
        _buttons = new Button[height, width];
        _board = new string[height, width];
        InitializeGame();
    }

    private void InitializeGame() {
        GameGrid.ColumnDefinitions.Clear();
        GameGrid.RowDefinitions.Clear();

        const int cell = 48;

        for (var i = 0; i < _width; i++)
            GameGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        for (var i = 0; i < _height; i++)
            GameGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));

        var random = new Random();
        var positions = new List<(int, int)>();

        for (var r = 0; r < _height; r++)
        for (var c = 0; c < _width; c++)
            positions.Add((r, c));

        // Rozmieszczanie zwierząt
        PlaceAnimals(random, positions, "Dydelf", _dydelfy);
        PlaceAnimals(random, positions, "Szop", _szopy);
        PlaceAnimals(random, positions, "Krokodyl", _krokodyle);

        // Tworzenie przycisków
        for (var r = 0; r < _height; r++)
        {
            for (var c = 0; c < _width; c++)
            {
                var button = new Button
                {
                    Content = "🗑️",
                    Background = Brushes.Gray,
                    Tag = "hidden",
                    Width = cell,
                    Height = cell,
                    FontSize = cell * 0.45,     // bigger text
                    HorizontalContentAlignment = HorizontalAlignment.Center,
                    VerticalContentAlignment = VerticalAlignment.Center,
                    Padding = new Thickness(0),
                    Margin = new Thickness(1),  // tiny gap between buttons (set to 0 for no gap)
                };

                button.Click += Button_Click;
                _buttons[r, c] = button;
                Grid.SetRow(button, r);
                Grid.SetColumn(button, c);
                GameGrid.Children.Add(button);
            }
        }

        // Timer gry
        _secondsLeft = _time;
        _gameTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        _gameTimer.Tick += GameTimer_Tick;
        _gameTimer.Start();
    }

    private void PlaceAnimals(Random random, List<(int, int)> positions, string animal, int count) {
        for (var i = 0; i < count; i++) {
            if (positions.Count == 0) break;
            var index = random.Next(positions.Count);
            var (r, c) = positions[index];
            positions.RemoveAt(index);
            _board[r, c] = animal;
        }
    }

    private async void Button_Click(object sender, EventArgs e) {
        var button = (Button)sender;
        var r = Grid.GetRow(button);
        var c = Grid.GetColumn(button);

        if ((string)button.Tag! != "hidden") return;

        button.Tag = "revealed";
        button.Background = Brushes.LightGray; // 🔑 odkryte → jasnoszare
        var content = _board[r, c];

        switch (content) {
            case "Dydelf":
                button.Content = "🐁";
                _foundDydelfs++;
                if (_foundDydelfs == _dydelfy) EndGame(true);
                break;
            case "Szop":
                button.Content = "🦝";
                await HandleSzop(r, c);
                break;
            case "Krokodyl":
                button.Content = "🐊";
                await HandleKrokodyl(button);
                break;
            default:
                button.Content = "";
                button.Background = Brushes.LightGray;
                break;
        }
    }

    private async Task HandleSzop(int r, int c) {
        await Task.Delay(2000);
        _buttons[r, c].Content = "?";
        _buttons[r, c].Tag = "hidden";
        _buttons[r, c].Background = Brushes.Gray;

        for (var dr = -1; dr <= 1; dr++) {
            for (var dc = -1; dc <= 1; dc++) {
                int nr = r + dr, nc = c + dc;
                if (nr < 0 || nr >= _height || nc < 0 || nc >= _width) continue;
                
                var button = _buttons[nr, nc];

                // jeśli była odkryta i była to komórka z dydelfem → cofamy licznik
                if ((string)button.Tag! == "revealed" && _board[nr, nc] == "Dydelf")
                {
                    _foundDydelfs--;
                }

                // reset wyglądu i stanu komórki
                button.Content = "🗑️";
                button.Tag = "hidden";
                button.Background = Brushes.Gray;
            }
        }
    }

    private async Task HandleKrokodyl(Button button) {
        var cancelled = false;

        // tymczasowy handler na kliknięcie krokodyla
        void CoverHandler(object? sender, EventArgs e)
        {
            // reset wyglądu i stanu
            button.Content = "🗑️";
            button.Tag = "hidden";
            button.Background = Brushes.Gray;

            cancelled = true;

            // odpinamy się, żeby nie zostawał dodatkowy handler
            button.Click -= CoverHandler;
        }

        button.Click += CoverHandler;

        // czekamy 2 sekundy, ale co 100ms sprawdzamy stan
        var closeTime = DateTime.Now.AddSeconds(2);
        while (DateTime.Now < closeTime)
        {
            if (cancelled) return; // gracz zdążył kliknąć
            await Task.Delay(100);
        }

        // czas minął, a krokodyl dalej odkryty
        button.Click -= CoverHandler;
        if ((string)button.Tag! == "revealed")
            EndGame(false);
    }

    private void GameTimer_Tick(object sender, EventArgs e) {
        _secondsLeft--;
        if (_secondsLeft <= 0) EndGame(false);
    }

    private void EndGame(bool win) {
        _gameTimer.Stop();
        IsEnabled = false;
        MessageBox.Show(this, win ? "Wygrana!" : "Porażka!");
    }
}

public static class MessageBox {
    public static void Show(Window parent, string text) {
        var window = new Window {
            Title = "Koniec gry",
            Content = text,
            MinHeight = 400,
            MinWidth = 400,
            VerticalAlignment = VerticalAlignment.Center,
            HorizontalAlignment = HorizontalAlignment.Center,
            SizeToContent = SizeToContent.WidthAndHeight
        };
        window.ShowDialog(parent);
    }
}