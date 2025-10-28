using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace ZoneViewFormsApp
{
    public class Actor : INotifyPropertyChanged
    {
        private double _x, _y, _direction, _speed;
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        // Derived properties for display
        public string PositionString => $@"({X:F2}, {Y:F2})";
        public string DirectionString => $@"{Direction:F2}°";

        public double X { get => _x; set { _x = value; OnPropertyChanged(); OnPropertyChanged(nameof(PositionString)); } }
        public double Y { get => _y; set { _y = value; OnPropertyChanged(); OnPropertyChanged(nameof(PositionString)); } }

        public PointF? TargetPosition { get; set; } = null;

        public double Direction { get => _direction; set { _direction = value; OnPropertyChanged(); OnPropertyChanged(nameof(DirectionString)); } }
        public double Speed { get => _speed; set { _speed = value; OnPropertyChanged(); } }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged([System.Runtime.CompilerServices.CallerMemberName] string? propertyName = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    public class Zone
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public BindingList<Actor> Actors { get; set; } = new BindingList<Actor>();
    }

    public partial class Form1 : Form
    {
        private const double WorldWidth = 2000;
        private const double WorldHeight = 1500;

        private readonly List<Zone> _zones;
        private readonly System.Windows.Forms.Timer _timer;
        private readonly BindingList<Actor> _currentZoneActors;
        private readonly BindingSource _actorBindingSource;

        private readonly Matrix _transformMatrix;
        private Point _panStartPoint;
        private bool _isPanning;
        private bool _isFollowingActor;

        public Form1()
        {
            InitializeComponent();

            // Initialize readonly fields in the constructor
            _zones = CreateMockData();
            _currentZoneActors = new BindingList<Actor>();
            _actorBindingSource = new BindingSource { DataSource = _currentZoneActors };
            _transformMatrix = new Matrix();
            _timer = new System.Windows.Forms.Timer { Interval = 33 };

            // Event subscriptions and initial setup
            typeof(Panel).InvokeMember("DoubleBuffered",
                System.Reflection.BindingFlags.SetProperty | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic,
                null, actorCanvasPanel, new object[] { true });

            zoneListBox.DataSource = _zones;
            zoneListBox.DisplayMember = "Name";

            actorListView.VirtualMode = true;
            actorListView.RetrieveVirtualItem += ActorListView_RetrieveVirtualItem;

            BindActorDetails();

            _timer.Tick += Timer_Tick;
            _timer.Start();

            if (zoneListBox.Items.Count > 0) zoneListBox.SelectedIndex = 0;
        }

        private void BindActorDetails()
        {
            actorIdLabel.DataBindings.Add("Text", _actorBindingSource, "Id", true, DataSourceUpdateMode.Never, "N/A");
            actorNameLabel.DataBindings.Add("Text", _actorBindingSource, "Name", true, DataSourceUpdateMode.Never, "N/A");
            actorSpeedTextBox.DataBindings.Add("Text", _actorBindingSource, "Speed", true, DataSourceUpdateMode.OnValidation, "0");

            _actorBindingSource.CurrentChanged += (sender, e) => UpdateDetails();
            UpdateDetails();
        }

        private void UpdateDetails()
        {
            if (_actorBindingSource.Current is Actor currentActor)
            {
                actorPositionLabel.Text = currentActor.PositionString;
                actorDirectionLabel.Text = currentActor.DirectionString;
            }
            else
            {
                actorIdLabel.Text = "N/A";
                actorNameLabel.Text = "N/A";
                actorPositionLabel.Text = "";
                actorDirectionLabel.Text = "";
                actorSpeedTextBox.Text = "";
            }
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

        private void Timer_Tick(object? sender, EventArgs e)
        {
            if (zoneListBox.SelectedItem is not Zone selectedZone) return;
            UpdateActors(selectedZone);
            if (_isFollowingActor) UpdateCamera();
            actorCanvasPanel.Invalidate();
            if (_actorBindingSource.Current is Actor) UpdateDetails();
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
                    if (Math.Sqrt(vectorX * vectorX + vectorY * vectorY) < actor.Speed) actor.TargetPosition = null;
                    else actor.Direction = Math.Atan2(vectorY, vectorX) * 180 / Math.PI;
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
            if (_actorBindingSource.Current is not Actor selectedActor) return;
            float scale = _transformMatrix.Elements[0];
            var target = new PointF((float)(-selectedActor.X * scale + actorCanvasPanel.Width / 2.0), (float)(-selectedActor.Y * scale + actorCanvasPanel.Height / 2.0));
            var clamped = ClampCamera(target);
            _transformMatrix.Elements[4] += (clamped.X - _transformMatrix.Elements[4]) * 0.1f;
            _transformMatrix.Elements[5] += (clamped.Y - _transformMatrix.Elements[5]) * 0.1f;
        }

        private PointF ClampCamera(PointF target)
        {
            float scale = _transformMatrix.Elements[0];
            float minX = actorCanvasPanel.Width - (float)(WorldWidth * scale);
            float minY = actorCanvasPanel.Height - (float)(WorldHeight * scale);
            return new PointF(Math.Clamp(target.X, Math.Min(minX, 0), 0), Math.Clamp(target.Y, Math.Min(minY, 0), 0));
        }

        private void ActorCanvasPanel_Paint(object? sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var saved = e.Graphics.Transform;
            e.Graphics.Transform = _transformMatrix;
            DrawGrid(e.Graphics);
            if (zoneListBox.SelectedItem is Zone zone) DrawActors(e.Graphics, zone);
            e.Graphics.Transform = saved;
        }

        private void DrawGrid(Graphics g)
        {
            const int gridSpacing = 100;
            using var gridPen = new Pen(ColorTranslator.FromHtml("#E0E0E0"), 1.0f / _transformMatrix.Elements[0]);
            for (float x = 0; x <= WorldWidth; x += gridSpacing) g.DrawLine(gridPen, x, 0, x, (float)WorldHeight);
            for (float y = 0; y <= WorldHeight; y += gridSpacing) g.DrawLine(gridPen, 0, y, (float)WorldWidth, y);
        }

        private void DrawActors(Graphics g, Zone zone)
        {
            var selectedActor = _actorBindingSource.Current as Actor;
            using var actorBrush = new SolidBrush(ColorTranslator.FromHtml("#1E88E5"));
            using var selectedActorBrush = new SolidBrush(ColorTranslator.FromHtml("#FBC02D"));
            using var directionPen = new Pen(ColorTranslator.FromHtml("#E53935"), 2);
            using var targetPen = new Pen(ColorTranslator.FromHtml("#007ACC"), 1) { DashStyle = DashStyle.Dash };

            foreach (var actor in zone.Actors)
            {
                bool isSelected = actor == selectedActor;
                float actorSize = isSelected ? 12 : 10;
                var actorRect = new RectangleF((float)actor.X - actorSize / 2, (float)actor.Y - actorSize / 2, actorSize, actorSize);

                if (actor.TargetPosition.HasValue)
                {
                    g.DrawLine(targetPen, new PointF((float)actor.X, (float)actor.Y), actor.TargetPosition.Value);
                }

                g.FillEllipse(isSelected ? selectedActorBrush : actorBrush, actorRect);
                if (isSelected) g.DrawEllipse(Pens.Black, actorRect);

                var rad = actor.Direction * Math.PI / 180;
                var center = new PointF((float)actor.X, (float)actor.Y);
                g.DrawLine(directionPen, center, new PointF(center.X + (float)Math.Cos(rad) * 15, center.Y + (float)Math.Sin(rad) * 15));
            }
        }

        private void zoneListBox_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (zoneListBox.SelectedItem is not Zone selectedZone) return;
            _currentZoneActors.Clear();
            selectedZone.Actors.ToList().ForEach(actor => _currentZoneActors.Add(actor));
            searchActorTextBox_TextChanged(sender, e);
            actorCanvasPanel.Invalidate();
        }

        private void ActorListView_RetrieveVirtualItem(object? sender, RetrieveVirtualItemEventArgs e)
        {
            if (e.ItemIndex < 0 || e.ItemIndex >= _actorBindingSource.Count) return;
            if (_actorBindingSource[e.ItemIndex] is Actor actor) e.Item = new ListViewItem(new[] { actor.Id.ToString(), actor.Name }) { Tag = actor };
        }

        private void actorListView_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (actorListView.SelectedIndices.Count <= 0) return;
            int virtualIndex = actorListView.SelectedIndices[0];
            if (virtualIndex < 0 || virtualIndex >= _actorBindingSource.Count) return;
            if (_actorBindingSource[virtualIndex] is Actor selectedActor)
            {
                int sourceIndex = _currentZoneActors.IndexOf(selectedActor);
                if (sourceIndex != -1) _actorBindingSource.Position = sourceIndex;
            }
            actorCanvasPanel.Invalidate();
        }

        private void searchActorTextBox_TextChanged(object? sender, EventArgs e)
        {
            var filterText = searchActorTextBox.Text;
            var sourceList = _currentZoneActors;

            var filteredList = (string.IsNullOrEmpty(filterText) || filterText == "Search...")
                ? new BindingList<Actor>(sourceList.ToList())
                : new BindingList<Actor>(sourceList.Where(a => a.Name.Contains(filterText, StringComparison.OrdinalIgnoreCase) || a.Id.ToString().Contains(filterText)).ToList());

            _actorBindingSource.DataSource = filteredList;
            actorListView.VirtualListSize = filteredList.Count;
            actorListView.Invalidate();
        }

        private void searchActorTextBox_GotFocus(object? sender, EventArgs e) { if (searchActorTextBox.Text == "Search...") { searchActorTextBox.Text = ""; searchActorTextBox.ForeColor = Color.Black; } }
        private void searchActorTextBox_LostFocus(object? sender, EventArgs e) { if (string.IsNullOrWhiteSpace(searchActorTextBox.Text)) { searchActorTextBox.Text = "Search..."; searchActorTextBox.ForeColor = Color.Gray; } }
        private void followActorCheckBox_CheckedChanged(object? sender, EventArgs e) => _isFollowingActor = followActorCheckBox.Checked;

        private void actorSpeedTextBox_Leave(object? sender, EventArgs e)
        {
            if (_actorBindingSource.Current is not Actor actor) return;
            if (double.TryParse(actorSpeedTextBox.Text, out var speed) && speed >= 0) actor.Speed = speed;
            else actorSpeedTextBox.Text = actor.Speed.ToString();
        }

        private void actorCanvasPanel_MouseWheel(object? sender, MouseEventArgs e)
        {
            var worldPos = GetMouseWorldPosition(e.Location);
            float scaleFactor = e.Delta > 0 ? 1.1f : 1 / 1.1f;
            if (_transformMatrix.Elements[0] * scaleFactor < 0.1f || _transformMatrix.Elements[0] * scaleFactor > 5f) return;

            _transformMatrix.Translate(-worldPos.X, -worldPos.Y, MatrixOrder.Append);
            _transformMatrix.Scale(scaleFactor, scaleFactor, MatrixOrder.Append);
            _transformMatrix.Translate(worldPos.X, worldPos.Y, MatrixOrder.Append);

            var clamped = ClampCamera(new PointF(_transformMatrix.Elements[4], _transformMatrix.Elements[5]));
            _transformMatrix.Elements[4] = clamped.X;
            _transformMatrix.Elements[5] = clamped.Y;

            _isFollowingActor = false; followActorCheckBox.Checked = false;
            actorCanvasPanel.Invalidate();
        }

        private void actorCanvasPanel_MouseDown(object? sender, MouseEventArgs e)
        {
            var worldPos = GetMouseWorldPosition(e.Location);
            if (e.Button == MouseButtons.Left)
            {
                var clickedActor = _currentZoneActors.FirstOrDefault(a => new RectangleF((float)a.X - 5, (float)a.Y - 5, 10, 10).Contains(worldPos));
                if (clickedActor != null)
                {
                    int index = -1;
                    for (int i = 0; i < _actorBindingSource.Count; i++)
                    {
                        if (_actorBindingSource[i] == clickedActor)
                        {
                            index = i;
                            break;
                        }
                    }
                    if (index != -1) actorListView.SelectedIndices.Add(index);
                }
                else
                {
                    _isPanning = true;
                    _panStartPoint = e.Location;
                }
            }
            else if (e.Button == MouseButtons.Right && _actorBindingSource.Current is Actor selectedActor)
            {
                selectedActor.TargetPosition = worldPos;
            }
        }

        private void actorCanvasPanel_MouseUp(object? sender, MouseEventArgs e) => _isPanning = false;

        private void actorCanvasPanel_MouseMove(object? sender, MouseEventArgs e)
        {
            if (!_isPanning) return;
            var delta = new Point(e.Location.X - _panStartPoint.X, e.Location.Y - _panStartPoint.Y);
            var currentScale = _transformMatrix.Elements[0];
            _transformMatrix.Translate(delta.X / currentScale, delta.Y / currentScale, MatrixOrder.Append);
            var clamped = ClampCamera(new PointF(_transformMatrix.Elements[4], _transformMatrix.Elements[5]));
            _transformMatrix.Elements[4] = clamped.X;
            _transformMatrix.Elements[5] = clamped.Y;
            _panStartPoint = e.Location;
            _isFollowingActor = false; followActorCheckBox.Checked = false;
            actorCanvasPanel.Invalidate();
        }

        private PointF GetMouseWorldPosition(Point screenPoint)
        {
            var inverseMatrix = _transformMatrix.Clone();
            inverseMatrix.Invert();
            var points = new PointF[] { screenPoint };
            inverseMatrix.TransformPoints(points);
            return points[0];
        }
    }
}
