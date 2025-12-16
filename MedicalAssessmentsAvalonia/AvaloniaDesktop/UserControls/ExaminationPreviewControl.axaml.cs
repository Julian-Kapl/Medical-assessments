using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using Core.Entities;
using Core.Extensions;

namespace AvaloniaDesktop.UserControls;

public partial class ExaminationPreviewControl : UserControl
{
    public ExaminationPreviewControl()
    {
        InitializeComponent();
        DataStreamsProperty.Changed.AddClassHandler<ExaminationPreviewControl>(OnStreamsChanged);
    }
    
    public static readonly StyledProperty<List<DataStream>> DataStreamsProperty =
        AvaloniaProperty.Register<ExaminationPreviewControl, List<DataStream>>(
            nameof(List<DataStream>), 
            new List<DataStream>(), 
            defaultBindingMode: BindingMode.TwoWay);
    
    private static void OnStreamsChanged(ExaminationPreviewControl sender, AvaloniaPropertyChangedEventArgs e)
    {
        sender.InvalidateVisual();
    }

    public List<DataStream> DataStreams
    {
        get => GetValue(DataStreamsProperty);
        set => SetValue(DataStreamsProperty, value);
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
    
    public override void Render(DrawingContext drawingContext)
    {
        var from = new Point(0, 0);
        var to = new Point(Bounds.Width, Bounds.Height);
        drawingContext.DrawLine(Pens[3], from, to);
        DrawDataStreams(drawingContext);
    }

    private double _scaleX = 1.0;
    private double _scaleY = 1.0;
    private double _offsetX = 1.0;
    private double _offsetY = 1.0;

    private int _streamCount = 0;

    double ScaleX(double x) => (x + _offsetX) * _scaleX;
    double ScaleY(double y, int idx) => Bounds.Height - (Bounds.Height * idx / _streamCount) - ((y + _offsetY) * _scaleY);

    private void DrawDataStreams(DrawingContext context)
    {
        // TODO: draw all streams
    }

    private void DrawDataStream(DrawingContext context, DataStream dataStream, int streamIndex)
    {
        var data = dataStream.Values.ParseToDecimalList(';');

        var stepWidth = Bounds.Width / (double)data.Count;

        var left = 0;
        var right = stepWidth * data.Count;

        var bottom = (double)data.Min();
        var top = (double)data.Max();

        var width = (double)(right - left);
        var height = (double)(top - bottom);

        _scaleX = Bounds.Width / width;
        _scaleY = Bounds.Height / _streamCount / height;

        _offsetX = -left;
        _offsetY = -bottom;

        if (_scaleX == 0.0 || _scaleY == 0.0) return;

        var from = new Point(ScaleX(0), ScaleY((double)data.First(), streamIndex));
        int index = 0;

        foreach (var val in data.Skip(1))
        {
            var to = new Point(ScaleX(index++ * stepWidth), ScaleY((double)val, streamIndex));
            context.DrawLine(Pens[streamIndex % Pens.Length], from, to);

            from = to;
        }
    }

}