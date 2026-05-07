using System.Collections.ObjectModel;
using AppLongChemFarm.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AppLongChemFarm.ViewModels
{
    /// <summary>
    /// Объект-«таблетка», падающий по экрану. Координаты обновляются игровым таймером.
    /// </summary>
    public partial class FallingPill : ObservableObject
    {
        public int Id { get; }
        public double Speed { get; }                // px за тик
        public double Size { get; }                 // диаметр

        [ObservableProperty] private double x;
        [ObservableProperty] private double y;

        public FallingPill(int id, double x, double y, double speed, double size)
        {
            Id = id;
            X = x;
            Y = y;
            Speed = speed;
            Size = size;
        }
    }

    public partial class GameViewModel : ObservableObject
    {
        private const int RoundSeconds = 30;
        private const int TickMs = 30;
        private const double SpawnEveryMs = 600;

        private readonly IProgressService _progress;
        private readonly Random _rng = new();
        private IDispatcherTimer? _gameTimer;
        private double _msSinceSpawn;
        private double _msLeft;
        private int _idCounter;

        public ObservableCollection<FallingPill> Pills { get; } = new();

        [ObservableProperty] private double fieldWidth = 360;
        [ObservableProperty] private double fieldHeight = 600;
        [ObservableProperty] private int score;
        [ObservableProperty] private int bestScore;
        [ObservableProperty] private int secondsLeft = RoundSeconds;
        [ObservableProperty] private bool isRunning;

        public string TimerText => $"{SecondsLeft:00} c";

        public GameViewModel(IProgressService progress)
        {
            _progress = progress;
        }

        partial void OnSecondsLeftChanged(int value) => OnPropertyChanged(nameof(TimerText));

        [RelayCommand]
        private async Task AppearingAsync()
        {
            BestScore = await _progress.GetGameBestScoreAsync();
        }

        [RelayCommand]
        private void Start()
        {
            if (IsRunning) return;

            Score = 0;
            SecondsLeft = RoundSeconds;
            _msLeft = RoundSeconds * 1000;
            _msSinceSpawn = 0;
            Pills.Clear();

            _gameTimer ??= Application.Current!.Dispatcher.CreateTimer();
            _gameTimer.Interval = TimeSpan.FromMilliseconds(TickMs);
            _gameTimer.Tick -= OnTick;
            _gameTimer.Tick += OnTick;
            _gameTimer.Start();

            IsRunning = true;
        }

        [RelayCommand]
        private async Task StopAsync()
        {
            await StopRoundAsync();
        }

        public void TryHitPill(double tapX, double tapY)
        {
            if (!IsRunning) return;
            for (int i = Pills.Count - 1; i >= 0; i--)
            {
                var p = Pills[i];
                if (tapX >= p.X && tapX <= p.X + p.Size &&
                    tapY >= p.Y && tapY <= p.Y + p.Size)
                {
                    _ = TapAsync(p);
                    return;
                }
            }
        }

        [RelayCommand]
        private async Task TapAsync(FallingPill? pill)
        {
            if (!IsRunning || pill is null) return;
            if (Pills.Remove(pill))
            {
                Score++;
                if (Score > BestScore)
                {
                    BestScore = Score;
                    await _progress.SaveGameBestScoreAsync(Score);
                }
            }
        }

        private void OnTick(object? sender, EventArgs e)
        {
            _msLeft -= TickMs;
            _msSinceSpawn += TickMs;

            SecondsLeft = Math.Max(0, (int)Math.Ceiling(_msLeft / 1000.0));

            if (_msSinceSpawn >= SpawnEveryMs)
            {
                _msSinceSpawn = 0;
                SpawnPill();
            }

            for (int i = Pills.Count - 1; i >= 0; i--)
            {
                var p = Pills[i];
                p.Y += p.Speed;
                if (p.Y > FieldHeight)
                    Pills.RemoveAt(i);
            }

            if (_msLeft <= 0)
                _ = StopRoundAsync();
        }

        private void SpawnPill()
        {
            var size = _rng.Next(56, 78);
            var x = _rng.NextDouble() * Math.Max(0, FieldWidth - size);
            var speed = 2.2 + _rng.NextDouble() * 3.8;
            Pills.Add(new FallingPill(++_idCounter, x, -size, speed, size));
        }

        private async Task StopRoundAsync()
        {
            if (_gameTimer is not null)
            {
                _gameTimer.Stop();
                _gameTimer.Tick -= OnTick;
            }
            IsRunning = false;
            Pills.Clear();
            await _progress.SaveGameBestScoreAsync(Score);
            BestScore = await _progress.GetGameBestScoreAsync();
        }
    }
}
