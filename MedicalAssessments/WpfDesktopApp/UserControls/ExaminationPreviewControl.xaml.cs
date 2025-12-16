using Core.Entities;
using Core.Extensions;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfDesktopApp.UserControls
{
    /// <summary>
    /// Interaction logic for ExaminationPreviewControl.xaml
    /// </summary>
    public partial class ExaminationPreviewControl : UserControl
    {
        public ExaminationPreviewControl()
        {
            InitializeComponent();
        }
        public static DependencyProperty DataStreamsProperty = DependencyProperty.Register(nameof(DataStreams), typeof(List<DataStream>), typeof(ExaminationPreviewControl),
      new PropertyMetadata(new List<DataStream>(), OnMovesChanged));

        public IList<DataStream> DataStreams
        {
            get => (IList<DataStream>)GetValue(DataStreamsProperty);
            set => SetValue(DataStreamsProperty, value);
        }

        private static void OnMovesChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
        {
            var ctrl = (ExaminationPreviewControl)dependencyObject;
            ctrl.InvalidateVisual();
        }

        private static readonly Pen[] Pens = [
            new Pen(new SolidColorBrush(Colors.Red),        1.0d),
            new Pen(new SolidColorBrush(Colors.Orange),     1.0d),
            new Pen(new SolidColorBrush(Colors.Yellow),     1.0d),
            new Pen(new SolidColorBrush(Colors.Green),      1.0d),
            new Pen(new SolidColorBrush(Colors.Blue),       1.0d),
            new Pen(new SolidColorBrush(Colors.DarkBlue),   1.0d),
            new Pen(new SolidColorBrush(Colors.Violet),     1.0d),
            new Pen(new SolidColorBrush(Colors.DarkViolet), 1.0d),
            new Pen(new SolidColorBrush(Colors.Black),      1.0d),
            new Pen(new SolidColorBrush(Colors.White),      1.0d),
            new Pen(new SolidColorBrush(Colors.Gray),       1.0d),
            new Pen(new SolidColorBrush(Colors.Magenta),    1.0d),
            new Pen(new SolidColorBrush(Colors.Olive),      1.0d),
            new Pen(new SolidColorBrush(Colors.DarkGreen),  1.0d),
            new Pen(new SolidColorBrush(Colors.Peru),       1.0d),
            new Pen(new SolidColorBrush(Colors.Aqua),       1.0d)
        ];

        protected override void OnRender(DrawingContext drawingContext)
        {
            DrawDataStreams(drawingContext);
        }

        private double _scaleX = 1.0;
        private double _scaleY = 1.0;
        private double _offsetX = 1.0;
        private double _offsetY = 1.0;

        private int _streamCount = 0;

        double ScaleX(double x) => (x + _offsetX) * _scaleX;
        double ScaleY(double y, int idx) => ActualHeight - (ActualHeight * idx / _streamCount) - ((y + _offsetY) * _scaleY);

        private void DrawDataStreams(DrawingContext context)
        {
            // TODO: draw all streams
            if (DataStreams == null || DataStreams.Count == 0)
                return;
            _streamCount = DataStreams.Count;
            for(int i  = 0; i < _streamCount; i++)
            {
                DrawDataStream(context, DataStreams[i], i);
            }
        }

        private void DrawDataStream(DrawingContext context, DataStream dataStream, int streamIndex)
        {
            var data = dataStream.Values.ParseToDecimalList(';');

            var stepWidth = ActualWidth / (double)data.Count;

            var left = 0;
            var right = stepWidth * data.Count;

            var bottom = (double)data.Min();
            var top = (double)data.Max();

            var width = (double)(right - left);
            var height = (double)(top - bottom);

            _scaleX = ActualWidth / width;
            _scaleY = ActualHeight / _streamCount / height;

            _offsetX = -left;
            _offsetY = -bottom;

            if (_scaleX == 0.0 || _scaleY == 0.0) return;

            var from = new Point
            {
                X = ScaleX(0),
                Y = ScaleY((double)data.First(), streamIndex)
            };
            int index = 0;

            foreach (var val in data.Skip(1))
            {
                var to = new Point
                {
                    X = ScaleX(index++ * stepWidth),
                    Y = ScaleY((double)val, streamIndex)
                };
                context.DrawLine(Pens[streamIndex % Pens.Length], from, to);

                from = to;
            }
        }
    }
}
