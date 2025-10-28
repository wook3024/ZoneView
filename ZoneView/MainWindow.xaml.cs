using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace ZoneView;

public class Actor : INotifyPropertyChanged
{
    private double _x, _y, _direction, _speed;
    public int Id { get; set; }
    public string Name { get; set; }

    public double X { get => _x; set { _x = value; OnPropertyChanged(); } }
    public double Y { get => _y; set { _y = value; OnPropertyChanged(); } }

    public Point? TargetPosition { get; set; } = null;

    public double Direction { get => _direction; set { _direction = value; OnPropertyChanged(); } }
    public double Speed { get => _speed; set { _speed = value; OnPropertyChanged(); } }

    public event PropertyChangedEventHandler PropertyChanged;
    protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}

public class Zone
{
    public int Id { get; set; }
    public string Name { get; set; }
    public ObservableCollection<Actor> Actors { get; set; } = new();
}

public partial class MainWindow : Window
{
    private const double WorldWidth = 2000;
    private const double WorldHeight = 1500;

    private readonly List<Zone> _zones;
    private readonly DispatcherTimer _timer;
    private readonly ObservableCollection<Actor> _currentZoneActors;
    private readonly ICollectionView _actorCollectionView;

    private readonly ScaleTransform _scaleTransform;
    private readonly TranslateTransform _translateTransform;
    private Point? _panStartPoint;
    private Point _panStartTransform;
    private bool _isPanning;
    private bool _isFollowingActor;

