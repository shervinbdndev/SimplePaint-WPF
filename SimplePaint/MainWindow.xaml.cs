using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace SimplePaint
{
    public partial class MainWindow : Window
    {
        private bool _isDrawing;
        private Point _lastPoint;
        private Brush _currentBrush = Brushes.Black;

        public MainWindow()
        {
            InitializeComponent();
        }

        
        private void Color_Select(object sender, MouseButtonEventArgs e)
        {
            if (sender is System.Windows.Controls.Border border)
            {
                _currentBrush = border.Background;
            }
        }

        
        private void Canvas_MouseDown(object sender, MouseButtonEventArgs e)
        {
            _isDrawing = true;
            _lastPoint = e.GetPosition(DrawCanvas);
        }

        
        private void Canvas_MouseMove(object sender, MouseEventArgs e)
        {
            if (!_isDrawing) return;

            Point currentPoint = e.GetPosition(DrawCanvas);

            var line = new Line
            {
                X1 = _lastPoint.X,
                Y1 = _lastPoint.Y,
                X2 = currentPoint.X,
                Y2 = currentPoint.Y,
                Stroke = _currentBrush,
                StrokeThickness = 3,
                StrokeStartLineCap = PenLineCap.Round,
                StrokeEndLineCap = PenLineCap.Round
            };

            DrawCanvas.Children.Add(line);
            _lastPoint = currentPoint;
        }

        
        private void Canvas_MouseUp(object sender, MouseButtonEventArgs e)
        {
            _isDrawing = false;
        }
    }
}