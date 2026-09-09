using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Markup.Xaml;
using Avalonia.Threading;

namespace AutoClicker.Views;

public partial class MarkerWindow : Window
{
    private const double MarkerSizeDip = 28d;

    private readonly TextBlock _numberText;
    private bool _suppressMove;
    private bool _dragging;
    private PixelPoint _dragStartPointerScreen;
    private PixelPoint _dragStartWindowPosition;
    private PixelPoint _targetPoint;

    public int PointNumber { get; private set; }
    public bool IsDragging => _dragging;
    public event EventHandler<PixelPoint>? TargetChanged;
    public event EventHandler? DragStateChanged;

    // Required by Avalonia's runtime XAML loader.
    public MarkerWindow() : this(1, new PixelPoint(0, 0))
    {
    }

    public MarkerWindow(int pointNumber, PixelPoint target)
    {
        AvaloniaXamlLoader.Load(this);
        _numberText = this.FindControl<TextBlock>("NumberText")!;
        PointNumber = pointNumber;
        _numberText.Text = pointNumber.ToString();
        _targetPoint = target;

        PointerPressed += OnPointerPressed;
        PointerMoved += OnPointerMoved;
        PointerReleased += OnPointerReleased;
        PointerCaptureLost += (_, _) => EndDrag();

        // A transparent top-level window can be nudged by a window manager when it is
        // hidden/shown again. Keep the marker's visual centre locked to the stored target.
        PositionChanged += (_, _) =>
        {
            if (!_dragging && !_suppressMove)
                ApplyTargetPosition();
        };

        Opened += (_, _) => ReapplyTargetPosition();
        ApplyTargetPosition();
    }

    public void SetPointNumber(int number)
    {
        PointNumber = number;
        _numberText.Text = number.ToString();
    }

    public PixelPoint GetTargetPoint() => _targetPoint;

    public void SetTargetPoint(PixelPoint target)
    {
        _targetPoint = target;
        ApplyTargetPosition();
    }

    /// <summary>
    /// Re-applies the exact physical-pixel target immediately and once more after the
    /// current window-manager/layout cycle. This prevents the small vertical drift that
    /// can otherwise occur after closing a modal dialog or showing a hidden marker.
    /// </summary>
    public void ReapplyTargetPosition()
    {
        ApplyTargetPosition();
        Dispatcher.UIThread.Post(ApplyTargetPosition, DispatcherPriority.Background);
    }

    private PixelPoint GetCenterOffsetPixels()
    {
        var scale = RenderScaling > 0 ? RenderScaling : 1d;
        var halfSize = (int)Math.Round((MarkerSizeDip / 2d) * scale, MidpointRounding.AwayFromZero);
        return new PixelPoint(halfSize, halfSize);
    }

    private PixelPoint ExpectedWindowPosition()
    {
        var offset = GetCenterOffsetPixels();
        return new PixelPoint(_targetPoint.X - offset.X, _targetPoint.Y - offset.Y);
    }

    private void ApplyTargetPosition()
    {
        var expected = ExpectedWindowPosition();
        if (Position.Equals(expected))
            return;

        _suppressMove = true;
        try
        {
            Position = expected;
        }
        finally
        {
            _suppressMove = false;
        }
    }

    private void UpdateTargetFromPosition(bool notify)
    {
        if (_suppressMove)
            return;

        var offset = GetCenterOffsetPixels();
        _targetPoint = new PixelPoint(Position.X + offset.X, Position.Y + offset.Y);
        if (notify)
            TargetChanged?.Invoke(this, _targetPoint);
    }

    private void OnPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        var point = e.GetCurrentPoint(this);
        if (!point.Properties.IsLeftButtonPressed)
            return;

        _dragging = true;
        _dragStartPointerScreen = Avalonia.VisualExtensions.PointToScreen(this, e.GetPosition(this));
        _dragStartWindowPosition = Position;
        e.Pointer.Capture(this);
        e.Handled = true;
        DragStateChanged?.Invoke(this, EventArgs.Empty);
    }

    private void OnPointerMoved(object? sender, PointerEventArgs e)
    {
        if (!_dragging)
            return;

        var currentPointerScreen = Avalonia.VisualExtensions.PointToScreen(this, e.GetPosition(this));
        var dx = currentPointerScreen.X - _dragStartPointerScreen.X;
        var dy = currentPointerScreen.Y - _dragStartPointerScreen.Y;

        _suppressMove = true;
        try
        {
            Position = new PixelPoint(_dragStartWindowPosition.X + dx, _dragStartWindowPosition.Y + dy);
        }
        finally
        {
            _suppressMove = false;
        }

        UpdateTargetFromPosition(notify: true);
        e.Handled = true;
    }

    private void OnPointerReleased(object? sender, PointerReleasedEventArgs e)
    {
        if (!_dragging)
            return;

        UpdateTargetFromPosition(notify: true);
        e.Pointer.Capture(null);
        EndDrag();
        e.Handled = true;
    }

    private void EndDrag()
    {
        if (!_dragging)
            return;

        _dragging = false;
        // Lock to the exact centre derived from the final target after capture is released.
        ReapplyTargetPosition();
        DragStateChanged?.Invoke(this, EventArgs.Empty);
    }
}
