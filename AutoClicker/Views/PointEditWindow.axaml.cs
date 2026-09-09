using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using AutoClicker.Models;
using AutoClicker.Services;

namespace AutoClicker.Views;

public partial class PointEditWindow : Window
{
    private readonly NumericUpDown _xBox;
    private readonly NumericUpDown _yBox;
    private readonly NumericUpDown _delayBox;
    private readonly ComboBox _unitBox;

    public int XValue => (int)Math.Clamp(_xBox.Value ?? 0m, 0m, AppLimits.MaxCoordinate);
    public int YValue => (int)Math.Clamp(_yBox.Value ?? 0m, 0m, AppLimits.MaxCoordinate);
    public decimal DelayValue => Math.Clamp(_delayBox.Value ?? AppLimits.MinDelayFor(DelayUnit), AppLimits.MinDelayFor(DelayUnit), AppLimits.MaxDelayFor(DelayUnit));
    public DelayUnit DelayUnit => _unitBox.SelectedIndex switch
    {
        1 => DelayUnit.Second,
        2 => DelayUnit.Minute,
        _ => DelayUnit.Millisecond
    };

    // Required by Avalonia's runtime XAML loader.
    public PointEditWindow() : this(new ClickPoint { Number = 1 })
    {
    }

    public PointEditWindow(ClickPoint point)
    {
        AvaloniaXamlLoader.Load(this);
        _xBox = this.FindControl<NumericUpDown>("XBox")!;
        _yBox = this.FindControl<NumericUpDown>("YBox")!;
        _delayBox = this.FindControl<NumericUpDown>("DelayBox")!;
        _unitBox = this.FindControl<ComboBox>("UnitBox")!;

        ApplyLanguage(point.Number);
        _xBox.Value = Math.Clamp(point.X, 0, AppLimits.MaxCoordinate);
        _yBox.Value = Math.Clamp(point.Y, 0, AppLimits.MaxCoordinate);
        _unitBox.SelectedIndex = point.DelayUnit switch
        {
            DelayUnit.Second => 1,
            DelayUnit.Minute => 2,
            _ => 0
        };
        UpdateLimits();
        _delayBox.Value = Math.Clamp(point.DelayValue, AppLimits.MinDelayFor(point.DelayUnit), AppLimits.MaxDelayFor(point.DelayUnit));

        _unitBox.SelectionChanged += (_, _) => UpdateLimits();
        this.FindControl<Button>("SaveButton")!.Click += (_, _) => Close(true);
        this.FindControl<Button>("CancelButton")!.Click += (_, _) => Close(false);
    }

    private void ApplyLanguage(int pointNumber)
    {
        Title = LocalizationService.T("dialog.point.title");
        this.FindControl<TextBlock>("TitleText")!.Text = LocalizationService.T("dialog.point.heading", pointNumber);
        this.FindControl<TextBlock>("DelayLabelText")!.Text = LocalizationService.T("dialog.point.delay");
        this.FindControl<TextBlock>("NoteText")!.Text = LocalizationService.T("dialog.point.note");
        this.FindControl<ComboBoxItem>("MillisecondsItem")!.Content = LocalizationService.T("unit.ms");
        this.FindControl<ComboBoxItem>("SecondsItem")!.Content = LocalizationService.T("unit.second");
        this.FindControl<ComboBoxItem>("MinutesItem")!.Content = LocalizationService.T("unit.minute");
        this.FindControl<Button>("CancelButton")!.Content = LocalizationService.T("dialog.cancel");
        this.FindControl<Button>("SaveButton")!.Content = LocalizationService.T("dialog.point.save");
    }

    private void UpdateLimits()
    {
        var min = AppLimits.MinDelayFor(DelayUnit);
        var max = AppLimits.MaxDelayFor(DelayUnit);
        _delayBox.Minimum = min;
        _delayBox.Maximum = max;
        _delayBox.Increment = DelayUnit == DelayUnit.Millisecond ? 100m : 1m;
        _delayBox.Value = Math.Clamp(_delayBox.Value ?? min, min, max);
    }
}
