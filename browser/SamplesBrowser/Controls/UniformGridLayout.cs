using Microsoft.Maui.Layouts;
using Microsoft.Maui.Controls;

namespace SamplesBrowser.Controls;

/// <summary>
/// Lays its children out in rows of equal-width columns, as WinUI's UniformGridLayout does for the
/// card grids: as many columns as fit at <see cref="MinItemWidth"/>, then each column stretched to
/// share the width. A row is as tall as its tallest child.
/// </summary>
public class UniformGridLayout : Layout
{
    public static readonly BindableProperty MinItemWidthProperty =
        BindableProperty.Create(nameof(MinItemWidth), typeof(double), typeof(UniformGridLayout), 300d,
            propertyChanged: (b, o, n) => ((UniformGridLayout)b).InvalidateMeasure());

    public static readonly BindableProperty MinColumnSpacingProperty =
        BindableProperty.Create(nameof(MinColumnSpacing), typeof(double), typeof(UniformGridLayout), 12d,
            propertyChanged: (b, o, n) => ((UniformGridLayout)b).InvalidateMeasure());

    public static readonly BindableProperty MinRowSpacingProperty =
        BindableProperty.Create(nameof(MinRowSpacing), typeof(double), typeof(UniformGridLayout), 12d,
            propertyChanged: (b, o, n) => ((UniformGridLayout)b).InvalidateMeasure());

    public double MinItemWidth
    {
        get => (double)GetValue(MinItemWidthProperty);
        set => SetValue(MinItemWidthProperty, value);
    }

    public double MinColumnSpacing
    {
        get => (double)GetValue(MinColumnSpacingProperty);
        set => SetValue(MinColumnSpacingProperty, value);
    }

    public double MinRowSpacing
    {
        get => (double)GetValue(MinRowSpacingProperty);
        set => SetValue(MinRowSpacingProperty, value);
    }

    protected override ILayoutManager CreateLayoutManager() => new Manager(this);

    private sealed class Manager : ILayoutManager
    {
        private readonly UniformGridLayout _layout;
        private double[] _rowHeights = Array.Empty<double>();
        private double _columnWidth;
        private int _columns = 1;

        public Manager(UniformGridLayout layout) => _layout = layout;

        public Size Measure(double widthConstraint, double heightConstraint)
        {
            var padding = _layout.Padding;
            var available = double.IsInfinity(widthConstraint)
                ? _layout.MinItemWidth
                : Math.Max(0, widthConstraint - padding.HorizontalThickness);
            var spacing = _layout.MinColumnSpacing;
            _columns = Math.Max(1, (int)Math.Floor((available + spacing) / (_layout.MinItemWidth + spacing)));
            _columnWidth = Math.Max(0, (available - spacing * (_columns - 1)) / _columns);

            var children = _layout.Where(c => c.Visibility != Visibility.Collapsed).ToList();
            var rows = (children.Count + _columns - 1) / _columns;
            _rowHeights = new double[rows];
            for (var i = 0; i < children.Count; i++)
            {
                var size = children[i].Measure(_columnWidth, double.PositiveInfinity);
                var row = i / _columns;
                _rowHeights[row] = Math.Max(_rowHeights[row], size.Height);
            }
            var height = _rowHeights.Sum() + _layout.MinRowSpacing * Math.Max(0, rows - 1) + padding.VerticalThickness;
            return new Size(available + padding.HorizontalThickness, height);
        }

        public Size ArrangeChildren(Rect bounds)
        {
            var padding = _layout.Padding;
            var children = _layout.Where(c => c.Visibility != Visibility.Collapsed).ToList();
            var y = bounds.Top + padding.Top;
            for (var row = 0; row < _rowHeights.Length; row++)
            {
                var x = bounds.Left + padding.Left;
                for (var col = 0; col < _columns; col++)
                {
                    var index = row * _columns + col;
                    if (index >= children.Count) break;
                    children[index].Arrange(new Rect(x, y, _columnWidth, _rowHeights[row]));
                    x += _columnWidth + _layout.MinColumnSpacing;
                }
                y += _rowHeights[row] + _layout.MinRowSpacing;
            }
            return bounds.Size;
        }
    }
}
