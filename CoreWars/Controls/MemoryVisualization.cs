using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using CoreWars.Core;
using CoreWars.Models;

namespace CoreWars.Controls;

/// <summary>
/// Custom control to visualize MARS memory
/// </summary>
public class MemoryVisualization : Canvas
{
    private Mars? _mars;
    private readonly List<Rectangle> _cells = [];
    private const int CellSize = 4;
    private int _columns;

    public static readonly DependencyProperty MarsProperty =
        DependencyProperty.Register(nameof(Mars), typeof(Mars), typeof(MemoryVisualization),
            new PropertyMetadata(null, OnMarsChanged));

    public Mars? Mars
    {
        get => (Mars?)GetValue(MarsProperty);
        set => SetValue(MarsProperty, value);
    }

    private static void OnMarsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is MemoryVisualization visualization)
        {
            visualization._mars = e.NewValue as Mars;
            visualization.InitializeVisualization();
        }
    }

    protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
    {
        base.OnRenderSizeChanged(sizeInfo);
        InitializeVisualization();
    }

    private void InitializeVisualization()
    {
        if (_mars == null || ActualWidth < 10 || ActualHeight < 10)
            return;

        Children.Clear();
        _cells.Clear();

        _columns = (int)(ActualWidth / CellSize);
        int rows = (int)Math.Ceiling((double)_mars.MemorySize / _columns);

        Width = _columns * CellSize;
        Height = rows * CellSize;

        for (int i = 0; i < _mars.MemorySize; i++)
        {
            var rect = new Rectangle
            {
                Width = CellSize,
                Height = CellSize,
                Fill = Brushes.Black,
                Stroke = Brushes.Gray,
                StrokeThickness = 0.1
            };

            int x = i % _columns;
            int y = i / _columns;

            Canvas.SetLeft(rect, x * CellSize);
            Canvas.SetTop(rect, y * CellSize);

            Children.Add(rect);
            _cells.Add(rect);
        }

        UpdateVisualization();
    }

    public void UpdateVisualization()
    {
        if (_mars == null || _cells.Count != _mars.MemorySize)
            return;

        for (int i = 0; i < _mars.MemorySize; i++)
        {
            Instruction inst = _mars.Memory[i];
            _cells[i].Fill = GetColorForInstruction(inst);
        }
    }

    public void HighlightCell(int address)
    {
        if (address >= 0 && address < _cells.Count)
        {
            _cells[address].Stroke = Brushes.Yellow;
            _cells[address].StrokeThickness = 2;

            // Reset after a short delay
            Dispatcher.InvokeAsync(async () =>
            {
                await Task.Delay(100);
                if (address < _cells.Count)
                {
                    _cells[address].Stroke = Brushes.Gray;
                    _cells[address].StrokeThickness = 0.1;
                }
            });
        }
    }

    private static Brush GetColorForInstruction(Instruction inst)
    {
        if (inst.Owner == -1)
            return Brushes.Black; // Empty

        // Different colors for different warriors
        Color baseColor = inst.Owner switch
        {
            0 => Colors.Red,
            1 => Colors.Blue,
            2 => Colors.Green,
            3 => Colors.Yellow,
            _ => Colors.Gray
        };

        // Vary intensity based on opcode
        double intensity = inst.OpCode switch
        {
            OpCode.DAT => 0.5,
            OpCode.SPL => 1.0,
            OpCode.JMP => 0.8,
            _ => 0.7
        };

        return new SolidColorBrush(Color.FromRgb(
            (byte)(baseColor.R * intensity),
            (byte)(baseColor.G * intensity),
            (byte)(baseColor.B * intensity)
        ));
    }
}
