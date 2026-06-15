using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows.Media;

namespace GraphApp
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<string> Functions { get; } = new()
        {
            "sin(x)",
            "cos(x)",
            "exp(x)"
        };

        private string _selectedFunction = "sin(x)";
        private double _coefficient = 1.0;
        private double _xMin = -5.0;
        private double _xMax = 5.0;
        private string _statusMessage = string.Empty;
        private PointCollection _graphPoints = new();
        private bool _isDrawing;

        public string SelectedFunction
        {
            get => _selectedFunction;
            set { _selectedFunction = value; OnPropertyChanged(); }
        }

        public double Coefficient
        {
            get => _coefficient;
            set { _coefficient = value; OnPropertyChanged(); }
        }

        public double XMin
        {
            get => _xMin;
            set { _xMin = value; OnPropertyChanged(); }
        }

        public double XMax
        {
            get => _xMax;
            set { _xMax = value; OnPropertyChanged(); }
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set { _statusMessage = value; OnPropertyChanged(); }
        }

        public PointCollection GraphPoints
        {
            get => _graphPoints;
            set { _graphPoints = value; OnPropertyChanged(); }
        }

        public ObservableCollection<GraphData> History { get; } = new();

        public ICommand DrawGraphCommand { get; }

        public MainViewModel()
        {
            DrawGraphCommand = new RelayCommand(_ => DrawGraph(), _ => !_isDrawing);
            _ = LoadHistoryAsync();
        }

        private async void DrawGraph()
        {
            if (_isDrawing) return;
            _isDrawing = true;

            try
            {
                var points = new PointCollection();
                double step = (XMax - XMin) / 1000;

                double scaleX = 650 / (XMax - XMin);
                double scaleY = 100;
                double offsetY = 225;

                for (double x = XMin; x <= XMax; x += step)
                {
                    double y = CalculateFunction(x);

                    double screenX = (x - XMin) * scaleX;
                    double screenY = offsetY - y * scaleY;

                    if (screenY >= 0 && screenY <= 450 && !double.IsNaN(screenY) && !double.IsInfinity(screenY))
                    {
                        points.Add(new System.Windows.Point(screenX, screenY));
                    }
                }

                GraphPoints = points;

                var data = new GraphData
                {
                    FunctionType = SelectedFunction,
                    Coefficient = Coefficient,
                    XMin = XMin,
                    XMax = XMax,
                    StartTime = DateTime.Now,
                    DataPoints = $"Точек: {points.Count}"
                };

                await DatabaseService.SaveGraphAsync(data);
                StatusMessage = $"{SelectedFunction} с коэф. {Coefficient} | x∈[{XMin},{XMax}] | {DateTime.Now:HH:mm:ss}";
                await LoadHistoryAsync();
            }
            catch (Exception ex)
            {
                StatusMessage = $"Ошибка: {ex.Message}";
            }
            finally
            {
                _isDrawing = false;
            }
        }

        private double CalculateFunction(double x)
        {
            double arg = Coefficient * x;

            return SelectedFunction switch
            {
                "sin(x)" => Math.Sin(arg),
                "cos(x)" => Math.Cos(arg),
                "exp(x)" => Math.Exp(arg),
                _ => 0
            };
        }

        private async Task LoadHistoryAsync()
        {
            try
            {
                var history = await DatabaseService.GetHistoryAsync(20);
                History.Clear();
                foreach (var item in history)
                {
                    History.Add(item);
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"Ошибка загрузки истории: {ex.Message}";
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}