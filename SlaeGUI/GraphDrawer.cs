using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Media;
using System;
using Slae;

namespace SlaeGUI
{
    public class GraphDrawer
    {
        private readonly Canvas _canvas;
        private readonly double _midX;
        private readonly double _midY;
        private const double Scale = 25.0; 

        public GraphDrawer(Canvas canvas)
        {
            _canvas = canvas;
            _midX = canvas.Width / 2;
            _midY = canvas.Height / 2;
        }

        public void Clear()
        {
            _canvas.Children.Clear();
        }

        public void DrawAxes()
        {
            var axisX = new Line { 
                StartPoint = new Point(0, _midY), 
                EndPoint = new Point(_canvas.Width, _midY), 
                Stroke = Brushes.LightGray, 
                StrokeThickness = 1 
            };
            var axisY = new Line { 
                StartPoint = new Point(_midX, 0), 
                EndPoint = new Point(_midX, _canvas.Height), 
                Stroke = Brushes.LightGray, 
                StrokeThickness = 1 
            };
            _canvas.Children.Add(axisX);
            _canvas.Children.Add(axisY);
        }

        // Малювання геометричної інтерпретації для систем 2x2
        public void DrawSystem(LinearSystem sys)
        {
            if (sys.N != 2) return;

            // Очищаємо полотно і малюємо осі координат
            Clear();
            DrawAxes();

            // Для кожного рівняння виду ax + by = c знаходимо дві точки на межах графіка
            // Рівняння прямої: y = (c - ax) / b
            double a1 = sys.Matrix[0, 0], b1 = sys.Matrix[0, 1], c1 = sys.Vector[0];
            double a2 = sys.Matrix[1, 0], b2 = sys.Matrix[1, 1], c2 = sys.Vector[1];

            double det = a1 * b2 - a2 * b1;

            if (Math.Abs(det) > 1e-9) 
            {
                double exactX = (c1 * b2 - c2 * b1) / det;
                double exactY = (a1 * c2 - a2 * c1) / det;

                DrawLineForEquation(a1, b1, c1, Brushes.Blue);
                DrawLineForEquation(a2, b2, c2, Brushes.Red);

                MarkPoint(exactX, exactY, $"({Math.Round(exactX, 2)}; {Math.Round(exactY, 2)})");
            }
            else
            {
                DrawLineForEquation(a1, b1, c1, Brushes.Blue);
                DrawLineForEquation(a2, b2, c2, Brushes.Red);
            }
        }

        private void DrawLineForEquation(double a, double b, double c, IBrush color)
        {
            if (Math.Abs(b) > 0.0001)
            {
                double x1 = -10, y1 = (c - a * x1) / b;
                double x2 = 10, y2 = (c - a * x2) / b;
                AddLine(x1, y1, x2, y2, color);
            }
            else if (Math.Abs(a) > 0.0001)
            {
                double x = c / a;
                AddLine(x, -10, x, 10, color);
            }
        }

        private void AddLine(double x1, double y1, double x2, double y2, IBrush color)
        {
            var line = new Line
            {
                StartPoint = new Point(_midX + x1 * Scale, _midY - y1 * Scale),
                EndPoint = new Point(_midX + x2 * Scale, _midY - y2 * Scale),
                Stroke = color,
                StrokeThickness = 2
            };
            _canvas.Children.Add(line);
        }

        private void MarkPoint(double x, double y, string label)
        {
            double canvasX = _midX + x * Scale;
            double canvasY = _midY - y * Scale;

            var ellipse = new Ellipse { Width = 6, Height = 6, Fill = Brushes.Black };
            Canvas.SetLeft(ellipse, canvasX - 3);
            Canvas.SetTop(ellipse, canvasY - 3);
            _canvas.Children.Add(ellipse);

            var text = new TextBlock
            {
                Text = label,
                Foreground = Brushes.Black,
                FontWeight = FontWeight.Bold,
                Background = Brushes.White 
            };
            Canvas.SetLeft(text, canvasX + 5);
            Canvas.SetTop(text, canvasY - 20);
            _canvas.Children.Add(text);
        }
    }
}