    public MainWindow()
    {
        InitializeComponent();
        _zones = CreateMockData();
        ZoneListBox.ItemsSource = _zones;

        _currentZoneActors = new ObservableCollection<Actor>();
        _actorCollectionView = CollectionViewSource.GetDefaultView(_currentZoneActors);
        ActorListView.ItemsSource = _actorCollectionView;
        _actorCollectionView.Filter = FilterActors;

        var transformGroup = new TransformGroup();
        _scaleTransform = new ScaleTransform(1, 1);
        _translateTransform = new TranslateTransform(0, 0);
        transformGroup.Children.Add(_scaleTransform);
        transformGroup.Children.Add(_translateTransform);
        ActorCanvas.RenderTransform = transformGroup;

        _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(33) }; // ~30 FPS
        _timer.Tick += Timer_Tick;
        _timer.Start();
    }

    private List<Zone> CreateMockData()
    {
        var zones = new List<Zone>();
        var random = new Random();
        for (var i = 1; i <= 5; i++)
        {
            var zone = new Zone { Id = i, Name = $"Zone {i}" };
            for (var j = 1; j <= 50; j++)
            {
                zone.Actors.Add(new Actor
                {
                    Id = (i * 100) + j, Name = $"Actor {j}",
                    X = random.Next(0, (int)WorldWidth), Y = random.Next(0, (int)WorldHeight),
                    Direction = random.Next(0, 360), Speed = random.Next(1, 4)
                });
            }
            zones.Add(zone);
        }
        return zones;
    }

    private void Timer_Tick(object sender, EventArgs e)
    {
        if (ZoneListBox.SelectedItem is not Zone selectedZone) return;
        UpdateActors(selectedZone);
        if (_isFollowingActor) UpdateCamera();
        DrawScene(selectedZone);
    }

    private void UpdateActors(Zone zone)
    {
        var random = new Random();
        foreach (var actor in zone.Actors)
        {
            if (actor.TargetPosition.HasValue)
            {
                var target = actor.TargetPosition.Value;
                var vectorX = target.X - actor.X;
                var vectorY = target.Y - actor.Y;
                var distance = Math.Sqrt(vectorX * vectorX + vectorY * vectorY);

                if (distance < actor.Speed)
                {
                    actor.TargetPosition = null; // Arrived
                }
                else
                {
                    actor.Direction = Math.Atan2(vectorY, vectorX) * 180 / Math.PI;
                }
            }
            else
            {
                if (random.Next(0, 20) > 18) actor.Direction += random.Next(-25, 26);
            }

            var rad = actor.Direction * Math.PI / 180;
            actor.X += Math.Cos(rad) * actor.Speed;
            actor.Y += Math.Sin(rad) * actor.Speed;

            if (actor.X < 0 || actor.X > WorldWidth) { actor.X = Math.Clamp(actor.X, 0, WorldWidth); actor.Direction += 180; }
            if (actor.Y < 0 || actor.Y > WorldHeight) { actor.Y = Math.Clamp(actor.Y, 0, WorldHeight); actor.Direction += 180; }
        }
    }

    private void UpdateCamera()
    {
        if (ActorListView.SelectedItem is not Actor selectedActor) return;

        var targetX = -selectedActor.X * _scaleTransform.ScaleX + ActorCanvas.ActualWidth / 2;
        var targetY = -selectedActor.Y * _scaleTransform.ScaleY + ActorCanvas.ActualHeight / 2;

        var clampedTarget = ClampCamera(new Point(targetX, targetY));

        _translateTransform.X += (clampedTarget.X - _translateTransform.X) * 0.1;
        _translateTransform.Y += (clampedTarget.Y - _translateTransform.Y) * 0.1;
    }

    private Point ClampCamera(Point target)
    {
        double minX = ActorCanvas.ActualWidth - (WorldWidth * _scaleTransform.ScaleX);
        double minY = ActorCanvas.ActualHeight - (WorldHeight * _scaleTransform.ScaleY);
        minX = Math.Min(minX, 0);
        minY = Math.Min(minY, 0);

        return new Point(
            Math.Clamp(target.X, minX, 0),
            Math.Clamp(target.Y, minY, 0)
        );
    }

    private void DrawScene(Zone zone)
    {
        ActorCanvas.Children.Clear();
        DrawGrid();
        DrawActors(zone);
    }

    private void DrawGrid()
    {
        const int gridSpacing = 100;
        var gridBrush = (Brush)FindResource("GridLineColor");
        double thickness = 1.0 / _scaleTransform.ScaleX; // Dynamic thickness

        for (double x = 0; x <= WorldWidth; x += gridSpacing)
        {
            var line = new Line
            {
                X1 = x, Y1 = 0,
                X2 = x, Y2 = WorldHeight,
                Stroke = gridBrush,
                StrokeThickness = thickness
            };
            ActorCanvas.Children.Add(line);
        }
        for (double y = 0; y <= WorldHeight; y += gridSpacing)
        {
            var line = new Line
            {
                X1 = 0, Y1 = y,
                X2 = WorldWidth, Y2 = y,
                Stroke = gridBrush,
                StrokeThickness = thickness
            };
            ActorCanvas.Children.Add(line);
        }
    }

    private void DrawActors(Zone zone)
    {
        var selectedActor = ActorListView.SelectedItem as Actor;

        foreach (var actor in zone.Actors)
        {
            bool isSelected = actor == selectedActor;
            var actorSize = isSelected ? 12 : 10;
            var halfActorSize = actorSize / 2.0;

            if (actor.TargetPosition.HasValue)
            {
                var targetLine = new Line
                {
                    X1 = actor.X + halfActorSize, Y1 = actor.Y + halfActorSize,
                    X2 = actor.TargetPosition.Value.X + halfActorSize, Y2 = actor.TargetPosition.Value.Y + halfActorSize,
                    Stroke = (Brush)FindResource("AccentColor"), StrokeThickness = 1, StrokeDashArray = new DoubleCollection { 4, 2 }
                };
                ActorCanvas.Children.Add(targetLine);
            }

            var actorShape = new Ellipse
            {
                Width = actorSize, Height = actorSize,
                Fill = isSelected ? (Brush)FindResource("SelectedActorColor") : (Brush)FindResource("ActorColor"),
                Stroke = isSelected ? Brushes.Black : Brushes.Transparent, StrokeThickness = 1, Tag = actor
            };
            Canvas.SetLeft(actorShape, actor.X);
            Canvas.SetTop(actorShape, actor.Y);
            ActorCanvas.Children.Add(actorShape);

            var rad = actor.Direction * Math.PI / 180;
            var directionLine = new Line
            {
                X1 = actor.X + halfActorSize, Y1 = actor.Y + halfActorSize,
                X2 = actor.X + halfActorSize + Math.Cos(rad) * (actorSize + 5),
                Y2 = actor.Y + halfActorSize + Math.Sin(rad) * (actorSize + 5),
                Stroke = (Brush)FindResource("DirectionLineColor"), StrokeThickness = 2
            };
            ActorCanvas.Children.Add(directionLine);
        }
    }

    private Point GetMousePositionOnCanvas(MouseEventArgs e) => e.GetPosition(ActorCanvas);

    private void ActorCanvas_MouseWheel(object sender, MouseWheelEventArgs e)
    {
        var position = GetMousePositionOnCanvas(e);
        var scale = e.Delta > 0 ? 1.1 : 1 / 1.1;
        var newScaleX = _scaleTransform.ScaleX * scale;
        var newScaleY = _scaleTransform.ScaleY * scale;

        if (newScaleX < 0.1 || newScaleX > 5) return; // Zoom limits

        _scaleTransform.ScaleX = newScaleX;
        _scaleTransform.ScaleY = newScaleY;

        var newTranslateX = position.X - (position.X - _translateTransform.X) * scale;
        var newTranslateY = position.Y - (position.Y - _translateTransform.Y) * scale;
        var clamped = ClampCamera(new Point(newTranslateX, newTranslateY));
        _translateTransform.X = clamped.X;
        _translateTransform.Y = clamped.Y;

        _isFollowingActor = false;
        FollowActorCheckBox.IsChecked = false;
    }

    private void ActorCanvas_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        var canvas = (UIElement)sender;
        var clickPoint = GetMousePositionOnCanvas(e);

        HitTestResult hitTestResult = VisualTreeHelper.HitTest(ActorCanvas, clickPoint);
        if (hitTestResult != null && hitTestResult.VisualHit is FrameworkElement fe && fe.Tag is Actor clickedActor)
        {
            ActorListView.SelectedItem = clickedActor;
            _isPanning = false;
        }
        else
        {
            _panStartPoint = clickPoint;
            _panStartTransform = new Point(_translateTransform.X, _translateTransform.Y);
            _isPanning = true;
            canvas.CaptureMouse();
        }
    }

    private void ActorCanvas_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        var canvas = (UIElement)sender;
        canvas.ReleaseMouseCapture();
        _isPanning = false;
        _panStartPoint = null;
    }

    private void ActorCanvas_MouseMove(object sender, MouseEventArgs e)
    {
        if (!_isPanning || !_panStartPoint.HasValue) return;

        var currentPoint = GetMousePositionOnCanvas(e);
        var delta = currentPoint - _panStartPoint.Value;
        var newTranslateX = _panStartTransform.X + delta.X;
        var newTranslateY = _panStartTransform.Y + delta.Y;

        var clamped = ClampCamera(new Point(newTranslateX, newTranslateY));
        _translateTransform.X = clamped.X;
        _translateTransform.Y = clamped.Y;

        _isFollowingActor = false;
        FollowActorCheckBox.IsChecked = false;
    }

    private void ActorCanvas_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (ActorListView.SelectedItem is not Actor selectedActor) return;
        var worldPoint = ActorCanvas.RenderTransform.Inverse.Transform(GetMousePositionOnCanvas(e));
        selectedActor.TargetPosition = worldPoint;
    }

    private void ZoneListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (ZoneListBox.SelectedItem is not Zone selectedZone) return;
        _currentZoneActors.Clear();
        foreach (var actor in selectedZone.Actors) _currentZoneActors.Add(actor);
        _actorCollectionView.Refresh();
        DrawScene(selectedZone);
    }

    private void ActorListView_SelectionChanged(object sender, SelectionChangedEventArgs e) { if (ZoneListBox.SelectedItem is Zone zone) DrawScene(zone); }

    private void FollowActorCheckBox_Changed(object sender, RoutedEventArgs e)
    {
        _isFollowingActor = FollowActorCheckBox.IsChecked == true;
    }

    private void Speed_LostFocus(object sender, RoutedEventArgs e)
    {
        if (ActorListView.SelectedItem is not Actor selectedActor) return;
        if (sender is not TextBox speedTextBox) return;

        if (double.TryParse(speedTextBox.Text, out var newSpeed) && newSpeed >= 0)
        {
            selectedActor.Speed = newSpeed;
        }
        else
        {
            speedTextBox.Text = selectedActor.Speed.ToString();
        }
    }

    private void SearchActorTextBox_TextChanged(object sender, TextChangedEventArgs e) { if (_actorCollectionView != null) _actorCollectionView.Refresh(); }
    private bool FilterActors(object item)
    {
        if (item is not Actor actor) return false;
        var searchText = SearchActorTextBox.Text;
        if (string.IsNullOrEmpty(searchText) || searchText == "Search...") return true;
        return actor.Name.Contains(searchText, StringComparison.OrdinalIgnoreCase) || actor.Id.ToString().Contains(searchText);
    }

    private void SearchActorTextBox_GotFocus(object sender, RoutedEventArgs e)
    {
        if (SearchActorTextBox.Text != "Search...") return;
        SearchActorTextBox.Text = "";
        SearchActorTextBox.Foreground = (Brush)FindResource("ForegroundColor");
    }

    private void SearchActorTextBox_LostFocus(object sender, RoutedEventArgs e)
    {
        if (!string.IsNullOrWhiteSpace(SearchActorTextBox.Text)) return;
        SearchActorTextBox.Text = "Search...";
        SearchActorTextBox.Foreground = (Brush)FindResource("MutedForegroundColor");
    }
}